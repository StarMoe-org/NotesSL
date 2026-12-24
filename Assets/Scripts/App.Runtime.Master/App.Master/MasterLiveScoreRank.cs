using System;
using App.LiveBase;
using Fwk.Master;
using UnityEngine;

namespace App.Master
{
	[Serializable]
	public sealed class MasterLiveScoreRank : MasterDataModel<long>
	{
		[Header("ライブスコアランクのグループ")]
		[SerializeField]
		private int _group;

		[Header("ライブスコアランク")]
		[SerializeField]
		private LiveScoreRank _liveScoreRank;

		[Header("ライブスコア値")]
		[SerializeField]
		private int _requiredScore;

		public int Group => _group;

		public LiveScoreRank LiveScoreRank => _liveScoreRank;

		public int RequiredScore => _requiredScore;
	}
}
