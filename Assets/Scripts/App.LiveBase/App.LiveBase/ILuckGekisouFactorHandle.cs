namespace App.LiveBase
{
	public interface ILuckGekisouFactorHandle
	{
		int AddLuckLotProbabilityUp(int timeMs, float factor);

		void SubtractLuckLotProbabilityUp(int timeMs, int factorId);

		int AddLuckGaugeUp(int timeMs, float factor);

		void SubtractLuckGaugeUp(int timeMs, int factorId);
	}
}
