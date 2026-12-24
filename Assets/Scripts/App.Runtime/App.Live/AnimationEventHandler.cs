using System;
using UnityEngine;

namespace App.Live
{
	public class AnimationEventHandler : MonoBehaviour
	{
		private Action _action;

		public void Register(Action action)
		{
			_action = action;
		}

		public void OnAnimationEvent()
		{
			_action?.Invoke();
		}
	}
}
