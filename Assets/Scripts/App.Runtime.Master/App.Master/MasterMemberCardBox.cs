using System;
using System.Collections.Generic;
using Fwk.Master;
using ZLinq;

namespace App.Master
{
	[Serializable]
	public sealed class MasterMemberCardBox : MasterDataModelBox<MasterMemberCard, long>
	{
		private static readonly IReadOnlyList<MasterMemberCard> EmptyCards = Array.Empty<MasterMemberCard>();

		private readonly Dictionary<(long CharacterId, CardRarity Rarity), IReadOnlyList<MasterMemberCard>> _cardsByCharacterAndRarityCache = new Dictionary<(long, CardRarity), IReadOnlyList<MasterMemberCard>>();

		private readonly Dictionary<long, IReadOnlyList<MasterMemberCard>> _cardsByCharacterIdCache = new Dictionary<long, IReadOnlyList<MasterMemberCard>>();

		public static MasterMemberCardBox Load()
		{
			return MasterDataModelBox<MasterMemberCard, long>.Load<MasterMemberCardBox>("MasterMemberCard");
		}

		protected override void OnChange()
		{
			_cardsByCharacterAndRarityCache.Clear();
			_cardsByCharacterIdCache.Clear();
		}

		public IReadOnlyList<MasterMemberCard> GetCardsByCharacterIdAndRarity(long characterId, CardRarity rarity)
		{
			(long, CardRarity) tuple = default;
			tuple = (characterId, rarity);
			IReadOnlyList<MasterMemberCard> readOnlyList;
			if (_cardsByCharacterAndRarityCache.TryGetValue(tuple, out IReadOnlyList<MasterMemberCard> value))
			{
				readOnlyList = value;
			}
			else
			{
				readOnlyList = BuildCards(characterId, rarity);
				_cardsByCharacterAndRarityCache.Add(tuple, readOnlyList);
			}
			return readOnlyList;
		}

		public MasterMemberCard? GetFirstCardByCharacterIdAndRarity(long characterId, CardRarity rarity)
		{
			IReadOnlyList<MasterMemberCard> cardsByCharacterIdAndRarity = GetCardsByCharacterIdAndRarity(characterId, rarity);
			if (cardsByCharacterIdAndRarity.Count >= 1)
			{
				return cardsByCharacterIdAndRarity[0];
			}
			return null;
		}

		private IReadOnlyList<MasterMemberCard> BuildCards(long characterId, CardRarity rarity)
		{
			List<MasterMemberCard> list = (from card in this.AsValueEnumerable()
				where card.CharacterID == characterId && card.Rarity == rarity
				orderby card.GetMasterID()
				select card).ToList();
			if (list.Count > 0)
			{
				return list;
			}
			return EmptyCards;
		}
	}
}
