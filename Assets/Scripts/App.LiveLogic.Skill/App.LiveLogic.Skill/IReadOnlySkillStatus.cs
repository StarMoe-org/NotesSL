using System.Collections.Generic;

namespace App.LiveLogic.Skill
{
	public interface IReadOnlySkillStatus
	{
		IReadOnlyDictionary<long, IReadOnlySkillEffectState> SkillEffectStateDictionary { get; }
	}
}
