using System;
using UnityEngine;

namespace Fwk.Motion
{
	[RequireComponent(typeof(Animator))]
	public class SimpleAnimationTrigger : MonoBehaviour
	{
		[SerializeField]
		private Animator _animator;

		[SerializeField]
		private float _blendTime;

		private Action _callback;

		public void PlayAnimation(string motionName)
		{
			if (gameObject.activeInHierarchy)
			{
				_animator.CrossFade(motionName, _blendTime, 0, 0f);
			}
		}

		public void PlayAnimation(string motionName, Action callback)
		{
			_callback = callback;
			if (gameObject.activeInHierarchy)
			{
				_animator.CrossFade(motionName, _blendTime, 0, 0f);
			}
		}
	}
}
