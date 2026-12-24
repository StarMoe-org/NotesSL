using System;
using System.Collections.Generic;
using App.LiveBase;
using App.LiveLogic;
using App.LiveLogic.Skill;

namespace App.Live
{
	public class LiveResourceLoadParameter : ILiveResourceLoadParameter
	{
		public LiveScreenMode ScreenMode { get; set; }

		public LiveMode LiveMode { get; set; }

		public bool IsGekisouEnabled { get; set; }

		public bool IsShowLiveSkillEffect { get; set; }

		public bool UseLiveMusicVideo
		{
			get
			{
				LiveScreenMode liveScreenMode = ScreenMode;
				return ((int)(liveScreenMode & LiveScreenMode.SimpleLive2D) | (int)((uint)liveScreenMode >> 2 << 2)) == 0;
			}
		}

		public IReadOnlyLiveMusicScoreData MusicScoreData { get; set; }

		public IMemberDataContainer MemberDataContainer { get; set; } = EmptyMemberDataContainer.Get();

		public ISkillDataContainer SkillDataContainer { get; set; } = EmptySkillDataContainer.Get();

		public IReadOnlyList<long> GekisouVideoIdOrderList { get; set; } = Array.Empty<long>();

		public long LiveBackgroundMovieId { get; set; } = -1L;

		public IReadOnlyList<long> UseCharacterAssetIdList { get; set; } = Array.Empty<long>();

		public string MusicJacketAssetAddressPath { get; set; }

		public long NoteSkinId { get; set; }

		public long NoteEffectSkinId { get; set; }

		public long LiveSkinId { get; set; }

		public LiveQuality CurrentQuality { get; set; }

		public bool IsTutorial { get; set; }

		public GekisouEffectMode GekisouEffectMode { get; set; } = GekisouEffectMode.Standard;
	}
}
