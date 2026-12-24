namespace FTLiveSimulator
{
	public interface IJudgementTimingParameter
	{
		IJudgementTimingUnit[] JudgementTimingSortedUnits { get; }

		int AfterMaxTimeMs { get; }
	}
}
