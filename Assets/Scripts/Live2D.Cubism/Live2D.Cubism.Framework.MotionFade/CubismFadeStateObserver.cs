using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2CS.Layouts;
using UnityEngine;
using UnityEngine.Animations;

namespace Live2D.Cubism.Framework.MotionFade
{
	public class CubismFadeStateObserver : StateMachineBehaviour, ICubismFadeState
	{
		private CubismFadeMotionList _cubismFadeMotionList;

		private List<CubismFadePlayingMotion> _playingMotions;

		private bool _isDefaulState;

		private int _layerIndex;

		private float _layerWeight;

		private bool _isStateTransitionFinished;

		public List<CubismFadePlayingMotion> GetPlayingMotions()
		{
			return _playingMotions;
		}

		public float GetLayerWeight()
		{
			return _layerWeight;
		}

		public bool GetStateTransitionFinished()
		{
			return _isStateTransitionFinished;
		}

		public void StopAnimation(int index)
		{
			_playingMotions.RemoveAt(index);
		}

		private void OnEnable()
		{
			List<CubismFadePlayingMotion> playingMotions = _playingMotions;
			_isStateTransitionFinished = false;
			if (playingMotions == null)
			{
				_playingMotions = new List<CubismFadePlayingMotion>();
			}
		}

		public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex, AnimatorControllerPlayable controller)
		{
			CubismFadeController component = animator.gameObject.GetComponent<CubismFadeController>();
			if (component == null)
			{
				return;
			}
			_cubismFadeMotionList = component.CubismFadeMotionList;
			_isStateTransitionFinished = false;
			_layerIndex = layerIndex;
			_layerWeight = ((layerIndex == 0) ? 1f : animator.GetLayerWeight(layerIndex));
			AnimatorControllerPlayable animatorControllerPlayable = controller;
			AnimatorClipInfo[] array = animatorControllerPlayable.GetNextAnimatorClipInfo(layerIndex);
			int num = array.Length;
			_isDefaulState = (long)(uint)num == 0L;
			if ((long)(uint)num == 0L)
			{
				array = animatorControllerPlayable.GetCurrentAnimatorClipInfo(layerIndex);
			}
			List<CubismFadePlayingMotion> playingMotions = _playingMotions;
			int count = playingMotions.Count;
			if (count >= 1 && playingMotions[count + -1].Motion != null)
			{
				List<CubismFadePlayingMotion> playingMotions2 = _playingMotions;
				CubismFadePlayingMotion cubismFadePlayingMotion = playingMotions2[playingMotions2.Count + -1];
				float time = Time.time;
				if (cubismFadePlayingMotion.Motion is null)
				{
					throw new NullReferenceException();
				}
				float fadeOutTime = cubismFadePlayingMotion.Motion.FadeOutTime;
				float num2 = cubismFadePlayingMotion.StartTime;
				while (true)
				{
					if (cubismFadePlayingMotion.IsLooping)
					{
						float motionLength = cubismFadePlayingMotion.Motion.MotionLength;
						if (num2 + motionLength >= time)
						{
							break;
						}
						num2 += motionLength;
						continue;
					}
					num2 = cubismFadePlayingMotion.StartTime;
					break;
				}
				List<CubismFadePlayingMotion> playingMotions3 = _playingMotions;
				playingMotions3[playingMotions3.Count + -1] = new CubismFadePlayingMotion
				{
					StartTime = num2,
					EndTime = ((!(time + fadeOutTime < cubismFadePlayingMotion.EndTime) && !(cubismFadePlayingMotion.EndTime < 0f)) ? cubismFadePlayingMotion.EndTime : (time + fadeOutTime)),
					FadeInStartTime = cubismFadePlayingMotion.FadeInStartTime,
					Speed = cubismFadePlayingMotion.Speed,
					Motion = cubismFadePlayingMotion.Motion,
					IsLooping = cubismFadePlayingMotion.IsLooping,
					Weight = cubismFadePlayingMotion.Weight,
					FadeInTime = cubismFadePlayingMotion.FadeInTime,
					InstanceId = cubismFadePlayingMotion.InstanceId,
					IsAnimationEndEventInvoked = cubismFadePlayingMotion.IsAnimationEndEventInvoked
				};
			}
			int num3 = array.Length;
			if (num3 < 1)
			{
				return;
			}
			long num4 = 0L;
			uint num5 = (uint)num3;
			while (true)
			{
				int num9;
				if ((ulong)num4 < (ulong)num5)
				{
					AnimationEvent[] events = array[(nint)num4].clip.events;
					int num6 = events.Length;
					if (num6 < 1)
					{
						num9 = -1;
						goto IL_06f3;
					}
					int num7 = 0;
					long num8 = 0L;
					while (true)
					{
						if ((uint)num7 >= (uint)num6)
						{
							throw new IndexOutOfRangeException();
						}
						if (!(events[(nint)num8].functionName != "InstanceId"))
						{
							break;
						}
						num6 = events.Length;
						if (num7 + 1 >= num6)
						{
							num9 = -1;
							goto IL_06f3;
						}
						num7++;
						num8++;
					}
					if ((uint)num7 >= (uint)events.Length)
					{
						throw new IndexOutOfRangeException();
					}
					num9 = events[(nint)num8].intParameter;
				}
				else
				{
					throw new IndexOutOfRangeException();
				}
				IL_06f3:
				CubismFadeMotionList cubismFadeMotionList = _cubismFadeMotionList;
				int[] motionInstanceIds = cubismFadeMotionList.MotionInstanceIds;
				int num10 = motionInstanceIds.Length;
				CubismFadeMotionData cubismFadeMotionData;
				if (num10 < 1)
				{
					cubismFadeMotionData = null;
				}
				else
				{
					int num11 = 0;
					long num12 = 0L;
					while (true)
					{
						if (num10 == num11)
						{
							throw new IndexOutOfRangeException();
						}
						if (motionInstanceIds[(nint)num12] == num9)
						{
							break;
						}
						if ((num10 & ~((int)((uint)num10 >> 31 << 31) >> 31)) == num11 + 1)
						{
							cubismFadeMotionData = null;
							goto IL_08ca;
						}
						num12 = (uint)(num11 + 1);
						num11++;
					}
					CubismFadeMotionData[] cubismFadeMotionObjects = cubismFadeMotionList.CubismFadeMotionObjects;
					if ((uint)num11 >= (uint)cubismFadeMotionObjects.Length)
					{
						throw new IndexOutOfRangeException();
					}
					cubismFadeMotionData = cubismFadeMotionObjects[(nint)num12];
				}
				IL_08ca:
				float time2 = Time.time;
				float time3 = Time.time;
				float motionLength2 = cubismFadeMotionData.MotionLength;
				if ((ulong)num4 >= (ulong)(uint)array.Length)
				{
					throw new IndexOutOfRangeException();
				}
				bool isLooping = array[(nint)num4].clip.isLooping;
				float fadeInTime = cubismFadeMotionData.FadeInTime;
				int? num13 = null;
				num13 = num9;
				List<CubismFadePlayingMotion> playingMotions4 = _playingMotions;
				if (playingMotions4 == null)
				{
					break;
				}
				int version = Unsafe.As<Cpp2CS.Layouts.System_Collections_Generic_List_1<CubismFadePlayingMotion>>(playingMotions4)._version;
				CubismFadePlayingMotion[] items = Unsafe.As<Cpp2CS.Layouts.System_Collections_Generic_List_1<CubismFadePlayingMotion>>(playingMotions4)._items;
				Unsafe.As<Cpp2CS.Layouts.System_Collections_Generic_List_1<CubismFadePlayingMotion>>(playingMotions4)._version = version + 1;
				if (items == null)
				{
					break;
				}
				int count2 = playingMotions4.Count;
				if ((uint)count2 < (uint)items.Length)
				{
					Unsafe.As<Cpp2CS.Layouts.System_Collections_Generic_List_1<CubismFadePlayingMotion>>(playingMotions4)._size = count2 + 1;
					items[count2].StartTime = time2;
					items[count2].EndTime = ((motionLength2 <= 0f) ? (-1f) : (motionLength2 + time2));
					items[count2].FadeInStartTime = time3;
					items[count2].Speed = 1f;
					items[count2].Motion = cubismFadeMotionData;
					items[count2].IsLooping = isLooping;
					items[count2].Weight = 0f;
					items[count2].FadeInTime = fadeInTime;
					items[count2].InstanceId = num13;
					items[count2].IsAnimationEndEventInvoked = false;
				}
				else
				{
					playingMotions4.Add(new CubismFadePlayingMotion
					{
						StartTime = time2,
						EndTime = ((motionLength2 <= 0f) ? (-1f) : (motionLength2 + time2)),
						FadeInStartTime = time3,
						Speed = 1f,
						Motion = cubismFadeMotionData,
						IsLooping = isLooping,
						FadeInTime = fadeInTime,
						InstanceId = num13
					});
				}
				int num14 = array.Length;
				if (num4 + 1L >= num14)
				{
					return;
				}
				num4++;
				num5 = (uint)num14;
			}
			throw new NullReferenceException();
		}

		public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
			_isStateTransitionFinished = true;
		}
	}
}
