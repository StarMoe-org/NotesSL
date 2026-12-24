using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using App.LiveBase;
using App.LiveLogic;
using App.LiveLogic.Gekisou;
using App.Master;
using FTLiveSimulator;
using Fwk.Generic;
using ZLinq;
using ZLinq.Linq;

namespace App.Live.Luck
{
	public static class LuckGekisouConfigCreator
	{
		public static ILuckNoteConfig Create()
		{
			return new LuckNoteMasterConfig(CreateDictionary(SingletonBase<MasterLoader>.Instance.Get<MasterLiveGekisouLuckBasePointBox>()), CreateDictionary(SingletonBase<MasterLoader>.Instance.Get<MasterLiveGekisouLuckBonusLotBox>()));
		}

		private static Dictionary<(NoteCategory, NoteSimulateJudgement), BasePointLotteryItem[]> CreateDictionary(IEnumerable<MasterLiveGekisouLuckBasePoint> basePoint)
		{
			ValueEnumerable<GroupBy<Where<FromEnumerable<MasterLiveGekisouLuckBasePoint>, MasterLiveGekisouLuckBasePoint>, MasterLiveGekisouLuckBasePoint, (NoteCategory, NoteSimulateJudgement)>, IGrouping<(NoteCategory, NoteSimulateJudgement), MasterLiveGekisouLuckBasePoint>> source = from x in basePoint.AsValueEnumerable()
				where x.Weight > 0
				group x by x.Key;
			Func<IGrouping<(NoteCategory, NoteSimulateJudgement), MasterLiveGekisouLuckBasePoint>, (NoteCategory, NoteSimulateJudgement)> keySelector = (IGrouping<(NoteCategory, NoteSimulateJudgement), MasterLiveGekisouLuckBasePoint> x) => x.Key;
			return source.ToDictionary(keySelector, (IGrouping<(NoteCategory, NoteSimulateJudgement), MasterLiveGekisouLuckBasePoint> x) => (from y in x.AsValueEnumerable()
				select Convert(y).Value).ToArray());
		}

		private static Dictionary<ChanceLotType, LuckBonusLotteryItem[]> CreateDictionary(IEnumerable<MasterLiveGekisouLuckBonusLot> luckBonus)
		{
			ValueEnumerable<GroupBy<Where<FromEnumerable<MasterLiveGekisouLuckBonusLot>, MasterLiveGekisouLuckBonusLot>, MasterLiveGekisouLuckBonusLot, ChanceLotType>, IGrouping<ChanceLotType, MasterLiveGekisouLuckBonusLot>> source = from x in luckBonus.AsValueEnumerable()
				where x.Weight > 0
				group x by x.Key;
			Func<IGrouping<ChanceLotType, MasterLiveGekisouLuckBonusLot>, ChanceLotType> keySelector = (IGrouping<ChanceLotType, MasterLiveGekisouLuckBonusLot> x) => x.Key;
			return source.ToDictionary(keySelector, (IGrouping<ChanceLotType, MasterLiveGekisouLuckBonusLot> x) => (from y in x.AsValueEnumerable()
				select Convert(y).Value).ToArray());
		}

		private static KeyValuePair<(NoteCategory, NoteSimulateJudgement), BasePointLotteryItem> Convert(MasterLiveGekisouLuckBasePoint basePoint)
		{
			NoteCategory noteCategory = basePoint.NoteCategory;
			NoteSimulateJudgement noteSimulateJudgement = basePoint.NoteSimulateJudgement;
			(NoteCategory, NoteSimulateJudgement) tuple = default;
			tuple = (noteCategory, noteSimulateJudgement);
			BasePointLotteryItem value = new BasePointLotteryItem(basePoint.Weight, basePoint.BasePoint);
			KeyValuePair<(NoteCategory, NoteSimulateJudgement), BasePointLotteryItem> keyValuePair = default;
			return new KeyValuePair<(NoteCategory, NoteSimulateJudgement), BasePointLotteryItem>(tuple, value);
		}

		private static KeyValuePair<ChanceLotType, LuckBonusLotteryItem> Convert(MasterLiveGekisouLuckBonusLot master)
		{
			ChanceLotType chanceLotType = master.ChanceLotType;
			LuckBonusLotteryItem value = new LuckBonusLotteryItem(bonus: master.LotResult, weight: master.Weight);
			KeyValuePair<ChanceLotType, LuckBonusLotteryItem> keyValuePair = default;
			return new KeyValuePair<ChanceLotType, LuckBonusLotteryItem>(chanceLotType, value);
		}
	}
}
