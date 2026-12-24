using App.BluetoothAudio;
using App.Local;
using App.Options;
using Fwk.Generic;
using Fwk.Local;

namespace App.Sound
{
	public class LocalConfigSoundVolumeProvider
	{
		private static ILocalSoundVolume LocalSoundVolume => SingletonBase<LocalData>.Instance.Cache;

		private static ILocalAppConfig LocalAppConfig => SingletonBase<LocalData>.Instance.Cache;

		public float GetVolume(OptionItemType optionItemType)
		{
			if (BluetoothAudioDetector.IsConnected())
			{
				return GetBluetoothVolume(optionItemType);
			}
			return GetNormalVolume(optionItemType);
		}

		private float GetNormalVolume(OptionItemType optionItemType)
		{
			if (optionItemType > (OptionItemType)409)
			{
				switch (optionItemType)
				{
				case OptionItemType.LiveNoteSeVolume:
				{
					ILocalAppConfig localAppConfig4 = LocalAppConfig;
					if (localAppConfig4 == null)
					{
						break;
					}
					return localAppConfig4.LiveNotesSeSoundVolume;
				}
				case OptionItemType.LiveMusicVolume:
				{
					ILocalAppConfig localAppConfig2 = LocalAppConfig;
					if (localAppConfig2 == null)
					{
						break;
					}
					return localAppConfig2.LiveBgmSoundVolume;
				}
				case OptionItemType.LiveVoiceVolume:
				{
					ILocalAppConfig localAppConfig3 = LocalAppConfig;
					if (localAppConfig3 == null)
					{
						break;
					}
					return localAppConfig3.LiveVoiceSoundVolume;
				}
				case OptionItemType.LiveSeVolume:
				{
					ILocalAppConfig localAppConfig = LocalAppConfig;
					if (localAppConfig == null)
					{
						break;
					}
					return localAppConfig.LiveSeSoundVolume;
				}
				}
			}
			else
			{
				switch (optionItemType)
				{
				case OptionItemType.SystemVoiceVolume:
					return LocalSoundVolume.VoiceSoundVolume;
				case OptionItemType.SystemSeVolume:
					return LocalSoundVolume.SeSoundVolume;
				case OptionItemType.SystemBgmVolume:
					return LocalSoundVolume.BgmSoundVolume;
				}
			}
			return 1f;
		}

		private float GetBluetoothVolume(OptionItemType optionItemType)
		{
			if (optionItemType > (OptionItemType)409)
			{
				switch (optionItemType)
				{
				case OptionItemType.LiveNoteSeVolume:
				{
					ILocalAppConfig localAppConfig4 = LocalAppConfig;
					if (localAppConfig4 == null)
					{
						break;
					}
					return localAppConfig4.BluetoothLiveNotesSeSoundVolume;
				}
				case OptionItemType.LiveMusicVolume:
				{
					ILocalAppConfig localAppConfig2 = LocalAppConfig;
					if (localAppConfig2 == null)
					{
						break;
					}
					return localAppConfig2.BluetoothLiveBgmSoundVolume;
				}
				case OptionItemType.LiveVoiceVolume:
				{
					ILocalAppConfig localAppConfig3 = LocalAppConfig;
					if (localAppConfig3 == null)
					{
						break;
					}
					return localAppConfig3.BluetoothLiveVoiceSoundVolume;
				}
				case OptionItemType.LiveSeVolume:
				{
					ILocalAppConfig localAppConfig = LocalAppConfig;
					if (localAppConfig == null)
					{
						break;
					}
					return localAppConfig.BluetoothLiveSeSoundVolume;
				}
				}
			}
			else
			{
				switch (optionItemType)
				{
				case OptionItemType.SystemVoiceVolume:
					return LocalSoundVolume.BluetoothVoiceSoundVolume;
				case OptionItemType.SystemSeVolume:
					return LocalSoundVolume.BluetoothSeSoundVolume;
				case OptionItemType.SystemBgmVolume:
					return LocalSoundVolume.BluetoothBgmSoundVolume;
				}
			}
			return 1f;
		}
	}
}
