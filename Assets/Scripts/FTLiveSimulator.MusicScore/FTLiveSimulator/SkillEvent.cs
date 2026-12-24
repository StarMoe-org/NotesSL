namespace FTLiveSimulator
{
	public class SkillEvent : IReadOnlyLiveSkillEvent
	{
		private readonly MusicScorePosition _musicScorePosition;

		public int Index { get; }

		public IReadOnlyMusicScorePosition MusicScorePosition => _musicScorePosition;

		public SkillEvent(int index, MusicScorePosition musicScorePosition)
		{
			_musicScorePosition = musicScorePosition;
			Index = index;
		}
	}
}
