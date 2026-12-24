using UnityEngine;

namespace SiriusAsset.Live
{
	public class UILiveRankIconView : MonoBehaviour
	{
		private static readonly int _inAnimHash = Animator.StringToHash("in");

		private static readonly int _outAnimHash = Animator.StringToHash("out");

		[SerializeField]
		private Animator[] _rankAnimators;

		public int AnimatorCount => _rankAnimators.Length;

		public void PlayIn(int index, bool immediately = false)
		{
			Play(index, _inAnimHash, immediately);
		}

		public void PlayOut(int index, bool immediately = false)
		{
			Play(index, _outAnimHash, immediately);
		}

		public void SetSpeed(int index, float speed)
		{
			_rankAnimators[index].speed = speed;
		}

		public void ResetSpeed()
		{
			Animator[] rankAnimators = _rankAnimators;
			if (rankAnimators.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				rankAnimators[(nint)num].speed = 1f;
				if (num2 + 1 >= rankAnimators.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		public void Activate(int index)
		{
			_rankAnimators[index].gameObject.SetActiveFast(active: true);
		}

		public void DeactivateAll()
		{
			Animator[] rankAnimators = _rankAnimators;
			if (rankAnimators.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				rankAnimators[(nint)num].gameObject.SetActiveFast(active: false);
				if (num2 + 1 >= rankAnimators.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		private void Play(int index, int animHash, bool immediately)
		{
			Animator animator = _rankAnimators[index];
			if (immediately)
			{
				animator.Play(animHash, 0, 1f);
			}
			else
			{
				animator.Play(animHash);
			}
		}
	}
}
