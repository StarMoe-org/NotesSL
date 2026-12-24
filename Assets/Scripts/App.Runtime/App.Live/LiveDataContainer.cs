using System.Collections.Generic;
using App.LiveLogic;
using App.LiveLogic.Skill;
using App.Master;

namespace App.Live
{
	public class LiveDataContainer : ILiveDataContainer
	{
		public IReadOnlyLiveMusicScoreData MusicScoreData { get; set; }

		public IReadOnlyDictionary<long, ILiveCharacter> LiveCharacterDictionary { get; set; }

		public IMemberDataContainer MemberDataContainer { get; set; }

		public ISkillDataContainer SkillDataContainer { get; set; }

		public MasterLiveStartCharacterVoice ConfirmStartCharacterVoice { get; set; }

		public MasterCharacterVoice ConfirmClearCharacterVoice { get; set; }

		public MasterCharacterVoice ConfirmFullComboCharacterVoice { get; set; }

		public MasterCharacterVoice ConfirmAllPerfectCharacterVoice { get; set; }

		public IReadOnlyList<MasterLiveDialogueCommon> ComboCommonVoices { get; set; }

		public IReadOnlyList<MasterLiveDialogueFixedPair> ComboFixedVoices { get; set; }

		public IReadOnlyList<MasterLiveDialogueCommon> LiveSkillCommonVoices { get; set; }

		public IReadOnlyList<MasterLiveDialogueFixedPair> LiveSkillFixedVoices { get; set; }
	}
}
