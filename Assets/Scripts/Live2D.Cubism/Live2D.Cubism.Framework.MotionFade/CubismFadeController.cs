using System;
using System.Collections.Generic;
using Live2D.Cubism.Core;
using Live2D.Cubism.Framework.Motion;
using UnityEngine;

namespace Live2D.Cubism.Framework.MotionFade
{
	[RequireComponent(typeof(Animator))]
	public class CubismFadeController : MonoBehaviour, ICubismUpdatable
	{
		[SerializeField]
		public CubismFadeMotionList CubismFadeMotionList;

		private CubismMotionController _motionController;

		private ICubismFadeState[] _fadeStates;

		private Animator _animator;

		private CubismParameterStore _parameterStore;

		private bool[] _isFading;

		private CubismParameter[] DestinationParameters { get; set; }

		private CubismPart[] DestinationParts { get; set; }

		[HideInInspector]
		public bool HasUpdateController { get; set; }

		public int ExecutionOrder => CubismUpdateExecutionOrder.CubismFadeController;

		public void Refresh()
		{
			_animator = GetComponent<Animator>();
			if (!(_animator == null))
			{
				DestinationParameters = this.FindCubismModel().Parameters;
				DestinationParts = this.FindCubismModel().Parts;
				_motionController = GetComponent<CubismMotionController>();
				_parameterStore = GetComponent<CubismParameterStore>();
				bool flag = GetComponent<CubismUpdateController>() != null;
				Animator animator = _animator;
				HasUpdateController = flag;
				_fadeStates = animator.GetBehaviours<CubismFadeStateObserver>();
				ICubismFadeState[] fadeStates = _fadeStates;
				if ((fadeStates == null || fadeStates.Length == 0) && _motionController != null)
				{
					_fadeStates = _motionController.GetFadeStates();
				}
				ICubismFadeState[] fadeStates2 = _fadeStates;
				if (fadeStates2 != null)
				{
					_isFading = new bool[fadeStates2.Length];
				}
			}
		}

		public void OnLateUpdate()
		{
			if (!enabled || _fadeStates == null || _parameterStore == null || DestinationParameters == null || DestinationParts == null)
			{
				return;
			}
			float time = Time.time;
			ICubismFadeState[] fadeStates = _fadeStates;
			int num = 0;
			long num2 = 0L;
			while (num < fadeStates.Length)
			{
				_isFading[(nint)num2] = false;
				List<CubismFadePlayingMotion> playingMotions = fadeStates[(nint)num2].GetPlayingMotions();
				if (playingMotions != null)
				{
					int count = playingMotions.Count;
					if (count >= 2)
					{
						CubismFadePlayingMotion cubismFadePlayingMotion = playingMotions[count + -1];
						float[] parameterFadeInTimes = cubismFadePlayingMotion.Motion.ParameterFadeInTimes;
						int num3 = parameterFadeInTimes.Length;
						if (0L < num3)
						{
							long num4 = 0L;
							while (true)
							{
								if (!((time - cubismFadePlayingMotion.FadeInStartTime) * cubismFadePlayingMotion.Speed <= cubismFadePlayingMotion.FadeInTime))
								{
									if ((uint)num4 >= (uint)num3)
									{
										throw new IndexOutOfRangeException();
									}
									float num5 = parameterFadeInTimes[(nint)num4];
									if ((!(num5 >= 0f) || !((time - cubismFadePlayingMotion.FadeInStartTime) * cubismFadePlayingMotion.Speed <= num5)) && _fadeStates[(nint)num2].GetStateTransitionFinished())
									{
										parameterFadeInTimes = cubismFadePlayingMotion.Motion.ParameterFadeInTimes;
										num3 = parameterFadeInTimes.Length;
										if (num4 + 1L < num3)
										{
											num4++;
											continue;
										}
										break;
									}
								}
								_isFading[(nint)num2] = true;
								break;
							}
						}
					}
				}
				fadeStates = _fadeStates;
				num2 = (uint)(num + 1);
				num++;
			}
			long num6 = 0L;
			int num7 = 0;
			bool flag = true;
			while (num6 < fadeStates.Length)
			{
				bool[] isFading = _isFading;
				if ((uint)num6 >= (uint)isFading.Length)
				{
					throw new IndexOutOfRangeException();
				}
				if (isFading[num7])
				{
					flag = false;
				}
				else
				{
					List<CubismFadePlayingMotion> playingMotions2 = fadeStates[(nint)num6].GetPlayingMotions();
					int count2 = playingMotions2.Count;
					if (count2 + -2 >= 0)
					{
						int num8 = count2 + -2;
						while (true)
						{
							if (!(time <= playingMotions2[num8].EndTime))
							{
								_fadeStates[(nint)num6].StopAnimation(num8);
							}
							if (num8 <= 0)
							{
								break;
							}
							num8 += -1;
						}
					}
				}
				fadeStates = _fadeStates;
				num6++;
				num7++;
			}
			if (flag)
			{
				return;
			}
			_parameterStore.RestoreParameters();
			ICubismFadeState[] fadeStates2 = _fadeStates;
			long num9 = 0L;
			int num10 = 0;
			while (true)
			{
				if (num9 >= fadeStates2.Length)
				{
					return;
				}
				bool[] isFading2 = _isFading;
				if ((uint)num9 >= (uint)isFading2.Length)
				{
					break;
				}
				if (isFading2[num10])
				{
					UpdateFade(fadeStates2[(nint)num9]);
					fadeStates2 = _fadeStates;
				}
				num9++;
				num10++;
			}
			throw new IndexOutOfRangeException();
		}

