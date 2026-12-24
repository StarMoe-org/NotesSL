using System.Collections.Generic;
using App.LiveLogic;
using App.Master;
using Fwk.Generic;
using ZLinq;
using ZLinq.Linq;

namespace App.Live
{
	public class LiveDialogueDataCreator
	{
		public static IReadOnlyList<MasterLiveDialogueCommon> CreateCommonVoices(IReadOnlyList<IMemberData> selfMembers)
		{
			List<MasterLiveDialogueCommon> list = new List<MasterLiveDialogueCommon>(5);
			MasterLoader instance = SingletonBase<MasterLoader>.Instance;
			ValueEnumerable<FromEnumerable<long>, long> valueEnumerable = instance.GetAllLiveDialogueCommonIDs().AsValueEnumerable();
			ValueEnumerator<FromEnumerable<long>, long> enumerator = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable);
			using FromEnumerable<long> fromEnumerable = valueEnumerable.Enumerator;
			long current;
			while (fromEnumerable.TryGetNext(out current))
			{
				MasterLiveDialogueCommon liveDialogueCommon = instance.GetLiveDialogueCommon(current);
				long characterId = liveDialogueCommon.CharacterID;
				if (selfMembers.AsValueEnumerable().Any((IMemberData m) => m.CharacterID == characterId))
				{
					list.Add(liveDialogueCommon);
				}
			}
			return list;
		}

		public static IReadOnlyList<MasterLiveDialogueFixedPair> CreateFixedVoices(IReadOnlyList<IMemberData> selfMembers)
		{
			List<MasterLiveDialogueFixedPair> list = new List<MasterLiveDialogueFixedPair>(5);
			MasterLoader instance = SingletonBase<MasterLoader>.Instance;
			ValueEnumerable<FromEnumerable<long>, long> valueEnumerable = instance.GetAllLiveDialogueFixedPairIDs().AsValueEnumerable();
			ValueEnumerator<FromEnumerable<long>, long> enumerator = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable);
			using FromEnumerable<long> fromEnumerable = valueEnumerable.Enumerator;
			long current;
			while (fromEnumerable.TryGetNext(out current))
			{
				MasterLiveDialogueFixedPair liveDialogueFixedPair = instance.GetLiveDialogueFixedPair(current);
				long characterId = liveDialogueFixedPair.CharacterID01;
				long characterId2 = liveDialogueFixedPair.CharacterID02;
				if (selfMembers.AsValueEnumerable().Any((IMemberData m) => m.CharacterID == characterId) && selfMembers.AsValueEnumerable().Any((IMemberData m) => m.CharacterID == characterId2))
				{
					list.Add(liveDialogueFixedPair);
				}
			}
			return list;
		}
	}
}
