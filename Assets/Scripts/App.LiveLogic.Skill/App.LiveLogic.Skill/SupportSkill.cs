using System.Collections.Generic;
using App.LiveBase;

namespace App.LiveLogic.Skill
{
	public class SupportSkill : IReadOnlySkill
	{
		public long Id { get; }

		public long DataId { get; }

		public string Name { get; }

		public string Description { get; }

		public SkillType Type => SkillType.Support;

		public int MemberSkillIndex { get; }

		public int SlotIndex { get; }

		public IReadOnlyList<IReadOnlyList<ISkillConditionData>> SkillConditions { get; }

		public IReadOnlyList<IReadOnlySkillEffect> Effects { get; }

		public GekisouMissionType GekisouMissionType { get; }

		public SupportSkill(long id, long dataId, string name, string description, IReadOnlyList<IReadOnlySkillEffect> effects, IReadOnlyList<IReadOnlyList<ISkillConditionData>> conditions, int parentMemberSkillIndex, int slotIndex)
		{
			Id = id;
			DataId = dataId;
			Name = name;
			Description = description;
			Effects = effects;
			SkillConditions = conditions;
			MemberSkillIndex = parentMemberSkillIndex;
			SlotIndex = slotIndex;
		}
	}
}
