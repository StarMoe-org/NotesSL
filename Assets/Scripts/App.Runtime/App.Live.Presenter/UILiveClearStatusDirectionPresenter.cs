using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using SiriusAsset.Live;

namespace App.Live.Presenter
{
	public sealed class UILiveClearStatusDirectionPresenter : IDisposable
	{
		private readonly UILiveClearStatusDirectionView _view;

		private CancellationTokenSource _cancellationTokenSource;

		private Action _completeAction;

		public UILiveClearStatusDirectionPresenter(UILiveClearStatusDirectionView view)
		{
			_view = view;
			_cancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(view.gameObject.GetCancellationTokenOnDestroy());
		}

		public void Dispose()
		{
			CancellationTokenSource cancellationTokenSource = _cancellationTokenSource;
			if (cancellationTokenSource != null)
			{
				cancellationTokenSource.Cancel();
				CancellationTokenSource cancellationTokenSource2 = _cancellationTokenSource;
				if (cancellationTokenSource2 == null)
				{
					_cancellationTokenSource = null;
					_completeAction = null;
					return;
				}
				cancellationTokenSource2.Dispose();
			}
			_cancellationTokenSource = null;
			_completeAction = null;
		}

		public void Initialize(IReadOnlyLiveBootData bootData)
		{
			_view.ResetDirection();
		}

		public void StateInitialize()
		{
			_view.ResetDirection();
		}

		public UniTask RenderOneFrame(CancellationToken ct)
		{
			return LiveEffectWarmupUtility.RenderOneFrameAsync(_view.gameObject, ct);
		}

		public void SetFinishDirectionCompleteAction(Action action)
		{
			_completeAction = action;
		}

		public void PlayFinishDirection(int currentLife, bool isFullCombo, bool isAllPerfect, bool isAssistFullCombo)
		{
			if (_cancellationTokenSource != null)
			{
				PlayFinishDirectionAsync(ResolveDirectionType(currentLife, isFullCombo, isAllPerfect, isAssistFullCombo), _cancellationTokenSource.Token).Forget();
			}
		}

		private async UniTaskVoid PlayFinishDirectionAsync(LiveClearDirectionType directionType, CancellationToken ct)
		{
			if (!(await PlayAsync(directionType, ct).SuppressCancellationThrow()))
			{
				_completeAction?.Invoke();
			}
		}

		private UniTask PlayAsync(LiveClearDirectionType directionType, CancellationToken ct)
		{
			return directionType switch
			{
				LiveClearDirectionType.PerfectCombo => _view.PlayPerfectComboAsync(ct), 
				LiveClearDirectionType.AssistFullCombo => _view.PlayAssistFullComboAsync(ct), 
				LiveClearDirectionType.FullCombo => _view.PlayFullComboAsync(ct), 
				LiveClearDirectionType.LiveFailure => _view.PlayLiveFailureAsync(ct), 
				LiveClearDirectionType.LiveClear => _view.PlayLiveClearAsync(ct), 
				_ => throw new ArgumentOutOfRangeException("directionType", directionType, null), 
			};
		}

		private static LiveClearDirectionType ResolveDirectionType(int currentLife, bool isFullCombo, bool isAllPerfect, bool isAssistFullCombo)
		{
			return (currentLife < 1 || isAllPerfect || isFullCombo) ? ((currentLife < 1) ? LiveClearDirectionType.LiveFailure : ((!isAllPerfect) ? LiveClearDirectionType.FullCombo : LiveClearDirectionType.PerfectCombo)) : (isAssistFullCombo ? LiveClearDirectionType.AssistFullCombo : LiveClearDirectionType.LiveClear);
		}
	}
}
