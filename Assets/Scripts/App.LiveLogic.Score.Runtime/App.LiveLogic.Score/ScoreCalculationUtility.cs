using System;

namespace App.LiveLogic.Score
{
	public static class ScoreCalculationUtility
	{
		public static int GetFrame(int ms)
		{
			if ((uint)ms >> 31 << 31 == 0)
			{
				int result;
				if ((float)Math.Ceiling((float)ms / 40f) == float.PositiveInfinity)
				{
					result = int.MinValue;
				}
				else
				{
					float num = (float)Math.Ceiling((float)ms / 40f);
					result = ((num == num) ? ((!(num < 2.1474836E+09f)) ? int.MaxValue : ((num > -2.1474836E+09f) ? ((int)num) : int.MinValue)) : 0);
				}
				return result;
			}
			return 0;
		}
	}
}
