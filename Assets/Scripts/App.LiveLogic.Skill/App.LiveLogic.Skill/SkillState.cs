using System;
using System.Collections.Generic;
using ZLinq;
using ZLinq.Linq;

namespace App.LiveLogic.Skill
{
	public class SkillState : IReadOnlySkillState, IEquatable<IReadOnlySkillState>
	{
		public long SkillId { get; }

		public long SkillStateId { get; }

		public IReadOnlySkill Skill { get; }

		public SkillSimulateState SimulateState { get; private set; }

		public IReadOnlyList<IReadOnlySkillEffectState> SkillEffectStateList { get; }

		public SkillState(long skillStateId, IReadOnlySkill skill, IReadOnlyList<SkillEffectState> skillEffectUnitStateInstanceList)
		{
			SkillId = skill.Id;
			Skill = skill;
			SkillEffectStateList = skillEffectUnitStateInstanceList;
			SkillStateId = skillStateId;
			using ValueEnumerator<FromEnumerable<SkillEffectState>, SkillEffectState> valueEnumerator = skillEffectUnitStateInstanceList.AsValueEnumerable().GetEnumerator<FromEnumerable<SkillEffectState>, SkillEffectState>();
			while (true)
			{
				bool flag = valueEnumerator.MoveNext();
				SkillEffectState current = valueEnumerator.Current;
				if (!flag)
				{
					break;
				}
				current.SetParentSkillState(this);
			}
		}

		public void SetSimulateState(SkillSimulateState simulateState)
		{
			SimulateState = simulateState;
		}

		public bool Equals(IReadOnlySkillState other)
		{
			return this == other;
		}
	}
}
