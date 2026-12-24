using System.Collections.Generic;

namespace App.LiveLogic.Skill
{
	public interface IReadOnlySkillEffect
	{
		long EffectId { get; }

		SkillType SkillType { get; }

		long DataId { get; }

		long ParentSkillDataId { get; }

		int Level { get; }

		IReadOnlyList<IReadOnlyList<ISkillConditionData>> SkillTriggerConditions { get; }

		SkillTriggerType SkillTriggerType { get; }

		IReadOnlyList<IReadOnlyList<ISkillConditionData>> SkillConditions { get; }

		IReadOnlyList<IReadOnlyList<ISkillConditionData>> SkillReleaseConditions { get; }

		IReadOnlyList<IReadOnlySkillTarget> SkillTargets { get; }

		SkillEffectType SkillEffectType { get; }

		float ActivationTimeSecond { get; }

		int EffectValue { get; }

		int MaxEffectValue { get; }

		int EffectLimitCount { get; }

		int EffectExecuteLimitCount { get; }

		IReadOnlyList<IReadOnlyList<ISkillConditionData>> EffectExecuteLimitResetConditions { get; }

		ISkillCumulativeConditionData SkillCumulativeCondition { get; }
	}
}
