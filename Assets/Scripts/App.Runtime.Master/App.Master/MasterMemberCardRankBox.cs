using System;
using System.Collections.Generic;
using Fwk.Master;
using ZLinq;

namespace App.Master
{
	[Serializable]
	public sealed class MasterMemberCardRankBox : MasterDataModelBox<MasterMemberCardRank, long>
	{
		private Dictionary<(int group, int rank), MasterMemberCardRank> _cardRankByGroupAndRank = new Dictionary<(int, int), MasterMemberCardRank>();

		private Dictionary<int, MasterMemberCardRank> _maxRankByGroup = new Dictionary<int, MasterMemberCardRank>();

		public static MasterMemberCardRankBox Load()
		{
			return MasterDataModelBox<MasterMemberCardRank, long>.Load<MasterMemberCardRankBox>("MasterMemberCardRank");
		}

		protected override void OnChange()
		{
			_cardRankByGroupAndRank.Clear();
			_maxRankByGroup.Clear();
		}

		public MasterMemberCardRank GetByGroupAndRank(int group, int rank)
		{
			int group2 = group;
			int rank2 = rank;
			Dictionary<(int, int), MasterMemberCardRank> cardRankByGroupAndRank = _cardRankByGroupAndRank;
			(int, int) tuple = default;
			MasterMemberCardRank masterMemberCardRank;
			if (cardRankByGroupAndRank.TryGetValue((group, rank), out var value))
			{
				masterMemberCardRank = value;
			}
			else
			{
				masterMemberCardRank = this.AsValueEnumerable().FirstOrDefault((MasterMemberCardRank x) => x.Group == group2 && x.Rank == rank2);
				int item = group2;
				int item2 = rank2;
				Dictionary<(int, int), MasterMemberCardRank> cardRankByGroupAndRank2 = _cardRankByGroupAndRank;
				(int, int) tuple2 = default;
				cardRankByGroupAndRank2.Add((item, item2), masterMemberCardRank);
			}
			return masterMemberCardRank;
		}
	}
}
