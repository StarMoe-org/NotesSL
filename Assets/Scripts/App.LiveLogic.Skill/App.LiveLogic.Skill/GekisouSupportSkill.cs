using System.Collections.Generic;
using App.LiveBase;

namespace App.LiveLogic.Skill
{
	public class GekisouSupportSkill : IReadOnlySkill
	{
		public long Id { get; }

		public long DataId { get; }

		public string Name { get; }

		public SkillType Type => SkillType.GekisouSupport;

		public int MemberSkillIndex { get; }

		public int SlotIndex { get; }

		public IReadOnlyList<IReadOnlySkillEffect> Effects { get; }

		public GekisouMissionType GekisouMissionType { get; }

		public GekisouSupportSkill(long id, long dataId, string name, IReadOnlyList<IReadOnlySkillEffect> effects, GekisouMissionType gekisouMissionType, int parentMemberSkillIndex, int slotIndex)
		{
			Id = id;
			DataId = dataId;
			Name = name;
			Effects = effects;
			GekisouMissionType = gekisouMissionType;
			MemberSkillIndex = parentMemberSkillIndex;
			SlotIndex = slotIndex;
		}
	}
}
