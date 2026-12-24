using System;
using Cpp2CS;
using Live2D.Cubism.Core;
using Live2D.Cubism.Framework;
using Live2D.Cubism.Framework.MotionFade;
using UnityEngine;

namespace Live2DAnimation
{
	public class Live2DParameterLoopController : MonoBehaviour, ICubismUpdatable
	{
		private CubismModel _model;

		private CubismFadeMotionList _fadeMotionList;

		private CubismParameterStore _parameterStore;

		private CubismFadeMotionData _currentMotion;

		private CubismParameter[] _targetParameters;

		private float _phaseTime;

		private float _currentWeight;

		private float _fadeStartWeight;

		private float _fadeTargetWeight;

		private float _fadeElapsedTime;

		private float _fadeDuration;

		private bool _isStopping;

		public int ExecutionOrder => 350;

		public bool HasUpdateController { get; set; }

		public void Initialize(CubismModel model, CubismFadeMotionList fadeMotionList, CubismParameterStore parameterStore)
		{
			_model = model;
			_fadeMotionList = fadeMotionList;
			_parameterStore = parameterStore;
			HasUpdateController = GetComponent<CubismUpdateController>() != null;
		}

		public void Play(string motionName, float fadeInTime)
		{
			if (_model == null)
			{
				return;
			}
			string text;
			if (!string.IsNullOrEmpty(motionName))
			{
				if (!motionName.StartsWith("misc_", StringComparison.Ordinal))
				{
					text = "ループモーション(misc_)以外は再生できません: ";
				}
				else
				{
					CubismFadeMotionData cubismFadeMotionData = FindFadeMotion(motionName);
					if (cubismFadeMotionData == null)
					{
						text = "ループモーションが見つかりません: ";
					}
					else if (!(cubismFadeMotionData.MotionLength <= 0f))
					{
						if (HasValidCurves(cubismFadeMotionData))
						{
							string[] parameterIds = cubismFadeMotionData.ParameterIds;
							CubismParameter[] array = new CubismParameter[parameterIds.Length];
							if (parameterIds.Length >= 1)
							{
								long num = 0L;
								while (true)
								{
									array[(nint)num] = _model.Parameters.FindById(parameterIds[(nint)num]);
									if (array[(nint)num] == null)
									{
										string[] array2 = new string[5] { "ループモーションのパラメータがモデルに存在しません: ", null, null, null, null };
										if ((uint)array2.Length >> 1 << 1 == 0)
										{
											throw new IndexOutOfRangeException();
										}
										array2[1] = motionName;
										array2[2] = " (";
										if ((uint)num >= (uint)parameterIds.Length)
										{
											throw new IndexOutOfRangeException();
										}
										if ((uint)array2.Length >> 2 << 2 == 0)
										{
											throw new IndexOutOfRangeException();
										}
										array2[3] = parameterIds[(nint)num];
										array2[4] = ")";
										Debug.LogWarning(string.Concat(array2));
									}
									if (num + 1L >= parameterIds.Length)
									{
										break;
									}
									num++;
								}
							}
							RestoreTargetParametersToDefault();
							_currentMotion = cubismFadeMotionData;
							_targetParameters = array;
							float currentWeight = _currentWeight;
							_phaseTime = 0f;
							_isStopping = false;
							_fadeStartWeight = currentWeight;
							_fadeTargetWeight = 1f;
							_fadeElapsedTime = 0f;
							float num2 = 0f;
							uint num3 = (uint)BitConverter.SingleToInt32Bits(fadeInTime);
							uint num4 = (uint)BitConverter.SingleToInt32Bits(num2);
							_fadeDuration = ((fadeInTime == num2) ? BitConverter.Int32BitsToSingle((int)(num3 & num4)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? (((num4 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num4)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? (((num3 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num3)) : ((!(fadeInTime > num2)) ? num2 : fadeInTime))))));
							float num5 = 0f;
							uint num6 = (uint)BitConverter.SingleToInt32Bits(fadeInTime);
							uint num7 = (uint)BitConverter.SingleToInt32Bits(num5);
							if (((fadeInTime == num5) ? BitConverter.Int32BitsToSingle((int)(num6 & num7)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? (((num7 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num7)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? (((num6 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num6)) : ((!(fadeInTime > num5)) ? num5 : fadeInTime)))))) <= 0f)
							{
								_currentWeight = 1f;
							}
							return;
						}
						text = "ループモーションのカーブ定義が不正です: ";
					}
					else
					{
						text = "ループモーションの長さが不正です: ";
					}
				}
			}
			else
			{
				text = "ループモーション(misc_)以外は再生できません: ";
			}
			Debug.LogWarning(text + motionName);
		}

