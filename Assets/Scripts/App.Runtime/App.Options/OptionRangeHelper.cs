using App.Master;
using Fwk.Generic;

namespace App.Options
{
	public static class OptionRangeHelper
	{
		public static bool TryGetRange(OptionItemType itemType, out int min, out int max)
		{
			if (TryGetRangeCore(itemType, out min, out max))
			{
				return true;
			}
			Debug.LogError($"[OptionRangeHelper] {itemType} not found in MasterOptionRange");
			return false;
		}

		public static int GetClampedNoteTimingOffsetMs(this OptionPresetData preset, OptionItemType itemType)
		{
			return ClampMs(itemType, preset.GetNoteTimingOffsetMs(itemType));
		}

		public static int GetClampedChartPositionOffsetMs(this OptionPresetData preset, OptionItemType itemType)
		{
			return 0 - ClampMs(itemType, 0 - preset.GetChartPositionOffsetMs(itemType));
		}

		private static int ClampMs(OptionItemType itemType, int valueMs)
		{
			if (!TryGetRangeCore(itemType, out var min, out var max))
			{
				return valueMs;
			}
			return (min > valueMs) ? min : ((valueMs >= max) ? max : valueMs);
		}

		public static bool TryGetDefaultInt(OptionItemType itemType, out int value)
		{
			MasterOptionDefault firstByOptionItemType = SingletonBase<MasterLoader>.Instance.Get<MasterOptionDefaultBox>().GetFirstByOptionItemType(itemType);
			if (firstByOptionItemType != null)
			{
				if (!int.TryParse(firstByOptionItemType.ValueString, out value))
				{
					value = 0;
					return false;
				}
				return true;
			}
			value = 0;
			return false;
		}

		public static float GetSlideOpacity01(OptionPresetData preset)
		{
			if (TryGetDefaultInt(OptionItemType.SlideOpacity, out var value) && value >= 1)
			{
				return (float)preset.GetInt(OptionItemType.SlideOpacity) / (float)value;
			}
			return preset.GetSlideOpacity01();
		}

		public static float GetGuideOpacity01(OptionPresetData preset)
		{
			if (TryGetDefaultInt(OptionItemType.GuideOpacity, out var value) && value >= 1)
			{
				return (float)preset.GetInt(OptionItemType.GuideOpacity) / (float)value;
			}
			return preset.GetGuideOpacity01();
		}

		private static bool TryGetRangeCore(OptionItemType itemType, out int min, out int max)
		{
			MasterOptionRange byOptionItemType = SingletonBase<MasterLoader>.Instance.Get<MasterOptionRangeBox>().GetByOptionItemType(itemType);
			if (byOptionItemType != null)
			{
				min = byOptionItemType.MinValue;
				max = byOptionItemType.MaxValue;
				return true;
			}
			min = 0;
			max = 0;
			return false;
		}
	}
}
