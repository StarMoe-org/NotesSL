using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cpp2CS;
using Cpp2CS.Layouts;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Fwk.Cam;
using Fwk.Generic;
using Fwk.Resource;
using Fwk.Sound;
using JetBrains.Annotations;
using UnityEngine;

namespace Fwk.UI
{
	public sealed class UIManager : SingletonBehaviour<UIManager>
	{
		private sealed class BlurSuppressionScope : IDisposable
		{
			private readonly IDisposable _suppression;

			private UIManager _owner;

			public BlurSuppressionScope(UIManager owner)
			{
				_owner = owner;
				_suppression = owner._blurController.AcquireSuppression();
				owner.RefreshMainWidget();
			}

			public void Dispose()
			{
				if (!(_owner == null))
				{
					_suppression.Dispose();
					UIManager owner = _owner;
					_owner = null;
					owner.RefreshMainWidget();
				}
			}
		}

		private sealed class WidgetRenderModeOverrideScope : IDisposable
		{
			private readonly Predicate<UIWidget> _predicate;

			private readonly RenderMode _renderMode;

			private readonly Dictionary<UIWidget, IDisposable> _handles = new Dictionary<UIWidget, IDisposable>();

			private readonly List<UIWidget> _releaseBuffer = new List<UIWidget>();

			private UIManager _owner;

			public WidgetRenderModeOverrideScope(UIManager owner, Predicate<UIWidget> predicate, RenderMode renderMode)
			{
				_owner = owner;
				_predicate = predicate;
				_renderMode = renderMode;
			}

			public void Refresh(List<UIWidget> widgets)
			{
				if (_owner == null)
				{
					return;
				}
				foreach (UIWidget widget in widgets)
				{
					if (!(widget == null) && !_handles.ContainsKey(widget) && _predicate(widget))
					{
						_handles[widget] = widget.AcquireRenderModeOverride(_renderMode);
					}
				}
				_releaseBuffer.Clear();
				foreach (KeyValuePair<UIWidget, IDisposable> handle in _handles)
				{
					if (handle.Key == null || !widgets.Contains(handle.Key) || !_predicate(handle.Key))
					{
						_releaseBuffer.Add(handle.Key);
					}
				}
				foreach (UIWidget item in _releaseBuffer)
				{
					if (_handles.TryGetValue(item, out var value))
					{
						value?.Dispose();
						bool flag = _handles.Remove(item);
					}
				}
				_releaseBuffer.Clear();
			}

			public void Dispose()
			{
				if (_owner == null)
				{
					return;
				}
				foreach (IDisposable value in _handles.Values)
				{
					value?.Dispose();
				}
				_handles.Clear();
				_owner.RemoveRenderModeOverrideScope(this);
				_owner = null;
			}
		}

		[SerializeField]
		private Transform _container;

		private readonly Dictionary<UIWidget, ResourceHandle> _createdWidgetMap = new Dictionary<UIWidget, ResourceHandle>();

		private readonly List<UIWidget> _containerWidgets = new List<UIWidget>();

		private readonly List<UIWidget> _activeWidgets = new List<UIWidget>();

		private readonly List<UIWidget> _mainWidgets = new List<UIWidget>();

		private readonly List<UIWidget> _externalWidgets = new List<UIWidget>();

		private readonly List<WidgetRenderModeOverrideScope> _renderModeOverrideScopes = new List<WidgetRenderModeOverrideScope>();

		[SerializeField]
		private UICameraController _cameraController;

		[SerializeField]
		private UIInputController _inputController;

		[SerializeField]
		private UISoundEffectCatalog _uiSoundEffectCatalog;

		private readonly UIBlurController _blurController = new UIBlurController();

		private ISoundPlaySe _soundPlaySe;

		public CanvasSortOrder CurrentMainWidgetSortOrder { get; private set; }

		protected override void OnDestroySingleton()
		{
			_blurController?.Kill();
		}

		protected override UniTask OnKillAsync(CancellationToken cancellationToken)
		{
			ReleaseAllWidgetRenderModeOverrides();
			List<UIWidget> list = new List<UIWidget>(_createdWidgetMap.Keys);
			int count = list.Count;
			if (count + -1 >= 0)
			{
				int num = count + -1;
				while (true)
				{
					DestroyUIWidget(list[num]);
					if (num + -1 == -1)
					{
						break;
					}
					num += -1;
				}
			}
			UseMainCamera();
			_cameraController.SoftReset();
			_blurController.SoftReset();
			_inputController.SoftReset();
			_createdWidgetMap.Clear();
			_containerWidgets.Clear();
			_activeWidgets.Clear();
			_mainWidgets.Clear();
			_externalWidgets.Clear();
			return UniTask.CompletedTask;
		}

