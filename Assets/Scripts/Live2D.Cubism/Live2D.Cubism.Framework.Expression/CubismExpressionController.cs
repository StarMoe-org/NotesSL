using System;
using System.Collections.Generic;
using Live2D.Cubism.Core;
using Live2D.Cubism.Framework.MotionFade;
using UnityEngine;

namespace Live2D.Cubism.Framework.Expression
{
	public class CubismExpressionController : MonoBehaviour, ICubismUpdatable
	{
		[SerializeField]
		public CubismExpressionList ExpressionsList;

		[SerializeField]
		public bool UseLegacyBlendCalculation;

		private CubismModel _model;

		private List<CubismPlayingExpression> _playingExpressions = new List<CubismPlayingExpression>();

		[SerializeField]
		public int CurrentExpressionIndex = -1;

		public float CurrentFadeInTime = -1f;

		private int _lastExpressionIndex = -1;

		private List<CubismExpressionParameterValue> _expressionParameterValues = new List<CubismExpressionParameterValue>();

		[HideInInspector]
		public bool HasUpdateController { get; set; }

		public int ExecutionOrder => CubismUpdateExecutionOrder.CubismExpressionController;

		private void StartExpression()
		{
			if (ExpressionsList == null || ExpressionsList.CubismExpressionObjects == null)
			{
				return;
			}
			int currentExpressionIndex = CurrentExpressionIndex;
			List<CubismPlayingExpression> playingExpressions = _playingExpressions;
			_lastExpressionIndex = currentExpressionIndex;
			int count = playingExpressions.Count;
			long num;
			bool flag2;
			if (count < 1)
			{
				bool flag = (uint)currentExpressionIndex >> 31 != 0;
				num = (uint)currentExpressionIndex;
				flag2 = flag;
			}
			else
			{
				CubismPlayingExpression cubismPlayingExpression = playingExpressions[count + -1];
				float expressionUserTime = cubismPlayingExpression.ExpressionUserTime;
				float fadeOutTime = cubismPlayingExpression.FadeOutTime;
				float expressionEndTime = cubismPlayingExpression.ExpressionEndTime;
				if (expressionEndTime == 0f || expressionUserTime + fadeOutTime < expressionEndTime)
				{
					cubismPlayingExpression.ExpressionEndTime = expressionUserTime + fadeOutTime;
				}
				List<CubismPlayingExpression> playingExpressions2 = _playingExpressions;
				playingExpressions2[playingExpressions2.Count + -1] = cubismPlayingExpression;
				currentExpressionIndex = CurrentExpressionIndex;
				bool flag3 = (uint)currentExpressionIndex >> 31 != 0;
				num = (uint)currentExpressionIndex;
				flag2 = flag3;
			}
			if (flag2)
			{
				return;
			}
			CubismExpressionData[] cubismExpressionObjects = ExpressionsList.CubismExpressionObjects;
			if (currentExpressionIndex < cubismExpressionObjects.Length)
			{
				CubismPlayingExpression cubismPlayingExpression2 = CubismPlayingExpression.Create(_model, cubismExpressionObjects[(nint)num]);
				if (cubismPlayingExpression2 != null)
				{
					_playingExpressions.Add(cubismPlayingExpression2);
				}
			}
		}

		public void OnLateUpdate()
		{
			if (enabled && !(_model == null))
			{
				if (CurrentExpressionIndex != _lastExpressionIndex)
				{
					StartExpression();
				}
				if (UseLegacyBlendCalculation)
				{
					UpdateExpressionLegacy();
				}
				else
				{
					UpdateExpression();
				}
			}
		}

