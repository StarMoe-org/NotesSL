namespace FTLiveSimulator
{
	public class NoteJudgementDiffMsConverterDefault : INoteJudgementDiffMsConverter
	{
		public int ConvertJudgementDiff(NoteSimulateJudgement liveNoteJudgement, int diffMs)
		{
			return diffMs;
		}
	}
}