		public void Boot(ICamera main, ICamera sub, ISoundPlaySe soundPlaySe)
		{
			_soundPlaySe = soundPlaySe;
			_cameraController.Init(main, sub);
			_blurController._activeWidgetsRef = _activeWidgets;
			_inputController.Init();
			if (_cameraController is null)
			{
				throw new NullReferenceException();
			}
			if (_blurController == null)
			{
				throw new NullReferenceException();
			}
			_inputController.Setup();
		}

		public async UniTask<T> CreateUIWidgetAsync<T>(CancellationToken token) where T : UIWidget
		{
			return await CreateUIWidgetAsync<T>("UI/Prefab/" + typeof(T).Name, token);
		}

		public UniTask<T> CreateRequiredUIWidgetAsync<T>(CancellationToken token) where T : UIWidget
		{
			return CreateRequiredUIWidgetAsync<T>("UI/Prefab/" + typeof(T).Name, token);
		}

		public async UniTask<T> CreateRequiredUIWidgetAsync<T>(string assetAddress, CancellationToken token) where T : UIWidget
		{
			T widget = await CreateUIWidgetAsync<T>(assetAddress, token);
			if (widget == null)
			{
				throw new InvalidOperationException("Failed to create required UI widget: " + assetAddress);
			}
			return widget;
		}

		public async UniTask<T> CreateUIWidgetAsync<T>(string assetAddress, CancellationToken token) where T : UIWidget
		{
			ResourceHandle resourceHandle = await SingletonBehaviour<ResourceManager>.Instance.LoadAsync<GameObject>(assetAddress, token, _container);
			if (token.IsCancellationRequested)
			{
				resourceHandle.Dispose();
				token.ThrowIfCancellationRequested();
			}
			T val;
			if (resourceHandle.IsAvailable)
			{
				GameObject loadedGameObject = resourceHandle.GetLoadedGameObject();
				if (loadedGameObject == null)
				{
					Debug.LogError("Failed to load " + assetAddress + " (GameObject が null)");
					resourceHandle.Dispose();
					val = null;
				}
				else
				{
					val = loadedGameObject.GetComponent<T>();
					if (val == null)
					{
						string[] array = new string[5] { "Failed to load ", null, null, null, null };
						if ((uint)array.Length >> 1 << 1 == 0)
						{
							throw new IndexOutOfRangeException();
						}
						array[1] = assetAddress;
						array[2] = " (";
						string text = typeof(T).Name;
						if ((uint)array.Length >> 2 << 2 == 0)
						{
							throw new IndexOutOfRangeException();
						}
						array[3] = text;
						array[4] = " が付いていない。prefab の配線か、スクリプト参照の解決に失敗している)";
						Debug.LogError(string.Concat(array));
						resourceHandle.Dispose();
						val = null;
					}
					else
					{
						val.transform.SetParent(_container, worldPositionStays: false);
						_createdWidgetMap[val] = resourceHandle;
						_containerWidgets.Add(val);
						if (val.IsMainWidget)
						{
							_mainWidgets.Add(val);
						}
						if (val.UseGlassMorphism)
						{
							_blurController.AddGlassMorphismWidget(val);
						}
						Camera camera = _cameraController.CurrentCamera.Camera;
						Action<UIWidget> onShown = OnWidgetShown;
						Action<UIWidget> onHidden = OnWidgetHidden;
						Action<UIWidget> onOpened = OnWidgetOpened;
						Action<UIWidget, bool> onClosing = OnWidgetClosing;
						Action<UIWidget, bool> onClosed = OnWidgetClosed;
						val.OnCreate(camera, onShown, onHidden, onOpened, onClosing, onClosed);
					}
				}
			}
			else
			{
				Debug.LogError("Failed to load " + assetAddress + " (リソースが利用不可)");
				resourceHandle.Dispose();
				val = null;
			}
			return val;
		}

