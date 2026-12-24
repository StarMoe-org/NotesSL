using System.Collections.Generic;

namespace FTLiveSimulator
{
	public class SlideEndUpdater : UpdaterBase
	{
		public SlideEndUpdater(ILineEndNote slideEndNote, NoteSimulateResult noteSimulateResult, IReadOnlyDictionary<NoteJudgementType, IJudgementTimingParameter> judgementParameterDictionary, INoteBeforePlayingTimeGetter noteBeforePlayingTimeGetter, IJudgementAreaOffsetProvider offsetProvider, IInputTimingProvider inputTimingProvider)
			: base(slideEndNote, noteSimulateResult, judgementParameterDictionary, noteBeforePlayingTimeGetter, offsetProvider, inputTimingProvider)
		{
		}

		protected override bool IsJudgementDerivation(ILiveSimulateFrameResult frameResult, LiveSimulateInputUnit targetInputUnit, LiveSimulateFlickInputUnit flickInputUnit, int inputMusicTimeMs, ILiveSimulateAutoInput autoInput, out int judgementTimeMs)
		{
			judgementTimeMs = ((targetInputUnit.InputState != InputState.PressExit) ? _note.MusicScorePosition.TimeMs : inputMusicTimeMs);
			return NoteJudgementLogic.IsJudgementSlideEndNote(targetInputUnit, _noteSimulateResult, _beforeJudgeTimeMs, _afterJudgementTimeMs);
		}
	}
}
