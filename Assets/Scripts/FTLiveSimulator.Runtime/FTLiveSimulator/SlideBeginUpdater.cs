using System.Collections.Generic;

namespace FTLiveSimulator
{
	public class SlideBeginUpdater : UpdaterBase
	{
		public SlideBeginUpdater(INote slideBeginNote, NoteSimulateResult noteSimulateResult, IReadOnlyDictionary<NoteJudgementType, IJudgementTimingParameter> judgementParameterDictionary, INoteBeforePlayingTimeGetter noteBeforePlayingTimeGetter, IJudgementAreaOffsetProvider offsetProvider, IInputTimingProvider inputTimingProvider)
			: base(slideBeginNote, noteSimulateResult, judgementParameterDictionary, noteBeforePlayingTimeGetter, offsetProvider, inputTimingProvider)
		{
		}

		protected override bool IsJudgementDerivation(ILiveSimulateFrameResult frameResult, LiveSimulateInputUnit targetInputUnit, LiveSimulateFlickInputUnit flickInputUnit, int inputMusicTimeMs, ILiveSimulateAutoInput autoInput, out int judgementTimeMs)
		{
			NoteSimulateResult noteSimulateResult = _noteSimulateResult;
			judgementTimeMs = inputMusicTimeMs;
			return NoteJudgementLogic.IsJudgementNormalNote(targetInputUnit, noteSimulateResult);
		}
	}
}
