using System;
using System.Collections.Generic;
using App.CardParameter;
using App.Local;
using App.Master;
using App.UI;
using Fwk.Generic;
using JetBrains.Annotations;
using ZLinq;
using ZLinq.Linq;

namespace App
{
	public static class SingletonCardParameterCalculator
	{
		private static CardParameterCalculator _instance;

		private static IMemberCardData[] _members = new IMemberCardData[5];

		private static ISupportCardData[] _supports = new ISupportCardData[5];

		private static IPlayerBonusData[] _playerBonuses = new IPlayerBonusData[5];

		public static CardParameterCalculator Instance => _instance;

		public static void Initialize(MasterLoader masterLoader)
		{
			MasterParameter parameter = masterLoader.GetParameter("music_type_base_bonus_rate");
			MasterParameter parameter2 = masterLoader.GetParameter("music_tag_base_bonus_rate");
			MasterParameter parameter3 = masterLoader.GetParameter("type_link_base_bonus_rate");
			long bpMusicTypeBonusBase = long.Parse(parameter.Value);
			long bpMusicTagBonusBase = long.Parse(parameter2.Value);
			long bpTypeLinkBonusBase = long.Parse(parameter3.Value);
			IReadOnlyDictionary<int, int> bonusByRank = masterLoader.Get<MasterCharacterRankBox>().GetBonusByRank();
			IReadOnlyDictionary<int, int> bonusByRank2 = masterLoader.Get<MasterCharacterTotalRankBox>().GetBonusByRank();
			Dictionary<int, IReadOnlyDictionary<int, IMemberRankBonus>> dictionary = new Dictionary<int, IReadOnlyDictionary<int, IMemberRankBonus>>();
			ValueEnumerable<FromEnumerable<long>, long> valueEnumerable = masterLoader.GetAllMemberCardRankIDs().AsValueEnumerable();
			ValueEnumerator<FromEnumerable<long>, long> enumerator = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable);
			using (FromEnumerable<long> fromEnumerable = valueEnumerable.Enumerator)
			{
				long current;
				while (fromEnumerable.TryGetNext(out current))
				{
					MasterMemberCardRank memberCardRank = masterLoader.GetMemberCardRank(current);
					int key = memberCardRank.Group;
					if (!dictionary.ContainsKey(key))
					{
						dictionary[key] = new Dictionary<int, IMemberRankBonus>();
					}
					((Dictionary<int, IMemberRankBonus>)dictionary[key])[memberCardRank.Rank] = memberCardRank;
				}
			}
			Dictionary<int, IReadOnlyDictionary<int, int>> dictionary2 = new Dictionary<int, IReadOnlyDictionary<int, int>>();
			ValueEnumerable<FromEnumerable<long>, long> valueEnumerable2 = masterLoader.GetAllSupportCardRankIDs().AsValueEnumerable();
			ValueEnumerator<FromEnumerable<long>, long> enumerator2 = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable2);
			using (FromEnumerable<long> fromEnumerable2 = valueEnumerable2.Enumerator)
			{
				long current2;
				while (fromEnumerable2.TryGetNext(out current2))
				{
					MasterSupportCardRank supportCardRank = masterLoader.GetSupportCardRank(current2);
					int key2 = supportCardRank.Group;
					if (!dictionary2.ContainsKey(key2))
					{
						dictionary2[key2] = new Dictionary<int, int>();
					}
					((Dictionary<int, int>)dictionary2[key2])[supportCardRank.Rank] = supportCardRank.CardTypeLinkBonusRate;
				}
			}
			Initialize(bpMusicTypeBonusBase, bpMusicTagBonusBase, bpTypeLinkBonusBase, bonusByRank, bonusByRank2, dictionary, dictionary2);
		}

		public static void Initialize(long bpMusicTypeBonusBase, long bpMusicTagBonusBase, long bpTypeLinkBonusBase, IReadOnlyDictionary<int, int> charaRankSortedBonusByRank, IReadOnlyDictionary<int, int> charaTotalRankSortedBonusByRank, IReadOnlyDictionary<int, IReadOnlyDictionary<int, IMemberRankBonus>> memberRankBonusDictionary, IReadOnlyDictionary<int, IReadOnlyDictionary<int, int>> supportRankBonusDictionary)
		{
			if (_instance == null)
			{
				_instance = new CardParameterCalculator(bpMusicTypeBonusBase, bpMusicTagBonusBase, bpTypeLinkBonusBase, charaRankSortedBonusByRank, charaTotalRankSortedBonusByRank, memberRankBonusDictionary, supportRankBonusDictionary);
			}
		}

		public static void Release()
		{
			_instance = null;
			_members = new IMemberCardData[5];
			_supports = new ISupportCardData[5];
			_playerBonuses = new IPlayerBonusData[5];
		}
	}
}
