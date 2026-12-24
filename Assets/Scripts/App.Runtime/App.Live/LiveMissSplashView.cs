using Fwk.UI;
using UnityEngine;

namespace App.Live
{
	public class LiveMissSplashView : UIPart
	{
		[SerializeField]
		private Animator _animator;

		[SerializeField]
		private string _animationClicpName;

		private int _animationClipHash;

		private int AnimationClipHash
		{
			get
			{
				int num = _animationClipHash;
				if (num == 0)
				{
					num = (_animationClipHash = Animator.StringToHash(_animationClicpName));
				}
				return num;
			}
		}

		public void Play()
		{
			if (!(_animator == null))
			{
				_animator.Play(AnimationClipHash);
			}
		}
	}
}
