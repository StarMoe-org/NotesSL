using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Fwk.GameLoop;
using Fwk.Generic;
using Fwk.UI;
using UnityEngine;

namespace Fwk.Transition
{
	public sealed class TransitionManager : SingletonBehaviour<TransitionManager>
	{
		[SerializeField]
		private UITransitionWidget _uiTransitionWidget;

		private Color _fadeBlack = new Color
		{
			a = 1f
		};

		private bool _isUsingFullscreenRenderMode;

		private RenderMode _restoreRenderMode;

		private int _fullscreenRenderModeVersion;

		private IDisposable _frontWidgetOverrideScope;

		private IDisposable _blurSuppressionScope;

		protected override UniTask OnKillAsync(CancellationToken cancellationToken)
		{
			ReleaseFrontWidgetOverride();
			if (SingletonBehaviour<UIManager>.ExistsInstance())
			{
				SingletonBehaviour<UIManager>.Instance.UnregisterExternalWidget(_uiTransitionWidget);
			}
			UnityEngine.Object.Destroy(gameObject);
			return UniTask.CompletedTask;
		}

		public void Boot()
		{
			SingletonBehaviour<UIManager>.Instance.RegisterExternalWidget(_uiTransitionWidget);
			_uiTransitionWidget.Init();
		}

		public void FadeOutBlack(float fadeOutDuration = 0.1f, Action onFadeOutFinished = null)
		{
			FadeOutByColor(in _fadeBlack, fadeOutDuration, onFadeOutFinished);
		}

		public void FadeOutByColor(in Color fadeOutColor, float fadeOutDuration = 0.1f, Action onFadeOutFinished = null)
		{
			BeginFullscreenRenderMode();
			_uiTransitionWidget.FadeOutByColor(in fadeOutColor, fadeOutDuration, onFadeOutFinished);
		}

		public void FadeInImmediate()
		{
			FadeIn(0f);
		}

		public void FadeIn(float fadeInDuration = 0.1f, bool isForce = false, Action onFadeInFinished = null, Color? overrideColor = null, UITransitionWidget.Mode? overrideMode = null)
		{
			Action onFadeInFinished2;
			if (!_isUsingFullscreenRenderMode)
			{
				onFadeInFinished2 = onFadeInFinished;
			}
			else
			{
				_uiTransitionWidget.SetRenderMode(RenderMode.ScreenSpaceOverlay);
				int fullscreenRenderModeVersion = _fullscreenRenderModeVersion;
				Action originalOnFadeInFinished = onFadeInFinished;
				int fullscreenRenderModeVersion2 = fullscreenRenderModeVersion;
				onFadeInFinished2 = () =>
				{
					RestoreRenderMode(fullscreenRenderModeVersion2);
					originalOnFadeInFinished?.Invoke();
				};
			}
			_uiTransitionWidget.FadeIn(fadeInDuration, isForce, onFadeInFinished2, overrideColor, overrideMode);
		}

		public bool IsFadeOutFinished()
		{
			return _uiTransitionWidget.IsFadeOutFinished();
		}

		public bool IsFadeInFinished()
		{
			return _uiTransitionWidget.IsFadeInFinished();
		}

		public void OnUpdate()
		{
			if (_uiTransitionWidget != null)
			{
				float systemDeltaTime = AppTimeManager.GetSystemDeltaTime();
				UITransitionWidget uiTransitionWidget = _uiTransitionWidget;
				if (uiTransitionWidget.IsShowing)
				{
					uiTransitionWidget.OnUpdated(systemDeltaTime);
				}
			}
			if (_frontWidgetOverrideScope != null && SingletonBehaviour<UIManager>.ExistsInstance())
			{
				SingletonBehaviour<UIManager>.Instance.RefreshWidgetRenderModeOverrides();
			}
		}

		private void BeginFullscreenRenderMode()
		{
			int fullscreenRenderModeVersion = _fullscreenRenderModeVersion;
			bool isUsingFullscreenRenderMode = _isUsingFullscreenRenderMode;
			_fullscreenRenderModeVersion = fullscreenRenderModeVersion + 1;
			if (!isUsingFullscreenRenderMode)
			{
				_restoreRenderMode = _uiTransitionWidget.GetRenderMode();
				_isUsingFullscreenRenderMode = true;
			}
			_uiTransitionWidget.SetRenderMode(RenderMode.ScreenSpaceOverlay);
			RefreshFrontWidgetOverride();
		}

		private void RestoreRenderMode(int fullscreenRenderModeVersion)
		{
			if (_isUsingFullscreenRenderMode && _fullscreenRenderModeVersion == fullscreenRenderModeVersion)
			{
				_uiTransitionWidget.SetRenderMode(_restoreRenderMode);
				_isUsingFullscreenRenderMode = false;
				ReleaseFrontWidgetOverride();
			}
		}

		private void RefreshFrontWidgetOverride()
		{
			if (_isUsingFullscreenRenderMode)
			{
				if (_uiTransitionWidget.CanvasSortOrder == CanvasSortOrder.TransitionFront)
				{
					ReleaseFrontWidgetOverride();
				}
				else if (SingletonBehaviour<UIManager>.ExistsInstance())
				{
					if (_frontWidgetOverrideScope != null)
					{
						SingletonBehaviour<UIManager>.Instance.RefreshWidgetRenderModeOverrides();
						return;
					}
					_frontWidgetOverrideScope = SingletonBehaviour<UIManager>.Instance.AcquireWidgetRenderModeOverride(IsInFrontOfTransition, RenderMode.ScreenSpaceOverlay);
					_blurSuppressionScope = SingletonBehaviour<UIManager>.Instance.AcquireBlurSuppression();
				}
			}
			else
			{
				ReleaseFrontWidgetOverride();
			}
		}

		private void ReleaseFrontWidgetOverride()
		{
			_frontWidgetOverrideScope?.Dispose();
			_frontWidgetOverrideScope = null;
			_blurSuppressionScope?.Dispose();
			_blurSuppressionScope = null;
		}

		private bool IsInFrontOfTransition(UIWidget widget)
		{
			if (!(widget == _uiTransitionWidget))
			{
				CanvasSortOrder canvasSortOrder = widget.CanvasSortOrder;
				if (canvasSortOrder + -98304 == (CanvasSortOrder)1695)
				{
					return false;
				}
				return canvasSortOrder > _uiTransitionWidget.CanvasSortOrder;
			}
			return false;
		}
	}
}
