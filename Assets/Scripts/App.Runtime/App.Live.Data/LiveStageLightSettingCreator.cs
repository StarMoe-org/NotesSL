using App.LiveBase;
using App.Master;
using Fwk.Generic;

namespace App.Live.Data
{
	public sealed class LiveStageLightSettingCreator
	{
		private readonly MasterLoader _masterLoader;

		public LiveStageLightSettingCreator(MasterLoader masterLoader)
		{
			_masterLoader = masterLoader;
		}

		public LiveStageLightSetting Create(IReadOnlyLiveMusic music)
		{
			if (music != null)
			{
				MasterLiveMusic liveMusic = _masterLoader.GetLiveMusic(music.MasterId);
				if (liveMusic == null)
				{
					return LiveStageLightSetting.CreateDummy();
				}
				return Create(liveMusic);
			}
			return LiveStageLightSetting.CreateDummy();
		}

		public LiveStageLightSetting Create(MasterLiveMusic master)
		{
			MasterLiveMusicLightColor liveMusicLightColor = _masterLoader.GetLiveMusicLightColor(master.MusicLightColorIDNormal);
			MasterLiveMusicLightColor liveMusicLightColor2 = _masterLoader.GetLiveMusicLightColor(master.MusicLightColorIDChorus);
			return new LiveStageLightSetting(normalStageLightMoveType: GetLightMoveSpeed(master.StageLightMotionNormal), normalLazerLightMoveType: master.LazerLightMotionNormal, chorusLazerLightMoveType: master.LazerLightMotionChorus, chorusStageLightMoveType: GetLightMoveSpeed(master.StageLightMotionChorus), normalLightColors: liveMusicLightColor.GetAllColorArray, chorusLightColors: liveMusicLightColor2.GetAllColorArray);
		}

		private static float GetLightMoveSpeed(LiveMusicLightMoveType moveType)
		{
			MasterLoader instance;
			LiveSettingType settingType;
			if (moveType <= LiveMusicLightMoveType.Low)
			{
				switch (moveType)
				{
				default:
					return 1f;
				case LiveMusicLightMoveType.Low:
					instance = SingletonBase<MasterLoader>.Instance;
					settingType = LiveSettingType.live_stage_light_speed_low;
					break;
				case LiveMusicLightMoveType.VeryLow:
					instance = SingletonBase<MasterLoader>.Instance;
					settingType = LiveSettingType.live_stage_light_speed_very_low;
					break;
				case LiveMusicLightMoveType.None:
					return -1f;
				}
			}
			else
			{
				switch (moveType)
				{
				default:
					return 1f;
				case LiveMusicLightMoveType.VeryHigh:
					instance = SingletonBase<MasterLoader>.Instance;
					settingType = LiveSettingType.live_stage_light_speed_very_high;
					break;
				case LiveMusicLightMoveType.High:
					instance = SingletonBase<MasterLoader>.Instance;
					settingType = LiveSettingType.live_stage_light_speed_high;
					break;
				case LiveMusicLightMoveType.Mid:
					instance = SingletonBase<MasterLoader>.Instance;
					settingType = LiveSettingType.live_stage_light_speed_mid;
					break;
				}
			}
			return instance.GetLiveSettingsValueFloat(settingType);
		}
	}
}
