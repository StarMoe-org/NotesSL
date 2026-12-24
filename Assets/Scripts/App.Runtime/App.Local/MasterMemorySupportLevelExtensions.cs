using App.CardParameter;
using App.Master;

namespace App.Local
{
	public static class MasterMemorySupportLevelExtensions
	{
		public static CardPower GetPowerBonus(this MasterMemorySupportLevel level)
		{
			return CardPower.CreateInt(level.Performance, level.Technic, level.Visual);
		}
	}
}
