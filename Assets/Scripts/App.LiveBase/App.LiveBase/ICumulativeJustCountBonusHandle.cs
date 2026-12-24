namespace App.LiveBase
{
	public interface ICumulativeJustCountBonusHandle
	{
		int AddCumulativeJustCountBonus(int unitCount, int effectValue, int maxCumulativeCount, int maxEffectValue);

		void DisableCumulativeJustCountBonus(int finishTimeMs, int ruleId);
	}
}
