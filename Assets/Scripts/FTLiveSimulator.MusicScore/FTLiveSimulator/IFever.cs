namespace FTLiveSimulator
{
	public interface IFever
	{
		int Index { get; }

		IReadOnlyMusicScorePosition StartPosition { get; }

		IReadOnlyMusicScorePosition EndPosition { get; }
	}
}
