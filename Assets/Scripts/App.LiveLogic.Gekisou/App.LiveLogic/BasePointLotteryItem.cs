using System;

namespace App.LiveLogic
{
	public class BasePointLotteryItem : ILotteryItem, IComparable<BasePointLotteryItem>
	{
		public int Weight { get; private set; }

		public int Point { get; private set; }

		public BasePointLotteryItem(int weight, int point)
		{
			Weight = weight;
			Point = point;
		}

		public int CompareTo(BasePointLotteryItem other)
		{
			if (other != null)
			{
				return ((int)Point).CompareTo(other.Point);
			}
			return 1;
		}
	}
}
