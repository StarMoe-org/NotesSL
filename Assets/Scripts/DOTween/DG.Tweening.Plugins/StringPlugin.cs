using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using DG.Tweening.Core;
using DG.Tweening.Core.Easing;
using DG.Tweening.Core.Enums;
using DG.Tweening.Plugins.Core;
using DG.Tweening.Plugins.Options;

namespace DG.Tweening.Plugins
{
	public class StringPlugin : ABSTweenPlugin<string, string, StringOptions>
	{
		private static readonly StringBuilder _Buffer = new StringBuilder();

		private static readonly List<char> _OpenedTags = new List<char>();

		public override void SetFrom(TweenerCore<string, string, StringOptions> t, bool isRelative)
		{
			DOGetter<string> getter = t.getter;
			string endValue = t.endValue;
			t.endValue = getter();
			t.startValue = endValue;
			t.setter(t.startValue);
		}

		public override void Reset(TweenerCore<string, string, StringOptions> t)
		{
			t.changeValue = "";
			t.endValue = "";
			t.startValue = "";
		}

		public override string ConvertToStartValue(TweenerCore<string, string, StringOptions> t, string value)
		{
			return value;
		}

		public override void SetRelativeEndValue(TweenerCore<string, string, StringOptions> t)
		{
		}

		public override void SetChangeValue(TweenerCore<string, string, StringOptions> t)
		{
			t.changeValue = t.endValue;
			bool flag = string.IsNullOrEmpty(t.startValue);
			bool flag2 = string.IsNullOrEmpty(t.changeValue);
			int startValueStrippedLength = ((!flag) ? Regex.Replace(t.startValue, "<[^>]*>", "").Length : 0);
			t.plugOptions.startValueStrippedLength = startValueStrippedLength;
			int changeValueStrippedLength = ((!flag2) ? Regex.Replace(t.changeValue, "<[^>]*>", "").Length : 0);
			t.plugOptions.changeValueStrippedLength = changeValueStrippedLength;
			int num;
			int num2;
			if (flag)
			{
				if (!flag2)
				{
					num = 0;
					num2 = t.changeValue.Length;
					goto IL_01ce;
				}
				num = 0;
			}
			else
			{
				num = t.startValue.Length;
				if (!flag2)
				{
					num2 = t.changeValue.Length;
					goto IL_01ce;
				}
			}
			num2 = 0;
			IL_01ce:
			if (num >= 4 && t.startValue[num + -1] == '>')
			{
				int num3 = num + -3;
				while (true)
				{
					if (t.startValue[num3] != '<')
					{
						if (num3 <= 0)
						{
							break;
						}
						num3 += -1;
						continue;
					}
					if (t.startValue[num3 + 1] != '/')
					{
						int startValueStrippedLength2 = t.plugOptions.startValueStrippedLength;
						t.plugOptions.startValueStrippedLength = startValueStrippedLength2 + 1;
					}
					break;
				}
			}
			if (num2 < 4 || t.changeValue[num2 + -1] != '>')
			{
				return;
			}
			int num4 = num2 + -3;
			while (t.changeValue[num4] != '<')
			{
				if (num4 <= 0)
				{
					return;
				}
				num4 += -1;
			}
			if (t.changeValue[num4 + 1] != '/')
			{
				int changeValueStrippedLength2 = t.plugOptions.changeValueStrippedLength;
				t.plugOptions.changeValueStrippedLength = changeValueStrippedLength2 + 1;
			}
			return;
		}

		public override float GetSpeedBasedDuration(StringOptions options, float unitsXSecond, string changeValue)
		{
			int num = (options.richTextEnabled ? options.changeValueStrippedLength : changeValue.Length);
			return (!((float)num / unitsXSecond < 0f)) ? ((float)num / unitsXSecond) : (-((float)num / unitsXSecond));
		}

