using App.CardParameter;
using App.Master;

namespace App.Local
{
	public static class MasterSupportCardLevelExtensions
	{
		public static CardPower CalcPower(this MasterSupportCardLevel cardLevel, int performancePowerMax, int technicPowerMax, int visualPowerMax)
		{
			int performanceRate = cardLevel.PerformanceRate;
			int technicRate = cardLevel.TechnicRate;
			return CardPower.CreateBP((long)performanceRate * (long)performancePowerMax / 10000L, (long)technicRate * (long)technicPowerMax / 10000L, (long)cardLevel.VisualRate * (long)visualPowerMax / 10000L);
		}
	}
}
