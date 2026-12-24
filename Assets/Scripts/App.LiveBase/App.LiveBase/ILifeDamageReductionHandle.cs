namespace App.LiveBase
{
	public interface ILifeDamageReductionHandle
	{
		int EnableDamageReduction(int timeMs, int reductionBP);

		void DisableDamageReduction(int timeMs, int id);
	}
}
