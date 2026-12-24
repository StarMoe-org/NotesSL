using System.Collections.Generic;
using App.LiveBase;
using App.LiveLogic;
using App.LiveLogic.Gekisou;
using FTLiveSimulator;

namespace App.Live
{
	public class LuckNoteMasterConfig : ILuckNoteConfig
	{
		private readonly Dictionary<(NoteCategory, NoteSimulateJudgement), BasePointLotteryItem[]> _basePointLotteryItems;

		private readonly Dictionary<ChanceLotType, LuckBonusLotteryItem[]> _luckBonusLotteryItems;

		public LuckNoteMasterConfig(Dictionary<(NoteCategory, NoteSimulateJudgement), BasePointLotteryItem[]> basePoint, Dictionary<ChanceLotType, LuckBonusLotteryItem[]> luckBonus)
		{
			_basePointLotteryItems = basePoint;
			_luckBonusLotteryItems = luckBonus;
		}

		public IReadOnlyList<BasePointLotteryItem> GetBasePoints(NoteSimulateJudgement judgementType)
		{
			Dictionary<(NoteCategory, NoteSimulateJudgement), BasePointLotteryItem[]> basePointLotteryItems = _basePointLotteryItems;
			(NoteCategory, NoteSimulateJudgement) tuple = default;
			return basePointLotteryItems[(NoteCategory.Normal, judgementType)];
		}

		public IReadOnlyList<BasePointLotteryItem> GetHoldBasePoints()
		{
			Dictionary<(NoteCategory, NoteSimulateJudgement), BasePointLotteryItem[]> basePointLotteryItems = _basePointLotteryItems;
			(NoteCategory, NoteSimulateJudgement) tuple = default;
			return basePointLotteryItems[(NoteCategory.Hold, NoteSimulateJudgement.Perfect)];
		}

		public IReadOnlyList<LuckBonusLotteryItem> GetLuckBonuses(ChanceLotType lotType)
		{
			return _luckBonusLotteryItems[lotType];
		}
	}
}
