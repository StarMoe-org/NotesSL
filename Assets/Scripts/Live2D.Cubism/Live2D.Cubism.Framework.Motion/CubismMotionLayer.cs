using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2CS.Layouts;
using Live2D.Cubism.Framework.MotionFade;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace Live2D.Cubism.Framework.Motion
{
	public class CubismMotionLayer : ICubismFadeState
	{
		public Action<int, int> AnimationBeginHandler;

		public Action<int, int> AnimationEndHandler;

		private PlayableGraph _playableGraph;

		private List<CubismFadePlayingMotion> _playingMotions;

		private CubismMotionState _motionState;

		private CubismFadeMotionList _cubismFadeMotionList;

		private int _layerIndex;

		private float _layerWeight;

		private bool _isFinished;

		private bool _isPaused;

		private float _pauseTime;

		public AnimationMixerPlayable PlayableOutput { get; private set; }

		public CubismMotionState MotionState => _motionState;

		public bool IsFinished => _isFinished;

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
			return true;
		}

		public void StopAnimation(int index)
		{
			_playingMotions.RemoveAt(index);
		}

		public static CubismMotionLayer CreateCubismMotionLayer(PlayableGraph playableGraph, CubismFadeMotionList fadeMotionList, int layerIndex, float layerWeight = 1f)
		{
			CubismMotionLayer cubismMotionLayer = new CubismMotionLayer();
			cubismMotionLayer._playableGraph = playableGraph;
			cubismMotionLayer._cubismFadeMotionList = fadeMotionList;
			cubismMotionLayer._layerIndex = layerIndex;
			cubismMotionLayer._layerWeight = layerWeight;
			cubismMotionLayer._isFinished = true;
			cubismMotionLayer._motionState = null;
			cubismMotionLayer._playingMotions = new List<CubismFadePlayingMotion>();
			cubismMotionLayer.PlayableOutput = AnimationMixerPlayable.Create(playableGraph, 1);
			return cubismMotionLayer;
		}

		private CubismFadePlayingMotion CreateFadePlayingMotion(AnimationClip clip, bool isLooping, float speed = 1f, float fadeInTime = -1f)
		{
			AnimationEvent[] events = clip.events;
			int num3;
			if (events.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				num3 = -1;
				while (true)
				{
					if (!(events[(nint)num].functionName != "InstanceId"))
					{
						num3 = events[(nint)num].intParameter;
					}
					if (num2 + 1 >= events.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			else
			{
				num3 = -1;
			}
			int[] motionInstanceIds = _cubismFadeMotionList.MotionInstanceIds;
			int num4 = motionInstanceIds.Length;
			bool isAnimationEndEventInvoked;
			float fadeInTime2;
			float weight;
			bool isLooping2;
			CubismFadeMotionData cubismFadeMotionData;
			float speed2;
			float fadeInStartTime;
			float endTime;
			float num7;
			int? instanceId;
			if (num4 >= 1)
			{
				int num5 = 0;
				long num6 = 0L;
				while (true)
				{
					if (num4 == num5)
					{
						throw new IndexOutOfRangeException();
					}
					if (motionInstanceIds[(nint)num6] != num3)
					{
						if ((num4 & ~((int)((uint)num4 >> 31 << 31) >> 31)) != num5 + 1)
						{
							num6 = (uint)(num5 + 1);
							num5++;
							continue;
						}
						Debug.LogError("CubismMotionController : Not found motion from CubismFadeMotionList.");
						isAnimationEndEventInvoked = false;
						instanceId = null;
						fadeInTime2 = 0f;
						weight = 0f;
						isLooping2 = false;
						cubismFadeMotionData = null;
						speed2 = 0f;
						fadeInStartTime = 0f;
						endTime = 0f;
						num7 = 0f;
						break;
					}
					num7 = Time.time;
					fadeInStartTime = Time.time;
					cubismFadeMotionData = _cubismFadeMotionList.CubismFadeMotionObjects[(nint)num6];
					float motionLength = cubismFadeMotionData.MotionLength;
					endTime = ((!(motionLength <= 0f)) ? (motionLength / speed + num7) : (-1f));
					instanceId = null;
					instanceId = num3;
					AnimationBeginHandler(_layerIndex, num3);
					fadeInTime2 = ((!(fadeInTime >= 0f)) ? cubismFadeMotionData.FadeInTime : fadeInTime);
					speed2 = speed;
					isLooping2 = isLooping;
					weight = 0f;
					isAnimationEndEventInvoked = false;
					break;
				}
			}
			else
			{
				Debug.LogError("CubismMotionController : Not found motion from CubismFadeMotionList.");
				isAnimationEndEventInvoked = false;
				instanceId = null;
				fadeInTime2 = 0f;
				weight = 0f;
				isLooping2 = false;
				cubismFadeMotionData = null;
				speed2 = 0f;
				fadeInStartTime = 0f;
				endTime = 0f;
				num7 = 0f;
			}
			return new CubismFadePlayingMotion
			{
				StartTime = num7,
				EndTime = endTime,
				FadeInStartTime = fadeInStartTime,
				Speed = speed2,
				Motion = cubismFadeMotionData,
				IsLooping = isLooping2,
				Weight = weight,
				FadeInTime = fadeInTime2,
				InstanceId = instanceId,
				IsAnimationEndEventInvoked = isAnimationEndEventInvoked
			};
		}

		public void PlayAnimation(AnimationClip clip, bool isLoop = true, float speed = 1f, float fadeInTime = -1f)
		{
			CubismMotionState motionState = _motionState;
			if (motionState != null)
			{
				AnimationMixerPlayable clipMixer = motionState.ClipMixer;
				_playableGraph.Disconnect(clipMixer, 0);
			}
			_motionState = CubismMotionState.CreateCubismMotionState(_playableGraph, clip, isLoop, speed);
			PlayableOutput.DisconnectInput(0);
			PlayableExtensions.ConnectInput(playable: PlayableOutput, inputIndex: 0, sourcePlayable: _motionState.ClipMixer, sourceOutputIndex: 0);
			PlayableOutput.SetInputWeight(0, 1f);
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
				float num = cubismFadePlayingMotion.StartTime;
				while (true)
				{
					if (cubismFadePlayingMotion.IsLooping)
					{
						float motionLength = cubismFadePlayingMotion.Motion.MotionLength;
						if (num + motionLength >= time)
						{
							break;
						}
						num += motionLength;
						continue;
					}
					num = cubismFadePlayingMotion.StartTime;
					break;
				}
				List<CubismFadePlayingMotion> playingMotions3 = _playingMotions;
				int count2 = playingMotions3.Count;
				int index = count2 + -1;
				CubismFadePlayingMotion value = new CubismFadePlayingMotion
				{
					StartTime = num
				};
				float endTime = cubismFadePlayingMotion.EndTime;
				float num2 = 0f;
				float num3 = endTime;
				uint num4 = (uint)BitConverter.SingleToInt32Bits(num3);
				uint num5 = (uint)BitConverter.SingleToInt32Bits(num2);
				value.EndTime = ((!(((num3 == num2) ? BitConverter.Int32BitsToSingle((int)(num4 & num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? (((num5 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num5)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? (((num4 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num4)) : ((!(num3 > num2)) ? num2 : num3)))))) > time + fadeOutTime)) ? cubismFadePlayingMotion.EndTime : (time + fadeOutTime));
				value.FadeInStartTime = cubismFadePlayingMotion.FadeInStartTime;
				value.Speed = cubismFadePlayingMotion.Speed;
				value.Motion = cubismFadePlayingMotion.Motion;
				value.Weight = cubismFadePlayingMotion.Weight;
				value.FadeInTime = cubismFadePlayingMotion.FadeInTime;
				value.InstanceId = cubismFadePlayingMotion.InstanceId;
				value.IsAnimationEndEventInvoked = cubismFadePlayingMotion.IsAnimationEndEventInvoked;
				playingMotions3[index] = value;
			}
			CubismFadePlayingMotion item = CreateFadePlayingMotion(clip, isLoop, speed, fadeInTime);
			_playingMotions.Add(item);
			_isFinished = false;
		}

		public void SetStateSpeed(int index, float newSpeed)
		{
			if ((uint)index >> 31 << 31 != 0)
			{
				return;
			}
			CubismFadePlayingMotion cubismFadePlayingMotion = _playingMotions[index];
			if (cubismFadePlayingMotion.Motion.MotionLength > 0f)
			{
				float time = Time.time;
				float motionLength = cubismFadePlayingMotion.Motion.MotionLength;
				if (cubismFadePlayingMotion.Speed * (time - cubismFadePlayingMotion.StartTime) >= motionLength)
				{
					return;
				}
			}
			float time2 = Time.time;
			float time3 = Time.time;
			float time4 = Time.time;
			float time5 = Time.time;
			_playingMotions[index] = new CubismFadePlayingMotion
			{
				StartTime = cubismFadePlayingMotion.StartTime,
				EndTime = time3 + cubismFadePlayingMotion.Speed * (cubismFadePlayingMotion.EndTime - time2) / newSpeed,
				FadeInStartTime = time5 - cubismFadePlayingMotion.Speed * (time4 - cubismFadePlayingMotion.FadeInStartTime) / newSpeed,
				Speed = newSpeed,
				Motion = cubismFadePlayingMotion.Motion,
				IsLooping = cubismFadePlayingMotion.IsLooping,
				Weight = cubismFadePlayingMotion.Weight,
				FadeInTime = cubismFadePlayingMotion.FadeInTime,
				InstanceId = cubismFadePlayingMotion.InstanceId,
				IsAnimationEndEventInvoked = cubismFadePlayingMotion.IsAnimationEndEventInvoked
			};
			_motionState.ClipMixer.SetSpeed(newSpeed);
		}

		public void SetStateSpeed(float speed)
		{
			List<CubismFadePlayingMotion> playingMotions = _playingMotions;
			for (int num = 0; num < playingMotions.Count; num++)
			{
				SetStateSpeed(num, speed);
				playingMotions = _playingMotions;
			}
		}

		public void PauseAnimation()
		{
			if (!_isPaused && !_isFinished)
			{
				_isPaused = true;
				_pauseTime = Time.time;
				_playableGraph.GetRootPlayable(0).SetSpeed(0.0);
			}
		}

		public void ResumeAnimation()
		{
			if (!_isPaused || _isFinished)
			{
				return;
			}
			float time = Time.time;
			List<CubismFadePlayingMotion> playingMotions = _playingMotions;
			float pauseTime = _pauseTime;
			for (int num = 0; num < playingMotions.Count; num++)
			{
				CubismFadePlayingMotion cubismFadePlayingMotion = playingMotions[num];
				List<CubismFadePlayingMotion> playingMotions2 = _playingMotions;
				if (playingMotions2 == null)
				{
					throw new NullReferenceException();
				}
				playingMotions2[num] = new CubismFadePlayingMotion
				{
					StartTime = time - pauseTime + cubismFadePlayingMotion.StartTime,
					EndTime = time - pauseTime + cubismFadePlayingMotion.EndTime,
					FadeInStartTime = time - pauseTime + cubismFadePlayingMotion.FadeInStartTime,
					Speed = cubismFadePlayingMotion.Speed,
					Motion = cubismFadePlayingMotion.Motion,
					IsLooping = cubismFadePlayingMotion.IsLooping,
					Weight = cubismFadePlayingMotion.Weight,
					FadeInTime = cubismFadePlayingMotion.FadeInTime,
					InstanceId = cubismFadePlayingMotion.InstanceId,
					IsAnimationEndEventInvoked = cubismFadePlayingMotion.IsAnimationEndEventInvoked
				};
				playingMotions = _playingMotions;
			}
			_isPaused = false;
			_playableGraph.GetRootPlayable(0).SetSpeed(1.0);
		}

		public void Update()
		{
			if (_isPaused)
			{
				return;
			}
			List<CubismFadePlayingMotion> playingMotions = _playingMotions;
			int num = 0;
			bool flag = true;
			for (; num < playingMotions.Count; playingMotions = _playingMotions, num++)
			{
				CubismFadePlayingMotion cubismFadePlayingMotion = playingMotions[num];
				if (!cubismFadePlayingMotion.IsLooping)
				{
					if (cubismFadePlayingMotion.IsAnimationEndEventInvoked)
					{
						continue;
					}
					if (Time.time > cubismFadePlayingMotion.EndTime)
					{
						List<CubismFadePlayingMotion> playingMotions2 = _playingMotions;
						if (playingMotions2 == null)
						{
							throw new NullReferenceException();
						}
						playingMotions2[num] = new CubismFadePlayingMotion
						{
							StartTime = cubismFadePlayingMotion.StartTime,
							EndTime = cubismFadePlayingMotion.EndTime,
							FadeInStartTime = cubismFadePlayingMotion.FadeInStartTime,
							Speed = cubismFadePlayingMotion.Speed,
							Motion = cubismFadePlayingMotion.Motion,
							IsLooping = cubismFadePlayingMotion.IsLooping,
							Weight = cubismFadePlayingMotion.Weight,
							FadeInTime = cubismFadePlayingMotion.FadeInTime,
							InstanceId = cubismFadePlayingMotion.InstanceId,
							IsAnimationEndEventInvoked = true
						};
						if (((int?)cubismFadePlayingMotion.InstanceId).HasValue)
						{
							int value = _playingMotions[num].InstanceId.Value;
							AnimationEndHandler?.Invoke(_layerIndex, value);
						}
						continue;
					}
				}
				flag = false;
			}
			if (flag)
			{
				_isFinished = true;
			}
		}
	}
}
