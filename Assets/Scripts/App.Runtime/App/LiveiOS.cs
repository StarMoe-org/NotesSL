using App.Live;
using App.Local;
using App.Master;
using Fwk.Generic;
using UnityEngine;

namespace App
{
	public static class LiveiOS
	{
		public static int GetIOSOffsetMs()
		{
			if (!IPhoneVersionChecker.IsIPhone13OrLater() && !IPadVersionChecker.IsPlainIpadGen9OrLater() && !IsiOSPromotionDevice())
			{
				return 0;
			}
			MasterLoader instance = SingletonBase<MasterLoader>.Instance;
			LocalCacheData cache = SingletonBase<LocalData>.Instance.Cache;
			if (cache.UseiOSPromotionInputOffset)
			{
				double iOSPromotionInputOffsetMs = cache.IOSPromotionInputOffsetMs;
				int result;
				if (iOSPromotionInputOffsetMs == double.PositiveInfinity)
				{
					result = int.MinValue;
				}
				else
				{
					double num = iOSPromotionInputOffsetMs;
					result = ((num == num) ? ((!(num < 2147483648.0)) ? int.MaxValue : ((num > -2147483648.0) ? ((int)num) : int.MinValue)) : 0);
				}
				return result;
			}
			return instance.GetLiveSettingsValueInt(LiveSettingType.IPhone13_greaterEqual_input_offset_ms);
		}

		public static bool IsiOSPromotionDevice()
		{
			if (Application.platform == RuntimePlatform.IPhonePlayer)
			{
				RefreshRate refreshRateRatio = Screen.currentResolution.refreshRateRatio;
				return (double)refreshRateRatio.numerator / (double)refreshRateRatio.denominator >= 100.0;
			}
			return false;
		}
	}
}
