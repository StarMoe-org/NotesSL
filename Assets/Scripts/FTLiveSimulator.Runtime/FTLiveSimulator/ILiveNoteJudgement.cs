using System.Collections.Generic;

namespace FTLiveSimulator
{
	public interface ILiveNoteJudgement
	{
		INote Note { get; }

		NoteJudgementType NoteJudgementType { get; }

		bool NeedsPressEnterClaim { get; }

		bool IsJudgement(ILiveSimulateFrameResult frameResult, LiveSimulateInputUnit targetInputUnit, LiveSimulateFlickInputUnit flickInputUnit, int inputMusicTimeMs, ILiveSimulateAutoInput autoInput);

		INoteSimulateJudgementResult UpdateJudgement(ILiveSimulateAutoInput autoInput);

		void SetEffectiveTimingDictionary(IReadOnlyDictionary<NoteJudgementType, IJudgementTimingParameter> dict);
	}
}
