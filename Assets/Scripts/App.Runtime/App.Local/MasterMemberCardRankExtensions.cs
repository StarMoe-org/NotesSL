using System;
using App.CardParameter;
using App.Master;

namespace App.Local
{
	public static class MasterMemberCardRankExtensions
	{
		public static CardPower CalcPowerBonus(this MasterMemberCardRank cardRank, int performancePowerMax, int technicPowerMax, int visualPowerMax)
		{
			float num = (float)Math.Floor((float)(cardRank.PerformanceRate * performancePowerMax) / 10000f);
			float num2 = (float)Math.Floor((float)(cardRank.TechnicRate * technicPowerMax) / 10000f);
			float num3 = (float)Math.Floor((float)(cardRank.VisualRate * visualPowerMax) / 10000f);
			int performance;
			if (num == float.PositiveInfinity)
			{
				performance = int.MinValue;
			}
			else
			{
				float num4 = num;
				performance = ((num4 == num4) ? ((!(num4 < 2.1474836E+09f)) ? int.MaxValue : ((num4 > -2.1474836E+09f) ? ((int)num4) : int.MinValue)) : 0);
			}
			int technique;
			if (num2 == float.PositiveInfinity)
			{
				technique = int.MinValue;
			}
			else
			{
				float num5 = num2;
				technique = ((num5 == num5) ? ((!(num5 < 2.1474836E+09f)) ? int.MaxValue : ((num5 > -2.1474836E+09f) ? ((int)num5) : int.MinValue)) : 0);
			}
			int visual;
			if (num3 == float.PositiveInfinity)
			{
				visual = int.MinValue;
			}
			else
			{
				float num6 = num3;
				visual = ((num6 == num6) ? ((!(num6 < 2.1474836E+09f)) ? int.MaxValue : ((num6 > -2.1474836E+09f) ? ((int)num6) : int.MinValue)) : 0);
			}
			return CardPower.CreateInt(performance, technique, visual);
		}
	}
}
