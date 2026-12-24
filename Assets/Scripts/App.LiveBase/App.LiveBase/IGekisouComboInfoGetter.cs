namespace App.LiveBase
{
	public interface IGekisouComboInfoGetter
	{
		bool TryGetActiveComboInRange(int timeMs, out int comboInRange);
	}
}
