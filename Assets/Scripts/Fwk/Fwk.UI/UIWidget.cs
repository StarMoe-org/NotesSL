using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Fwk.Display;
using Fwk.Utility;
using JetBrains.Annotations;
using UnityEngine;

namespace Fwk.UI
{
	public abstract class UIWidget : MonoBehaviour
	{
		private sealed class RenderModeOverrideHandle : IDisposable
		{
			private UIWidget _owner;

			public RenderMode RenderMode { get; }

			public RenderModeOverrideHandle(UIWidget owner, RenderMode renderMode)
			{
				_owner = owner;
				RenderMode = renderMode;
			}

			public void Dispose()
			{
				if (!(_owner == null))
				{
					_owner.ReleaseRenderModeOverride(this);
					_owner = null;
				}
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003COpen_003Ed__73 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public UIWidget _003C_003E4__this;

			public CancellationToken token;

			public TransitionType transitionType;

			internal CancellationTokenSource _003ClinkedTokenSource_003E5__2;

			internal UniTask.Awaiter _003C_003Eu__1;

			public void MoveNext()
			{
				int num2;
				Exception exception;
				try
				{
					int num = _003C_003E1__state;
					UIWidget uIWidget = _003C_003E4__this;
					if (num != 0)
					{
						if (!uIWidget.IsShowing || uIWidget.ForceOpen)
						{
							uIWidget._transitionCancelTokenSource?.Cancel();
							uIWidget._transitionCancelTokenSource?.Dispose();
							uIWidget._transitionCancelTokenSource = new CancellationTokenSource();
							_003ClinkedTokenSource_003E5__2 = CancellationTokenSource.CreateLinkedTokenSource(token, uIWidget._transitionCancelTokenSource.Token);
							goto IL_01b2;
						}
						goto end_IL_0006;
					}
					IL_01b2:
					bool flag = default;
					Exception ex;
					try
					{
						UniTask.Awaiter awaiter;
						if (num == 0)
						{
							awaiter = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							_003C_003E1__state = -1;
							flag = true;
						}
						else
						{
							flag = (uint)num >> 31 != 0;
							uIWidget.IsOpening = true;
							flag = (uint)num >> 31 != 0;
							uIWidget.Show();
							flag = (uint)num >> 31 != 0;
							Action<UIWidget> onOpened = uIWidget._onOpened;
							if (onOpened != null)
							{
								flag = (uint)num >> 31 != 0;
								onOpened(uIWidget);
							}
							CancellationTokenSource cancellationTokenSource = _003ClinkedTokenSource_003E5__2;
							flag = (uint)num >> 31 != 0;
							TransitionType transitionType = this.transitionType;
							flag = (uint)num >> 31 != 0;
							CancellationToken cancellationToken = cancellationTokenSource.Token;
							flag = (uint)num >> 31 != 0;
							flag = (uint)num >> 31 != 0;
							UniTask task = uIWidget.OnOpen(transitionType, cancellationToken);
							flag = (uint)num >> 31 != 0;
							flag = (uint)num >> 31 != 0;
							if (task.Status != UniTaskStatus.Pending)
							{
								awaiter = new UniTask.Awaiter(in task);
								goto IL_04da;
							}
							_003C_003E1__state = 0;
							_003C_003Eu__1 = new UniTask.Awaiter(in task);
							flag = false;
							UniTask.Awaiter awaiter2 = new UniTask.Awaiter(in task);
							flag = false;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
							goto end_IL_01b2;
						}
						IL_04da:
						awaiter.GetResult();
						ex = null;
						num2 = 14;
						goto IL_0545;
						end_IL_01b2:;
					}
					catch (Exception ex2)
					{
						ex = ex2;
						num2 = 0;
						goto IL_0545;
					}
					flag = false;
					num2 = 13;
					ex = null;
					IL_0545:
					try
					{
						if (flag)
						{
							uIWidget.IsOpening = false;
						}
						if (ex != null)
						{
							throw ex;
						}
						switch (num2)
						{
						case 14:
							num2 = 4;
							goto end_IL_0545;
						case 0:
							num2 = 4;
							goto end_IL_0545;
						}
						goto IL_06a2;
						end_IL_0545:;
					}
					finally
					{
						if (flag)
						{
							((IDisposable)_003ClinkedTokenSource_003E5__2)?.Dispose();
						}
					}
					end_IL_0006:;
				}
				catch (Exception ex3)
				{
					exception = ex3;
					goto IL_0713;
				}
				goto IL_06e8;
				IL_06a2:
				if (num2 != 4)
				{
					if (num2 != 0)
					{
						return;
					}
					exception = null;
					goto IL_0713;
				}
				IL_06e8:
				_003C_003E1__state = -2;
				_003ClinkedTokenSource_003E5__2 = null;
				_003C_003Et__builder.SetResult();
				return;
				IL_0713:
				_003C_003E1__state = -2;
				_003ClinkedTokenSource_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
			}

			[DebuggerHidden]
			public void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				_003C_003Et__builder.SetStateMachine(stateMachine);
			}
		}

