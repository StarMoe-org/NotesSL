namespace App.LiveLogic
{
	public interface IReadOnlyLifeParameter
	{
		int CurrentLife { get; }

		int MaxLife { get; }
	}
}