		private void UpdateExpressionLegacy()
		{
			List<CubismPlayingExpression> playingExpressions = _playingExpressions;
			int num = 0;
			int num2;
			while (true)
			{
				num2 = playingExpressions.Count;
				if (num >= num2)
				{
					break;
				}
				CubismPlayingExpression cubismPlayingExpression = playingExpressions[num];
				UpdateFadeWeight(cubismPlayingExpression);
				CubismParameter[] destinations = cubismPlayingExpression.Destinations;
				for (long num3 = 0L; num3 < destinations.Length; num3++)
				{
					if (!(destinations[(nint)num3] == null))
					{
						switch (cubismPlayingExpression.Blend[(nint)num3])
						{
						case CubismParameterBlendMode.Additive:
						{
							CubismParameter[] destinations3 = cubismPlayingExpression.Destinations;
							if ((uint)num3 >= (uint)destinations3.Length)
							{
								throw new IndexOutOfRangeException();
							}
							float[] value3 = cubismPlayingExpression.Value;
							if ((uint)num3 >= (uint)value3.Length)
							{
								throw new IndexOutOfRangeException();
							}
							CubismParameterExtensionMethods.AddToValue(weight: cubismPlayingExpression.FadeWeight, parameter: destinations3[(nint)num3], value: value3[(nint)num3]);
							break;
						}
						case CubismParameterBlendMode.Multiply:
						{
							CubismParameter[] destinations2 = cubismPlayingExpression.Destinations;
							if ((uint)num3 >= (uint)destinations2.Length)
							{
								throw new IndexOutOfRangeException();
							}
							float[] value2 = cubismPlayingExpression.Value;
							if ((uint)num3 >= (uint)value2.Length)
							{
								throw new IndexOutOfRangeException();
							}
							CubismParameterExtensionMethods.MultiplyValueBy(weight: cubismPlayingExpression.FadeWeight, parameter: destinations2[(nint)num3], value: value2[(nint)num3]);
							break;
						}
						case CubismParameterBlendMode.Override:
						{
							CubismParameter cubismParameter = cubismPlayingExpression.Destinations[(nint)num3];
							float[] value = cubismPlayingExpression.Value;
							float fadeWeight = cubismPlayingExpression.FadeWeight;
							float fadeInWeight = cubismPlayingExpression.FadeInWeight;
							cubismParameter.OverrideValue(cubismParameter.Value * (1f - fadeWeight) + value[(nint)num3] * fadeInWeight);
							break;
						}
						}
					}
					destinations = cubismPlayingExpression.Destinations;
				}
				_playingExpressions[num] = cubismPlayingExpression;
				playingExpressions = _playingExpressions;
				num++;
			}
			if (num2 + -1 < 0)
			{
				return;
			}
			while (true)
			{
				if (!(_playingExpressions[num2 + -1].FadeWeight > 0f))
				{
					_playingExpressions.RemoveAt(num2 + -1);
				}
				if (num2 + -1 <= 0)
				{
					break;
				}
				num2 += -1;
			}
		}

