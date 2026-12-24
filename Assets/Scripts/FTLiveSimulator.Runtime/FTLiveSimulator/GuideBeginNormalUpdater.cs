using System.Collections.Generic;

namespace FTLiveSimulator
{
	public class GuideBeginNormalUpdater : UpdaterBase
	{
		public GuideBeginNormalUpdater(INote note, NoteSimulateResult noteSimulateResult, IReadOnlyDictionary<NoteJudgementType, IJudgementTimingParameter> judgementParameterDictionary, INoteBeforePlayingTimeGetter noteBeforePlayingTimeGetter, IJudgementAreaOffsetProvider offsetProvider, IInputTimingProvider inputTimingProvider)
			: base(note, noteSimulateResult, judgementParameterDictionary, noteBeforePlayingTimeGetter, offsetProvider, inputTimingProvider)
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
