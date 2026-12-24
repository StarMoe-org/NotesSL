namespace App.LiveBase
{
	public interface ILifeDamageHandle
	{
		void Damage(int timeMs, int amount, bool safety);
	}
}
