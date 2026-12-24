using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace SiriusAsset.Live
{
	public class UILiveClearStatusDirectionView : MonoBehaviour
	{
		private static readonly int RESET_ANIMATOR_HASH = Animator.StringToHash("Reset");

		private static readonly int LIVE_CLEAR_ANIMATOR_HASH = Animator.StringToHash("LiveClear");

		private static readonly int LIVE_FAILURE_ANIMATOR_HASH = Animator.StringToHash("LiveFailure");

		private static readonly int FULL_COMBO_ANIMATOR_HASH = Animator.StringToHash("FullCombo");

		private static readonly int ASSIST_FULL_COMBO_ANIMATOR_HASH = Animator.StringToHash("AssistFullCombo");

		private static readonly int PERFECT_COMBO_ANIMATOR_HASH = Animator.StringToHash("PerfectCombo");

		[SerializeField]
		private Animator _animator;

		public void ResetDirection()
		{
			_animator.SetTrigger(RESET_ANIMATOR_HASH);
		}

		public UniTask PlayLiveClearAsync(CancellationToken ct)
		{
			return PlayAsync(LIVE_CLEAR_ANIMATOR_HASH, ct);
		}

		public UniTask PlayLiveFailureAsync(CancellationToken ct)
		{
			return PlayAsync(LIVE_FAILURE_ANIMATOR_HASH, ct);
		}

		public UniTask PlayFullComboAsync(CancellationToken ct)
		{
			return PlayAsync(FULL_COMBO_ANIMATOR_HASH, ct);
		}

		public UniTask PlayAssistFullComboAsync(CancellationToken ct)
		{
			return PlayAsync(ASSIST_FULL_COMBO_ANIMATOR_HASH, ct);
		}

		public UniTask PlayPerfectComboAsync(CancellationToken ct)
		{
			return PlayAsync(PERFECT_COMBO_ANIMATOR_HASH, ct);
		}

		private async UniTask PlayAsync(int animatorHash, CancellationToken ct)
		{
			_animator.SetTrigger(animatorHash);
			await UniTask.NextFrame(ct);
			float length = _animator.GetCurrentAnimatorStateInfo(0).length;
			if (length > 0f)
			{
				await UniTask.Delay(TimeSpan.FromSeconds(length), ignoreTimeScale: false, PlayerLoopTiming.Update, ct);
			}
		}
	}
}
