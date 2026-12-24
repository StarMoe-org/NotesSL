using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using Fwk.UI.Rendering;
using JetBrains.Annotations;
using UnityEngine;

namespace Fwk.UI
{
	public sealed class UIBlurController
	{
		private readonly struct BlurWidgetGroup
		{
			public readonly IReadOnlyList<UIWidget> FollowSubWidgets;

			public readonly IReadOnlyList<UIWidget> OtherSubWidgets;
		}

		private sealed class SuppressionHandle : IDisposable
		{
			private UIBlurController _owner;

			public SuppressionHandle(UIBlurController owner)
			{
				_owner = owner;
			}

			public void Dispose()
			{
				UIBlurController owner = _owner;
				if (owner != null)
				{
					int suppressCount = owner._suppressCount;
					_owner = null;
					owner._suppressCount = suppressCount + -1;
				}
			}
		}

		private readonly List<UIWidget> _glassMorphismWidgets = new List<UIWidget>();

		private readonly Dictionary<UIWidget, BlurWidgetGroup> _blurWidgetGroups = new Dictionary<UIWidget, BlurWidgetGroup>();

		internal List<UIWidget> _activeWidgetsRef;

		private CancellationTokenSource _cancellationTokenSource;

		private float _lastBlurDuration;

		private bool _isBlurStopping;

		private UIWidget _blurBaseMainWidget;

		private int _suppressCount;

		private readonly List<UIWidget> _sortingLayerAppliedWidgets = new List<UIWidget>();

		public void Kill()
		{
			ClearCancellationTokenSource();
		}

		public void SoftReset()
		{
			SwitchBlurAndGlassMorphism(null);
			RefreshCancellationTokenSource();
		}

		private void ClearCancellationTokenSource()
		{
			CancellationTokenSource cancellationTokenSource = _cancellationTokenSource;
			if (cancellationTokenSource != null)
			{
				cancellationTokenSource.Cancel();
				CancellationTokenSource cancellationTokenSource2 = _cancellationTokenSource;
				if (cancellationTokenSource2 == null)
				{
					_cancellationTokenSource = null;
					return;
				}
				cancellationTokenSource2.Dispose();
			}
			_cancellationTokenSource = null;
		}

		private void RefreshCancellationTokenSource()
		{
			ClearCancellationTokenSource();
			_cancellationTokenSource = new CancellationTokenSource();
		}

		public void AddGlassMorphismWidget(UIWidget widget)
		{
			if (!_glassMorphismWidgets.Contains(widget))
			{
				_glassMorphismWidgets.Add(widget);
			}
		}

		public void RemoveGlassMorphismWidget(UIWidget widget)
		{
			if (_glassMorphismWidgets.Contains(widget))
			{
				_glassMorphismWidgets.Remove(widget);
			}
		}

		[MustUseReturnValue]
		public IDisposable AcquireSuppression()
		{
			_suppressCount++;
			return new SuppressionHandle(this);
		}

		public void SwitchBlurAndGlassMorphism(UIWidget mainWidget)
		{
			ResetRecordedSortingLayers();
			UIWidget targetWidget;
			if (_suppressCount >= 1)
			{
				RefreshCancellationTokenSource();
				StopBlur();
				StopGlassMorphism();
				_lastBlurDuration = 0f;
				ResetAppliedSortingLayers();
			}
			else if (mainWidget != null && mainWidget.UseBlur)
			{
				if (UIRendererFeature.ExistsInstance() && UIRendererFeature.Instance.IsExecGlassMorphism())
				{
					StopGlassMorphism();
					ExecBlur();
				}
				else
				{
					ExecBlur(mainWidget.BlurDuration);
					_lastBlurDuration = mainWidget.BlurDuration;
				}
				SetBlurSortingLayer(mainWidget);
			}
			else if (TryGetFrontGlassMorphismWidget(out targetWidget))
			{
				StopBlur();
				ExecGlassMorphism();
				SetGlassMorphismSortingLayer(targetWidget);
			}
			else
			{
				StopBlur(_lastBlurDuration);
				StopGlassMorphism();
				_lastBlurDuration = 0f;
				ResetAppliedSortingLayers();
			}
		}

		public void ResetAppliedSortingLayers()
		{
			ResetRecordedSortingLayers();
			List<UIWidget> activeWidgetsRef = _activeWidgetsRef;
			if (activeWidgetsRef == null)
			{
				return;
			}
			foreach (UIWidget item in activeWidgetsRef)
			{
				item.ResetSortingLayer();
			}
		}

