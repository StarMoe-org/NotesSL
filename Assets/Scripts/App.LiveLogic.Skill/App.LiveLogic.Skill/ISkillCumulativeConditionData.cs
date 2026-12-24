using System.Collections.Generic;

namespace App.LiveLogic.Skill
{
	public interface ISkillCumulativeConditionData
	{
		long ID { get; }

		SkillCumulativeConditionType SkillCumulativeConditionType { get; }

		IReadOnlyList<int> ConditionValueList { get; }

		IReadOnlyList<long> ConditionTargetIDList { get; }

		int MaxCumulativeCount { get; }

		IReadOnlyList<IReadOnlySkillTarget> ConditionTargets { get; }
	}
}
