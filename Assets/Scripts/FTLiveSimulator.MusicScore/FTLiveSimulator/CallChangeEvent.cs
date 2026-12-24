namespace FTLiveSimulator
{
	public class CallChangeEvent
	{
		private readonly MusicScorePosition _musicScorePosition;

		public int Bar => ((IReadOnlyMusicScorePosition)_musicScorePosition).Bar;

		public IReadOnlyMusicScorePosition MusicScorePosition => _musicScorePosition;

		public float[] Rhythms { get; private set; }

		public CallChangeEvent(MusicScorePosition position, float[] rhythms)
		{
			_musicScorePosition = position;
			Rhythms = rhythms;
		}
	}
}
