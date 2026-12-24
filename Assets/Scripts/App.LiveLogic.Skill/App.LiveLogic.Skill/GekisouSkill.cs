using System.Collections.Generic;
using App.LiveBase;

namespace App.LiveLogic.Skill
{
	public class GekisouSkill : IReadOnlySkill
	{
		public long Id { get; }

		public long DataId { get; }

		public string Name { get; }

		public SkillType Type { get; }

		public int MemberSkillIndex { get; }

		public int SlotIndex => 0;

		public IReadOnlyList<IReadOnlySkillEffect> Effects { get; }

		public GekisouMissionType GekisouMissionType { get; }

		public GekisouSkill(long id, long dataId, string name, int memberSkillIndex, IReadOnlyList<IReadOnlySkillEffect> effects, GekisouMissionType gekisouMissionType)
		{
			Id = id;
			DataId = dataId;
			Name = name;
			Effects = effects;
			MemberSkillIndex = memberSkillIndex;
			GekisouMissionType = gekisouMissionType;
			Type = SkillType.Gekisou;
		}
	}
}