		[Header("UIWidgetの重なり順設定")]
		[SerializeField]
		private CanvasSortOrder _canvasSortOrder;

		[Header("UIWidgetに含まれるCanvasのリスト")]
		[SerializeField]
		private List<Canvas> _canvases = new List<Canvas>();

		[Header("UIメイン画面として扱うか\n画面内に他にメインとなるWidgetが存在してパーツ的に扱う場合はOFF")]
		[SerializeField]
		private bool _isMainWidget = true;

		[Header("表示時に全画面ブラーで後ろをぼかすか")]
		[SerializeField]
		private bool _useBlur;

		[Header("全画面ブラーのアニメーション時間（秒）。0で即時表示")]
		[SerializeField]
		private float _blurDuration;

		[Header("グラスモーフィズムを使用するか")]
		[SerializeField]
		private bool _useGlassMorphism;

		[Header("アセットスロットの最上位ノード（「アセットスロット一覧を更新」で設定）")]
		[SerializeField]
		private List<UIAssetSlotNode> _assetSlotRoots = new List<UIAssetSlotNode>();

		private RenderMode? _requestedRenderMode;

		private readonly List<RenderModeOverrideHandle> _renderModeOverrides = new List<RenderModeOverrideHandle>();

		private bool _isKilled;

		private Action<UIWidget> _onShown;

		private Action<UIWidget> _onHidden;

		private Action<UIWidget> _onOpened;

		private Action<UIWidget, bool> _onClosing;

		private Action<UIWidget, bool> _onClosed;

		private int _uiLayerId;

		private readonly List<Camera> _canvasDefaultCameras = new List<Camera>();

		private readonly UsingFlag _warmingUp = new UsingFlag();

		private int _additionalSortOrder;

		private CancellationTokenSource _transitionCancelTokenSource;

		public CanvasSortOrder CanvasSortOrder => _canvasSortOrder;

		public int TrueCanvasSortOrder
		{
			get
			{
				List<Canvas> canvases = _canvases;
				if (canvases.Count >= 1)
				{
					return canvases[0].sortingOrder;
				}
				return 99999;
			}
		}

		public int CanvasesCount => _canvases.Count;

		public bool IsMainWidget => _isMainWidget;

		public bool UseBlur => _useBlur;

		public float BlurDuration => _blurDuration;

		public bool UseGlassMorphism => _useGlassMorphism;

		public bool IsShowing => gameObject.activeSelf;

		public bool IsOpening { get; private set; }

		public bool IsClosing { get; private set; }

		public bool IsWarmingUp => _warmingUp;

		protected bool ForceOpen { get; set; }

		public int AdditionalSortOrder => _additionalSortOrder;

		protected void SetUseBlur(bool useBlur)
		{
			_useBlur = useBlur;
		}

		protected virtual void Awake()
		{
			Hide();
		}

		public virtual void Kill()
		{
			if (!_isKilled)
			{
				ForceOpen = false;
				_isKilled = true;
				_onShown = null;
				_onHidden = null;
				_onOpened = null;
				_onClosing = null;
				_canvasDefaultCameras.Clear();
				_transitionCancelTokenSource?.Dispose();
				OnKilled();
			}
		}

