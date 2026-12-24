namespace App.LiveBase
{
	public interface ILifeRecoveryHandle
	{
		void Recovery(int timeMs, int amount, bool allowOverHeal);
	}
}