		public override void EvaluateAndApply(StringOptions options, Tween t, bool isRelative, DOGetter<string> getter, DOSetter<string> setter, float elapsed, string startValue, string changeValue, float duration, bool usingInversePosition, int newCompletedSteps, UpdateNotice updateNotice)
		{
			StringBuilder buffer = _Buffer;
			StringBuilder stringBuilder = buffer.Remove(0, buffer.Length);
			string text;
			if (!isRelative)
			{
				text = startValue;
			}
			else if (t.loopType != LoopType.Incremental)
			{
				text = startValue;
			}
			else
			{
				bool isComplete = t.isComplete;
				int completedLoops = t.completedLoops;
				if (completedLoops - (isComplete ? ((sbyte)1) : ((sbyte)0)) < 1)
				{
					text = startValue;
				}
				else
				{
					StringBuilder stringBuilder2 = _Buffer.Append(startValue);
					int num = completedLoops - (isComplete ? ((sbyte)1) : ((sbyte)0));
					while (true)
					{
						StringBuilder stringBuilder3 = _Buffer.Append(changeValue);
						if (num == 1)
						{
							break;
						}
						num += -1;
					}
					text = _Buffer.ToString();
					StringBuilder buffer2 = _Buffer;
					StringBuilder stringBuilder4 = buffer2.Remove(0, buffer2.Length);
				}
			}
			int num2 = (options.richTextEnabled ? options.startValueStrippedLength : ((!string.IsNullOrEmpty(text)) ? text.Length : 0));
			int num3;
			float num4;
			if (!options.richTextEnabled)
			{
				float easeOvershootOrAmplitude = t.easeOvershootOrAmplitude;
				float easePeriod = t.easePeriod;
				Ease easeType = t.easeType;
				EaseFunction customEase = t.customEase;
				num3 = changeValue.Length;
				num4 = EaseManager.Evaluate(easeType, customEase, elapsed, duration, easeOvershootOrAmplitude, easePeriod);
			}
			else
			{
				num4 = EaseManager.Evaluate(t.easeType, t.customEase, elapsed, duration, t.easeOvershootOrAmplitude, t.easePeriod);
				num3 = options.changeValueStrippedLength;
			}
			float num5 = num4 * (float)num3;
			double num9;
			if (!(num5 >= 0f))
			{
				double num6 = Math.Truncate(num5);
				if ((((double)num5 != num6) ? ((double)num5 - num6) : (((double)num5 == 0.0) ? ((double)num5) : ((!((double)num5 < 0.0)) ? 0.0 : -0.0))) == -0.5)
				{
					double num7 = num6 + -1.0;
					double num8 = num6;
					num9 = (((((num8 != num8) ? 0L : ((!(num8 < 9.223372036854776E+18)) ? long.MaxValue : ((num8 > -9.223372036854776E+18) ? ((long)num8) : long.MinValue))) & 1L) != 0L) ? num7 : num6);
				}
				else
				{
					num9 = Math.Ceiling((double)num5 + -0.5);
				}
			}
			else
			{
				double num10 = Math.Truncate(num5);
				if ((((double)num5 != num10) ? ((double)num5 - num10) : (((double)num5 == 0.0) ? ((double)num5) : ((!((double)num5 < 0.0)) ? 0.0 : -0.0))) == 0.5)
				{
					double num11 = num10 + 1.0;
					double num12 = num10;
					num9 = (((((num12 != num12) ? 0L : ((!(num12 < 9.223372036854776E+18)) ? long.MaxValue : ((num12 > -9.223372036854776E+18) ? ((long)num12) : long.MinValue))) & 1L) != 0L) ? num11 : num10);
				}
				else
				{
					num9 = Math.Floor((double)num5 + 0.5);
				}
			}
			StringBuilder stringBuilder6;
			char[] chars;
			string pNewValue;
			if (isRelative)
			{
				int num13;
				if (num9 == double.PositiveInfinity)
				{
					num13 = int.MinValue;
				}
				else
				{
					double num14 = num9;
					num13 = ((num14 == num14) ? ((!(num14 < 2147483648.0)) ? int.MaxValue : ((num14 > -2147483648.0) ? ((int)num14) : int.MinValue)) : 0);
				}
				int num15 = num13;
				int length = ((num15 <= num3) ? (num15 & ~((int)((uint)num15 >> 31 << 31) >> 31)) : num3);
				StringBuilder stringBuilder5 = _Buffer.Append(text);
				stringBuilder6 = Append(changeValue, 0, length, options.richTextEnabled);
				if (options.scrambleMode != ScrambleMode.None)
				{
					chars = ScrambledCharsToUse(options);
					goto IL_0925;
				}
				pNewValue = stringBuilder6.ToString();
			}
			else
			{
				if (options.scrambleMode != ScrambleMode.None)
				{
					int num16;
					if (num9 == double.PositiveInfinity)
					{
						num16 = int.MinValue;
					}
					else
					{
						double num17 = num9;
						num16 = ((num17 == num17) ? ((!(num17 < 2147483648.0)) ? int.MaxValue : ((num17 > -2147483648.0) ? ((int)num17) : int.MinValue)) : 0);
					}
					int num18 = num16;
					stringBuilder6 = Append(changeValue, 0, (num18 <= num3) ? (num18 & ~((int)((uint)num18 >> 31 << 31) >> 31)) : num3, options.richTextEnabled);
					chars = ScrambledCharsToUse(options);
					goto IL_0925;
				}
				int num19;
				if (num9 == double.PositiveInfinity)
				{
					num19 = int.MinValue;
				}
				else
				{
					double num20 = num9;
					num19 = ((num20 == num20) ? ((!(num20 < 2147483648.0)) ? int.MaxValue : ((num20 > -2147483648.0) ? ((int)num20) : int.MinValue)) : 0);
				}
				int num21 = num19;
				int num22 = ((num21 <= num3) ? (num21 & ~((int)((uint)num21 >> 31 << 31) >> 31)) : num3);
				int num23;
				if (num2 - num3 < 1)
				{
					num23 = num22;
				}
				else
				{
					float num24 = (float)num22 / (float)num3 * (float)num2;
					int num25;
					if (num24 == float.PositiveInfinity)
					{
						num25 = int.MinValue;
					}
					else
					{
						float num26 = num24;
						num25 = ((num26 == num26) ? ((!(num26 < 2.1474836E+09f)) ? int.MaxValue : ((num26 > -2.1474836E+09f) ? ((int)num26) : int.MinValue)) : 0);
					}
					num23 = num25;
				}
				int num27;
				if (num9 == double.PositiveInfinity)
				{
					num27 = int.MinValue;
				}
				else
				{
					double num28 = num9;
					num27 = ((num28 == num28) ? ((!(num28 < 2147483648.0)) ? int.MaxValue : ((num28 > -2147483648.0) ? ((int)num28) : int.MinValue)) : 0);
				}
				int num29 = num27;
				int num30 = ((num29 <= num3) ? (num29 & ~((int)((uint)num29 >> 31 << 31) >> 31)) : num3);
				StringBuilder stringBuilder7 = Append(changeValue, 0, num30, options.richTextEnabled);
				if (num3 > num30 && num30 < num2)
				{
					if (this == null)
					{
						throw new NullReferenceException();
					}
					StringBuilder stringBuilder8 = Append(text, num30, num2 - num23 + (((byte)((options.richTextEnabled ? 1 : 0) & 1) << 31 >> 31) & num30), options.richTextEnabled);
				}
				pNewValue = _Buffer.ToString();
			}
			goto IL_0e10;
			IL_0925:
			int num31;
			if (num9 == double.PositiveInfinity)
			{
				num31 = int.MinValue;
			}
			else
			{
				double num32 = num9;
				num31 = ((num32 == num32) ? ((!(num32 < 2147483648.0)) ? int.MaxValue : ((num32 > -2147483648.0) ? ((int)num32) : int.MinValue)) : 0);
			}
			int num33 = num31;
			StringBuilder stringBuilder9 = stringBuilder6.AppendScrambledChars(num3 - ((num33 <= num3) ? (num33 & ~((int)((uint)num33 >> 31 << 31) >> 31)) : num3), chars);
			pNewValue = stringBuilder6.ToString();
			IL_0e10:
			setter(pNewValue);
		}

