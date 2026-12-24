using App.CardParameter;
using App.Master;

namespace App.Local
{
	public static class MasterMemoryMemberLevelExtensions
	{
		public static CardPower GetPowerBonus(this MasterMemoryMemberLevel level)
		{
			return CardPower.CreateInt(level.Performance, level.Technic, level.Visual);
		}
	}
}
