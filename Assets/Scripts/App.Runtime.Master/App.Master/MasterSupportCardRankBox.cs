using System;
using System.Collections.Generic;
using Fwk.Master;
using ZLinq;

namespace App.Master
{
	[Serializable]
	public sealed class MasterSupportCardRankBox : MasterDataModelBox<MasterSupportCardRank, long>
	{
		private Dictionary<(int group, int rank), MasterSupportCardRank> _cardRankByGroupAndRank = new Dictionary<(int, int), MasterSupportCardRank>();

		private Dictionary<int, MasterSupportCardRank> _maxCardRankByGroup = new Dictionary<int, MasterSupportCardRank>();

		public static MasterSupportCardRankBox Load()
		{
			return MasterDataModelBox<MasterSupportCardRank, long>.Load<MasterSupportCardRankBox>("MasterSupportCardRank");
		}

		protected override void OnChange()
		{
			_cardRankByGroupAndRank.Clear();
			_maxCardRankByGroup.Clear();
		}

		public MasterSupportCardRank GetByGroupAndRank(int group, int rank)
		{
			int group2 = group;
			int rank2 = rank;
			Dictionary<(int, int), MasterSupportCardRank> cardRankByGroupAndRank = _cardRankByGroupAndRank;
			(int, int) tuple = default;
			MasterSupportCardRank masterSupportCardRank;
			if (cardRankByGroupAndRank.TryGetValue((group, rank), out var value))
			{
				masterSupportCardRank = value;
			}
			else
			{
				masterSupportCardRank = this.AsValueEnumerable().FirstOrDefault((MasterSupportCardRank x) => x.Group == group2 && x.Rank == rank2);
				int item = group2;
				int item2 = rank2;
				Dictionary<(int, int), MasterSupportCardRank> cardRankByGroupAndRank2 = _cardRankByGroupAndRank;
				(int, int) tuple2 = default;
				cardRankByGroupAndRank2.Add((item, item2), masterSupportCardRank);
			}
			return masterSupportCardRank;
		}
	}
}
