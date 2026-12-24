using System.Collections.Generic;
using App.LiveLogic.Score;

namespace App.Live
{
	public class LiveResultCache
	{
		public IReadOnlyList<BattleLiveLogSnapshot> BattleLiveLogSnapshots;

		public IReadOnlyList<BattleLiveGekisouResult> GekisouResults;

		public IReadOnlyList<SkillEffectActivationInfo> SkillActivations;
	}
}
