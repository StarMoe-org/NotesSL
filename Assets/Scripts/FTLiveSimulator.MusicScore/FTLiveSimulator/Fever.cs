namespace FTLiveSimulator
{
	public class Fever : IFever
	{
		public int Index { get; }

		public IReadOnlyMusicScorePosition StartPosition { get; }

		public IReadOnlyMusicScorePosition EndPosition { get; }

		public Fever(int index, IReadOnlyMusicScorePosition startPosition, IReadOnlyMusicScorePosition endPosition)
		{
			Index = index;
			StartPosition = startPosition;
			EndPosition = endPosition;
		}
	}
}
