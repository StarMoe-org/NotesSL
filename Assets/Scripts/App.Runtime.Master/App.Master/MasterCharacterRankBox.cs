using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Fwk.Master;
using ZLinq;
using ZLinq.Linq;

namespace App.Master
{
	[Serializable]
	public sealed class MasterCharacterRankBox : MasterDataModelBox<MasterCharacterRank, long>
	{
		private Dictionary<int, int> _bonusByRankCache = new Dictionary<int, int>();

		public static MasterCharacterRankBox Load()
		{
			return MasterDataModelBox<MasterCharacterRank, long>.Load<MasterCharacterRankBox>("MasterCharacterRank");
		}

		protected override void OnChange()
		{
			_bonusByRankCache.Clear();
		}

		public IReadOnlyDictionary<int, int> GetBonusByRank()
		{
			if (!_bonusByRankCache.AsValueEnumerable().Any())
			{
				ValueEnumerable<OrderBy<FromEnumerable<MasterCharacterRank>, MasterCharacterRank, int>, MasterCharacterRank> source = from x in this.AsValueEnumerable()
					orderby x.Rank
					select x;
				Func<MasterCharacterRank, int> keySelector = (MasterCharacterRank x) => x.Rank;
				_bonusByRankCache = source.ToDictionary(keySelector, (MasterCharacterRank x) => x.Bonus);
			}
			return _bonusByRankCache;
		}
	}
}
