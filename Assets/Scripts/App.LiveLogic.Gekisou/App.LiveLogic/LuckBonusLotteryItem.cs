using System;
using App.LiveBase;

namespace App.LiveLogic
{
	public class LuckBonusLotteryItem : ILotteryItem, IComparable<LuckBonusLotteryItem>
	{
		public int Weight { get; private set; }

		public ChanceNoteLotResult Bonus { get; private set; }

		public LuckBonusLotteryItem(int weight, ChanceNoteLotResult bonus)
		{
			Weight = weight;
			Bonus = bonus;
		}

		public int CompareTo(LuckBonusLotteryItem other)
		{
			if (other != null)
			{
				ChanceNoteLotResult chanceNoteLotResult = other.Bonus;
				return Bonus.CompareTo(chanceNoteLotResult);
			}
			return 1;
		}
	}
}
