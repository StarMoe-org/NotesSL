
namespace App.Utility
{
	public static class HapticPlayer
	{
		public static void Play(in HapticPlayConfig config, float throttleSec)
		{
			if ((uint)(config.AndroidPlay + -1) <= 1u)
			{
				int androidEffect = config.AndroidEffect;
				(HapticFeedbacker.AndroidFeedbackType, HapticFeedbacker.IosFeedbackType) tuple = default;
				HapticFeedbacker.GenerateManual((androidType: (HapticFeedbacker.AndroidFeedbackType)androidEffect, iosType: HapticFeedbacker.IosFeedbackType.None), throttleSec, config.AndroidAmplitude);
			}
			else
			{
				Play(in config);
			}
		}

		public static void Play(in HapticPlayConfig config)
		{
			HapticAndroidPlay androidPlay = config.AndroidPlay;
			if ((uint)(androidPlay + -1) >= 2u)
			{
				switch (androidPlay)
				{
				case HapticAndroidPlay.Primitive:
					HapticFeedbacker.PlayPrimitive(config.AndroidEffect, config.AndroidScale);
					break;
				case HapticAndroidPlay.OneShot:
					HapticFeedbacker.PlayCustomOneShot(config.AndroidDurationMs, config.AndroidAmplitude);
					break;
				}
			}
			else
			{
				HapticFeedbacker.Generate((HapticFeedbacker.AndroidFeedbackType)config.AndroidEffect, HapticFeedbacker.IosFeedbackType.None, config.AndroidAmplitude);
			}
		}
	}
}
