using System;
using App.LiveBase;

namespace App.LiveLogic.Skill
{
	public interface IReadOnlySkillEffectState : IEquatable<IReadOnlySkillEffectState>
	{
		long StateId { get; }

		IReadOnlySkillState ParentSkillState { get; }

		IReadOnlySkillEffect SkillEffect { get; }

		SkillSimulateState SimulateState { get; }

		int ExecuteTimeMs { get; }

		int FinishTimeMs { get; }

		int CumulativeCount { get; }

		int CumulativeUnitCount => 0;

		int CumulativeMaxCount => 0;

		float ExtendedTimeMs { get; }
	}
}
