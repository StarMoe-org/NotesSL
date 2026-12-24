using System;
using App.Network;
using UnityEngine;

namespace App.Live
{
	[Serializable]
	public class BattleLiveGekisouResult : IReadOnlyNetworkSyncGekisouResult
	{
		[SerializeField]
		private int _gekisouIndex;

		[SerializeField]
		private int _gekisouMissionType;

		[SerializeField]
		private int _combo;

		[SerializeField]
		private int _luckTotalPoint;

		[SerializeField]
		private int _justCount;

		[SerializeField]
		private int _perfectCount;

		[SerializeField]
		private int _score;

		[SerializeField]
		private bool _hasNoInput;

		[SerializeField]
		private int _noLuckCount;

		[SerializeField]
		private int _luckyCount;

		[SerializeField]
		private int _superLuckyCount;

		[SerializeField]
		private int _luckyRushCount;

		public BattleLiveGekisouResult(int gekisouIndex, int gekisouMissionType, int combo, int luckTotalPoint, int justCount, int perfectCount, int score, bool hasNoInput, int noLuckCount, int luckyCount, int superLuckyCount, int luckyRushCount)
		{
			_gekisouIndex = gekisouIndex;
			_gekisouMissionType = gekisouMissionType;
			_combo = combo;
			_luckTotalPoint = luckTotalPoint;
			_justCount = justCount;
			_perfectCount = perfectCount;
			_score = score;
			_hasNoInput = hasNoInput;
			_noLuckCount = noLuckCount;
			_luckyCount = luckyCount;
			_superLuckyCount = superLuckyCount;
			_luckyRushCount = luckyRushCount;
		}
	}
}
