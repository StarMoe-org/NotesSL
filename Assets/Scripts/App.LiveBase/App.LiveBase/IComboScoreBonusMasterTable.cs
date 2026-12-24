namespace App.LiveBase
{
	public interface IComboScoreBonusMasterTable
	{
		float GetCumulativeFactor(ComboBonusType type, int combo);
	}
}
