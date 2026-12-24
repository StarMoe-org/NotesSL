using System.Collections.Generic;

namespace App.LiveLogic.Skill
{
	public class SkillEffectPhaseResolver
	{
		private readonly Dictionary<SkillEffectType, int> _phaseMap;

		private readonly int[] _orderedPhases;

		public SkillEffectPhaseResolver(IReadOnlyDictionary<SkillEffectType, int> phaseMap)
		{
			_phaseMap = new Dictionary<SkillEffectType, int>(phaseMap);
			SortedSet<int> sortedSet = new SortedSet<int>();
			foreach (int value in phaseMap.Values)
			{
				bool flag = sortedSet.Add(value);
			}
			_orderedPhases = new int[sortedSet.Count];
			sortedSet.CopyTo(_orderedPhases);
		}

		public int GetPhase(SkillEffectType effectType)
		{
			int value;
			return (!_phaseMap.TryGetValue(effectType, out value)) ? 1 : value;
		}

		public IReadOnlyList<int> GetOrderedPhases()
		{
			return _orderedPhases;
		}
	}
}
