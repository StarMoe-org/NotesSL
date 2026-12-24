using System;
using System.Collections.Generic;
using UnityEngine;

namespace App.Live
{
	public class AnimationFinishEventTrigger : IDisposable
	{
		private class Trigger : MonoBehaviour
		{
			private Action _action;

			public void SetAction(Action action)
			{
				_action = action;
			}

			public void OnFinishAnimationTrigger()
			{
				_action?.Invoke();
			}
		}

		private readonly Animator _animator;

		private readonly string _clipName;

		private readonly Trigger _trigger;

		private readonly Action _onFinishAnimation;

		public AnimationFinishEventTrigger(Animator animator, string clipName, Action onFinishAnimation)
		{
			if (animator == null)
			{
				return;
			}
			_animator = animator;
			_clipName = clipName;
			_onFinishAnimation = onFinishAnimation;
			RuntimeAnimatorController runtimeAnimatorController = animator.runtimeAnimatorController;
			if (runtimeAnimatorController == null)
			{
				return;
			}
			_trigger = animator.gameObject.AddComponent<Trigger>();
			_trigger.SetAction(OnFinishTriggerAnimation);
			AnimationClip[] animationClips = runtimeAnimatorController.animationClips;
			if (animationClips.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				AnimationClip animationClip = animationClips[(nint)num];
				if (!(animationClip.name != clipName))
				{
					AnimationEvent[] events = animationClip.events;
					if (events.Length < 1)
					{
						goto IL_0243;
					}
					long num3 = 0L;
					int num4 = 0;
					while (!(events[(nint)num3].functionName == "OnFinishAnimationTrigger"))
					{
						if (num4 + 1 >= events.Length)
						{
							goto IL_0243;
						}
						num3++;
						num4++;
					}
				}
				IL_02a1:
				if (num2 + 1 >= animationClips.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
				continue;
				IL_0243:
				animationClip.AddEvent(new AnimationEvent
				{
					functionName = "OnFinishAnimationTrigger",
					stringParameter = animationClip.name,
					time = animationClip.length
				});
				goto IL_02a1;
			}
		}

		public void Dispose()
		{
			if (_animator == null)
			{
				return;
			}
			RuntimeAnimatorController runtimeAnimatorController = _animator.runtimeAnimatorController;
			if (runtimeAnimatorController != null)
			{
				AnimationClip[] animationClips = runtimeAnimatorController.animationClips;
				if (animationClips.Length < 1)
				{
					UnityEngine.Object.Destroy(_trigger);
					return;
				}
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					AnimationClip animationClip = animationClips[(nint)num];
					if (!(animationClip.name != _clipName))
					{
						AnimationEvent[] events = animationClip.events;
						if (events.Length >= 1)
						{
							long num3 = 0L;
							int num4 = 0;
							while (true)
							{
								if (events[(nint)num3].functionName != "OnFinishAnimationTrigger")
								{
									if (num4 + 1 >= events.Length)
									{
										break;
									}
									num3++;
									num4++;
									continue;
								}
								List<AnimationEvent> list = new List<AnimationEvent>(events);
								list.RemoveAt(num4);
								animationClip.events = list.ToArray();
								break;
							}
						}
					}
					if (num2 + 1 >= animationClips.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
				UnityEngine.Object.Destroy(_trigger);
			}
			else
			{
				UnityEngine.Object.Destroy(_trigger);
			}
		}

		private void OnFinishTriggerAnimation()
		{
			_onFinishAnimation?.Invoke();
		}
	}
}
