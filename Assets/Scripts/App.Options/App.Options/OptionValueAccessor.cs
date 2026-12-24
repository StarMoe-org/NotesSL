using System;
using App.LiveBase;
using Fwk.Config;

namespace App.Options
{
	public static class OptionValueAccessor
	{
		public static float GetFloat(this OptionPresetData preset, OptionItemType itemType, float defaultValue = 0f)
		{
			if (!preset.Values.TryGetValue((int)itemType, out var value))
			{
				return defaultValue;
			}
			float result;
			return (!float.TryParse(value, out result)) ? defaultValue : result;
		}

		public static void SetFloat(this OptionPresetData preset, OptionItemType itemType, float value)
		{
			preset.Values[(int)itemType] = ((float)value).ToString();
		}

		public static int GetInt(this OptionPresetData preset, OptionItemType itemType, int defaultValue = 0)
		{
			if (!preset.Values.TryGetValue((int)itemType, out var value))
			{
				return defaultValue;
			}
			int result;
			return (!int.TryParse(value, out result)) ? defaultValue : result;
		}

		public static void SetInt(this OptionPresetData preset, OptionItemType itemType, int value)
		{
			preset.Values[(int)itemType] = ((int)value).ToString();
		}

		public static bool GetBool(this OptionPresetData preset, OptionItemType itemType, bool defaultValue = false)
		{
			if (!preset.Values.TryGetValue((int)itemType, out var value))
			{
				return defaultValue;
			}
			return ParseBool(value, defaultValue);
		}

		public static void SetBool(this OptionPresetData preset, OptionItemType itemType, bool value)
		{
			preset.Values[(int)itemType] = ((bool)value).ToString();
		}

		public static int GetNoteTimingOffsetMs(this OptionPresetData preset, OptionItemType timingType)
		{
			float num = preset.GetFloat(timingType) * 100f;
			double num5;
			if (!(num >= 0f))
			{
				double num2 = Math.Truncate(num);
				if ((((double)num != num2) ? ((double)num - num2) : (((double)num == 0.0) ? ((double)num) : ((!((double)num < 0.0)) ? 0.0 : -0.0))) == -0.5)
				{
					double num3 = num2 + -1.0;
					double num4 = num2;
					num5 = (((((num4 != num4) ? 0L : ((!(num4 < 9.223372036854776E+18)) ? long.MaxValue : ((num4 > -9.223372036854776E+18) ? ((long)num4) : long.MinValue))) & 1L) != 0L) ? num3 : num2);
				}
				else
				{
					num5 = Math.Ceiling((double)num + -0.5);
				}
			}
			else
			{
				double num6 = Math.Truncate(num);
				if ((((double)num != num6) ? ((double)num - num6) : (((double)num == 0.0) ? ((double)num) : ((!((double)num < 0.0)) ? 0.0 : -0.0))) == 0.5)
				{
					double num7 = num6 + 1.0;
					double num8 = num6;
					num5 = (((((num8 != num8) ? 0L : ((!(num8 < 9.223372036854776E+18)) ? long.MaxValue : ((num8 > -9.223372036854776E+18) ? ((long)num8) : long.MinValue))) & 1L) != 0L) ? num7 : num6);
				}
				else
				{
					num5 = Math.Floor((double)num + 0.5);
				}
			}
			int result;
			if (num5 == double.PositiveInfinity)
			{
				result = int.MinValue;
			}
			else
			{
				double num9 = num5;
				result = ((num9 == num9) ? ((!(num9 < 2147483648.0)) ? int.MaxValue : ((num9 > -2147483648.0) ? ((int)num9) : int.MinValue)) : 0);
			}
			return result;
		}

		public static int GetChartPositionOffsetMs(this OptionPresetData preset, OptionItemType chartPositionType)
		{
			float num = preset.GetFloat(chartPositionType) * -100f;
			double num5;
			if (!(num >= 0f))
			{
				double num2 = Math.Truncate(num);
				if ((((double)num != num2) ? ((double)num - num2) : (((double)num == 0.0) ? ((double)num) : ((!((double)num < 0.0)) ? 0.0 : -0.0))) == -0.5)
				{
					double num3 = num2 + -1.0;
					double num4 = num2;
					num5 = (((((num4 != num4) ? 0L : ((!(num4 < 9.223372036854776E+18)) ? long.MaxValue : ((num4 > -9.223372036854776E+18) ? ((long)num4) : long.MinValue))) & 1L) != 0L) ? num3 : num2);
				}
				else
				{
					num5 = Math.Ceiling((double)num + -0.5);
				}
			}
			else
			{
				double num6 = Math.Truncate(num);
				if ((((double)num != num6) ? ((double)num - num6) : (((double)num == 0.0) ? ((double)num) : ((!((double)num < 0.0)) ? 0.0 : -0.0))) == 0.5)
				{
					double num7 = num6 + 1.0;
					double num8 = num6;
					num5 = (((((num8 != num8) ? 0L : ((!(num8 < 9.223372036854776E+18)) ? long.MaxValue : ((num8 > -9.223372036854776E+18) ? ((long)num8) : long.MinValue))) & 1L) != 0L) ? num7 : num6);
				}
				else
				{
					num5 = Math.Floor((double)num + 0.5);
				}
			}
			int result;
			if (num5 == double.PositiveInfinity)
			{
				result = int.MinValue;
			}
			else
			{
				double num9 = num5;
				result = ((num9 == num9) ? ((!(num9 < 2147483648.0)) ? int.MaxValue : ((num9 > -2147483648.0) ? ((int)num9) : int.MinValue)) : 0);
			}
			return result;
		}

		public static float GetSlideOpacity01(this OptionPresetData preset)
		{
			return (float)preset.GetInt(OptionItemType.SlideOpacity) / 60f;
		}

		public static float GetGuideOpacity01(this OptionPresetData preset)
		{
			return (float)preset.GetInt(OptionItemType.GuideOpacity) / 60f;
		}

		public static AssistLevelMode GetAssistLevelMode(this OptionPresetData preset)
		{
			return (AssistLevelMode)preset.GetInt(OptionItemType.AssistLevelMode);
		}

		private static bool ParseBool(string value, bool defaultValue)
		{
			switch (value)
			{
			case "TRUE":
				return true;
			case "FALSE":
				return false;
			default:
			{
				if (!bool.TryParse(value, out var result))
				{
					if (!int.TryParse(value, out var result2))
					{
						return defaultValue;
					}
					return result2 != 0;
				}
				return result;
			}
			case "False":
				return false;
			case "True":
				return true;
			}
		}
	}
}
