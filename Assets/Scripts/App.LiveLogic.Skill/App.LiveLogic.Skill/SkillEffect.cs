using System.Collections.Generic;
using ZLinq;

namespace App.LiveLogic.Skill
{
	public class SkillEffect : IReadOnlySkillEffect
	{
		private float _ActivationTimeSecond;

		public long EffectId { get; }

		public SkillType SkillType { get; }

		public long DataId { get; }

		public long ParentSkillUniqueId { get; }

		public long ParentSkillDataId { get; }

		public int Level { get; }

		public IReadOnlyList<IReadOnlyList<ISkillConditionData>> SkillTriggerConditions { get; }

		public SkillTriggerType SkillTriggerType { get; }

		public IReadOnlyList<IReadOnlyList<ISkillConditionData>> SkillConditions { get; }

		public IReadOnlyList<IReadOnlyList<ISkillConditionData>> SkillReleaseConditions { get; }

		public IReadOnlyList<IReadOnlySkillTarget> SkillTargets { get; }

		public SkillEffectType SkillEffectType { get; }

		public float ActivationTimeSecond => _ActivationTimeSecond;

		public int EffectValue { get; }

		public int MaxEffectValue { get; }

		public int EffectLimitCount { get; }

		public int EffectExecuteLimitCount { get; }

		public IReadOnlyList<IReadOnlyList<ISkillConditionData>> EffectExecuteLimitResetConditions { get; }

		public ISkillCumulativeConditionData SkillCumulativeCondition { get; }

		public SkillEffect(long effectId, SkillType skillType, long parentSkillId, ISkillEffectData data, IReadOnlyList<IReadOnlyList<ISkillConditionData>> skillTriggerConditions, SkillTriggerType skillTriggerType, IReadOnlyList<IReadOnlyList<ISkillConditionData>> skillConditions, IReadOnlyList<IReadOnlySkillTarget> skillTargets, IReadOnlyList<IReadOnlyList<ISkillConditionData>> skillReleaseConditions, IReadOnlyList<IReadOnlyList<ISkillConditionData>> effectExecuteLimitResetConditions, ISkillCumulativeConditionData skillCumulativeCondition)
		{
			EffectId = effectId;
			SkillType = skillType;
			ParentSkillUniqueId = parentSkillId;
			DataId = data.ID;
			ParentSkillDataId = data.ParentSkillId;
			Level = data.Level;
			SkillEffectType = data.SkillEffectType;
			float activationTimeSecond = data.ActivationTimeSecond;
			_ActivationTimeSecond = (((!(activationTimeSecond <= 0f) || skillTriggerType != SkillTriggerType.Sustained) && skillType != SkillType.Leader) ? activationTimeSecond : 2.1474836E+09f);
			EffectValue = data.EffectValue;
			MaxEffectValue = data.MaxEffectValue;
			EffectLimitCount = data.EffectLimitCount;
			EffectExecuteLimitCount = data.EffectExecuteLimitCount;
			SkillTriggerConditions = skillTriggerConditions;
			SkillTriggerType = skillTriggerType;
			SkillConditions = skillConditions;
			SkillTargets = skillTargets;
			SkillReleaseConditions = skillReleaseConditions;
			EffectExecuteLimitResetConditions = effectExecuteLimitResetConditions;
			SkillCumulativeCondition = skillCumulativeCondition;
		}
	}
}