		private void UpdateExpression()
		{
			List<CubismPlayingExpression> playingExpressions = _playingExpressions;
			int count = playingExpressions.Count;
			float num7;
			if (count >= 1)
			{
				int num = 0;
				float num2 = 0f;
				float num6;
				while (true)
				{
					CubismPlayingExpression cubismPlayingExpression = _playingExpressions[num];
					CubismParameter[] destinations = cubismPlayingExpression.Destinations;
					long num3 = 0L;
					while (true)
					{
						int num4 = destinations.Length;
						if (num3 >= num4)
						{
							break;
						}
						int count2 = _expressionParameterValues.Count;
						if (count2 < 1)
						{
							goto IL_0190;
						}
						int num5 = 0;
						while (true)
						{
							CubismExpressionParameterValue cubismExpressionParameterValue = _expressionParameterValues[num5];
							destinations = cubismPlayingExpression.Destinations;
							num4 = destinations.Length;
							CubismParameter cubismParameter = destinations[(nint)num3];
							if ((object)cubismExpressionParameterValue.Parameter == cubismParameter)
							{
								break;
							}
							if (count2 == num5 + 1)
							{
								goto IL_0190;
							}
							num5++;
						}
						IL_0241:
						destinations = cubismPlayingExpression.Destinations;
						num3++;
						continue;
						IL_0190:
						if ((uint)num3 >= (uint)num4)
						{
							throw new IndexOutOfRangeException();
						}
						CubismParameter cubismParameter2 = destinations[(nint)num3];
						if (cubismParameter2 != null)
						{
							float value = cubismParameter2.Value;
							_expressionParameterValues.Add(new CubismExpressionParameterValue
							{
								Parameter = cubismParameter2,
								MultiplyValue = 1f,
								OverwriteValue = value
							});
						}
						goto IL_0241;
					}
					CalculateExpressionParameters(num, cubismPlayingExpression);
					float currentFadeInTime = CurrentFadeInTime;
					float fadeInTime = cubismPlayingExpression.FadeInTime;
					num6 = ((((currentFadeInTime >= 0f) ? currentFadeInTime : fadeInTime) != 0f) ? CubismFadeMath.GetEasingSine((cubismPlayingExpression.ExpressionUserTime - cubismPlayingExpression.ExpressionStartTime) / ((currentFadeInTime >= 0f) ? currentFadeInTime : fadeInTime)) : 1f);
					if (num + 1 == count)
					{
						break;
					}
					num++;
					num2 += num6;
				}
				playingExpressions = _playingExpressions;
				num7 = num2 + num6;
			}
			else
			{
				num7 = 0f;
			}
			int count3 = playingExpressions.Count;
			if (count3 > 1 && playingExpressions[count3 + -1].FadeWeight >= 1f)
			{
				int count4 = _playingExpressions.Count;
				if (count4 + -2 >= 0)
				{
					int num8 = count4 + -1;
					while (true)
					{
						_playingExpressions.RemoveAt(num8 + -1);
						if (num8 + -1 <= 0)
						{
							break;
						}
						num8 += -1;
					}
				}
			}
			int count5 = _expressionParameterValues.Count;
			if (count5 < 1)
			{
				return;
			}
			int num9 = 0;
			while (true)
			{
				CubismExpressionParameterValue cubismExpressionParameterValue2 = _expressionParameterValues[num9];
				cubismExpressionParameterValue2.Parameter.OverrideValue(cubismExpressionParameterValue2.MultiplyValue * (cubismExpressionParameterValue2.AdditiveValue + cubismExpressionParameterValue2.OverwriteValue), (!(num7 > 1f)) ? num7 : 1f);
				if (count5 == num9 + 1)
				{
					break;
				}
				num9++;
			}
		}

		private void UpdateFadeWeight(CubismPlayingExpression playingExpression)
		{
			float expressionUserTime = playingExpression.ExpressionUserTime;
			float deltaTime = Time.deltaTime;
			float currentFadeInTime = CurrentFadeInTime;
			float fadeInTime = playingExpression.FadeInTime;
			playingExpression.ExpressionUserTime = expressionUserTime + deltaTime;
			float num = ((!(Math.Abs((currentFadeInTime >= 0f) ? currentFadeInTime : fadeInTime) < float.Epsilon)) ? CubismFadeMath.GetEasingSine((expressionUserTime + deltaTime) / ((currentFadeInTime >= 0f) ? currentFadeInTime : fadeInTime)) : 1f);
			float expressionEndTime = playingExpression.ExpressionEndTime;
			playingExpression.FadeInWeight = num;
			float num2;
			if (Math.Abs(expressionEndTime) < float.Epsilon)
			{
				num2 = 1f;
			}
			else if (expressionEndTime < 0f)
			{
				num2 = 1f;
			}
			else
			{
				num2 = CubismFadeMath.GetEasingSine((expressionEndTime - playingExpression.ExpressionUserTime) / playingExpression.FadeOutTime);
				num = playingExpression.FadeInWeight;
			}
			float weight = playingExpression.Weight;
			playingExpression.FadeOutWeight = num2;
			playingExpression.FadeWeight = num2 * (weight * num);
		}

