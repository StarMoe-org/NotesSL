using System;
using Cpp2CS;
using DG.Tweening.Core;
using DG.Tweening.Core.Easing;
using DG.Tweening.Core.Enums;
using DG.Tweening.Plugins.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace DG.Tweening.Plugins
{
	public class QuaternionPlugin : ABSTweenPlugin<Quaternion, Vector3, QuaternionOptions>
	{
		public override void Reset(TweenerCore<Quaternion, Vector3, QuaternionOptions> t)
		{
		}

		public override void SetFrom(TweenerCore<Quaternion, Vector3, QuaternionOptions> t, bool isRelative)
		{
			DOGetter<Quaternion> getter = t.getter;
			if (getter == null)
			{
				throw new NullReferenceException();
			}
			float x = t.endValue.x;
			float y = t.endValue.y;
			float z = t.endValue.z;
			Vector3 eulerAngles = getter().eulerAngles;
			RotateMode rotateMode = t.plugOptions.rotateMode;
			t.endValue = eulerAngles;
			float z3;
			float y5;
			float x5;
			if (rotateMode != RotateMode.FastBeyond360)
			{
				if (rotateMode != RotateMode.Fast || t.isRelative)
				{
					Quaternion rotation = t.getter();
					float num7;
					float num8;
					float num9;
					float num10;
					float z2;
					float y2;
					float x2;
					if (t.plugOptions.rotateMode == RotateMode.WorldAxisAdd)
					{
						Quaternion quaternion = Quaternion.Inverse(rotation);
						Quaternion quaternion2 = Quaternion.Euler((ILSpyHelper_AsRefReadOnly(new Vector3
						{
							x = x * (MathF.PI / 180f),
							y = y * (MathF.PI / 180f),
							z = z * (MathF.PI / 180f)
						})) * 57.29578f);
						float num = rotation.z * (quaternion2.y * (rotation.w * quaternion.w - rotation.x * quaternion.x - rotation.y * quaternion.y - rotation.z * quaternion.z) + (rotation.z * quaternion.x + (rotation.w * quaternion.y + rotation.y * quaternion.w) - rotation.x * quaternion.z) * quaternion2.w + (rotation.w * quaternion.z + rotation.z * quaternion.w + rotation.x * quaternion.y - rotation.y * quaternion.x) * quaternion2.x - (rotation.y * quaternion.z + (rotation.x * quaternion.w + rotation.w * quaternion.x) - rotation.z * quaternion.y) * quaternion2.z) + (rotation.x * (quaternion2.w * (rotation.w * quaternion.w - rotation.x * quaternion.x - rotation.y * quaternion.y - rotation.z * quaternion.z) - (rotation.y * quaternion.z + (rotation.x * quaternion.w + rotation.w * quaternion.x) - rotation.z * quaternion.y) * quaternion2.x - (rotation.z * quaternion.x + (rotation.w * quaternion.y + rotation.y * quaternion.w) - rotation.x * quaternion.z) * quaternion2.y - (rotation.w * quaternion.z + rotation.z * quaternion.w + rotation.x * quaternion.y - rotation.y * quaternion.x) * quaternion2.z) + rotation.w * ((rotation.z * quaternion.x + (rotation.w * quaternion.y + rotation.y * quaternion.w) - rotation.x * quaternion.z) * quaternion2.z + ((rotation.w * quaternion.w - rotation.x * quaternion.x - rotation.y * quaternion.y - rotation.z * quaternion.z) * quaternion2.x + (rotation.y * quaternion.z + (rotation.x * quaternion.w + rotation.w * quaternion.x) - rotation.z * quaternion.y) * quaternion2.w) - (rotation.w * quaternion.z + rotation.z * quaternion.w + rotation.x * quaternion.y - rotation.y * quaternion.x) * quaternion2.y)) - rotation.y * ((rotation.y * quaternion.z + (rotation.x * quaternion.w + rotation.w * quaternion.x) - rotation.z * quaternion.y) * quaternion2.y + ((rotation.w * quaternion.z + rotation.z * quaternion.w + rotation.x * quaternion.y - rotation.y * quaternion.x) * quaternion2.w + (rotation.w * quaternion.w - rotation.x * quaternion.x - rotation.y * quaternion.y - rotation.z * quaternion.z) * quaternion2.z) - (rotation.z * quaternion.x + (rotation.w * quaternion.y + rotation.y * quaternion.w) - rotation.x * quaternion.z) * quaternion2.x);
						float num2 = rotation.x * ((rotation.y * quaternion.z + (rotation.x * quaternion.w + rotation.w * quaternion.x) - rotation.z * quaternion.y) * quaternion2.y + ((rotation.w * quaternion.z + rotation.z * quaternion.w + rotation.x * quaternion.y - rotation.y * quaternion.x) * quaternion2.w + (rotation.w * quaternion.w - rotation.x * quaternion.x - rotation.y * quaternion.y - rotation.z * quaternion.z) * quaternion2.z) - (rotation.z * quaternion.x + (rotation.w * quaternion.y + rotation.y * quaternion.w) - rotation.x * quaternion.z) * quaternion2.x) + (rotation.w * (quaternion2.y * (rotation.w * quaternion.w - rotation.x * quaternion.x - rotation.y * quaternion.y - rotation.z * quaternion.z) + (rotation.z * quaternion.x + (rotation.w * quaternion.y + rotation.y * quaternion.w) - rotation.x * quaternion.z) * quaternion2.w + (rotation.w * quaternion.z + rotation.z * quaternion.w + rotation.x * quaternion.y - rotation.y * quaternion.x) * quaternion2.x - (rotation.y * quaternion.z + (rotation.x * quaternion.w + rotation.w * quaternion.x) - rotation.z * quaternion.y) * quaternion2.z) + rotation.y * (quaternion2.w * (rotation.w * quaternion.w - rotation.x * quaternion.x - rotation.y * quaternion.y - rotation.z * quaternion.z) - (rotation.y * quaternion.z + (rotation.x * quaternion.w + rotation.w * quaternion.x) - rotation.z * quaternion.y) * quaternion2.x - (rotation.z * quaternion.x + (rotation.w * quaternion.y + rotation.y * quaternion.w) - rotation.x * quaternion.z) * quaternion2.y - (rotation.w * quaternion.z + rotation.z * quaternion.w + rotation.x * quaternion.y - rotation.y * quaternion.x) * quaternion2.z)) - rotation.z * ((rotation.z * quaternion.x + (rotation.w * quaternion.y + rotation.y * quaternion.w) - rotation.x * quaternion.z) * quaternion2.z + ((rotation.w * quaternion.w - rotation.x * quaternion.x - rotation.y * quaternion.y - rotation.z * quaternion.z) * quaternion2.x + (rotation.y * quaternion.z + (rotation.x * quaternion.w + rotation.w * quaternion.x) - rotation.z * quaternion.y) * quaternion2.w) - (rotation.w * quaternion.z + rotation.z * quaternion.w + rotation.x * quaternion.y - rotation.y * quaternion.x) * quaternion2.y);
						float num3 = rotation.y * ((rotation.z * quaternion.x + (rotation.w * quaternion.y + rotation.y * quaternion.w) - rotation.x * quaternion.z) * quaternion2.z + ((rotation.w * quaternion.w - rotation.x * quaternion.x - rotation.y * quaternion.y - rotation.z * quaternion.z) * quaternion2.x + (rotation.y * quaternion.z + (rotation.x * quaternion.w + rotation.w * quaternion.x) - rotation.z * quaternion.y) * quaternion2.w) - (rotation.w * quaternion.z + rotation.z * quaternion.w + rotation.x * quaternion.y - rotation.y * quaternion.x) * quaternion2.y) + (rotation.z * (quaternion2.w * (rotation.w * quaternion.w - rotation.x * quaternion.x - rotation.y * quaternion.y - rotation.z * quaternion.z) - (rotation.y * quaternion.z + (rotation.x * quaternion.w + rotation.w * quaternion.x) - rotation.z * quaternion.y) * quaternion2.x - (rotation.z * quaternion.x + (rotation.w * quaternion.y + rotation.y * quaternion.w) - rotation.x * quaternion.z) * quaternion2.y - (rotation.w * quaternion.z + rotation.z * quaternion.w + rotation.x * quaternion.y - rotation.y * quaternion.x) * quaternion2.z) + rotation.w * ((rotation.y * quaternion.z + (rotation.x * quaternion.w + rotation.w * quaternion.x) - rotation.z * quaternion.y) * quaternion2.y + ((rotation.w * quaternion.z + rotation.z * quaternion.w + rotation.x * quaternion.y - rotation.y * quaternion.x) * quaternion2.w + (rotation.w * quaternion.w - rotation.x * quaternion.x - rotation.y * quaternion.y - rotation.z * quaternion.z) * quaternion2.z) - (rotation.z * quaternion.x + (rotation.w * quaternion.y + rotation.y * quaternion.w) - rotation.x * quaternion.z) * quaternion2.x)) - rotation.x * (quaternion2.y * (rotation.w * quaternion.w - rotation.x * quaternion.x - rotation.y * quaternion.y - rotation.z * quaternion.z) + (rotation.z * quaternion.x + (rotation.w * quaternion.y + rotation.y * quaternion.w) - rotation.x * quaternion.z) * quaternion2.w + (rotation.w * quaternion.z + rotation.z * quaternion.w + rotation.x * quaternion.y - rotation.y * quaternion.x) * quaternion2.x - (rotation.y * quaternion.z + (rotation.x * quaternion.w + rotation.w * quaternion.x) - rotation.z * quaternion.y) * quaternion2.z);
						float num4 = quaternion2.w * (rotation.w * quaternion.w - rotation.x * quaternion.x - rotation.y * quaternion.y - rotation.z * quaternion.z) - (rotation.y * quaternion.z + (rotation.x * quaternion.w + rotation.w * quaternion.x) - rotation.z * quaternion.y) * quaternion2.x - (rotation.z * quaternion.x + (rotation.w * quaternion.y + rotation.y * quaternion.w) - rotation.x * quaternion.z) * quaternion2.y - (rotation.w * quaternion.z + rotation.z * quaternion.w + rotation.x * quaternion.y - rotation.y * quaternion.x) * quaternion2.z;
						float num5 = (rotation.z * quaternion.x + (rotation.w * quaternion.y + rotation.y * quaternion.w) - rotation.x * quaternion.z) * quaternion2.z + ((rotation.w * quaternion.w - rotation.x * quaternion.x - rotation.y * quaternion.y - rotation.z * quaternion.z) * quaternion2.x + (rotation.y * quaternion.z + (rotation.x * quaternion.w + rotation.w * quaternion.x) - rotation.z * quaternion.y) * quaternion2.w) - (rotation.w * quaternion.z + rotation.z * quaternion.w + rotation.x * quaternion.y - rotation.y * quaternion.x) * quaternion2.y;
						float num6 = quaternion2.y * (rotation.w * quaternion.w - rotation.x * quaternion.x - rotation.y * quaternion.y - rotation.z * quaternion.z) + (rotation.z * quaternion.x + (rotation.w * quaternion.y + rotation.y * quaternion.w) - rotation.x * quaternion.z) * quaternion2.w + (rotation.w * quaternion.z + rotation.z * quaternion.w + rotation.x * quaternion.y - rotation.y * quaternion.x) * quaternion2.x - (rotation.y * quaternion.z + (rotation.x * quaternion.w + rotation.w * quaternion.x) - rotation.z * quaternion.y) * quaternion2.z;
						num7 = (rotation.y * quaternion.z + (rotation.x * quaternion.w + rotation.w * quaternion.x) - rotation.z * quaternion.y) * quaternion2.y + ((rotation.w * quaternion.z + rotation.z * quaternion.w + rotation.x * quaternion.y - rotation.y * quaternion.x) * quaternion2.w + (rotation.w * quaternion.w - rotation.x * quaternion.x - rotation.y * quaternion.y - rotation.z * quaternion.z) * quaternion2.z) - (rotation.z * quaternion.x + (rotation.w * quaternion.y + rotation.y * quaternion.w) - rotation.x * quaternion.z) * quaternion2.x;
						num8 = num6;
						num9 = num5;
						num10 = num4;
						z2 = num3;
						y2 = num2;
						x2 = num;
					}
					else
					{
						Quaternion quaternion3 = Quaternion.Euler((ILSpyHelper_AsRefReadOnly(new Vector3
						{
							x = x * (MathF.PI / 180f),
							y = y * (MathF.PI / 180f),
							z = z * (MathF.PI / 180f)
						})) * 57.29578f);
						float num11 = rotation.y * quaternion3.z + (rotation.w * quaternion3.x + rotation.x * quaternion3.w) - rotation.z * quaternion3.y;
						float num12 = rotation.z * quaternion3.x + (rotation.y * quaternion3.w + rotation.w * quaternion3.y) - rotation.x * quaternion3.z;
						float num13 = rotation.x * quaternion3.y + (rotation.w * quaternion3.z + rotation.z * quaternion3.w) - rotation.y * quaternion3.x;
						float w = quaternion3.w;
						float x3 = quaternion3.x;
						float y3 = quaternion3.y;
						num7 = quaternion3.z;
						num8 = y3;
						num9 = x3;
						num10 = w;
						z2 = num13;
						y2 = num12;
						x2 = num11;
					}
					Vector3 vector = (t.startValue = new Quaternion
					{
						x = x2,
						y = y2,
						z = z2,
						w = rotation.w * num10 - rotation.x * num9 - rotation.y * num8 - rotation.z * num7
					}.eulerAngles);
					t.endValue = new Vector3
					{
						x = -x,
						y = -y,
						z = -z
					};
					float x4 = vector.x;
					float y4 = vector.y;
					z3 = vector.z;
					y5 = y4;
					x5 = x4;
				}
				else
				{
					Vector3 vector2 = (t.startValue = GetEulerValForCalculations(t, new Vector3
					{
						x = x,
						y = y,
						z = z
					}, eulerAngles));
					float x6 = vector2.x;
					float y6 = vector2.y;
					z3 = vector2.z;
					y5 = y6;
					x5 = x6;
				}
			}
			else
			{
				float num14 = x + eulerAngles.x;
				float num15 = y + eulerAngles.y;
				z += eulerAngles.z;
				y = num15;
				x = num14;
				Vector3 vector2 = (t.startValue = GetEulerValForCalculations(t, new Vector3
				{
					x = x,
					y = y,
					z = z
				}, eulerAngles));
				float x7 = vector2.x;
				float y7 = vector2.y;
				z3 = vector2.z;
				y5 = y7;
				x5 = x7;
			}
			t.setter(Quaternion.Euler(x5, y5, z3));
			static T ILSpyHelper_AsRefReadOnly<T>(T temp) => temp;
		}

		public override Vector3 ConvertToStartValue(TweenerCore<Quaternion, Vector3, QuaternionOptions> t, Quaternion value)
		{
			return value.eulerAngles;
		}

		public override void SetRelativeEndValue(TweenerCore<Quaternion, Vector3, QuaternionOptions> t)
		{
			float x = t.endValue.x;
			float y = t.endValue.y;
			float z = t.endValue.z;
			float x2 = t.startValue.x;
			float y2 = t.startValue.y;
			float z2 = t.startValue.z;
			t.endValue = new Vector3
			{
				x = x + x2,
				y = y + y2,
				z = z + z2
			};
		}

		public override void SetChangeValue(TweenerCore<Quaternion, Vector3, QuaternionOptions> t)
		{
			bool isFrom = t.isFrom;
			float num = t.endValue.x;
			Vector3 endValue = t.endValue;
			float num2 = endValue.y;
			float num3 = endValue.z;
			if (!isFrom)
			{
				Vector3 vector = GetEulerValForCalculations(t, endValue, t.startValue);
				float x = vector.x;
				float y = vector.y;
				num3 = vector.z;
				num2 = y;
				num = x;
			}
			RotateMode rotateMode = t.plugOptions.rotateMode;
			float x2 = t.startValue.x;
			float y2 = t.startValue.y;
			float z = t.startValue.z;
			switch (rotateMode)
			{
			case RotateMode.Fast:
			{
				if (t.isRelative)
				{
					num -= x2;
					num2 -= y2;
					num3 -= z;
					break;
				}
				float num4 = NativeImports.fmodf(num, 360f);
				float num5 = ((num > 360f) ? num4 : ((!(num < 360f)) ? num : num4)) - x2;
				float num6 = NativeImports.fmodf(num2, 360f);
				float num7 = ((num2 > 360f) ? num6 : ((!(num2 < 360f)) ? num2 : num6)) - y2;
				float num8 = NativeImports.fmodf(num3, 360f);
				float num9 = ((num3 > 360f) ? num8 : ((!(num3 < 360f)) ? num3 : num8)) - z;
				float num10 = ((!(((!(num5 > 0f)) ? (-num5) : num5) > 180f)) ? num5 : ((!(num5 > 0f)) ? (num5 + 360f) : (-(360f - num5))));
				float num11 = ((!(((!(num7 > 0f)) ? (-num7) : num7) > 180f)) ? num7 : ((!(num7 > 0f)) ? (num7 + 360f) : (-(360f - num7))));
				num3 = ((!(((!(num9 > 0f)) ? (-num9) : num9) > 180f)) ? num9 : ((!(num9 > 0f)) ? (num9 + 360f) : (-(360f - num9))));
				num2 = num11;
				num = num10;
				break;
			}
			default:
				if (t.isRelative)
				{
					num -= x2;
					num2 -= y2;
					num3 -= z;
				}
				break;
			case RotateMode.FastBeyond360:
				num -= x2;
				num2 -= y2;
				num3 -= z;
				break;
			}
			t.changeValue = new Vector3
			{
				x = num,
				y = num2,
				z = num3
			};
		}

		public override float GetSpeedBasedDuration(QuaternionOptions options, float unitsXSecond, Vector3 changeValue)
		{
			return (float)Math.Sqrt(changeValue.z * changeValue.z + (changeValue.x * changeValue.x + changeValue.y * changeValue.y)) / unitsXSecond;
		}

		public override void EvaluateAndApply(QuaternionOptions options, Tween t, bool isRelative, DOGetter<Quaternion> getter, DOSetter<Quaternion> setter, float elapsed, Vector3 startValue, Vector3 changeValue, float duration, bool usingInversePosition, int newCompletedSteps, UpdateNotice updateNotice)
		{
			float z;
			float num;
			float num2;
			if (!options.dynamicLookAt)
			{
				if (t == null)
				{
					throw new NullReferenceException();
				}
				float x = changeValue.x;
				float y = changeValue.y;
				z = changeValue.z;
				num = y;
				num2 = x;
			}
			else
			{
				TweenerCore<Quaternion, Vector3, QuaternionOptions> tweenerCore = t as TweenerCore<Quaternion, Vector3, QuaternionOptions>;
				if (t == null)
				{
					throw new NullReferenceException();
				}
				if (!(t is TweenerCore<Quaternion, Vector3, QuaternionOptions>))
				{
					throw new InvalidCastException();
				}
				tweenerCore.endValue = options.dynamicLookAtWorldPosition;
				bool flag = SpecialPluginsUtils.SetLookAt(tweenerCore);
				SetChangeValue(tweenerCore);
				z = tweenerCore.changeValue.z;
				num2 = tweenerCore.changeValue.x;
				num = tweenerCore.changeValue.y;
			}
			LoopType loopType = t.loopType;
			float num3;
			float num4;
			float num5;
			if (loopType != LoopType.Incremental)
			{
				float x2 = startValue.x;
				float y2 = startValue.y;
				num3 = startValue.z;
				num4 = y2;
				num5 = x2;
			}
			else
			{
				bool isComplete = t.isComplete;
				int completedLoops = t.completedLoops;
				float num6 = startValue.x + num2 * (float)(completedLoops - (isComplete ? ((sbyte)1) : ((sbyte)0)));
				float num7 = startValue.y + num * (float)(completedLoops - (isComplete ? ((sbyte)1) : ((sbyte)0)));
				num3 = startValue.z + z * (float)(completedLoops - (isComplete ? ((sbyte)1) : ((sbyte)0)));
				num4 = num7;
				num5 = num6;
			}
			if (t.isSequenced)
			{
				Sequence sequenceParent = t.sequenceParent;
				if (sequenceParent.loopType == LoopType.Incremental)
				{
					float num8 = ((loopType == LoopType.Incremental) ? ((float)t.loops) : 1f);
					bool isComplete2 = sequenceParent.isComplete;
					int completedLoops2 = sequenceParent.completedLoops;
					num5 += num2 * num8 * (float)(completedLoops2 - (isComplete2 ? ((sbyte)1) : ((sbyte)0)));
					num4 += num * num8 * (float)(completedLoops2 - (isComplete2 ? ((sbyte)1) : ((sbyte)0)));
					num3 += z * num8 * (float)(completedLoops2 - (isComplete2 ? ((sbyte)1) : ((sbyte)0)));
				}
			}
			float num9 = EaseManager.Evaluate(t.easeType, t.customEase, elapsed, duration, t.easeOvershootOrAmplitude, t.easePeriod);
			if ((uint)options.rotateMode >> 1 << 1 == 2)
			{
				Quaternion rotation = Quaternion.Euler(startValue.x, startValue.y, startValue.z);
				if (options.rotateMode == RotateMode.WorldAxisAdd)
				{
					Quaternion quaternion = Quaternion.Inverse(rotation);
					Quaternion quaternion2 = Quaternion.Euler((ILSpyHelper_AsRefReadOnly(new Vector3
					{
						x = num9 * num2 * (MathF.PI / 180f),
						y = num9 * num * (MathF.PI / 180f),
						z = z * num9 * (MathF.PI / 180f)
					})) * 57.29578f);
					float num10 = rotation.z * ((rotation.x * quaternion.y + (rotation.w * quaternion.z + rotation.z * quaternion.w) - rotation.y * quaternion.x) * quaternion2.x + ((rotation.w * quaternion.w - rotation.x * quaternion.x - rotation.y * quaternion.y - rotation.z * quaternion.z) * quaternion2.y + (rotation.z * quaternion.x + (rotation.w * quaternion.y + rotation.y * quaternion.w) - rotation.x * quaternion.z) * quaternion2.w) - (rotation.y * quaternion.z + (rotation.w * quaternion.x + rotation.x * quaternion.w) - rotation.z * quaternion.y) * quaternion2.z) + (rotation.x * ((rotation.w * quaternion.w - rotation.x * quaternion.x - rotation.y * quaternion.y - rotation.z * quaternion.z) * quaternion2.w - (rotation.y * quaternion.z + (rotation.w * quaternion.x + rotation.x * quaternion.w) - rotation.z * quaternion.y) * quaternion2.x - (rotation.z * quaternion.x + (rotation.w * quaternion.y + rotation.y * quaternion.w) - rotation.x * quaternion.z) * quaternion2.y - (rotation.x * quaternion.y + (rotation.w * quaternion.z + rotation.z * quaternion.w) - rotation.y * quaternion.x) * quaternion2.z) + rotation.w * ((rotation.z * quaternion.x + (rotation.w * quaternion.y + rotation.y * quaternion.w) - rotation.x * quaternion.z) * quaternion2.z + ((rotation.w * quaternion.w - rotation.x * quaternion.x - rotation.y * quaternion.y - rotation.z * quaternion.z) * quaternion2.x + (rotation.y * quaternion.z + (rotation.w * quaternion.x + rotation.x * quaternion.w) - rotation.z * quaternion.y) * quaternion2.w) - (rotation.x * quaternion.y + (rotation.w * quaternion.z + rotation.z * quaternion.w) - rotation.y * quaternion.x) * quaternion2.y)) - rotation.y * ((rotation.y * quaternion.z + (rotation.w * quaternion.x + rotation.x * quaternion.w) - rotation.z * quaternion.y) * quaternion2.y + ((rotation.w * quaternion.w - rotation.x * quaternion.x - rotation.y * quaternion.y - rotation.z * quaternion.z) * quaternion2.z + (rotation.x * quaternion.y + (rotation.w * quaternion.z + rotation.z * quaternion.w) - rotation.y * quaternion.x) * quaternion2.w) - (rotation.z * quaternion.x + (rotation.w * quaternion.y + rotation.y * quaternion.w) - rotation.x * quaternion.z) * quaternion2.x);
					float num11 = rotation.x * ((rotation.y * quaternion.z + (rotation.w * quaternion.x + rotation.x * quaternion.w) - rotation.z * quaternion.y) * quaternion2.y + ((rotation.w * quaternion.w - rotation.x * quaternion.x - rotation.y * quaternion.y - rotation.z * quaternion.z) * quaternion2.z + (rotation.x * quaternion.y + (rotation.w * quaternion.z + rotation.z * quaternion.w) - rotation.y * quaternion.x) * quaternion2.w) - (rotation.z * quaternion.x + (rotation.w * quaternion.y + rotation.y * quaternion.w) - rotation.x * quaternion.z) * quaternion2.x) + (rotation.y * ((rotation.w * quaternion.w - rotation.x * quaternion.x - rotation.y * quaternion.y - rotation.z * quaternion.z) * quaternion2.w - (rotation.y * quaternion.z + (rotation.w * quaternion.x + rotation.x * quaternion.w) - rotation.z * quaternion.y) * quaternion2.x - (rotation.z * quaternion.x + (rotation.w * quaternion.y + rotation.y * quaternion.w) - rotation.x * quaternion.z) * quaternion2.y - (rotation.x * quaternion.y + (rotation.w * quaternion.z + rotation.z * quaternion.w) - rotation.y * quaternion.x) * quaternion2.z) + rotation.w * ((rotation.x * quaternion.y + (rotation.w * quaternion.z + rotation.z * quaternion.w) - rotation.y * quaternion.x) * quaternion2.x + ((rotation.w * quaternion.w - rotation.x * quaternion.x - rotation.y * quaternion.y - rotation.z * quaternion.z) * quaternion2.y + (rotation.z * quaternion.x + (rotation.w * quaternion.y + rotation.y * quaternion.w) - rotation.x * quaternion.z) * quaternion2.w) - (rotation.y * quaternion.z + (rotation.w * quaternion.x + rotation.x * quaternion.w) - rotation.z * quaternion.y) * quaternion2.z)) - rotation.z * ((rotation.z * quaternion.x + (rotation.w * quaternion.y + rotation.y * quaternion.w) - rotation.x * quaternion.z) * quaternion2.z + ((rotation.w * quaternion.w - rotation.x * quaternion.x - rotation.y * quaternion.y - rotation.z * quaternion.z) * quaternion2.x + (rotation.y * quaternion.z + (rotation.w * quaternion.x + rotation.x * quaternion.w) - rotation.z * quaternion.y) * quaternion2.w) - (rotation.x * quaternion.y + (rotation.w * quaternion.z + rotation.z * quaternion.w) - rotation.y * quaternion.x) * quaternion2.y);
					float num12 = rotation.y * ((rotation.z * quaternion.x + (rotation.w * quaternion.y + rotation.y * quaternion.w) - rotation.x * quaternion.z) * quaternion2.z + ((rotation.w * quaternion.w - rotation.x * quaternion.x - rotation.y * quaternion.y - rotation.z * quaternion.z) * quaternion2.x + (rotation.y * quaternion.z + (rotation.w * quaternion.x + rotation.x * quaternion.w) - rotation.z * quaternion.y) * quaternion2.w) - (rotation.x * quaternion.y + (rotation.w * quaternion.z + rotation.z * quaternion.w) - rotation.y * quaternion.x) * quaternion2.y) + (rotation.z * ((rotation.w * quaternion.w - rotation.x * quaternion.x - rotation.y * quaternion.y - rotation.z * quaternion.z) * quaternion2.w - (rotation.y * quaternion.z + (rotation.w * quaternion.x + rotation.x * quaternion.w) - rotation.z * quaternion.y) * quaternion2.x - (rotation.z * quaternion.x + (rotation.w * quaternion.y + rotation.y * quaternion.w) - rotation.x * quaternion.z) * quaternion2.y - (rotation.x * quaternion.y + (rotation.w * quaternion.z + rotation.z * quaternion.w) - rotation.y * quaternion.x) * quaternion2.z) + rotation.w * ((rotation.y * quaternion.z + (rotation.w * quaternion.x + rotation.x * quaternion.w) - rotation.z * quaternion.y) * quaternion2.y + ((rotation.w * quaternion.w - rotation.x * quaternion.x - rotation.y * quaternion.y - rotation.z * quaternion.z) * quaternion2.z + (rotation.x * quaternion.y + (rotation.w * quaternion.z + rotation.z * quaternion.w) - rotation.y * quaternion.x) * quaternion2.w) - (rotation.z * quaternion.x + (rotation.w * quaternion.y + rotation.y * quaternion.w) - rotation.x * quaternion.z) * quaternion2.x)) - rotation.x * ((rotation.x * quaternion.y + (rotation.w * quaternion.z + rotation.z * quaternion.w) - rotation.y * quaternion.x) * quaternion2.x + ((rotation.w * quaternion.w - rotation.x * quaternion.x - rotation.y * quaternion.y - rotation.z * quaternion.z) * quaternion2.y + (rotation.z * quaternion.x + (rotation.w * quaternion.y + rotation.y * quaternion.w) - rotation.x * quaternion.z) * quaternion2.w) - (rotation.y * quaternion.z + (rotation.w * quaternion.x + rotation.x * quaternion.w) - rotation.z * quaternion.y) * quaternion2.z);
					float w = rotation.w * ((rotation.w * quaternion.w - rotation.x * quaternion.x - rotation.y * quaternion.y - rotation.z * quaternion.z) * quaternion2.w - (rotation.y * quaternion.z + (rotation.w * quaternion.x + rotation.x * quaternion.w) - rotation.z * quaternion.y) * quaternion2.x - (rotation.z * quaternion.x + (rotation.w * quaternion.y + rotation.y * quaternion.w) - rotation.x * quaternion.z) * quaternion2.y - (rotation.x * quaternion.y + (rotation.w * quaternion.z + rotation.z * quaternion.w) - rotation.y * quaternion.x) * quaternion2.z) - rotation.x * ((rotation.z * quaternion.x + (rotation.w * quaternion.y + rotation.y * quaternion.w) - rotation.x * quaternion.z) * quaternion2.z + ((rotation.w * quaternion.w - rotation.x * quaternion.x - rotation.y * quaternion.y - rotation.z * quaternion.z) * quaternion2.x + (rotation.y * quaternion.z + (rotation.w * quaternion.x + rotation.x * quaternion.w) - rotation.z * quaternion.y) * quaternion2.w) - (rotation.x * quaternion.y + (rotation.w * quaternion.z + rotation.z * quaternion.w) - rotation.y * quaternion.x) * quaternion2.y) - rotation.y * ((rotation.x * quaternion.y + (rotation.w * quaternion.z + rotation.z * quaternion.w) - rotation.y * quaternion.x) * quaternion2.x + ((rotation.w * quaternion.w - rotation.x * quaternion.x - rotation.y * quaternion.y - rotation.z * quaternion.z) * quaternion2.y + (rotation.z * quaternion.x + (rotation.w * quaternion.y + rotation.y * quaternion.w) - rotation.x * quaternion.z) * quaternion2.w) - (rotation.y * quaternion.z + (rotation.w * quaternion.x + rotation.x * quaternion.w) - rotation.z * quaternion.y) * quaternion2.z) - rotation.z * ((rotation.y * quaternion.z + (rotation.w * quaternion.x + rotation.x * quaternion.w) - rotation.z * quaternion.y) * quaternion2.y + ((rotation.w * quaternion.w - rotation.x * quaternion.x - rotation.y * quaternion.y - rotation.z * quaternion.z) * quaternion2.z + (rotation.x * quaternion.y + (rotation.w * quaternion.z + rotation.z * quaternion.w) - rotation.y * quaternion.x) * quaternion2.w) - (rotation.z * quaternion.x + (rotation.w * quaternion.y + rotation.y * quaternion.w) - rotation.x * quaternion.z) * quaternion2.x);
					float z2 = num12;
					float y3 = num11;
					float x3 = num10;
					setter(new Quaternion
					{
						x = x3,
						y = y3,
						z = z2,
						w = w
					});
				}
				else
				{
					Quaternion quaternion3 = Quaternion.Euler((ILSpyHelper_AsRefReadOnly(new Vector3
					{
						x = num9 * num2 * (MathF.PI / 180f),
						y = num9 * num * (MathF.PI / 180f),
						z = z * num9 * (MathF.PI / 180f)
					})) * 57.29578f);
					float num13 = rotation.y * quaternion3.z + (rotation.w * quaternion3.x + rotation.x * quaternion3.w) - rotation.z * quaternion3.y;
					float num14 = rotation.z * quaternion3.x + (rotation.w * quaternion3.y + rotation.y * quaternion3.w) - rotation.x * quaternion3.z;
					float num15 = rotation.x * quaternion3.y + (rotation.w * quaternion3.z + rotation.z * quaternion3.w) - rotation.y * quaternion3.x;
					float w = rotation.w * quaternion3.w - rotation.x * quaternion3.x - rotation.y * quaternion3.y - rotation.z * quaternion3.z;
					float z2 = num15;
					float y3 = num14;
					float x3 = num13;
					setter(new Quaternion
					{
						x = x3,
						y = y3,
						z = z2,
						w = w
					});
				}
			}
			else
			{
				Quaternion quaternion4 = Quaternion.Euler(num5 + num2 * num9, num4 + num * num9, num3 + z * num9);
				if (setter == null)
				{
					throw new NullReferenceException();
				}
				float x4 = quaternion4.x;
				float y4 = quaternion4.y;
				float z3 = quaternion4.z;
				float w = quaternion4.w;
				float z2 = z3;
				float y3 = y4;
				float x3 = x4;
				setter(new Quaternion
				{
					x = x3,
					y = y3,
					z = z2,
					w = w
				});
			}
			static T ILSpyHelper_AsRefReadOnly<T>(T temp) => temp;
		}

		private Vector3 GetEulerValForCalculations(TweenerCore<Quaternion, Vector3, QuaternionOptions> t, Vector3 val, Vector3 counterVal)
		{
			float epsilon;
			int num;
			float z;
			float y2;
			float x2;
			if (!t.isRelative)
			{
				epsilon = Mathf.Epsilon;
				if ((((Math.Abs(val.z - counterVal.z) < ((!(((!(Math.Abs(counterVal.z) > Math.Abs(val.z))) ? Math.Abs(val.z) : Math.Abs(counterVal.z)) * 1E-06f > epsilon * 8f)) ? (epsilon * 8f) : (((!(Math.Abs(counterVal.z) > Math.Abs(val.z))) ? Math.Abs(val.z) : Math.Abs(counterVal.z)) * 1E-06f))) ? (((Math.Abs(val.y - counterVal.y) < ((!(((!(Math.Abs(counterVal.y) > Math.Abs(val.y))) ? Math.Abs(val.y) : Math.Abs(counterVal.y)) * 1E-06f > epsilon * 8f)) ? (epsilon * 8f) : (((!(Math.Abs(counterVal.y) > Math.Abs(val.y))) ? Math.Abs(val.y) : Math.Abs(counterVal.y)) * 1E-06f))) ? 1 : 0) & 1) : 0) & 1) != 0 || (((Math.Abs(val.x - counterVal.x) < ((!(((!(Math.Abs(counterVal.x) > Math.Abs(val.x))) ? Math.Abs(val.x) : Math.Abs(counterVal.x)) * 1E-06f > epsilon * 8f)) ? (epsilon * 8f) : (((!(Math.Abs(counterVal.x) > Math.Abs(val.x))) ? Math.Abs(val.x) : Math.Abs(counterVal.x)) * 1E-06f))) ? ((Math.Abs(val.z - counterVal.z) < ((!(((!(Math.Abs(counterVal.z) > Math.Abs(val.z))) ? Math.Abs(val.z) : Math.Abs(counterVal.z)) * 1E-06f > epsilon * 8f)) ? (epsilon * 8f) : (((!(Math.Abs(counterVal.z) > Math.Abs(val.z))) ? Math.Abs(val.z) : Math.Abs(counterVal.z)) * 1E-06f))) ? 1 : (((Math.Abs(val.y - counterVal.y) < ((!(((!(Math.Abs(counterVal.y) > Math.Abs(val.y))) ? Math.Abs(val.y) : Math.Abs(counterVal.y)) * 1E-06f > epsilon * 8f)) ? (epsilon * 8f) : (((!(Math.Abs(counterVal.y) > Math.Abs(val.y))) ? Math.Abs(val.y) : Math.Abs(counterVal.y)) * 1E-06f))) ? 1 : 0) & 1)) : 0) & 1) != 0 || (((Math.Abs(180f - val.x - counterVal.x) < ((!(((!(Math.Abs(counterVal.x) > Math.Abs(180f - val.x))) ? Math.Abs(180f - val.x) : Math.Abs(counterVal.x)) * 1E-06f > epsilon * 8f)) ? (epsilon * 8f) : (((!(Math.Abs(counterVal.x) > Math.Abs(180f - val.x))) ? Math.Abs(180f - val.x) : Math.Abs(counterVal.x)) * 1E-06f))) ? (((Math.Abs(val.z + 180f - counterVal.z) < ((!(((!(Math.Abs(counterVal.z) > Math.Abs(val.z + 180f))) ? Math.Abs(val.z + 180f) : Math.Abs(counterVal.z)) * 1E-06f > epsilon * 8f)) ? (epsilon * 8f) : (((!(Math.Abs(counterVal.z) > Math.Abs(val.z + 180f))) ? Math.Abs(val.z + 180f) : Math.Abs(counterVal.z)) * 1E-06f))) ? 1 : (((Math.Abs(val.y + 180f - counterVal.y) < ((!(((!(Math.Abs(counterVal.y) > Math.Abs(val.y + 180f))) ? Math.Abs(val.y + 180f) : Math.Abs(counterVal.y)) * 1E-06f > epsilon * 8f)) ? (epsilon * 8f) : (((!(Math.Abs(counterVal.y) > Math.Abs(val.y + 180f))) ? Math.Abs(val.y + 180f) : Math.Abs(counterVal.y)) * 1E-06f))) ? 1 : 0) & 1)) & ((((Math.Abs(val.z - counterVal.z) < ((!(((!(Math.Abs(counterVal.z) > Math.Abs(val.z))) ? Math.Abs(val.z) : Math.Abs(counterVal.z)) * 1E-06f > epsilon * 8f)) ? (epsilon * 8f) : (((!(Math.Abs(counterVal.z) > Math.Abs(val.z))) ? Math.Abs(val.z) : Math.Abs(counterVal.z)) * 1E-06f))) ? (((Math.Abs(val.y - counterVal.y) < ((!(((!(Math.Abs(counterVal.y) > Math.Abs(val.y))) ? Math.Abs(val.y) : Math.Abs(counterVal.y)) * 1E-06f > epsilon * 8f)) ? (epsilon * 8f) : (((!(Math.Abs(counterVal.y) > Math.Abs(val.y))) ? Math.Abs(val.y) : Math.Abs(counterVal.y)) * 1E-06f))) ? 1 : 0) & 1) : 0) | ((Math.Abs(val.x - counterVal.x) < ((!(((!(Math.Abs(counterVal.x) > Math.Abs(val.x))) ? Math.Abs(val.x) : Math.Abs(counterVal.x)) * 1E-06f > epsilon * 8f)) ? (epsilon * 8f) : (((!(Math.Abs(counterVal.x) > Math.Abs(val.x))) ? Math.Abs(val.x) : Math.Abs(counterVal.x)) * 1E-06f))) ? ((Math.Abs(val.z - counterVal.z) < ((!(((!(Math.Abs(counterVal.z) > Math.Abs(val.z))) ? Math.Abs(val.z) : Math.Abs(counterVal.z)) * 1E-06f > epsilon * 8f)) ? (epsilon * 8f) : (((!(Math.Abs(counterVal.z) > Math.Abs(val.z))) ? Math.Abs(val.z) : Math.Abs(counterVal.z)) * 1E-06f))) ? 1 : (((Math.Abs(val.y - counterVal.y) < ((!(((!(Math.Abs(counterVal.y) > Math.Abs(val.y))) ? Math.Abs(val.y) : Math.Abs(counterVal.y)) * 1E-06f > epsilon * 8f)) ? (epsilon * 8f) : (((!(Math.Abs(counterVal.y) > Math.Abs(val.y))) ? Math.Abs(val.y) : Math.Abs(counterVal.y)) * 1E-06f))) ? 1 : 0) & 1)) : 0)) ^ 1)) : 0) & 1) != 0 || (Math.Abs(val.z + 180f - counterVal.z) < ((!(((!(Math.Abs(counterVal.z) > Math.Abs(val.z + 180f))) ? Math.Abs(val.z + 180f) : Math.Abs(counterVal.z)) * 1E-06f > epsilon * 8f)) ? (epsilon * 8f) : (((!(Math.Abs(counterVal.z) > Math.Abs(val.z + 180f))) ? Math.Abs(val.z + 180f) : Math.Abs(counterVal.z)) * 1E-06f)) && Math.Abs(val.y + 180f - counterVal.y) < ((!(((!(Math.Abs(counterVal.y) > Math.Abs(val.y + 180f))) ? Math.Abs(val.y + 180f) : Math.Abs(counterVal.y)) * 1E-06f > epsilon * 8f)) ? (epsilon * 8f) : (((!(Math.Abs(counterVal.y) > Math.Abs(val.y + 180f))) ? Math.Abs(val.y + 180f) : Math.Abs(counterVal.y)) * 1E-06f))))
				{
					if ((((Math.Abs(val.z - counterVal.z) < ((!(((!(Math.Abs(counterVal.z) > Math.Abs(val.z))) ? Math.Abs(val.z) : Math.Abs(counterVal.z)) * 1E-06f > epsilon * 8f)) ? (epsilon * 8f) : (((!(Math.Abs(counterVal.z) > Math.Abs(val.z))) ? Math.Abs(val.z) : Math.Abs(counterVal.z)) * 1E-06f))) ? (((Math.Abs(val.y - counterVal.y) < ((!(((!(Math.Abs(counterVal.y) > Math.Abs(val.y))) ? Math.Abs(val.y) : Math.Abs(counterVal.y)) * 1E-06f > epsilon * 8f)) ? (epsilon * 8f) : (((!(Math.Abs(counterVal.y) > Math.Abs(val.y))) ? Math.Abs(val.y) : Math.Abs(counterVal.y)) * 1E-06f))) ? 1 : 0) & 1) : 0) | ((Math.Abs(val.x - counterVal.x) < ((!(((!(Math.Abs(counterVal.x) > Math.Abs(val.x))) ? Math.Abs(val.x) : Math.Abs(counterVal.x)) * 1E-06f > epsilon * 8f)) ? (epsilon * 8f) : (((!(Math.Abs(counterVal.x) > Math.Abs(val.x))) ? Math.Abs(val.x) : Math.Abs(counterVal.x)) * 1E-06f))) ? ((Math.Abs(val.z - counterVal.z) < ((!(((!(Math.Abs(counterVal.z) > Math.Abs(val.z))) ? Math.Abs(val.z) : Math.Abs(counterVal.z)) * 1E-06f > epsilon * 8f)) ? (epsilon * 8f) : (((!(Math.Abs(counterVal.z) > Math.Abs(val.z))) ? Math.Abs(val.z) : Math.Abs(counterVal.z)) * 1E-06f))) ? 1 : (((Math.Abs(val.y - counterVal.y) < ((!(((!(Math.Abs(counterVal.y) > Math.Abs(val.y))) ? Math.Abs(val.y) : Math.Abs(counterVal.y)) * 1E-06f > epsilon * 8f)) ? (epsilon * 8f) : (((!(Math.Abs(counterVal.y) > Math.Abs(val.y))) ? Math.Abs(val.y) : Math.Abs(counterVal.y)) * 1E-06f))) ? 1 : 0) & 1)) : 0)) != 0)
					{
						if (Math.Abs(val.x - counterVal.x) < ((!(((!(Math.Abs(counterVal.x) > Math.Abs(val.x))) ? Math.Abs(val.x) : Math.Abs(counterVal.x)) * 1E-06f > epsilon * 8f)) ? (epsilon * 8f) : (((!(Math.Abs(counterVal.x) > Math.Abs(val.x))) ? Math.Abs(val.x) : Math.Abs(counterVal.x)) * 1E-06f)))
						{
							if (Math.Abs(val.y - counterVal.y) < ((!(((!(Math.Abs(counterVal.y) > Math.Abs(val.y))) ? Math.Abs(val.y) : Math.Abs(counterVal.y)) * 1E-06f > epsilon * 8f)) ? (epsilon * 8f) : (((!(Math.Abs(counterVal.y) > Math.Abs(val.y))) ? Math.Abs(val.y) : Math.Abs(counterVal.y)) * 1E-06f)))
							{
								num = 2;
								goto IL_17be;
							}
							goto IL_17d6;
						}
					}
					else if (Math.Abs(180f - val.x - counterVal.x) < ((!(((!(Math.Abs(counterVal.x) > Math.Abs(180f - val.x))) ? Math.Abs(180f - val.x) : Math.Abs(counterVal.x)) * 1E-06f > epsilon * 8f)) ? (epsilon * 8f) : (((!(Math.Abs(counterVal.x) > Math.Abs(180f - val.x))) ? Math.Abs(180f - val.x) : Math.Abs(counterVal.x)) * 1E-06f)))
					{
						if (Math.Abs(val.y + 180f - counterVal.y) < ((!(((!(Math.Abs(counterVal.y) > Math.Abs(val.y + 180f))) ? Math.Abs(val.y + 180f) : Math.Abs(counterVal.y)) * 1E-06f > epsilon * 8f)) ? (epsilon * 8f) : (((!(Math.Abs(counterVal.y) > Math.Abs(val.y + 180f))) ? Math.Abs(val.y + 180f) : Math.Abs(counterVal.y)) * 1E-06f)))
						{
							num = 2;
							goto IL_17be;
						}
						goto IL_17d6;
					}
					goto IL_242f;
				}
				float x = val.x;
				float y = val.y;
				z = val.z;
				y2 = y;
				x2 = x;
			}
			else
			{
				float x3 = val.x;
				float y3 = val.y;
				z = val.z;
				y2 = y3;
				x2 = x3;
			}
			return new Vector3
			{
				x = x2,
				y = y2,
				z = z
			};
			IL_242f:
			if (!(Math.Abs(val.z - counterVal.z) < ((!(((!(Math.Abs(counterVal.z) > Math.Abs(val.z))) ? Math.Abs(val.z) : Math.Abs(counterVal.z)) * 1E-06f > epsilon * 8f)) ? (epsilon * 8f) : (((!(Math.Abs(counterVal.z) > Math.Abs(val.z))) ? Math.Abs(val.z) : Math.Abs(counterVal.z)) * 1E-06f))))
			{
				float num2 = 180f - val.x;
				float num3 = val.y + 180f;
				z = val.z + 180f;
				y2 = num3;
				x2 = num2;
				return new Vector3
				{
					x = x2,
					y = y2,
					z = z
				};
			}
			IL_255b:
			if (!(Math.Abs(val.y - counterVal.y) < ((!(((!(Math.Abs(counterVal.y) > Math.Abs(val.y))) ? Math.Abs(val.y) : Math.Abs(counterVal.y)) * 1E-06f > epsilon * 8f)) ? (epsilon * 8f) : (((!(Math.Abs(counterVal.y) > Math.Abs(val.y))) ? Math.Abs(val.y) : Math.Abs(counterVal.y)) * 1E-06f))))
			{
				float num4 = 180f - val.x;
				float num5 = val.y + 180f;
				z = val.z + 180f;
				y2 = num5;
				x2 = num4;
			}
			else
			{
				float x4 = val.x;
				float y4 = val.y;
				z = val.z;
				y2 = y4;
				x2 = x4;
			}
			return new Vector3
			{
				x = x2,
				y = y2,
				z = z
			};
			IL_17be:
			if (num == 0)
			{
				goto IL_242f;
			}
			IL_17d6:
			if ((((((Math.Abs(val.z - counterVal.z) < ((!(((!(Math.Abs(counterVal.z) > Math.Abs(val.z))) ? Math.Abs(val.z) : Math.Abs(counterVal.z)) * 1E-06f > epsilon * 8f)) ? (epsilon * 8f) : (((!(Math.Abs(counterVal.z) > Math.Abs(val.z))) ? Math.Abs(val.z) : Math.Abs(counterVal.z)) * 1E-06f))) ? (((Math.Abs(val.y - counterVal.y) < ((!(((!(Math.Abs(counterVal.y) > Math.Abs(val.y))) ? Math.Abs(val.y) : Math.Abs(counterVal.y)) * 1E-06f > epsilon * 8f)) ? (epsilon * 8f) : (((!(Math.Abs(counterVal.y) > Math.Abs(val.y))) ? Math.Abs(val.y) : Math.Abs(counterVal.y)) * 1E-06f))) ? 1 : 0) & 1) : 0) | ((Math.Abs(val.x - counterVal.x) < ((!(((!(Math.Abs(counterVal.x) > Math.Abs(val.x))) ? Math.Abs(val.x) : Math.Abs(counterVal.x)) * 1E-06f > epsilon * 8f)) ? (epsilon * 8f) : (((!(Math.Abs(counterVal.x) > Math.Abs(val.x))) ? Math.Abs(val.x) : Math.Abs(counterVal.x)) * 1E-06f))) ? ((Math.Abs(val.z - counterVal.z) < ((!(((!(Math.Abs(counterVal.z) > Math.Abs(val.z))) ? Math.Abs(val.z) : Math.Abs(counterVal.z)) * 1E-06f > epsilon * 8f)) ? (epsilon * 8f) : (((!(Math.Abs(counterVal.z) > Math.Abs(val.z))) ? Math.Abs(val.z) : Math.Abs(counterVal.z)) * 1E-06f))) ? 1 : (((Math.Abs(val.y - counterVal.y) < ((!(((!(Math.Abs(counterVal.y) > Math.Abs(val.y))) ? Math.Abs(val.y) : Math.Abs(counterVal.y)) * 1E-06f > epsilon * 8f)) ? (epsilon * 8f) : (((!(Math.Abs(counterVal.y) > Math.Abs(val.y))) ? Math.Abs(val.y) : Math.Abs(counterVal.y)) * 1E-06f))) ? 1 : 0) & 1)) : 0)) != 0) ? ((Math.Abs(val.x - counterVal.x) < ((!(((!(Math.Abs(counterVal.x) > Math.Abs(val.x))) ? Math.Abs(val.x) : Math.Abs(counterVal.x)) * 1E-06f > epsilon * 8f)) ? (epsilon * 8f) : (((!(Math.Abs(counterVal.x) > Math.Abs(val.x))) ? Math.Abs(val.x) : Math.Abs(counterVal.x)) * 1E-06f))) ? ((!(Math.Abs(val.y - counterVal.y) < ((!(((!(Math.Abs(counterVal.y) > Math.Abs(val.y))) ? Math.Abs(val.y) : Math.Abs(counterVal.y)) * 1E-06f > epsilon * 8f)) ? (epsilon * 8f) : (((!(Math.Abs(counterVal.y) > Math.Abs(val.y))) ? Math.Abs(val.y) : Math.Abs(counterVal.y)) * 1E-06f)))) ? 1 : 2) : 0) : ((Math.Abs(180f - val.x - counterVal.x) < ((!(((!(Math.Abs(counterVal.x) > Math.Abs(180f - val.x))) ? Math.Abs(180f - val.x) : Math.Abs(counterVal.x)) * 1E-06f > epsilon * 8f)) ? (epsilon * 8f) : (((!(Math.Abs(counterVal.x) > Math.Abs(180f - val.x))) ? Math.Abs(180f - val.x) : Math.Abs(counterVal.x)) * 1E-06f))) ? ((!(Math.Abs(val.y + 180f - counterVal.y) < ((!(((!(Math.Abs(counterVal.y) > Math.Abs(val.y + 180f))) ? Math.Abs(val.y + 180f) : Math.Abs(counterVal.y)) * 1E-06f > epsilon * 8f)) ? (epsilon * 8f) : (((!(Math.Abs(counterVal.y) > Math.Abs(val.y + 180f))) ? Math.Abs(val.y + 180f) : Math.Abs(counterVal.y)) * 1E-06f)))) ? 1 : 2) : 0)) == 1)
			{
				if (!(Math.Abs(val.z - counterVal.z) < ((!(((!(Math.Abs(counterVal.z) > Math.Abs(val.z))) ? Math.Abs(val.z) : Math.Abs(counterVal.z)) * 1E-06f > epsilon * 8f)) ? (epsilon * 8f) : (((!(Math.Abs(counterVal.z) > Math.Abs(val.z))) ? Math.Abs(val.z) : Math.Abs(counterVal.z)) * 1E-06f))))
				{
					float num6 = 180f - val.x;
					float num7 = val.y + 180f;
					z = val.z + 180f;
					y2 = num7;
					x2 = num6;
				}
				else if (Math.Abs(val.x - counterVal.x) < ((!(((!(Math.Abs(counterVal.x) > Math.Abs(val.x))) ? Math.Abs(val.x) : Math.Abs(counterVal.x)) * 1E-06f > epsilon * 8f)) ? (epsilon * 8f) : (((!(Math.Abs(counterVal.x) > Math.Abs(val.x))) ? Math.Abs(val.x) : Math.Abs(counterVal.x)) * 1E-06f)))
				{
					float x5 = val.x;
					float y5 = val.y;
					z = val.z;
					y2 = y5;
					x2 = x5;
				}
				else
				{
					float num8 = 180f - val.x;
					float num9 = val.y + 180f;
					z = val.z + 180f;
					y2 = num9;
					x2 = num8;
				}
			}
			else
			{
				if (Math.Abs(val.x - counterVal.x) < ((!(((!(Math.Abs(counterVal.x) > Math.Abs(val.x))) ? Math.Abs(val.x) : Math.Abs(counterVal.x)) * 1E-06f > epsilon * 8f)) ? (epsilon * 8f) : (((!(Math.Abs(counterVal.x) > Math.Abs(val.x))) ? Math.Abs(val.x) : Math.Abs(counterVal.x)) * 1E-06f)))
				{
					goto IL_255b;
				}
				float num10 = 180f - val.x;
				float num11 = val.y + 180f;
				z = val.z + 180f;
				y2 = num11;
				x2 = num10;
			}
			return new Vector3
			{
				x = x2,
				y = y2,
				z = z
			};
		}
	}
}
