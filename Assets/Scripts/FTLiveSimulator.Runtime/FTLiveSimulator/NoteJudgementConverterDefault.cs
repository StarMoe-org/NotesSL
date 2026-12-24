namespace FTLiveSimulator
{
	public class NoteJudgementConverterDefault : INoteJudgementConverter
	{
		public NoteSimulateJudgement ConvertJudgement(INoteSimulateJudgementResult liveNoteJudgement)
		{
			return liveNoteJudgement.Judgement;
		}
	}
}
