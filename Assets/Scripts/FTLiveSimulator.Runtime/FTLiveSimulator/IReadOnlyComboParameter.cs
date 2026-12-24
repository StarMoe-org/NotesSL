namespace FTLiveSimulator
{
	public interface IReadOnlyComboParameter
	{
		int CurrentCombo { get; }

		int MaxCombo { get; }

		bool IsAllPerfect { get; }

		bool IsFullCombo { get; }
	}
}