		protected virtual void OnKilled()
		{
		}

		protected virtual void OnDestroy()
		{
			Kill();
		}

		public void OnCreate(Camera uiCamera, Action<UIWidget> onShown = null, Action<UIWidget> onHidden = null, Action<UIWidget> onOpened = null, Action<UIWidget, bool> onClosing = null, Action<UIWidget, bool> onClosed = null)
		{
			_uiLayerId = LayerMask.NameToLayer("UI");
			InitializeCamera(uiCamera);
			_onShown = onShown;
			_onHidden = onHidden;
			_onOpened = onOpened;
			_onClosing = onClosing;
			_onClosed = onClosed;
			InitLocalization();
		}

		private void InitializeCamera(Camera uiCamera)
		{
			foreach (Canvas canvase in _canvases)
			{
				if (canvase.gameObject.layer == _uiLayerId || canvase.worldCamera == null)
				{
					canvase.worldCamera = uiCamera;
				}
				_canvasDefaultCameras.Add(canvase.worldCamera);
			}
		}

		public void OnCameraChanged(Camera currentCamera, Camera mainCamera = null, int useMainCameraLayerId = 0, Camera subCamera = null, int useSubCameraLayerId = 0)
		{
			List<Canvas>.Enumerator enumerator = _canvases.GetEnumerator();
			int num = 0;
			try
			{
				while (enumerator.MoveNext())
				{
					Canvas current = enumerator.Current;
					if (mainCamera != null && current.gameObject.layer == useMainCameraLayerId)
					{
						current.worldCamera = mainCamera;
					}
					else if (subCamera != null && current.gameObject.layer == useSubCameraLayerId)
					{
						current.worldCamera = subCamera;
					}
					else if (current.gameObject.layer == _uiLayerId)
					{
						current.worldCamera = currentCamera;
					}
					else
					{
						current.worldCamera = _canvasDefaultCameras[num];
					}
					num++;
				}
			}
			finally
			{
				enumerator.Dispose();
			}
		}

		public void OnUpdate(float deltaTime)
		{
			if (IsShowing)
			{
				OnUpdated(deltaTime);
			}
		}

		public virtual void OnUpdated(float deltaTime)
		{
		}

		public void Show()
		{
			if (!IsShowing || ForceOpen)
			{
				gameObject.SetActiveFast(active: true);
				OnShown();
				_onShown?.Invoke(this);
			}
		}

		protected virtual void OnShown()
		{
		}

		public void Hide()
		{
			if (IsShowing)
			{
				gameObject.SetActiveFast(active: false);
				OnHidden();
				_onHidden?.Invoke(this);
			}
		}

		protected virtual void OnHidden()
		{
		}

		public async UniTask Open(CancellationToken token)
		{
			await Open(TransitionType.None, token);
		}

		[AsyncStateMachine(typeof(_003COpen_003Ed__73))]
		public UniTask Open(TransitionType transitionType, CancellationToken token)
		{
			_003COpen_003Ed__73 obj = new _003COpen_003Ed__73
			{
				_003C_003E1__state = -1,
				_003C_003E4__this = this,
				token = token,
				transitionType = transitionType
			};
			obj.MoveNext();
			return ((AsyncUniTaskMethodBuilder)obj._003C_003Et__builder).Task;
		}

		protected virtual UniTask OnOpen(TransitionType transitionType, CancellationToken token)
		{
			return UniTask.CompletedTask;
		}

		public async UniTask Close(CancellationToken token)
		{
			await Close(TransitionType.None, keepBlurAndGrassMorphism: false, token);
		}

		public async UniTask Close(TransitionType transitionType, bool keepBlurAndGrassMorphism, CancellationToken token)
		{
			if (!IsShowing || IsClosing)
			{
				return;
			}
			Action<UIWidget, bool> onClosing = _onClosing;
			IsClosing = true;
			int num;
			bool arg = default;
			if (onClosing == null)
			{
				num = 0;
			}
			else
			{
				arg = keepBlurAndGrassMorphism;
				num = 1;
			}
			try
			{
				UniTask uniTask = default;
				switch (num)
				{
				case 1:
					onClosing(this, arg);
					goto default;
				default:
					uniTask = OnClose(transitionType, token);
					break;
				case 2:
					break;
				}
				await uniTask;
				Hide();
				_onClosed?.Invoke(this, keepBlurAndGrassMorphism);
			}
			finally
			{
				IsClosing = false;
			}
		}

