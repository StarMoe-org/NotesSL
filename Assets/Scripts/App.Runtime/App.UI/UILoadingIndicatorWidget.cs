using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Fwk.UI;
using UnityEngine;

namespace App.UI
{
	public class UILoadingIndicatorWidget : UIWidget
	{
		[SerializeField]
		private CanvasGroup _canvasGroup;

		[SerializeField]
		private Animator _animator;

		[SerializeField]
		private UISafeArea _safeArea;

		private CancellationTokenSource _outWatchCts;

		public void AdjustSafeArea()
		{
			_safeArea.ForceUpdate();
		}

		public void SetVisible(bool visible)
		{
			CancelOutWatch();
			_animator.enabled = true;
			if (visible)
			{
				_canvasGroup.alpha = 1f;
				_animator.Play("loading_dicator_in");
			}
			else
			{
				_animator.CrossFadeInFixedTime("loading_dicator_out", 0.1f);
				WatchOutFinishAsync().Forget();
			}
		}

		public void SnapToHidden()
		{
			CancelOutWatch();
			_animator.enabled = true;
			_animator.Play("loading_dicator_out", 0, 1f);
			_animator.Update(0f);
			_animator.enabled = false;
			_canvasGroup.alpha = 0f;
		}

		private async UniTask WatchOutFinishAsync()
		{
			_outWatchCts = CancellationTokenSource.CreateLinkedTokenSource(this.GetCancellationTokenOnDestroy());
			CancellationToken token = _outWatchCts.Token;
			try
			{
				await UniTask.WaitUntil(() =>
				{
					AnimatorStateInfo currentAnimatorStateInfo = _animator.GetCurrentAnimatorStateInfo(0);
					if (_animator.IsInTransition(0))
					{
						return false;
					}
					return currentAnimatorStateInfo.IsName("loading_dicator_out") && currentAnimatorStateInfo.normalizedTime >= 1f;
				}, PlayerLoopTiming.PostLateUpdate, token);
				_animator.enabled = false;
				_canvasGroup.alpha = 0f;
			}
			catch (Exception ex)
			{
				if (ex is OperationCanceledException)
				{
					return;
				}
				throw ex;
			}
		}

		private void CancelOutWatch()
		{
			CancellationTokenSource outWatchCts = _outWatchCts;
			if (outWatchCts != null)
			{
				outWatchCts.Cancel();
				CancellationTokenSource outWatchCts2 = _outWatchCts;
				if (outWatchCts2 == null)
				{
					_outWatchCts = null;
					return;
				}
				outWatchCts2.Dispose();
			}
			_outWatchCts = null;
		}
	}
}
