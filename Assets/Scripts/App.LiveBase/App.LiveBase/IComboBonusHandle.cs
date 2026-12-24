namespace App.LiveBase
{
	public interface IComboBonusHandle
	{
		int AddComboBonus(int ownerId, int timeMs, float factor, bool isGekisouSkill = false);

		float GetComboBonusFactor(int factorId);

		void DisableComboBonus(int timeMs, int factorId, bool isGekisouSkill = false);
	}
}
