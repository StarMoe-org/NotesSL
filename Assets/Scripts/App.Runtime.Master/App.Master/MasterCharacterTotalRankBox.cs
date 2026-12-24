using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Fwk.Master;
using ZLinq;
using ZLinq.Linq;

namespace App.Master
{
	[Serializable]
	public sealed class MasterCharacterTotalRankBox : MasterDataModelBox<MasterCharacterTotalRank, long>
	{
		private Dictionary<int, int> _bonusByRankCache = new Dictionary<int, int>();

		public static MasterCharacterTotalRankBox Load()
		{
			return MasterDataModelBox<MasterCharacterTotalRank, long>.Load<MasterCharacterTotalRankBox>("MasterCharacterTotalRank");
		}

		protected override void OnChange()
		{
			_bonusByRankCache.Clear();
		}

		public IReadOnlyDictionary<int, int> GetBonusByRank()
		{
			if (!_bonusByRankCache.AsValueEnumerable().Any())
			{
				ValueEnumerable<OrderBy<FromEnumerable<MasterCharacterTotalRank>, MasterCharacterTotalRank, int>, MasterCharacterTotalRank> source = from x in this.AsValueEnumerable()
					orderby x.TotalRank
					select x;
				Func<MasterCharacterTotalRank, int> keySelector = (MasterCharacterTotalRank x) => x.TotalRank;
				_bonusByRankCache = source.ToDictionary(keySelector, (MasterCharacterTotalRank x) => x.Bonus);
			}
			return _bonusByRankCache;
		}
	}
}
