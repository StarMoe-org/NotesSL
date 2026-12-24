using System.Collections.Generic;
using App.LiveBase;
using FTLiveSimulator;

namespace App.LiveLogic.Gekisou
{
	public interface ILuckNoteConfig
	{
		IReadOnlyList<BasePointLotteryItem> GetBasePoints(NoteSimulateJudgement judgementType);

		IReadOnlyList<BasePointLotteryItem> GetHoldBasePoints();

		IReadOnlyList<LuckBonusLotteryItem> GetLuckBonuses(ChanceLotType lotType);
	}
}
