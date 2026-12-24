using System.Collections.Generic;

namespace FTLiveSimulator
{
	public class GuideEndUpdater : UpdaterBase
	{
		public GuideEndUpdater(INote note, NoteSimulateResult noteSimulateResult, IReadOnlyDictionary<NoteJudgementType, IJudgementTimingParameter> judgementParameterDictionary, INoteBeforePlayingTimeGetter noteBeforePlayingTimeGetter, IJudgementAreaOffsetProvider offsetProvider, IInputTimingProvider inputTimingProvider)
			: base(note, noteSimulateResult, judgementParameterDictionary, noteBeforePlayingTimeGetter, offsetProvider, inputTimingProvider)
		{
		}

		protected override NoteSimulateJudgementResult EditJudgementResultDerivation(NoteSimulateJudgementResult judgementResult, ILiveSimulateAutoInput autoInput)
		{
			judgementResult.SetOriginJudgement(NoteSimulateJudgement.Pass);
			return judgementResult;
		}

		protected override void OnUpdatePlayingLast(INote note, IReadOnlyMusicScorePosition currentPosition, int offsetJudgeTimeMs)
		{
			NoteJudgementType noteJudgementType = NoteJudgementType;
			int timeMs = currentPosition.TimeMs;
			SetLastJudgement(new JudgementResultInfo
			{
				JudgementType = noteJudgementType,
				Judgement = NoteSimulateJudgement.Pass,
				JudgementTimeMs = timeMs,
				Timing = NoteSimulateJudgementTiming.LastTiming,
				JudgementDiffMs = int.MaxValue
			});
		}
	}
}
