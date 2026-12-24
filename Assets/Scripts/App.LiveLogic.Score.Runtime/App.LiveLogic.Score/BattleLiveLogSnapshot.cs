using System;
using System.Collections.Generic;
using MessagePack;

namespace App.LiveLogic.Score
{
	[Serializable]
	[MessagePackObject(false)]
	public class BattleLiveLogSnapshot
	{
		[Key(0)]
		public int TimeMs;

		[Key(1)]
		public Dictionary<int, int> Contributions;

		[Key(2)]
		public List<SkillEffectActivationInfo> SkillActivations;

		[Key(3)]
		public int TotalScore;

		[Key(4)]
		public int Combo;

		[Key(5)]
		public int GekisouBonus;

		[SerializationConstructor]
		public BattleLiveLogSnapshot(int timeMs, Dictionary<int, int> contributions, List<SkillEffectActivationInfo> skillActivations, int totalScore, int combo, int gekisouBonus)
		{
			TimeMs = timeMs;
			Contributions = ((contributions == null) ? new Dictionary<int, int>() : contributions);
			SkillActivations = ((skillActivations == null) ? new List<SkillEffectActivationInfo>() : skillActivations);
			TotalScore = totalScore;
			Combo = combo;
			GekisouBonus = gekisouBonus;
		}

		public static BattleLiveLogSnapshot FromOwnerContributionSnapshot(OwnerContributionSnapshot snapshot, List<SkillEffectActivationInfo> skillActivations)
		{
			return new BattleLiveLogSnapshot(snapshot.TimeMs, new Dictionary<int, int>(snapshot.Contributions), (skillActivations == null) ? new List<SkillEffectActivationInfo>() : skillActivations, snapshot.TotalScore, snapshot.Combo, snapshot.GekisouBonus);
		}
	}
}
