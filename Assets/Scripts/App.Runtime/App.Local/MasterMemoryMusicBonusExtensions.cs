using App.CardParameter;
using App.Master;

namespace App.Local
{
	public static class MasterMemoryMusicBonusExtensions
	{
		public static CardPower GetPowerBonus(this MasterMemoryMusicBonus bonus)
		{
			return CardPower.CreateInt(bonus.Performance, bonus.Technic, bonus.Visual);
		}
	}
}
