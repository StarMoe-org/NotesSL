using System;
using App.LiveBase;
using Fwk.Master;
using UnityEngine;

namespace App.Master
{
	[Serializable]
	public class MasterLiveGekisouRankingScoreBonus : MasterDataModel<long>
	{
		[SerializeField]
		private GekisouMissionPattern _missionPattern;

		[SerializeField]
		private int _rank;

		[SerializeField]
		private int _count;

		[SerializeField]
		private int _scoreBonusPercent;

		public GekisouMissionPattern MissionPattern => _missionPattern;

		public int Rank => _rank;

		public int Count => _count;

		public int ScoreBonusPercent => _scoreBonusPercent;
	}
}
