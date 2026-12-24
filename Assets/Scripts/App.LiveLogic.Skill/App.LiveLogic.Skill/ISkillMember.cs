using System.Collections.Generic;
using App.LiveBase;

namespace App.LiveLogic.Skill
{
	public interface ISkillMember
	{
		long ID { get; }

		long AssetID { get; }

		long CharacterID { get; }

		long BandID { get; }

		SkillTargetMemberType MemberType { get; }

		IReadOnlyList<long> TagIDs { get; }

		long LiveSkillID { get; }

		long LeaderSkillID { get; }

		long GekisouSkillID { get; }

		IReadOnlyList<SkillCategory> LiveSkillCategories { get; }

		IReadOnlyList<SkillCategory> GekisouSkillCategories { get; }

		GekisouMissionType GekisouMissionType => GekisouMissionType.None;
	}
}
