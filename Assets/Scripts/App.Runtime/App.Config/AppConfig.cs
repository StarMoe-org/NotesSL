using System.Threading;
using App.BluetoothAudio;
using App.Local;
using App.Options;
using App.Sound;
using Cysharp.Threading.Tasks;
using Fwk.Config;
using Fwk.Generic;
using Fwk.Sound;
using UnityEngine;

namespace App.Config
{
	public sealed class AppConfig : GameConfig
	{
		private readonly LocalConfigSoundVolumeProvider _soundVolumeProvider = new LocalConfigSoundVolumeProvider();

		private static AppConfig s_instance;

		private ILocalAppConfig _localAppConfig;

		[SerializeField]
		private AppConfigDefaultData _appConfigDefaultData;

		public new static AppConfig Instance
		{
			get
			{
				AppConfig result;
				if (s_instance != null)
				{
					result = s_instance;
				}
				else
				{
					GameConfig instance = SingletonBehaviour<GameConfig>.Instance;
					result = ((instance is null) ? null : (instance as AppConfig));
				}
				s_instance = result;
				return result;
			}
		}

		private ILocalAppConfig LocalAppConfig
		{
			get
			{
				ILocalAppConfig localAppConfig = _localAppConfig;
				if (localAppConfig == null)
				{
					localAppConfig = (_localAppConfig = LocalConfig as ILocalAppConfig);
				}
				return localAppConfig;
			}
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ReloadDomain()
		{
			s_instance = null;
		}

		private AppConfigDataModel GetAppConfigDefaultDataModel()
		{
			return _appConfigDefaultData.DefaultData;
		}

		protected override UniTask OnKillAsync(CancellationToken cancellationToken)
		{
			BluetoothAudioDetector.OnChanged -= OnBluetoothAudioChanged;
			_localAppConfig = null;
			return base.OnKillAsync(cancellationToken);
		}

		protected override void OnFirstSetup()
		{
			base.OnFirstSetup();
			ApplyDefaultAppConfigData();
		}

		private void OnBluetoothAudioChanged(bool _)
		{
			SyncBluetoothSettingsToLocalConfig();
			UpdateSystemSoundVolumeConfig();
			UpdateLiveSoundVolumeConfig();
		}

		private void SyncBluetoothSettingsToLocalConfig()
		{
			if (LocalConfig == null || !SingletonBase<LocalData>.Instance.IsLoaded())
			{
				return;
			}
			Player player = SingletonBase<LocalData>.Instance.Cache.Player;
			if (player == null)
			{
				return;
			}
			OptionData optionData = player.GetOptionData();
			if (optionData != null)
			{
				OptionPresetData currentPreset = optionData.GetCurrentPreset();
				if (currentPreset != null)
				{
					LocalConfig.SetBluetoothBgmSoundVolume(OptionSoundUtility.GetBluetoothVolume(currentPreset, OptionItemType.BluetoothSystemBgmVolume));
					LocalConfig.SetBluetoothSeSoundVolume(OptionSoundUtility.GetBluetoothVolume(currentPreset, OptionItemType.BluetoothSystemSeVolume));
					LocalConfig.SetBluetoothVoiceSoundVolume(OptionSoundUtility.GetBluetoothVolume(currentPreset, OptionItemType.BluetoothSystemVoiceVolume));
					LocalAppConfig?.SetBluetoothLiveBgmSoundVolume(OptionSoundUtility.GetBluetoothVolume(currentPreset, OptionItemType.BluetoothLiveMusicVolume));
					LocalAppConfig?.SetBluetoothLiveSeSoundVolume(OptionSoundUtility.GetBluetoothVolume(currentPreset, OptionItemType.BluetoothLiveSeVolume));
					LocalAppConfig?.SetBluetoothLiveVoiceSoundVolume(OptionSoundUtility.GetBluetoothVolume(currentPreset, OptionItemType.BluetoothLiveVoiceVolume));
					LocalAppConfig?.SetBluetoothLiveNotesSeSoundVolume(OptionSoundUtility.GetBluetoothVolume(currentPreset, OptionItemType.BluetoothLiveNoteSeVolume));
				}
			}
		}

		private void ApplyDefaultAppConfigData()
		{
			LocalAppConfig.ApplyAllAppConfigData(GetAppConfigDefaultDataModel());
		}

		protected override BaseQualityMode JudgeQualityModeByDeviceSpec()
		{
			return new AppBaseQualityJudgement().JudgeQualityModeByDeviceSpec();
		}

		protected override void OnUpdateConfig()
		{
			base.OnUpdateConfig();
			UpdateSystemSoundVolumeConfig();
			UpdateLiveSoundVolumeConfig();
		}

		private void UpdateSystemSoundVolumeConfig()
		{
			if (LocalConfig != null && SingletonBase<LocalData>.Instance.IsLoaded())
			{
				ChangeSoundConfigVolume(SoundCategoryNames.Bgm, _soundVolumeProvider.GetVolume(OptionItemType.SystemBgmVolume));
				ChangeSoundConfigVolume(SoundCategoryNames.Se, _soundVolumeProvider.GetVolume(OptionItemType.SystemSeVolume));
				ChangeSoundConfigVolume(SoundCategoryNames.Voice, _soundVolumeProvider.GetVolume(OptionItemType.SystemVoiceVolume));
			}
		}

		private void UpdateLiveSoundVolumeConfig()
		{
			if (LocalConfig != null && SingletonBase<LocalData>.Instance.IsLoaded())
			{
				ApplyLiveMusicVolume();
				ApplyLiveSeVolume();
				ApplyLiveVoiceVolume();
				ApplyLiveNoteSeVolume();
			}
		}

		public void ApplyLiveMusicVolume()
		{
			ChangeSoundConfigVolume(LiveSoundCategoryNames.LiveBgm, _soundVolumeProvider.GetVolume(OptionItemType.LiveMusicVolume));
		}

		public void ApplyLiveSeVolume()
		{
			ChangeSoundConfigVolume(LiveSoundCategoryNames.LiveSe, _soundVolumeProvider.GetVolume(OptionItemType.LiveSeVolume));
		}

		public void ApplyLiveVoiceVolume()
		{
			ChangeSoundConfigVolume(LiveSoundCategoryNames.LiveVoice, _soundVolumeProvider.GetVolume(OptionItemType.LiveVoiceVolume));
		}

		public void ApplyLiveNoteSeVolume()
		{
			ChangeSoundConfigVolume(LiveSoundCategoryNames.LiveNotesSe, _soundVolumeProvider.GetVolume(OptionItemType.LiveNoteSeVolume));
		}
	}
}
