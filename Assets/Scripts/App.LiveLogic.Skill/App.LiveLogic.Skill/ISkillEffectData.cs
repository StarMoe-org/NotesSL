using System.Collections.Generic;

namespace App.LiveLogic.Skill
{
	public interface ISkillEffectData
	{
		long ID { get; }

		long ParentSkillId { get; }

		int Level { get; }

		int SkillTriggerConditionGroup { get; }

		SkillTriggerType SkillTriggerType { get; }

		int SkillConditionGroup { get; }

		int SkillReleaseConditionGroup { get; }

		IReadOnlyList<long> SkillTargetIds { get; }

		SkillEffectType SkillEffectType { get; }

		float ActivationTimeSecond { get; }

		int EffectValue { get; }

		int MaxEffectValue { get; }

		long SkillCumulativeConditionID { get; }

		int EffectLimitCount { get; }

		int EffectExecuteLimitCount { get; }

		int EffectExecuteLimitResetConditionGroup { get; }
	}
}
