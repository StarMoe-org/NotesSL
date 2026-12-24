using System.Collections.Generic;

namespace App.LiveLogic.Skill
{
	public class SkillUpdaterResult : IReadOnlySkillUpdaterResult
	{
		private readonly List<IReadOnlySkillEffectState> _updatedSkillEffectStateList = new List<IReadOnlySkillEffectState>();

		public IReadOnlyList<IReadOnlySkillEffectState> UpdatedSkillEffectStateList => _updatedSkillEffectStateList;

		public void AddUpdatedEffectState(IReadOnlySkillEffectState skillEffectState)
		{
			_updatedSkillEffectStateList.Add(skillEffectState);
		}

		public void Clear()
		{
			_updatedSkillEffectStateList.Clear();
		}
	}
}
