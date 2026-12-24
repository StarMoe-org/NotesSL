namespace FTLiveSimulator
{
	public interface IReadOnlyLiveSkillEvent
	{
		int Index { get; }

		IReadOnlyMusicScorePosition MusicScorePosition { get; }
	}
}
