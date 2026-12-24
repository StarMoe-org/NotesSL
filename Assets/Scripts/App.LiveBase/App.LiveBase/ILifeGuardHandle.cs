namespace App.LiveBase
{
	public interface ILifeGuardHandle
	{
		int EnableGuard(int timeMs);

		void DisableGuard(int timeMs, int id);
	}
}
