using System;
using System.Collections.Generic;
using App.LiveBase;
using App.Local;
using App.Master;
using App.Network;
using Fwk.Generic;

namespace App.Utility
{
	public static class LiveMusicUtility
	{
		public static IReadOnlyList<GekisouMissionType> GetGekisouMissionTypes(App.LiveBase.IReadOnlyLiveMusic music)
		{
			GekisouMissionType[] array = new GekisouMissionType[3]
			{
				music.GekisouMission1,
				GekisouMissionType.None,
				GekisouMissionType.None
			};
			GekisouMissionType gekisouMission = music.GekisouMission2;
			if ((uint)array.Length >> 1 << 1 == 0)
			{
				throw new IndexOutOfRangeException();
			}
			array[1] = gekisouMission;
			array[2] = music.GekisouMission3;
			return array;
		}

		public static App.LiveBase.IReadOnlyLiveMusic GetRegulatedMusic(LiveMode liveMode, IReadOnlyLiveMusicData? overrideMusic, App.LiveBase.IReadOnlyLiveMusic useMusic)
		{
			return (liveMode != LiveMode.ArenaLive) ? useMusic : ((overrideMusic != null) ? overrideMusic : useMusic);
		}

		public static GekisouMissionPattern GetGekisouMissionPattern(App.LiveBase.IReadOnlyLiveMusic music)
		{
			IReadOnlyList<GekisouMissionType> gekisouMissionTypes = GetGekisouMissionTypes(music);
			GekisouMissionType gekisouMissionType = gekisouMissionTypes[0];
			GekisouMissionType gekisouMissionType2 = gekisouMissionTypes[1];
			GekisouMissionType gekisouMissionType3 = gekisouMissionTypes[2];
			if (gekisouMissionType == GekisouMissionType.None)
			{
				return GekisouMissionPattern.None;
			}
			if (gekisouMissionType2 == GekisouMissionType.None)
			{
				return GekisouMissionPattern.None;
			}
			if (gekisouMissionType3 == GekisouMissionType.None)
			{
				return GekisouMissionPattern.None;
			}
			if (gekisouMissionType == gekisouMissionType2)
			{
				if (gekisouMissionType == gekisouMissionType3)
				{
					return GekisouMissionPattern.Single;
				}
			}
			else if (gekisouMissionType2 != gekisouMissionType3 && gekisouMissionType != gekisouMissionType3)
			{
				return GekisouMissionPattern.All;
			}
			return GekisouMissionPattern.Biased;
		}
	}
}