		private StringBuilder Append(string value, int startIndex, int length, bool richTextEnabled)
		{
			if (richTextEnabled)
			{
				_OpenedTags.Clear();
				int length2 = value.Length;
				int num;
				if (length >= 1)
				{
					num = 0;
					bool flag = false;
					int num2 = startIndex;
					int num3 = length;
					while (num <= length2 + -1)
					{
						char c = value[num];
						if (c == '<')
						{
							char c2 = value[num + 1];
							if (num >= length2 + -1 || c2 != '/')
							{
								_OpenedTags.Add((char)(((c2 != '#') ? c2 : 'c') & 0xFFFF));
							}
							else
							{
								List<char> openedTags = _OpenedTags;
								openedTags.RemoveAt(openedTags.Count + -1);
							}
							Match match = Regex.Match(value.Substring(num), "<.*?(>)");
							if (!match.Success)
							{
								flag = num >= length2 + -1 || c2 != '/';
							}
							else
							{
								if (num < length2 + -1 && c2 == '/' && !flag)
								{
									char c3 = value[num + 1];
									char[] array;
									if (c3 != 'c')
									{
										array = new char[1] { c3 };
									}
									else
									{
										array = new char[2];
										int num4 = array.Length;
										array[0] = '#';
										if (num4 == 1)
										{
											throw new IndexOutOfRangeException();
										}
										array[1] = 'c';
									}
									if (num + -1 >= 0)
									{
										int num5 = num;
										while (true)
										{
											if (value[num5 + -1] == '<' && value[num5] != '/' && Array.IndexOf(array, value[num5 + 1]) != -1)
											{
												StringBuilder stringBuilder = _Buffer.Insert(0, value.Substring(num5 + -1, value.IndexOf('>', num5 + -1) - num5 + 2));
												break;
											}
											if (num5 + -1 <= 0)
											{
												break;
											}
											num5 += -1;
										}
									}
								}
								StringBuilder stringBuilder2 = _Buffer.Append(match.Value);
								int index = match.Groups[1].Index;
								int num6 = index + num;
								int num7 = index + 1 + num3;
								bool flag2 = num >= length2 + -1 || c2 != '/';
								num2 = index + 1 + num2;
								flag = flag2;
								num3 = num7;
								num = num6;
							}
						}
						else if (num >= num2)
						{
							StringBuilder stringBuilder3 = _Buffer.Append(c);
						}
						if (num + 1 >= num3)
						{
							num++;
							break;
						}
						num++;
					}
				}
				else
				{
					num = 0;
				}
				if (_OpenedTags.Count >= 1 && num < length2 + -1)
				{
					while (_OpenedTags.Count >= 1 && num < length2 + -1)
					{
						Match match2 = Regex.Match(value.Substring(num), "(</).*?>");
						if (!match2.Success)
						{
							break;
						}
						char c4 = match2.Value[2];
						List<char> openedTags2 = _OpenedTags;
						if (c4 == openedTags2[openedTags2.Count + -1])
						{
							StringBuilder stringBuilder4 = _Buffer.Append(match2.Value);
							List<char> openedTags3 = _OpenedTags;
							openedTags3.RemoveAt(openedTags3.Count + -1);
						}
						num = match2.Value.Length + num;
					}
				}
			}
			else
			{
				StringBuilder stringBuilder5 = _Buffer.Append(value, startIndex, length);
			}
			return _Buffer;
		}

		private char[] ScrambledCharsToUse(StringOptions options)
		{
			if (options.scrambleMode <= ScrambleMode.Lowercase)
			{
				if (options.scrambleMode == ScrambleMode.Uppercase)
				{
					return StringPluginExtensions.ScrambledCharsUppercase;
				}
				if (options.scrambleMode == ScrambleMode.Lowercase)
				{
					return StringPluginExtensions.ScrambledCharsLowercase;
				}
			}
			else
			{
				if (options.scrambleMode == ScrambleMode.Numerals)
				{
					return StringPluginExtensions.ScrambledCharsNumerals;
				}
				if (options.scrambleMode == ScrambleMode.Custom)
				{
					return options.scrambledChars;
				}
			}
			return StringPluginExtensions.ScrambledCharsAll;
		}
	}
}
