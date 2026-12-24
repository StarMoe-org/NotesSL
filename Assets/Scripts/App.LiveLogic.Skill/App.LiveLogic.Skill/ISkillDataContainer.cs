using System.Collections.Generic;

namespace App.LiveLogic.Skill
{
	public interface ISkillDataContainer
	{
		IReadOnlyList<ILiveSkillData> LiveSkillOrder { get; }

		IReadOnlyList<IReadOnlyList<ISupportSkillData>> SupportSkillOrder { get; }

		IReadOnlyList<IGekisouSkillData> GekisouSkillOrder { get; }

		IReadOnlyList<IReadOnlyList<IGekisouSupportSkillData>> GekisouSupportSkillOrder { get; }

		IReadOnlyDictionary<SkillType, IReadOnlyDictionary<long, IReadOnlyDictionary<int, IReadOnlyList<long>>>> SkillEffectIdsDictionary { get; }

		IReadOnlyDictionary<SkillType, IReadOnlyDictionary<long, ISkillEffectData>> EffectDictionary { get; }

		IReadOnlyDictionary<long, IReadOnlySkillTarget> SkillTargetDictionary { get; }

		IReadOnlyDictionary<int, IReadOnlyList<IReadOnlyList<long>>> SkillConditionIdsDictionary { get; }

		IReadOnlyDictionary<long, ISkillConditionData> SkillConditionDictionary { get; }

		IReadOnlyDictionary<long, ISkillCumulativeConditionData> SkillCumulativeConditionDictionary { get; }
	}
}
