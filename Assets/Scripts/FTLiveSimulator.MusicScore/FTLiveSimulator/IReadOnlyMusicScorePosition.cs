namespace FTLiveSimulator
{
	public interface IReadOnlyMusicScorePosition
	{
		int Bar { get; }

		int Rhythm { get; }

		int RhythmicUnit { get; }

		float BarProgress { get; }

		int TimeMs { get; }
	}
}
