using System;
using App.Master;
using App.Utility;
using FTLiveSimulator;

namespace App
{
	public class HapticFeedbackParameter : IReadOnlyLiveHapticFeedbackParameter
	{
		private static readonly int SlotCount = Enum.GetValues(typeof(LiveHapticType)).Length;

		private readonly HapticPlayConfig[] _configs = new HapticPlayConfig[SlotCount];

		public bool IsVibrationEnabled { get; private set; } = true;

		public ref readonly HapticPlayConfig GetConfig(LiveHapticType type)
		{
			HapticPlayConfig[] configs = _configs;
			long num3;
			LiveHapticType liveHapticType;
			if ((uint)type >> 31 << 31 == 0)
			{
				int num = configs.Length;
				LiveHapticType num2 = ((num > (int)type) ? type : LiveHapticType.None);
				num3 = (uint)((num > (int)type) ? type : LiveHapticType.None);
				liveHapticType = num2;
			}
			else
			{
				liveHapticType = LiveHapticType.None;
				num3 = 0L;
			}
			if ((uint)liveHapticType >= (uint)configs.Length)
			{
				throw new IndexOutOfRangeException();
			}
			return ref configs[(nint)num3];
		}

		public void SetConfig(LiveHapticType type, in HapticPlayConfig config)
		{
			if ((uint)type >> 31 << 31 == 0)
			{
				HapticPlayConfig[] configs = _configs;
				if (configs.Length > (int)type)
				{
					float intensity = config.Intensity;
					HapticIosPlay iosPlay = config.IosPlay;
					HapticFeedbacker.IosFeedbackType iosPresetType = config.IosPresetType;
					float iosSharpness = config.IosSharpness;
					float iosDurationSec = config.IosDurationSec;
					bool iosIsTransient = config.IosIsTransient;
					HapticAndroidPlay androidPlay = config.AndroidPlay;
					int androidEffect = config.AndroidEffect;
					float androidScale = config.AndroidScale;
					int androidDurationMs = config.AndroidDurationMs;
					float androidAmplitude = config.AndroidAmplitude;
					configs[(int)type] = new HapticPlayConfig
					{
						Intensity = intensity,
						IosPlay = iosPlay,
						IosPresetType = iosPresetType,
						IosSharpness = iosSharpness,
						IosDurationSec = iosDurationSec,
						IosIsTransient = iosIsTransient,
						AndroidPlay = androidPlay,
						AndroidEffect = androidEffect,
						AndroidDurationMs = androidDurationMs,
						AndroidAmplitude = androidAmplitude,
						AndroidScale = androidScale
					};
				}
			}
		}

		public void SetIsVibrationEnabled(bool isEnabled)
		{
			IsVibrationEnabled = isEnabled;
		}
	}
}