		private void UpdateFade(ICubismFadeState fadeState)
		{
			List<CubismFadePlayingMotion> playingMotions = fadeState.GetPlayingMotions();
			if (playingMotions == null)
			{
				return;
			}
			float layerWeight = fadeState.GetLayerWeight();
			float time = Time.time;
			if (playingMotions.Count < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				CubismFadePlayingMotion value = playingMotions[num];
				if (!(value.Motion == null))
				{
					float fadeOutTime = value.Motion.FadeOutTime;
					float num2 = ((!(value.FadeInTime <= 0f)) ? CubismFadeMath.GetEasingSine((time - value.FadeInStartTime) * value.Speed / value.FadeInTime) : 1f);
					float num3 = ((!(fadeOutTime <= 0f)) ? ((!(value.EndTime < 0f)) ? CubismFadeMath.GetEasingSine((value.EndTime - time) / fadeOutTime) : 1f) : 1f);
					playingMotions[num] = value;
					Span<CubismParameter> span = DestinationParameters.AsSpan();
					if (span.Length >= 1)
					{
						int num4 = span.Length;
						int num5 = 0;
						while (true)
						{
							string id = span[num5].Id;
							int parameterIdIndex = value.Motion.GetParameterIdIndex(id);
							if ((uint)parameterIdIndex >> 31 << 31 == 0)
							{
								float value2 = value.Motion.ParameterCurves[parameterIdIndex].Evaluate((time - value.FadeInStartTime) * value.Speed);
								bool flag = span[num5].IsRepeat();
								CubismParameter cubismParameter = span[num5];
								float value3 = ((!flag) ? cubismParameter.GetParameterClampValue(value2) : cubismParameter.GetParameterRepeatValue(value2));
								float[] parameterFadeInTimes = value.Motion.ParameterFadeInTimes;
								if ((uint)parameterIdIndex >= (uint)parameterFadeInTimes.Length)
								{
									throw new IndexOutOfRangeException();
								}
								float[] parameterFadeOutTimes = value.Motion.ParameterFadeOutTimes;
								if ((uint)parameterIdIndex >= (uint)parameterFadeOutTimes.Length)
								{
									throw new IndexOutOfRangeException();
								}
								CubismParameter cubismParameter2 = span[num5];
								if (cubismParameter2 is null)
								{
									throw new NullReferenceException();
								}
								CubismParameterExtensionMethods.OverrideValue(value: Evaluate(parameterFadeInTime: parameterFadeInTimes[parameterIdIndex], parameterFadeOutTime: parameterFadeOutTimes[parameterIdIndex], currentValue: cubismParameter2.Value, value: value3, elapsedTime: (time - value.FadeInStartTime) * value.Speed, endTime: value.EndTime - (time - value.FadeInStartTime) * value.Speed, fadeInTime: num2, fadeOutTime: num3, motionWeight: layerWeight * (num2 * num3)), parameter: span[num5]);
							}
							if (num4 == 1)
							{
								break;
							}
							num5++;
							num4 += -1;
						}
					}
					Span<CubismPart> span2 = DestinationParts.AsSpan();
					if (span2.Length >= 1)
					{
						int num6 = span2.Length;
						int num7 = 0;
						while (true)
						{
							string id2 = span2[num7].Id;
							int parameterIdIndex2 = value.Motion.GetParameterIdIndex(id2);
							if ((uint)parameterIdIndex2 >> 31 << 31 == 0)
							{
								AnimationCurve[] parameterCurves = value.Motion.ParameterCurves;
								if ((uint)parameterIdIndex2 >= (uint)parameterCurves.Length)
								{
									throw new IndexOutOfRangeException();
								}
								float[] parameterFadeInTimes2 = value.Motion.ParameterFadeInTimes;
								if ((uint)parameterIdIndex2 >= (uint)parameterFadeInTimes2.Length)
								{
									throw new IndexOutOfRangeException();
								}
								float[] parameterFadeOutTimes2 = value.Motion.ParameterFadeOutTimes;
								if ((uint)parameterIdIndex2 >= (uint)parameterFadeOutTimes2.Length)
								{
									throw new IndexOutOfRangeException();
								}
								CubismPart cubismPart = span2[num7];
								if (cubismPart is null)
								{
									throw new NullReferenceException();
								}
								cubismPart.Opacity = Evaluate(parameterCurves[parameterIdIndex2], parameterFadeInTime: parameterFadeInTimes2[parameterIdIndex2], parameterFadeOutTime: parameterFadeOutTimes2[parameterIdIndex2], currentValue: cubismPart.Opacity, elapsedTime: (time - value.FadeInStartTime) * value.Speed, endTime: value.EndTime - (time - value.FadeInStartTime) * value.Speed, fadeInTime: num2, fadeOutTime: num3, motionWeight: layerWeight * (num2 * num3));
							}
							if (num6 == 1)
							{
								break;
							}
							num7++;
							num6 += -1;
						}
					}
				}
				if (num + 1 >= playingMotions.Count)
				{
					break;
				}
				num++;
			}
		}

