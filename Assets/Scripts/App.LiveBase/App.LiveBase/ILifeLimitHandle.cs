namespace App.LiveBase
{
	public interface ILifeLimitHandle
	{
		int AddLifeLimit(int timeMs, int limit);

		void SubtractLifeLimit(int timeMs, int factorId);
	}
}
