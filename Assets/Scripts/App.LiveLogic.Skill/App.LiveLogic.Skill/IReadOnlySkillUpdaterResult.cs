using System.Collections.Generic;

namespace App.LiveLogic.Skill
{
	public interface IReadOnlySkillUpdaterResult
	{
		IReadOnlyList<IReadOnlySkillEffectState> UpdatedSkillEffectStateList { get; }
	}
}
