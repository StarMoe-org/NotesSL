using System.Collections.Generic;

namespace App.LiveLogic.Skill
{
	public class SustainedSupportSkillEffectUpdateResult : ISustainedSupportSkillEffectUpdateResult
	{
		private readonly List<long> _updateSkillEffectIds = new List<long>(4);

		public IReadOnlyList<long> UpdateSkillEffectStateIds => _updateSkillEffectIds;

		public void AddUpdateEffectId(long effectId)
		{
			if (!_updateSkillEffectIds.Contains(effectId))
			{
				_updateSkillEffectIds.Add(effectId);
			}
		}
	}
}
