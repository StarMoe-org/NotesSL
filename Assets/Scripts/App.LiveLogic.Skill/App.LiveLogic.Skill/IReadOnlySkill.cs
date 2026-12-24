using System.Collections.Generic;
using App.LiveBase;

namespace App.LiveLogic.Skill
{
	public interface IReadOnlySkill
	{
		long Id { get; }

		long DataId { get; }

		SkillType Type { get; }

		int MemberSkillIndex { get; }

		int SlotIndex { get; }

		IReadOnlyList<IReadOnlySkillEffect> Effects { get; }

		GekisouMissionType GekisouMissionType { get; }
	}
}