		public void DestroyUIWidget(UIWidget widget)
		{
			if (!(widget == null))
			{
				bool flag = _containerWidgets.Remove(widget);
				_blurController.RemoveSortingLayerApplied(widget);
				if (_createdWidgetMap.Remove(widget, out var value))
				{
					bool flag2 = _mainWidgets.Remove(widget);
					_blurController.RemoveGlassMorphismWidget(widget);
					bool flag3 = _activeWidgets.Remove(widget);
					widget.Kill();
					value.Dispose();
				}
				else
				{
					widget.Kill();
				}
			}
		}

		public void RegisterExternalWidget(UIWidget widget)
		{
			if (!_externalWidgets.Contains(widget))
			{
				if (widget.IsMainWidget)
				{
					_mainWidgets.Add(widget);
				}
				if (widget.UseGlassMorphism)
				{
					_blurController.AddGlassMorphismWidget(widget);
				}
				_externalWidgets.Add(widget);
				_containerWidgets.Add(widget);
				widget.transform.SetParent(_container, worldPositionStays: false);
				widget.OnCreate(_cameraController.CurrentCamera.Camera, OnWidgetShown, OnWidgetHidden, OnWidgetOpened, OnWidgetClosing, OnWidgetClosed);
			}
		}

		public void UnregisterExternalWidget(UIWidget widget)
		{
			if (_externalWidgets.Contains(widget))
			{
				if (_mainWidgets.Contains(widget))
				{
					bool flag = _mainWidgets.Remove(widget);
				}
				if (widget.UseGlassMorphism)
				{
					_blurController.RemoveGlassMorphismWidget(widget);
				}
				bool flag2 = _externalWidgets.Remove(widget);
				_containerWidgets.Remove(widget);
			}
		}

		private void OnWidgetShown(UIWidget target)
		{
			if (!_activeWidgets.Contains(target))
			{
				_activeWidgets.Add(target);
			}
			bool useGlassMorphism = target.UseGlassMorphism;
			UIBlurController blurController = _blurController;
			if (useGlassMorphism)
			{
				blurController.AddGlassMorphismWidget(target);
			}
			else
			{
				blurController.RemoveGlassMorphismWidget(target);
			}
			AdjustSortOrder(target);
			_blurController.ApplyBlurSortingLayerToShownWidget(target);
		}

		private void OnWidgetHidden(UIWidget target)
		{
			target.ResetAdditionalSortOrder();
			if (!_activeWidgets.Remove(target) || target.IsClosing)
			{
				return;
			}
			if (!target.UseBlur)
			{
				if (target.UseGlassMorphism)
				{
					RefreshMainWidget();
				}
			}
			else
			{
				RefreshMainWidget();
			}
		}

		private void OnWidgetOpened(UIWidget target)
		{
			if (!target.UseBlur)
			{
				if (target.UseGlassMorphism)
				{
					RefreshMainWidget();
				}
			}
			else
			{
				RefreshMainWidget();
			}
		}

		private void OnWidgetClosing(UIWidget target, bool keepBlurAndGrassMorphism)
		{
			bool useGlassMorphism = target.UseGlassMorphism;
			UIBlurController blurController = _blurController;
			if (useGlassMorphism)
			{
				blurController.AddGlassMorphismWidget(target);
			}
			else
			{
				blurController.RemoveGlassMorphismWidget(target);
			}
		}

		private void OnWidgetClosed(UIWidget target, bool keepBlurAndGrassMorphism)
		{
			if (keepBlurAndGrassMorphism)
			{
				return;
			}
			if (!target.UseBlur)
			{
				if (target.UseGlassMorphism)
				{
					RefreshMainWidget();
				}
			}
			else
			{
				RefreshMainWidget();
			}
		}

		public void RefreshMainWidget()
		{
			SwitchMainContentWidget(out var mainWidget);
			_blurController.SwitchBlurAndGlassMorphism(mainWidget);
		}

		private void AdjustSortOrder(UIWidget target)
		{
			List<UIWidget>.Enumerator enumerator = _activeWidgets.GetEnumerator();
			int num = 0;
			int additionalSortOrder;
			try
			{
				while (true)
				{
					additionalSortOrder = num;
					if (!enumerator.MoveNext())
					{
						break;
					}
					UIWidget current = enumerator.Current;
					additionalSortOrder = num;
					if (!(target == current))
					{
						additionalSortOrder = 0;
						additionalSortOrder = num;
						if (target.CanvasSortOrder == current.CanvasSortOrder)
						{
							additionalSortOrder = num;
							int canvasesCount = current.CanvasesCount;
							int additionalSortOrder2 = current.AdditionalSortOrder;
							num = ((canvasesCount + num <= additionalSortOrder2) ? (additionalSortOrder2 + 1) : (canvasesCount + num));
						}
					}
				}
				additionalSortOrder = num;
			}
			finally
			{
				enumerator.Dispose();
			}
			target.SetAdditionalSortOrder(additionalSortOrder);
		}

