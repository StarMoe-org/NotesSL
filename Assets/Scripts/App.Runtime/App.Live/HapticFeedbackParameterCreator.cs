using App.Master;
using App.Options;
using App.Utility;
using Fwk.Generic;

namespace App.Live
{
	public static class HapticFeedbackParameterCreator
	{
		public static HapticFeedbackParameter Create(OptionPresetData preset)
		{
			HapticFeedbackParameter hapticFeedbackParameter = new HapticFeedbackParameter();
			hapticFeedbackParameter.SetIsVibrationEnabled(preset.GetBool(OptionItemType.Vibration));
			ApplyMaster(hapticFeedbackParameter);
			return hapticFeedbackParameter;
		}

		private static void ApplyMaster(HapticFeedbackParameter parameter)
		{
			MasterLoader instance = SingletonBase<MasterLoader>.Instance;
			foreach (long allLiveHapticID in instance.GetAllLiveHapticIDs())
			{
				MasterLiveHaptic liveHaptic = instance.GetLiveHaptic(allLiveHapticID);
				if (liveHaptic != null && liveHaptic.SetID == 1)
				{
					MasterLiveHapticRecipe liveHapticRecipe = instance.GetLiveHapticRecipe(liveHaptic.RecipeID);
					if (liveHapticRecipe != null)
					{
						HapticPlayConfig config = ToPlayConfig(liveHapticRecipe);
						parameter.SetConfig(liveHaptic.LiveHapticType, in config);
					}
				}
			}
		}

		private static HapticPlayConfig ToPlayConfig(MasterLiveHapticRecipe r)
		{
			float iosSharpness = r.IosSharpness;
			int iosDurationMs = r.IosDurationMs;
			HapticIosPlayType iosPlayType = r.IosPlayType;
			int iosPresetType = r.IosPresetType;
			bool iosIsTransient = r.IosIsTransient;
			int androidDurationMs = r.AndroidDurationMs;
			float androidScale = r.AndroidScale;
			float iosIntensity = r.IosIntensity;
			HapticAndroidPlayType androidPlayType = r.AndroidPlayType;
			int androidEffect = r.AndroidEffect;
			float androidAmplitude = r.AndroidAmplitude;
			return new HapticPlayConfig
			{
				Intensity = iosIntensity,
				IosPlay = (HapticIosPlay)iosPlayType,
				IosPresetType = (HapticFeedbacker.IosFeedbackType)iosPresetType,
				IosSharpness = iosSharpness,
				IosDurationSec = (float)iosDurationMs / 1000f,
				IosIsTransient = iosIsTransient,
				AndroidPlay = (HapticAndroidPlay)androidPlayType,
				AndroidEffect = androidEffect,
				AndroidDurationMs = androidDurationMs,
				AndroidAmplitude = androidAmplitude,
				AndroidScale = androidScale
			};
		}
	}
}
