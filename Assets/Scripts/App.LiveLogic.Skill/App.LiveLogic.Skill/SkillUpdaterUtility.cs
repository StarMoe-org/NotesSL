using System.Collections.Generic;
using ZLinq;
using ZLinq.Linq;

namespace App.LiveLogic.Skill
{
	public static class SkillUpdaterUtility
	{
		public static SkillSimulateState GetSimulateState(IReadOnlyList<IReadOnlySkillEffectState> stateList)
		{
			ValueEnumerable<FromEnumerable<IReadOnlySkillEffectState>, IReadOnlySkillEffectState> valueEnumerable = stateList.AsValueEnumerable();
			ValueEnumerator<FromEnumerable<IReadOnlySkillEffectState>, IReadOnlySkillEffectState> enumerator = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable);
			FromEnumerable<IReadOnlySkillEffectState> enumerator2 = valueEnumerable.Enumerator;
			bool flag = true;
			SkillSimulateState skillSimulateState = SkillSimulateState.Stay;
			using FromEnumerable<IReadOnlySkillEffectState> fromEnumerable = enumerator2;
			IReadOnlySkillEffectState current;
			while (fromEnumerable.TryGetNext(out current))
			{
				SkillSimulateState simulateState = current.SimulateState;
				switch (simulateState)
				{
				case SkillSimulateState.EndFrame:
					skillSimulateState = ((!flag) ? skillSimulateState : SkillSimulateState.EndFrame);
					break;
				case SkillSimulateState.Executing:
					skillSimulateState = simulateState;
					flag = false;
					break;
				case SkillSimulateState.ExecuteFrame:
					if ((skillSimulateState | SkillSimulateState.EndFrame) != SkillSimulateState.EndFrame)
					{
						flag = false;
						break;
					}
					skillSimulateState = SkillSimulateState.ExecuteFrame;
					flag = false;
					break;
				}
			}
			return skillSimulateState;
		}
	}
}