		public float Evaluate(AnimationCurve curve, float elapsedTime, float endTime, float fadeInTime, float fadeOutTime, float parameterFadeInTime, float parameterFadeOutTime, float motionWeight, float currentValue)
		{
			if (curve.length >= 1)
			{
				return Evaluate(curve.Evaluate(elapsedTime), elapsedTime, endTime, fadeInTime, fadeOutTime, parameterFadeInTime, parameterFadeOutTime, motionWeight, currentValue);
			}
			return currentValue;
		}

		public float Evaluate(float value, float elapsedTime, float endTime, float fadeInTime, float fadeOutTime, float parameterFadeInTime, float parameterFadeOutTime, float motionWeight, float currentValue)
		{
			return (value - currentValue) * ((!(parameterFadeInTime < 0f) || !(parameterFadeOutTime < 0f)) ? (((!(parameterFadeInTime < 0f)) ? ((!(parameterFadeInTime < float.Epsilon)) ? CubismFadeMath.GetEasingSine(elapsedTime / parameterFadeInTime) : 1f) : fadeInTime) * ((!(parameterFadeOutTime < 0f)) ? ((!(endTime < 0f)) ? ((!(parameterFadeOutTime < float.Epsilon)) ? CubismFadeMath.GetEasingSine(endTime / parameterFadeOutTime) : 1f) : 1f) : fadeOutTime)) : motionWeight) + currentValue;
		}

		private void OnEnable()
		{
			Refresh();
		}
	}
}
