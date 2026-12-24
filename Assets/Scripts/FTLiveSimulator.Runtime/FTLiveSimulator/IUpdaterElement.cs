namespace FTLiveSimulator
{
	public interface IUpdaterElement
	{
		int UpdatePriority { get; }

		void Update(IReadOnlyMusicScorePosition currentFrameMusicScorePosition, ILiveSimulateInput input);
	}
}
