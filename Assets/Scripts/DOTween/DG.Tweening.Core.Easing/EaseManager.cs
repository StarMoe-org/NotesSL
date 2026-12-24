using System;
using Cpp2CS;

namespace DG.Tweening.Core.Easing
{
	public static class EaseManager
	{
		public static float Evaluate(Ease easeType, EaseFunction customEase, float time, float duration, float overshootOrAmplitude, float period)
		{
			if ((uint)(easeType + -1) <= 36u)
			{
				float num33;
				float num2;
				float num;
				float num5;
				switch (easeType + -1)
				{
				case Ease.InOutFlash:
					return 1f;
				case Ease.INTERNAL_Zero:
					return customEase(time, duration, overshootOrAmplitude, period);
				case Ease.OutFlash:
					return Flash.EaseInOut(time, duration, overshootOrAmplitude, period);
				case Ease.InFlash:
					return Flash.EaseOut(time, duration, overshootOrAmplitude, period);
				case Ease.Flash:
					return Flash.EaseIn(time, duration, overshootOrAmplitude, period);
				case Ease.InOutBounce:
					return Flash.Ease(time, duration, overshootOrAmplitude, period);
				case Ease.OutBounce:
					return Bounce.EaseInOut(time, duration, overshootOrAmplitude, period);
				case Ease.InBounce:
					return Bounce.EaseOut(time, duration, overshootOrAmplitude, period);
				case Ease.InOutBack:
					return 1f - Bounce.EaseOut(duration - time, duration, overshootOrAmplitude, period);
				case Ease.OutBack:
				{
					float num36 = time / (duration * 0.5f);
					if (!(num36 < 1f))
					{
						float num37 = num36 + -2f;
						return (num37 * num37 * (overshootOrAmplitude * 1.525f + (overshootOrAmplitude * 1.525f + 1f) * num37) + 2f) * 0.5f;
					}
					return num36 * num36 * (num36 * (overshootOrAmplitude * 1.525f + 1f) - overshootOrAmplitude * 1.525f) * 0.5f;
				}
				case Ease.InBack:
				{
					float num42 = time / duration + -1f;
					return num42 * num42 * ((overshootOrAmplitude + 1f) * num42 + overshootOrAmplitude) + 1f;
				}
				case Ease.InOutElastic:
				{
					float num43 = time / duration;
					return num43 * num43 * (num43 * (overshootOrAmplitude + 1f) - overshootOrAmplitude);
				}
				case Ease.OutElastic:
				{
					if (time == 0f)
					{
						goto IL_0d48;
					}
					if (time / (duration * 0.5f) == 2f)
					{
						return 1f;
					}
					float num22;
					float num23;
					if (overshootOrAmplitude < 1f)
					{
						float num21 = ((period != 0f) ? period : (duration * 0.45000002f)) * 0.25f;
						num22 = 1f;
						num23 = num21;
					}
					else
					{
						double num24 = NativeImports.asin(1f / overshootOrAmplitude);
						float num25 = ((period != 0f) ? period : (duration * 0.45000002f)) / (MathF.PI * 2f) * (float)num24;
						num22 = overshootOrAmplitude;
						num23 = num25;
					}
					float num26 = time / (duration * 0.5f);
					if (num26 < 1f)
					{
						float num27 = num26 + -1f;
						num5 = num22 * (float)Math.Pow(2.0, num27 * 10f) * (float)NativeImports.sin((num27 * duration - num23) * (MathF.PI * 2f) / ((period != 0f) ? period : (duration * 0.45000002f)));
						goto IL_1467;
					}
					float num28 = num26 + -1f;
					return num22 * (float)Math.Pow(2.0, num28 * -10f) * (float)NativeImports.sin((num28 * duration - num23) * (MathF.PI * 2f) / ((period != 0f) ? period : (duration * 0.45000002f))) * 0.5f + 1f;
				}
				case Ease.InElastic:
				{
					if (time == 0f)
					{
						goto IL_0d48;
					}
					if (time / duration == 1f)
					{
						return 1f;
					}
					float num9;
					float num10;
					if (overshootOrAmplitude < 1f)
					{
						num9 = ((period != 0f) ? period : (duration * 0.3f)) * 0.25f;
						num10 = 1f;
					}
					else
					{
						num9 = ((period != 0f) ? period : (duration * 0.3f)) / (MathF.PI * 2f) * (float)NativeImports.asin(1f / overshootOrAmplitude);
						num10 = overshootOrAmplitude;
					}
					float num11 = ((period != 0f) ? period : (duration * 0.3f));
					float num12 = time / duration;
					return num10 * (float)Math.Pow(2.0, num12 * -10f) * (float)NativeImports.sin((num12 * duration - num9) * (MathF.PI * 2f) / num11) + 1f;
				}
				case Ease.InOutCirc:
				{
					if (time == 0f)
					{
						goto IL_0d48;
					}
					if (time / duration == 1f)
					{
						return 1f;
					}
					float num17;
					float num18;
					if (overshootOrAmplitude < 1f)
					{
						num17 = ((period != 0f) ? period : (duration * 0.3f)) * 0.25f;
						num18 = 1f;
					}
					else
					{
						num17 = ((period != 0f) ? period : (duration * 0.3f)) / (MathF.PI * 2f) * (float)NativeImports.asin(1f / overshootOrAmplitude);
						num18 = overshootOrAmplitude;
					}
					float num19 = ((period != 0f) ? period : (duration * 0.3f));
					float num20 = time / duration + -1f;
					return num18 * (float)Math.Pow(2.0, num20 * 10f) * (float)NativeImports.sin((num20 * duration - num17) * (MathF.PI * -2f) / num19);
				}
				case Ease.OutCirc:
				{
					float num48 = time / (duration * 0.5f);
					if (!(num48 < 1f))
					{
						float num49 = num48 + -2f;
						return ((float)Math.Sqrt(1f - num49 * num49) + 1f) * 0.5f;
					}
					num5 = (float)Math.Sqrt(1f - num48 * num48) + -1f;
					goto IL_1467;
				}
				case Ease.InCirc:
				{
					float num47 = time / duration + -1f;
					return (float)Math.Sqrt(1f - num47 * num47);
				}
				case Ease.InOutExpo:
				{
					float num46 = time / duration;
					return -((float)Math.Sqrt(1f - num46 * num46) + -1f);
				}
				case Ease.OutExpo:
				{
					if (time == 0f)
					{
						goto IL_0d48;
					}
					if (time == duration)
					{
						return 1f;
					}
					float num44 = time / (duration * 0.5f);
					float num45;
					if (num44 < 1f)
					{
						num5 = (float)Math.Pow(2.0, (num44 + -1f) * 10f);
						num45 = 0.5f;
					}
					else
					{
						num5 = 2f - (float)Math.Pow(2.0, (num44 + -1f) * -10f);
						num45 = 0.5f;
					}
					return num5 * num45;
				}
				case Ease.InExpo:
					if (time == duration)
					{
						return 1f;
					}
					return 1f - (float)Math.Pow(2.0, time * -10f / duration);
				case Ease.InOutQuint:
					if (time == 0f)
					{
						goto IL_0d48;
					}
					return (float)Math.Pow(2.0, (time / duration + -1f) * 10f);
				case Ease.OutQuint:
				{
					float num40 = time / (duration * 0.5f);
					if (!(num40 < 1f))
					{
						float num41 = num40 + -2f;
						return (num41 * (num41 * (num41 * (num41 * num41))) + 2f) * 0.5f;
					}
					return num40 * (num40 * (num40 * (num40 * (num40 * 0.5f))));
				}
				case Ease.InQuint:
				{
					float num39 = time / duration + -1f;
					return num39 * (num39 * (num39 * (num39 * num39))) + 1f;
				}
				case Ease.InOutQuart:
				{
					float num38 = time / duration;
					num5 = num38;
					num33 = num5 * (num38 * num38);
					goto IL_138a;
				}
				case Ease.OutQuart:
				{
					float num31 = time / (duration * 0.5f);
					if (num31 < 1f)
					{
						float num32 = num31 * 0.5f;
						num5 = num31;
						num33 = num5 * num32;
						goto IL_138a;
					}
					float num34 = num31 + -2f;
					float num35 = num34 * (num34 * num34);
					float num7 = num34;
					float num8 = num35;
					num2 = -2f;
					num = num7 * num8;
					goto IL_1430;
				}
				case Ease.InQuart:
				{
					float num30 = time / duration + -1f;
					return -(num30 * (num30 * (num30 * num30)) + -1f);
				}
				case Ease.InOutCubic:
				{
					float num29 = time / duration;
					num5 = num29;
					return num5 * (num5 * (num29 * num29));
				}
				case Ease.OutCubic:
				{
					float num15 = time / (duration * 0.5f);
					if (num15 < 1f)
					{
						return num15 * (num15 * (num15 * 0.5f));
					}
					float num16 = num15 + -2f;
					return (num16 * (num16 * num16) + 2f) * 0.5f;
				}
				case Ease.InCubic:
				{
					float num14 = time / duration + -1f;
					return num14 * (num14 * num14) + 1f;
				}
				case Ease.InOutQuad:
				{
					float num13 = time / duration;
					return num13 * (num13 * num13);
				}
				case Ease.OutQuad:
				{
					float num4 = time / (duration * 0.5f);
					if (num4 < 1f)
					{
						num5 = num4;
						return num5 * (num5 * 0.5f);
					}
					float num6 = num4 + -1f;
					float num7 = num6;
					float num8 = num6 + -2f;
					num2 = -1f;
					num = num7 * num8;
					goto IL_1430;
				}
				case Ease.InOutSine:
				{
					float num3 = time / duration;
					return num3 * num3;
				}
				case Ease.OutSine:
					num = (float)NativeImports.cos(time * MathF.PI / duration);
					num2 = -1f;
					goto IL_1430;
				case Ease.InSine:
					return (float)NativeImports.sin(time / duration * (MathF.PI / 2f));
				case Ease.Linear:
					return 1f - (float)NativeImports.cos(time / duration * (MathF.PI / 2f));
				default:
					return time / duration;
				case Ease.InQuad:
					break;
					IL_0d48:
					return 0f;
					IL_1430:
					return (num + num2) * -0.5f;
					IL_138a:
					return num5 * (num5 * num33);
					IL_1467:
					return num5 * -0.5f;
				}
			}
			float num50 = time / duration;
			return -(num50 * (num50 + -2f));
		}

		internal static bool IsFlashEase(Ease ease)
		{
			return (uint)ease >> 2 << 2 == 32;
		}
	}
}
