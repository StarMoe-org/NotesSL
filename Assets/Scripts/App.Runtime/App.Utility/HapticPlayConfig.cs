namespace App.Utility
{
	public struct HapticPlayConfig
	{
		public float Intensity;

		public HapticIosPlay IosPlay;

		public HapticFeedbacker.IosFeedbackType IosPresetType;

		public float IosSharpness;

		public float IosDurationSec;

		public bool IosIsTransient;

		public HapticAndroidPlay AndroidPlay;

		public int AndroidEffect;

		public int AndroidDurationMs;

		public float AndroidAmplitude;

		public float AndroidScale;

		public bool IsNone
		{
			get
			{
				if (IosPlay != HapticIosPlay.None)
				{
					return false;
				}
				return AndroidPlay == HapticAndroidPlay.None;
			}
		}
	}
}
