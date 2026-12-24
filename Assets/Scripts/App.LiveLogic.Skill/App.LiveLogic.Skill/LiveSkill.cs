using System.Collections.Generic;
using App.LiveBase;

namespace App.LiveLogic.Skill
{
	public class LiveSkill : IReadOnlySkill
	{
		public long Id { get; }

		public long DataId { get; }

		public string Name { get; }

		public SkillType Type { get; }

		public int MemberSkillIndex { get; }

		public int SlotIndex => 0;

		public IReadOnlyList<IReadOnlySkillEffect> Effects { get; }

		public GekisouMissionType GekisouMissionType { get; }

		public LiveSkill(long id, long dataId, string name, IReadOnlyList<IReadOnlySkillEffect> effects, int parentMemberSkillIndex)
		{
			Id = id;
			DataId = dataId;
			Name = name;
			Effects = effects;
			Type = SkillType.Live;
			MemberSkillIndex = parentMemberSkillIndex;
		}
	}
}
