using System.Collections.Generic;

namespace App.LiveLogic.Skill
{
	public interface ISustainedSupportSkillEffectUpdateResult
	{
		IReadOnlyList<long> UpdateSkillEffectStateIds { get; }
	}
}