		public void Stop(float fadeOutTime)
		{
			if (_currentMotion == null)
			{
				return;
			}
			if (!(fadeOutTime <= 0f))
			{
				float currentWeight = _currentWeight;
				_isStopping = true;
				_fadeStartWeight = currentWeight;
				_fadeTargetWeight = 0f;
				_fadeElapsedTime = 0f;
				float num = 0f;
				uint num2 = (uint)BitConverter.SingleToInt32Bits(fadeOutTime);
				uint num3 = (uint)BitConverter.SingleToInt32Bits(num);
				_fadeDuration = ((fadeOutTime == num) ? BitConverter.Int32BitsToSingle((int)(num2 & num3)) : (((num2 & 0x7FFFFFFF) > 2139095040 && (num2 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num2 & 0x7FFFFFFF) > 2139095040) ? (((num3 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num3)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? (((num2 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num2)) : ((!(fadeOutTime > num)) ? num : fadeOutTime))))));
				float num4 = 0f;
				uint num5 = (uint)BitConverter.SingleToInt32Bits(fadeOutTime);
				uint num6 = (uint)BitConverter.SingleToInt32Bits(num4);
				if (((fadeOutTime == num4) ? BitConverter.Int32BitsToSingle((int)(num5 & num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? (((num6 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num6)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? (((num5 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num5)) : ((!(fadeOutTime > num4)) ? num4 : fadeOutTime)))))) <= 0f)
				{
					_currentWeight = 0f;
				}
			}
			else
			{
				StopImmediately();
			}
		}

		public void StopImmediately()
		{
			if (!(_currentMotion == null))
			{
				RestoreTargetParametersToDefault();
				_currentMotion = null;
				_targetParameters = null;
				_phaseTime = 0f;
				_currentWeight = 0f;
				_isStopping = false;
			}
		}

		public void AdvanceTime(float deltaTime)
		{
			if (!(_currentMotion == null))
			{
				float phaseTime = NativeImports.fmodf(_phaseTime + deltaTime, _currentMotion.MotionLength);
				float fadeElapsedTime = _fadeElapsedTime;
				float fadeDuration = _fadeDuration;
				_phaseTime = phaseTime;
				float num2;
				if (fadeElapsedTime < fadeDuration)
				{
					_fadeElapsedTime = fadeElapsedTime + deltaTime;
					float num = ((!(fadeDuration <= 0f)) ? CubismFadeMath.GetEasingSine((fadeElapsedTime + deltaTime) / fadeDuration) : 1f);
					float fadeStartWeight = _fadeStartWeight;
					num2 = fadeStartWeight + (_fadeTargetWeight - fadeStartWeight) * ((num < 0f) ? 0f : ((!(num > 1f)) ? num : 1f));
				}
				else
				{
					num2 = _fadeTargetWeight;
				}
				bool isStopping = _isStopping;
				_currentWeight = num2;
				if (isStopping && num2 <= 0f)
				{
					StopImmediately();
				}
			}
		}

		public void OnLateUpdate()
		{
			if (!enabled || _currentMotion == null || _currentWeight <= 0f)
			{
				return;
			}
			CubismFadeMotionData currentMotion = _currentMotion;
			CubismParameter[] targetParameters = _targetParameters;
			AnimationCurve[] parameterCurves = currentMotion.ParameterCurves;
			long num = 4L;
			while (num + -4L < targetParameters.Length)
			{
				CubismParameter cubismParameter = targetParameters[(nint)(num + -4L)];
				if (!(cubismParameter == null))
				{
					float defaultValue = cubismParameter.DefaultValue;
					float num2 = parameterCurves[(nint)(num + -4L)].Evaluate(_phaseTime);
					float currentWeight = _currentWeight;
					cubismParameter.OverrideValue(defaultValue + (num2 - defaultValue) * ((currentWeight < 0f) ? 0f : ((!(currentWeight > 1f)) ? currentWeight : 1f)));
				}
				targetParameters = _targetParameters;
				num++;
			}
		}

		private void RestoreTargetParametersToDefault()
		{
			CubismParameter[] targetParameters = _targetParameters;
			if (targetParameters == null)
			{
				return;
			}
			CubismParameterStore parameterStore = _parameterStore;
			if (parameterStore is not null)
			{
				parameterStore.RestoreParameters();
				targetParameters = _targetParameters;
			}
			if (targetParameters.Length >= 1)
			{
				long num = 0L;
				while (true)
				{
					CubismParameter cubismParameter = targetParameters[(nint)num];
					if (!(cubismParameter == null))
					{
						cubismParameter.OverrideValue(cubismParameter.DefaultValue);
					}
					if (num + 1L >= targetParameters.Length)
					{
						break;
					}
					num++;
				}
			}
			_parameterStore?.SaveParameters();
		}

		private static bool HasValidCurves(CubismFadeMotionData motion)
		{
			string[] parameterIds = motion.ParameterIds;
			if (parameterIds == null)
			{
				return false;
			}
			AnimationCurve[] parameterCurves = motion.ParameterCurves;
			if (parameterCurves == null)
			{
				return false;
			}
			int num = parameterIds.Length;
			if (num != 0)
			{
				if (num != parameterCurves.Length)
				{
					return false;
				}
				if (num >= 1)
				{
					long num2 = 0L;
					uint num3 = (uint)(num + -1);
					AnimationCurve animationCurve;
					while (true)
					{
						animationCurve = parameterCurves[(nint)num2];
						if (animationCurve == null)
						{
							return animationCurve != null;
						}
						if (num3 < 1)
						{
							break;
						}
						num2++;
						num3 += uint.MaxValue;
					}
					return animationCurve != null;
				}
				return true;
			}
			return false;
		}

		private CubismFadeMotionData FindFadeMotion(string motionName)
		{
			CubismFadeMotionList fadeMotionList = _fadeMotionList;
			if (fadeMotionList is not null)
			{
				if (fadeMotionList.CubismFadeMotionObjects == null)
				{
					return null;
				}
				if (string.IsNullOrEmpty(motionName))
				{
					return null;
				}
				CubismFadeMotionData[] cubismFadeMotionObjects = _fadeMotionList.CubismFadeMotionObjects;
				if (cubismFadeMotionObjects.Length < 1)
				{
					return null;
				}
				long num = 0L;
				while (true)
				{
					CubismFadeMotionData cubismFadeMotionData = cubismFadeMotionObjects[(nint)num];
					if (!(cubismFadeMotionData == null) && string.Equals(cubismFadeMotionData.name.Replace(".fade", ""), motionName, StringComparison.Ordinal))
					{
						return cubismFadeMotionData;
					}
					if (num + 1L >= cubismFadeMotionObjects.Length)
					{
						break;
					}
					num++;
				}
				return null;
			}
			return null;
		}
	}
}