		private void ResetRecordedSortingLayers()
		{
			List<UIWidget> sortingLayerAppliedWidgets = _sortingLayerAppliedWidgets;
			for (int num = 0; num < sortingLayerAppliedWidgets.Count; num++)
			{
				UIWidget uIWidget = sortingLayerAppliedWidgets[num];
				if (!(uIWidget == null))
				{
					uIWidget.ResetSortingLayer();
				}
				sortingLayerAppliedWidgets = _sortingLayerAppliedWidgets;
			}
			sortingLayerAppliedWidgets.Clear();
		}

		private void RecordSortingLayerApplied(UIWidget widget)
		{
			if (!(widget == null) && !ContainsWidget(_sortingLayerAppliedWidgets, widget))
			{
				_sortingLayerAppliedWidgets.Add(widget);
			}
		}

		public void RemoveSortingLayerApplied(UIWidget widget)
		{
			int num = _sortingLayerAppliedWidgets.Count;
			if (num + -1 < 0)
			{
				return;
			}
			while (true)
			{
				if ((object)_sortingLayerAppliedWidgets[num + -1] == widget)
				{
					_sortingLayerAppliedWidgets.RemoveAt(num + -1);
				}
				if (num + -1 <= 0)
				{
					break;
				}
				num += -1;
			}
		}

		public void SetBlurSortingLayer(UIWidget mainWidget)
		{
			if (mainWidget == null)
			{
				return;
			}
			_blurBaseMainWidget = mainWidget;
			bool hasGroup = _blurWidgetGroups.TryGetValue(mainWidget, out var value);
			foreach (UIWidget item in _activeWidgetsRef)
			{
				if (!item.IsWarmingUp)
				{
					ApplyBlurSortingLayer(item, mainWidget, hasGroup, value);
				}
			}
		}

		public void ApplyBlurSortingLayerToShownWidget(UIWidget widget)
		{
			if (!(_blurBaseMainWidget == null) && !(widget == null) && !widget.IsWarmingUp)
			{
				ApplyBlurSortingLayer(hasGroup: _blurWidgetGroups.TryGetValue(_blurBaseMainWidget, out var value), widget: widget, mainWidget: _blurBaseMainWidget, group: value);
			}
		}

		private void ApplyBlurSortingLayer(UIWidget widget, UIWidget mainWidget, bool hasGroup, BlurWidgetGroup group)
		{
			if (hasGroup)
			{
				if (ContainsWidget(group.FollowSubWidgets, widget))
				{
					goto IL_0100;
				}
				if (ContainsWidget(group.OtherSubWidgets, widget))
				{
					goto IL_00f5;
				}
			}
			if (!(widget.TrueCanvasSortOrder < mainWidget.TrueCanvasSortOrder))
			{
				goto IL_0100;
			}
			IL_00f5:
			widget.ResetSortingLayer();
			return;
			IL_0100:
			widget.SetSortingLayer("UIBlurAbove");
			RecordSortingLayerApplied(widget);
		}

		private static bool ContainsWidget(IReadOnlyList<UIWidget> list, UIWidget widget)
		{
			if (list != null)
			{
				int num = 0;
				int count;
				while (true)
				{
					count = list.Count;
					if (num >= count)
					{
						return false;
					}
					if ((object)list[num] == widget)
					{
						break;
					}
					num++;
				}
				return num < count;
			}
			return false;
		}

		public void SetGlassMorphismSortingLayer(UIWidget mainWidget)
		{
			if (mainWidget == null)
			{
				return;
			}
			foreach (UIWidget item in _activeWidgetsRef)
			{
				if (item.TrueCanvasSortOrder < mainWidget.TrueCanvasSortOrder)
				{
					item.SetSortingLayer("UIBlurBelow");
					RecordSortingLayerApplied(item);
				}
				else
				{
					item.SetSortingLayer("Default");
				}
			}
		}

		public void ExecBlur(float duration)
		{
			if (!(duration <= 0f))
			{
				if (!UIRendererFeature.ExistsInstance())
				{
					return;
				}
				float startRate;
				if (UIRendererFeature.Instance.IsExecBlur())
				{
					if (!_isBlurStopping)
					{
						return;
					}
					_isBlurStopping = false;
					startRate = UIRendererFeature.Instance.GetBlurRate();
				}
				else
				{
					UIRendererFeature.Instance.ExecBlur(0f);
					startRate = 0f;
				}
				ChangeBlurRateOverTime(duration, startRate, 1f).Forget();
			}
			else
			{
				ExecBlur();
			}
		}

