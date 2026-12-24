namespace App.LiveBase
{
	public interface ILuckMinimumResultHandle
	{
		int EnableMinimumResult(int timeMs, ChanceNoteLotResult minimumResult, int effectLimitCount);

		void DisableMinimumResult(int timeMs, int id);

		bool IsMinimumResultActive(int id);

		int GetLastConsumedTimeMs(int id)
		{
			return -1;
		}
	}
}
