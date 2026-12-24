namespace FTLiveSimulator
{
	public interface INoteJudgementConverter
	{
		NoteSimulateJudgement ConvertJudgement(INoteSimulateJudgementResult liveNoteJudgement);
	}
}
