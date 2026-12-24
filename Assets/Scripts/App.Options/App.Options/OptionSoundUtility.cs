
namespace App.Options
{
	public static class OptionSoundUtility
	{
		public static OptionItemType GetMuteTypeForVolume(OptionItemType volumeType)
		{
			if (volumeType > OptionItemType.TraceSeVolume)
			{
				switch (volumeType)
				{
				case OptionItemType.GekisouTapSeVolume:
					return OptionItemType.GekisouTapSeMute;
				case OptionItemType.GekisouFlickSeVolume:
					return OptionItemType.GekisouFlickSeMute;
				case OptionItemType.GekisouSideFlickSeVolume:
					return OptionItemType.GekisouSideFlickSeMute;
				case OptionItemType.GekisouSlideSeVolume:
					return OptionItemType.GekisouSlideSeMute;
				case OptionItemType.BluetoothSystemBgmVolume:
					return OptionItemType.BluetoothSystemBgmMute;
				case OptionItemType.GekisouTraceSeVolume:
					return OptionItemType.GekisouTraceSeMute;
				case OptionItemType.BluetoothSystemVoiceVolume:
					return OptionItemType.BluetoothSystemVoiceMute;
				case OptionItemType.BluetoothSystemSeVolume:
					return OptionItemType.BluetoothSystemSeMute;
				case OptionItemType.BluetoothLiveNoteSeVolume:
					if (volumeType != OptionItemType.BluetoothLiveNoteSeVolume)
					{
						break;
					}
					return OptionItemType.BluetoothLiveNoteSeMute;
				case OptionItemType.BluetoothLiveMusicVolume:
					return OptionItemType.BluetoothLiveMusicMute;
				case OptionItemType.BluetoothLiveVoiceVolume:
					return OptionItemType.BluetoothLiveVoiceMute;
				case OptionItemType.BluetoothLiveSeVolume:
					return OptionItemType.BluetoothLiveSeMute;
				}
			}
			else if (volumeType > OptionItemType.LiveSeVolume)
			{
				switch (volumeType)
				{
				case OptionItemType.SideFlickSeVolume:
					return OptionItemType.SideFlickSeMute;
				case OptionItemType.FlickSeVolume:
					return OptionItemType.FlickSeMute;
				case OptionItemType.TraceSeVolume:
					return OptionItemType.TraceSeMute;
				case OptionItemType.SlideSeVolume:
					return OptionItemType.SlideSeMute;
				case OptionItemType.TapSeVolume:
					return OptionItemType.TapSeMute;
				case OptionItemType.EmptyTapSeVolume:
					return OptionItemType.EmptyTapSeMute;
				case OptionItemType.LiveVoiceVolume:
					return OptionItemType.LiveVoiceMute;
				}
			}
			else
			{
				switch (volumeType)
				{
				case OptionItemType.SystemVoiceVolume:
					return OptionItemType.SystemVoiceMute;
				case OptionItemType.SystemSeVolume:
					return OptionItemType.SystemSeMute;
				case OptionItemType.SystemBgmVolume:
					return OptionItemType.SystemBgmMute;
				case OptionItemType.LiveSeVolume:
					return OptionItemType.LiveSeMute;
				case OptionItemType.LiveNoteSeVolume:
					return OptionItemType.LiveNoteSeMute;
				case OptionItemType.LiveMusicVolume:
					return OptionItemType.LiveMusicMute;
				}
			}
			return OptionItemType.None;
		}

		public static float GetVolume(OptionPresetData preset, OptionItemType volumeType)
		{
			OptionItemType muteTypeForVolume = GetMuteTypeForVolume(volumeType);
			if (muteTypeForVolume != OptionItemType.None)
			{
				if (preset.GetBool(muteTypeForVolume))
				{
					return 0f;
				}
				float num = (float)preset.GetInt(volumeType) / 100f;
				return (num < 0f) ? 0f : ((!(num > 1f)) ? num : 1f);
			}
			float num2 = (float)preset.GetInt(volumeType) / 100f;
			return (num2 < 0f) ? 0f : ((!(num2 > 1f)) ? num2 : 1f);
		}

		public static bool GetMute(OptionPresetData preset, OptionItemType volumeType)
		{
			OptionItemType muteTypeForVolume = GetMuteTypeForVolume(volumeType);
			if (muteTypeForVolume != OptionItemType.None)
			{
				return preset.GetBool(muteTypeForVolume);
			}
			return (muteTypeForVolume & (OptionItemType)0xFF) != 0;
		}

		public static float GetBluetoothVolume(OptionPresetData preset, OptionItemType volumeType)
		{
			return GetVolume(preset, volumeType);
		}

		public static float GetIndividualNoteSeVolume(OptionPresetData preset, OptionItemType volumeType)
		{
			OptionItemType muteTypeForVolume = GetMuteTypeForVolume(volumeType);
			if (muteTypeForVolume != OptionItemType.None)
			{
				if (preset.GetBool(muteTypeForVolume))
				{
					return 0f;
				}
				float num = (float)preset.GetInt(volumeType) / 100f;
				return (num < 0f) ? 0f : ((!(num > 1f)) ? num : 1f);
			}
			float num2 = (float)preset.GetInt(volumeType) / 100f;
			return (num2 < 0f) ? 0f : ((!(num2 > 1f)) ? num2 : 1f);
		}
	}
}
