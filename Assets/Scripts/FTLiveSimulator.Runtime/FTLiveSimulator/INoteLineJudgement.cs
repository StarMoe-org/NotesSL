namespace FTLiveSimulator
{
	public interface INoteLineJudgement
	{
		void UpdateJudgement(ILiveSimulateFrameResult frameResult, ILiveSimulateInput input, IReadOnlyMusicScorePosition currentPosition);
	}
}
