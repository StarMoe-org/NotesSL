namespace App.LiveBase
{
	public interface ILuckScoreBonusHandle
	{
		int AddLuckScoreBonus(int timeMs, int bonus);

		void DisableLuckScoreBonus(int timeMs, int factorId);
	}
}
