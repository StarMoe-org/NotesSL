namespace App.LiveBase
{
	public interface IJustCountBonusHandle
	{
		int AddJustCountBonus(int timeMs, float bonus);

		void SubtractJustCountBonus(int timeMs, int bonusId);
	}
}
