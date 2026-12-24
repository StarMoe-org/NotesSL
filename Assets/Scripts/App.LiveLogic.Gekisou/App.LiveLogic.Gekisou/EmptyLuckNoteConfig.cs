using System;
using System.Collections.Generic;
using App.LiveBase;
using FTLiveSimulator;

namespace App.LiveLogic.Gekisou
{
	public class EmptyLuckNoteConfig : ILuckNoteConfig
	{
		private BasePointLotteryItem[] _basePointLotteryItems = Array.Empty<BasePointLotteryItem>();

		private LuckBonusLotteryItem[] _luckBonusLotteryItems = Array.Empty<LuckBonusLotteryItem>();

		public IReadOnlyList<BasePointLotteryItem> GetBasePoints(NoteSimulateJudgement judgementType)
		{
			return _basePointLotteryItems;
		}

		public IReadOnlyList<BasePointLotteryItem> GetHoldBasePoints()
		{
			return _basePointLotteryItems;
		}

		public IReadOnlyList<LuckBonusLotteryItem> GetLuckBonuses(ChanceLotType lotType)
		{
			return _luckBonusLotteryItems;
		}
	}
}
