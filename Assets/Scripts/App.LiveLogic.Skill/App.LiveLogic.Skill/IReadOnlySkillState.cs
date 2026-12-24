using System;
using System.Collections.Generic;

namespace App.LiveLogic.Skill
{
	public interface IReadOnlySkillState : IEquatable<IReadOnlySkillState>
	{
		long SkillId { get; }

		long SkillStateId { get; }

		IReadOnlySkill Skill { get; }

		SkillSimulateState SimulateState { get; }

		IReadOnlyList<IReadOnlySkillEffectState> SkillEffectStateList { get; }
	}
}