		private void SwitchMainContentWidget(out UIWidget mainWidget)
		{
			mainWidget = null;
			List<UIWidget>.Enumerator enumerator = _mainWidgets.GetEnumerator();
			int num = 0;
			try
			{
				while (enumerator.MoveNext())
				{
					UIWidget current = enumerator.Current;
					int trueCanvasSortOrder = current.TrueCanvasSortOrder;
					if (current.IsShowing && !current.IsClosing && !current.IsWarmingUp && trueCanvasSortOrder > num)
					{
						mainWidget = current;
						num = trueCanvasSortOrder;
					}
				}
			}
			finally
			{
				enumerator.Dispose();
			}
			CurrentMainWidgetSortOrder = ((mainWidget != null) ? mainWidget.CanvasSortOrder : CanvasSortOrder.World);
		}

		public void UseMainCamera()
		{
			_cameraController.UseMainCamera(_containerWidgets);
		}

		public void UseUICamera(CanvasSortOrder targetCanvasSortOrder = CanvasSortOrder.World, int useMainCameraLayerId = 0, int useSubCameraLayerId = 0)
		{
			_cameraController.UseUICamera(_containerWidgets, targetCanvasSortOrder, useMainCameraLayerId, useSubCameraLayerId);
		}

		[MustUseReturnValue]
		public IDisposable AcquireWidgetRenderModeOverride(Predicate<UIWidget> predicate, RenderMode renderMode)
		{
			WidgetRenderModeOverrideScope widgetRenderModeOverrideScope = new WidgetRenderModeOverrideScope(this, predicate, renderMode);
			_renderModeOverrideScopes.Add(widgetRenderModeOverrideScope);
			widgetRenderModeOverrideScope.Refresh(_containerWidgets);
			return widgetRenderModeOverrideScope;
		}

		public void RefreshWidgetRenderModeOverrides()
		{
			foreach (WidgetRenderModeOverrideScope renderModeOverrideScope in _renderModeOverrideScopes)
			{
				renderModeOverrideScope.Refresh(_containerWidgets);
			}
		}

		[MustUseReturnValue]
		public IDisposable AcquireBlurSuppression()
		{
			return new BlurSuppressionScope(this);
		}

		private void RemoveRenderModeOverrideScope(WidgetRenderModeOverrideScope scope)
		{
			_renderModeOverrideScopes.Remove(scope);
		}

		private void ReleaseAllWidgetRenderModeOverrides()
		{
			foreach (WidgetRenderModeOverrideScope item in new List<WidgetRenderModeOverrideScope>(_renderModeOverrideScopes))
			{
				item.Dispose();
			}
			_renderModeOverrideScopes.Clear();
		}

		public void StopBlur()
		{
			_blurController.StopBlur();
			_blurController.ResetAppliedSortingLayers();
		}

		public void StopGlassMorphism()
		{
			_blurController.StopGlassMorphism();
			_blurController.ResetAppliedSortingLayers();
		}

		public void PlayUISound(UISoundEffectType type, UISoundEffectPlayType playType = UISoundEffectPlayType.OneShot)
		{
			PlayUISound(_uiSoundEffectCatalog.GetSoundId(type), playType);
		}

		public void PlayUISound(long soundId, UISoundEffectPlayType playType = UISoundEffectPlayType.OneShot, bool loop = false)
		{
			ISoundPlaySe soundPlaySe = _soundPlaySe;
			if (soundPlaySe == null)
			{
				return;
			}
			switch (playType)
			{
			case UISoundEffectPlayType.OneShot:
				soundPlaySe.PlayOneShot(soundId, loop);
				break;
			case UISoundEffectPlayType.PlayIfNotPlaying:
				if (!soundPlaySe.IsSePlayingByMasterSoundId(soundId))
				{
					_soundPlaySe.PlayOneShot(soundId, loop);
				}
				break;
			case UISoundEffectPlayType.StopAndPlay:
				soundPlaySe.StopSeByMasterSoundId(soundId);
				_soundPlaySe.PlayOneShot(soundId, loop);
				break;
			}
		}
	}
}
