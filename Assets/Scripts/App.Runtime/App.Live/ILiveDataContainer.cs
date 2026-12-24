using System.Collections.Generic;
using App.LiveLogic;
using App.LiveLogic.Skill;
using App.Master;

namespace App.Live
{
	public interface ILiveDataContainer
	{
		IReadOnlyLiveMusicScoreData MusicScoreData { get; }

		IReadOnlyDictionary<long, ILiveCharacter> LiveCharacterDictionary { get; }

		IMemberDataContainer MemberDataContainer { get; }

		ISkillDataContainer SkillDataContainer { get; }

		MasterLiveStartCharacterVoice ConfirmStartCharacterVoice { get; }

		MasterCharacterVoice ConfirmClearCharacterVoice { get; }

		MasterCharacterVoice ConfirmFullComboCharacterVoice { get; }

		MasterCharacterVoice ConfirmAllPerfectCharacterVoice { get; }

		IReadOnlyList<MasterLiveDialogueCommon> ComboCommonVoices { get; }

		IReadOnlyList<MasterLiveDialogueFixedPair> ComboFixedVoices { get; }

		IReadOnlyList<MasterLiveDialogueCommon> LiveSkillCommonVoices { get; }

		IReadOnlyList<MasterLiveDialogueFixedPair> LiveSkillFixedVoices { get; }
	}
}
