using System.Collections.Generic;
using App.LiveBase;
using FTLiveSimulator;

namespace App.LiveLogic.Skill
{
	public interface IReadOnlySkillTarget
	{
		long ID { get; }

		long CharacterID { get; }

		long BandID { get; }

		SkillTargetMemberType TargetMemberType { get; }

		long TagID { get; }

		NoteSimulateJudgement Judgement { get; }

		SkillTargetMusicType TargetMusicType { get; }

		string TargetNameText { get; }

		IReadOnlyList<SkillCategory> LiveSkillCategories { get; }

		IReadOnlyList<SkillCategory> GekisouSkillCategories { get; }

		SkillTargetType SkillTargetType => SkillTargetType.None;

		GekisouMissionType GekisouMissionType => GekisouMissionType.None;
	}
}
