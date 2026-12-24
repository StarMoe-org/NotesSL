using System.Collections.Generic;
using App.LiveBase;
using App.LiveLogic;
using App.LiveLogic.Skill;

namespace App.Live
{
	public interface ILiveResourceLoadParameter
	{
		LiveScreenMode ScreenMode { get; }

		LiveMode LiveMode { get; }

		bool IsGekisouEnabled { get; }

		bool IsShowLiveSkillEffect { get; }

		bool UseLiveMusicVideo { get; }

		IReadOnlyLiveMusicScoreData MusicScoreData { get; }

		IMemberDataContainer MemberDataContainer { get; }

		IReadOnlyList<long> GekisouVideoIdOrderList { get; }

		long LiveBackgroundMovieId { get; }

		IReadOnlyList<long> UseCharacterAssetIdList { get; }

		string MusicJacketAssetAddressPath { get; }

		long NoteSkinId { get; }

		long NoteEffectSkinId { get; }

		long LiveSkinId { get; }

		LiveQuality CurrentQuality { get; }

		bool IsTutorial { get; }

		GekisouEffectMode GekisouEffectMode { get; }
	}
}