		public void ExecBlur()
		{
			if (!UIRendererFeature.ExistsInstance())
			{
				return;
			}
			if (UIRendererFeature.Instance.IsExecBlur())
			{
				if (!_isBlurStopping)
				{
					return;
				}
				_isBlurStopping = false;
				RefreshCancellationTokenSource();
			}
			UIRendererFeature.Instance.ExecBlur();
		}

		private async UniTask ChangeBlurRateOverTime(float duration, float startRate, float targetRate, Action onCompleted = null)
		{
			RefreshCancellationTokenSource();
			float elapsedTime = 0f;
			while (true)
			{
				if (!(elapsedTime < duration))
				{
					if (UIRendererFeature.ExistsInstance())
					{
						UIRendererFeature.Instance.ChangeBlurRate(targetRate);
						onCompleted?.Invoke();
					}
					break;
				}
				if (!UIRendererFeature.ExistsInstance())
				{
					break;
				}
				float num = elapsedTime;
				float deltaTime = Time.deltaTime;
				elapsedTime = num + deltaTime;
				UIRendererFeature.Instance.ChangeBlurRate(startRate + (targetRate - startRate) * (((((num + deltaTime) / duration < 0f) ? 0f : ((!((num + deltaTime) / duration > 1f)) ? ((num + deltaTime) / duration) : 1f)) < 0f) ? 0f : (((num + deltaTime) / duration < 0f) ? 0f : ((!((num + deltaTime) / duration > 1f)) ? ((num + deltaTime) / duration) : 1f))));
				await UniTask.Yield(PlayerLoopTiming.Update, _cancellationTokenSource.Token);
			}
		}

		public void StopBlur(float duration)
		{
			_blurBaseMainWidget = null;
			if (!(duration <= 0f))
			{
				if (UIRendererFeature.ExistsInstance() && UIRendererFeature.Instance.IsExecBlur() && !_isBlurStopping)
				{
					_isBlurStopping = true;
					StopBlurOverTimeAsync(duration).Forget();
				}
			}
			else
			{
				StopBlur();
			}
		}

		private async UniTask StopBlurOverTimeAsync(float duration)
		{
			try
			{
				await ChangeBlurRateOverTime(duration, UIRendererFeature.Instance.GetBlurRate(), 0f, () =>
				{
					UIRendererFeature.Instance.StopBlur();
				});
			}
			finally
			{
				_isBlurStopping = false;
			}
		}

		public void StopBlur()
		{
			_blurBaseMainWidget = null;
			if (UIRendererFeature.ExistsInstance() && UIRendererFeature.Instance.IsExecBlur())
			{
				if (_isBlurStopping)
				{
					_isBlurStopping = false;
					RefreshCancellationTokenSource();
				}
				UIRendererFeature.Instance.StopBlur();
			}
		}

		public void ExecGlassMorphism()
		{
			if (UIRendererFeature.ExistsInstance() && !UIRendererFeature.Instance.IsExecGlassMorphism())
			{
				UIRendererFeature.Instance.ExecGlassMorphism();
			}
		}

		public void StopGlassMorphism()
		{
			if (UIRendererFeature.ExistsInstance() && UIRendererFeature.Instance.IsExecGlassMorphism())
			{
				UIRendererFeature.Instance.StopGlassMorphism();
			}
		}

		private bool TryGetFrontGlassMorphismWidget(out UIWidget targetWidget)
		{
			targetWidget = null;
			List<UIWidget>.Enumerator enumerator = _glassMorphismWidgets.GetEnumerator();
			int num = 0;
			try
			{
				while (enumerator.MoveNext())
				{
					UIWidget current = enumerator.Current;
					int trueCanvasSortOrder = current.TrueCanvasSortOrder;
					if (current.IsShowing && !current.IsClosing && !current.IsWarmingUp && trueCanvasSortOrder > num)
					{
						targetWidget = current;
						num = trueCanvasSortOrder;
					}
				}
			}
			finally
			{
				enumerator.Dispose();
			}
			return targetWidget != null;
		}
	}
}
