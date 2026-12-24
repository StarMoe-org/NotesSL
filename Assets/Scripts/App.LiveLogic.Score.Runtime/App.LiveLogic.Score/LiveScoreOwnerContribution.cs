using System;
using System.Collections.Generic;
using UnityEngine;

namespace App.LiveLogic.Score
{
	[Serializable]
	public class LiveScoreOwnerContribution
	{
		[SerializeField]
		private Dictionary<int, int> _ownerScoreContribution = new Dictionary<int, int>();

		[SerializeField]
		private List<OwnerContributionSnapshot> _snapshots = new List<OwnerContributionSnapshot>();

		private int _lastSnapshotTimeMs;

		private ContributionBreakdown _contributionBreakdown;

		public void AddContribution(int ownerId, int score)
		{
			if (!_ownerScoreContribution.ContainsKey(ownerId))
			{
				_ownerScoreContribution[ownerId] = 0;
			}
			Dictionary<int, int> ownerScoreContribution = _ownerScoreContribution;
			ownerScoreContribution[ownerId] += score;
		}

		public void TryCreateSnapshot(int currentTimeMs, int snapshotIntervalMs, int totalScore, int combo, int fixedBonusScore)
		{
			if (currentTimeMs - _lastSnapshotTimeMs >= snapshotIntervalMs)
			{
				OwnerContributionSnapshot ownerContributionSnapshot = new OwnerContributionSnapshot();
				Dictionary<int, int> ownerScoreContribution = _ownerScoreContribution;
				ownerContributionSnapshot.TimeMs = currentTimeMs;
				ownerContributionSnapshot.Contributions = new Dictionary<int, int>(ownerScoreContribution);
				List<OwnerContributionSnapshot> snapshots = _snapshots;
				ownerContributionSnapshot.TotalScore = totalScore;
				ownerContributionSnapshot.Combo = combo;
				ownerContributionSnapshot.GekisouBonus = fixedBonusScore;
				snapshots.Add(ownerContributionSnapshot);
				_lastSnapshotTimeMs = currentTimeMs;
			}
		}

		public void CreateFinalSnapshot(int finalTimeMs, int totalScore, int combo, int fixedBonusScore)
		{
			List<OwnerContributionSnapshot> snapshots = _snapshots;
			int count = snapshots.Count;
			if (count >= 1)
			{
				if (snapshots[count + -1].TimeMs != finalTimeMs)
				{
					OwnerContributionSnapshot ownerContributionSnapshot = new OwnerContributionSnapshot();
					Dictionary<int, int> ownerScoreContribution = _ownerScoreContribution;
					ownerContributionSnapshot.TimeMs = finalTimeMs;
					ownerContributionSnapshot.Contributions = new Dictionary<int, int>(ownerScoreContribution);
					List<OwnerContributionSnapshot> snapshots2 = _snapshots;
					ownerContributionSnapshot.TotalScore = totalScore;
					ownerContributionSnapshot.Combo = combo;
					ownerContributionSnapshot.GekisouBonus = fixedBonusScore;
					snapshots2.Add(ownerContributionSnapshot);
					return;
				}
				snapshots = _snapshots;
			}
			if (snapshots.Count == 0)
			{
				OwnerContributionSnapshot ownerContributionSnapshot2 = new OwnerContributionSnapshot();
				Dictionary<int, int> ownerScoreContribution2 = _ownerScoreContribution;
				ownerContributionSnapshot2.TimeMs = finalTimeMs;
				ownerContributionSnapshot2.Contributions = new Dictionary<int, int>(ownerScoreContribution2);
				List<OwnerContributionSnapshot> snapshots3 = _snapshots;
				ownerContributionSnapshot2.TotalScore = totalScore;
				ownerContributionSnapshot2.Combo = combo;
				snapshots3.Add(ownerContributionSnapshot2);
			}
		}

		public IReadOnlyDictionary<int, int> GetCurrentContributions()
		{
			return _ownerScoreContribution;
		}

		public void SetContributionBreakdown(ContributionBreakdown breakdown)
		{
			_contributionBreakdown = breakdown;
		}

		public void Clear()
		{
			_ownerScoreContribution.Clear();
			_snapshots.Clear();
			_contributionBreakdown = null;
			_lastSnapshotTimeMs = 0;
		}

		public List<BattleLiveLogSnapshot> GenerateBattleLiveLogSnapshots(IReadOnlyList<SkillEffectActivationInfo> skillActivationHistory)
		{
			List<BattleLiveLogSnapshot> list = new List<BattleLiveLogSnapshot>(_snapshots.Count);
			List<OwnerContributionSnapshot> snapshots = _snapshots;
			for (int num = 0; num < snapshots.Count; num++)
			{
				OwnerContributionSnapshot ownerContributionSnapshot = snapshots[num];
				int num2 = ((num != 0) ? _snapshots[num + -1].TimeMs : 0);
				int timeMs = ownerContributionSnapshot.TimeMs;
				List<SkillEffectActivationInfo> list2 = new List<SkillEffectActivationInfo>();
				foreach (SkillEffectActivationInfo item in skillActivationHistory)
				{
					int timeMs2 = item.TimeMs;
					if (timeMs2 >= num2 && timeMs2 < timeMs)
					{
						list2.Add(item);
					}
				}
				list.Add(BattleLiveLogSnapshot.FromOwnerContributionSnapshot(ownerContributionSnapshot, list2));
				snapshots = _snapshots;
			}
			return list;
		}
	}
}
