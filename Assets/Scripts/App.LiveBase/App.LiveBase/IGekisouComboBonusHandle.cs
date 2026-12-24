namespace App.LiveBase
{
	public interface IGekisouComboBonusHandle
	{
		int AddGekisouComboBonus(int timeMs, float bonus);

		void SubtractGekisouComboBonus(int timeMs, int bonusId);
	}
}
