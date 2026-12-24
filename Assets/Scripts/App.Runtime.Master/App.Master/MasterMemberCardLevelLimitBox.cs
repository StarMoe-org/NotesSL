using System;
using System.Collections.Generic;
using Fwk.Master;
using ZLinq;

namespace App.Master
{
	[Serializable]
	public sealed class MasterMemberCardLevelLimitBox : MasterDataModelBox<MasterMemberCardLevelLimit, long>
	{
		private Dictionary<(CardRarity, int awakeCount), MasterMemberCardLevelLimit> _cardLevelLimitByRarityAndAwakeCount = new Dictionary<(CardRarity, int), MasterMemberCardLevelLimit>();

		private Dictionary<CardRarity, MasterMemberCardLevelLimit> _maxCardLevelLimitByRarity = new Dictionary<CardRarity, MasterMemberCardLevelLimit>();

		public static MasterMemberCardLevelLimitBox Load()
		{
			return MasterDataModelBox<MasterMemberCardLevelLimit, long>.Load<MasterMemberCardLevelLimitBox>("MasterMemberCardLevelLimit");
		}

		protected override void OnChange()
		{
			_cardLevelLimitByRarityAndAwakeCount.Clear();
			_maxCardLevelLimitByRarity.Clear();
		}

		public MasterMemberCardLevelLimit GetByRarityAndAwakeCount(CardRarity rarity, int awakeCount)
		{
			CardRarity rarity2 = rarity;
			int awakeCount2 = awakeCount;
			Dictionary<(CardRarity, int), MasterMemberCardLevelLimit> cardLevelLimitByRarityAndAwakeCount = _cardLevelLimitByRarityAndAwakeCount;
			(CardRarity, int) tuple = default;
			MasterMemberCardLevelLimit masterMemberCardLevelLimit;
			if (cardLevelLimitByRarityAndAwakeCount.TryGetValue((rarity, awakeCount), out var value))
			{
				masterMemberCardLevelLimit = value;
			}
			else
			{
				masterMemberCardLevelLimit = this.AsValueEnumerable().FirstOrDefault((MasterMemberCardLevelLimit x) => x.Rarity == rarity2 && x.AwakeCount == awakeCount2);
				CardRarity item = rarity2;
				int item2 = awakeCount2;
				Dictionary<(CardRarity, int), MasterMemberCardLevelLimit> cardLevelLimitByRarityAndAwakeCount2 = _cardLevelLimitByRarityAndAwakeCount;
				(CardRarity, int) tuple2 = default;
				cardLevelLimitByRarityAndAwakeCount2.Add((item, item2), masterMemberCardLevelLimit);
			}
			return masterMemberCardLevelLimit;
		}
	}
}
