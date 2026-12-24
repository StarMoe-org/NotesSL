using System.Collections.Generic;
using UnityEngine;

namespace App.LiveBase
{
	public interface IReadOnlyLiveMusic
	{
		string MusicName { get; }

		long MasterId { get; }

		long MusicMasterSoundId { get; }

		string MusicSoundFilePath { get; }

		SkillTargetMusicType SkillTargetMusicType { get; }

		GekisouMissionType GekisouMission1 { get; }

		GekisouMissionType GekisouMission2 { get; }

		GekisouMissionType GekisouMission3 { get; }

		GekisouCallType GekisouCallSe { get; }

		IEnumerable<(Color PenColor, int QuantityRatio)> PenlightColorPairs { get; }

		string TitleText { get; }

		string BandNameText { get; }

		string LyricistText { get; }

		string ComposerText { get; }

		string ArrangerText { get; }

		List<long> MusicVideoIDs { get; }
	}
}
