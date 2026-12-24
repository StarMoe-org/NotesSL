using System.Collections.Generic;

namespace FTLiveSimulator
{
	public class ComboSkipUpdater : UpdaterBase
	{
		protected override bool IsAutoJudgementNote => false;

		public ComboSkipUpdater(IComboNote note, NoteSimulateResult noteSimulateResult, IReadOnlyDictionary<NoteJudgementType, IJudgementTimingParameter> judgementParameterDictionary, INoteBeforePlayingTimeGetter noteBeforePlayingTimeGetter, IJudgementAreaOffsetProvider offsetProvider, IInputTimingProvider inputTimingProvider)
			: base(note, noteSimulateResult, judgementParameterDictionary, noteBeforePlayingTimeGetter, offsetProvider, inputTimingProvider)
		{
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