		private void CalculateExpressionParameters(int expressionIndex, CubismPlayingExpression playingExpression)
		{
			CubismParameter parameter = default;
			List<CubismExpressionParameterValue> expressionParameterValues = default;
			UpdateFadeWeight(playingExpression);
			int count = _expressionParameterValues.Count;
			if (count < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				CubismExpressionParameterValue cubismExpressionParameterValue = _expressionParameterValues[num];
				if (cubismExpressionParameterValue.Parameter == null)
				{
					goto IL_055f;
				}
				CubismParameter[] destinations = playingExpression.Destinations;
				int num2 = destinations.Length;
				float num3 = cubismExpressionParameterValue.Parameter.Value;
				float num8;
				float num9;
				float num10;
				if (num2 >= 1)
				{
					int num4 = 0;
					long num5 = 0L;
					bool flag = false;
					while (true)
					{
						if (num2 == num4)
						{
							throw new IndexOutOfRangeException();
						}
						CubismParameter cubismParameter = destinations[(nint)num5];
						if ((object)cubismExpressionParameterValue.Parameter == cubismParameter)
						{
							break;
						}
						if ((num2 & ~((int)((uint)num2 >> 31 << 31) >> 31)) == num4 + 1)
						{
							goto IL_043e;
						}
						int num6 = num4 + 1;
						long num7 = num5 + 1L;
						flag = (((ulong)(num5 + 1L) >> 31) & 1L) != 0L;
						num5 = num7;
						num4 = num6;
					}
					if (!flag)
					{
						float[] value = playingExpression.Value;
						if ((uint)num4 >= (uint)value.Length)
						{
							throw new IndexOutOfRangeException();
						}
						CubismParameterBlendMode cubismParameterBlendMode = playingExpression.Blend[(nint)num5];
						num8 = value[(nint)num5];
						if (cubismParameterBlendMode != CubismParameterBlendMode.Override)
						{
							switch (cubismParameterBlendMode)
							{
							default:
								return;
							case CubismParameterBlendMode.Additive:
								num9 = 1f;
								break;
							case CubismParameterBlendMode.Multiply:
								num9 = num8;
								num8 = 0f;
								break;
							}
							if (expressionIndex != 0)
							{
								num10 = num3;
								goto IL_03a1;
							}
						}
						else
						{
							if (expressionIndex != 0)
							{
								num9 = 1f;
								num10 = num8;
								num8 = 0f;
								goto IL_03a1;
							}
							num9 = 1f;
							num3 = num8;
							num8 = 0f;
						}
						goto IL_0421;
					}
				}
				goto IL_043e;
				IL_03a1:
				float fadeWeight = playingExpression.FadeWeight;
				float num11 = num8 * fadeWeight + cubismExpressionParameterValue.AdditiveValue * (1f - fadeWeight);
				float num12 = num9 * fadeWeight + cubismExpressionParameterValue.MultiplyValue * (1f - fadeWeight);
				num3 = num10 * fadeWeight + num3 * (1f - fadeWeight);
				num9 = num12;
				num8 = num11;
				goto IL_0421;
				IL_050a:
				expressionParameterValues[num] = new CubismExpressionParameterValue
				{
					Parameter = parameter,
					AdditiveValue = num8,
					MultiplyValue = num9,
					OverwriteValue = num3
				};
				IL_055f:
				if (num + 1 == count)
				{
					break;
				}
				num++;
				continue;
				IL_0421:
				expressionParameterValues = _expressionParameterValues;
				parameter = cubismExpressionParameterValue.Parameter;
				goto IL_050a;
				IL_043e:
				if (expressionIndex != 0)
				{
					float fadeWeight2 = playingExpression.FadeWeight;
					float num13 = fadeWeight2 * 0f + cubismExpressionParameterValue.AdditiveValue * (1f - fadeWeight2);
					float num14 = fadeWeight2 + cubismExpressionParameterValue.MultiplyValue * (1f - fadeWeight2);
					num3 = num3 * fadeWeight2 + num3 * (1f - fadeWeight2);
					num9 = num14;
					num8 = num13;
				}
				else
				{
					num8 = 0f;
					num9 = 1f;
				}
				expressionParameterValues = _expressionParameterValues;
				parameter = cubismExpressionParameterValue.Parameter;
				goto IL_050a;
			}
		}

		private void OnEnable()
		{
			_model = this.FindCubismModel();
			HasUpdateController = GetComponent<CubismUpdateController>() != null;
		}
	}
}
