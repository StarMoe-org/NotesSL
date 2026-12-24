using System.Collections.Generic;

namespace App.LiveLogic.Skill
{
	public interface ISkillConditionData
	{
		long ID { get; }

		SkillConditionType ConditionType { get; }

		IReadOnlyList<int> ConditionValues { get; }

		IReadOnlyList<IReadOnlySkillTarget> ConditionTargets { get; }

		bool IsPositive { get; }
	}
}