		protected virtual UniTask OnClose(TransitionType transitionType, CancellationToken token)
		{
			return UniTask.CompletedTask;
		}

		public void SetSortOrder(CanvasSortOrder order)
		{
			if (order == CanvasSortOrder.None)
			{
				return;
			}
			List<Canvas> canvases = _canvases;
			_canvasSortOrder = order;
			List<Canvas>.Enumerator enumerator = canvases.GetEnumerator();
			CanvasSortOrder canvasSortOrder = order;
			try
			{
				while (enumerator.MoveNext())
				{
					enumerator.Current.sortingOrder = (int)canvasSortOrder;
					canvasSortOrder++;
				}
			}
			finally
			{
				enumerator.Dispose();
			}
		}

		public void SetAdditionalSortOrder(int additionalOrder)
		{
			if (_canvasSortOrder + -98304 == (CanvasSortOrder)1695)
			{
				return;
			}
			List<Canvas> canvases = _canvases;
			_additionalSortOrder = additionalOrder;
			List<Canvas>.Enumerator enumerator = canvases.GetEnumerator();
			int num = additionalOrder;
			try
			{
				while (enumerator.MoveNext())
				{
					enumerator.Current.sortingOrder = (int)(num + _canvasSortOrder);
					num++;
				}
			}
			finally
			{
				enumerator.Dispose();
			}
		}

		public void ResetAdditionalSortOrder()
		{
			SetAdditionalSortOrder(0);
		}

		public void SetSortingLayer(string layerName)
		{
			foreach (Canvas canvase in _canvases)
			{
				canvase.sortingLayerName = layerName;
			}
		}

		public void ResetSortingLayer()
		{
			foreach (Canvas canvase in _canvases)
			{
				canvase.sortingLayerName = "Default";
			}
		}

		public void SetRenderMode(RenderMode renderMode)
		{
			RenderMode? renderMode2 = null;
			_requestedRenderMode = renderMode;
			ApplyEffectiveRenderMode();
		}

		public RenderMode GetRenderMode()
		{
			if (((RenderMode?)_requestedRenderMode).HasValue)
			{
				return _requestedRenderMode.Value;
			}
			List<Canvas> canvases = _canvases;
			if (canvases.Count != 0)
			{
				return canvases[0].renderMode;
			}
			return RenderMode.ScreenSpaceOverlay;
		}

		[MustUseReturnValue]
		public IDisposable AcquireRenderModeOverride(RenderMode renderMode)
		{
			if (!((RenderMode?)_requestedRenderMode).HasValue)
			{
				List<Canvas> canvases = _canvases;
				RenderMode value = ((canvases.Count >= 1) ? canvases[0].renderMode : RenderMode.ScreenSpaceOverlay);
				RenderMode? renderMode2 = null;
				_requestedRenderMode = value;
			}
			RenderModeOverrideHandle renderModeOverrideHandle = new RenderModeOverrideHandle(this, renderMode);
			_renderModeOverrides.Add(renderModeOverrideHandle);
			ApplyEffectiveRenderMode();
			return renderModeOverrideHandle;
		}

		private void ReleaseRenderModeOverride(RenderModeOverrideHandle handle)
		{
			if (_renderModeOverrides.Remove(handle))
			{
				ApplyEffectiveRenderMode();
			}
		}

		private void ApplyEffectiveRenderMode()
		{
			List<RenderModeOverrideHandle> renderModeOverrides = _renderModeOverrides;
			int count = renderModeOverrides.Count;
			RenderMode renderMode = ((count <= 0) ? GetRenderMode() : renderModeOverrides[count + -1].RenderMode);
			foreach (Canvas canvase in _canvases)
			{
				canvase.renderMode = renderMode;
			}
		}

		protected virtual void InitLocalization()
		{
		}
	}
}
