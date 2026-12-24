using System;
using System.Collections.Generic;

namespace FTLiveSimulator
{
	public class ConnectionTraceUpdater : TraceUpdaterBase
	{
		private readonly NoteSimulateResult _comboNoteSimulateResult;

		public ConnectionTraceUpdater(ILineConnectionNote note, NoteSimulateResult noteSimulateResult, IReadOnlyDictionary<NoteJudgementType, IJudgementTimingParameter> judgementParameterDictionary, INoteBeforePlayingTimeGetter noteBeforePlayingTimeGetter, IJudgementAreaOffsetProvider offsetProvider, IInputTimingProvider inputTimingProvider)
			: base(note, noteSimulateResult, judgementParameterDictionary, noteBeforePlayingTimeGetter, offsetProvider, inputTimingProvider)
		{
			_comboNoteSimulateResult = noteSimulateResult;
		}

		protected override bool IsJudgementTraceFallback(LiveSimulateInputUnit targetInputUnit)
		{
			return NoteJudgementLogic.IsJudgementTraceNote(targetInputUnit, _comboNoteSimulateResult);
		}

		protected override void OnUpdatePlayingLast(INote note, IReadOnlyMusicScorePosition currentPosition, int offsetJudgeTimeMs)
		{
			switch (_comboNoteSimulateResult.GetNoteOperateType())
			{
			case NoteOperateType.SlideConnectionTrace:
				base.OnUpdatePlayingLast(null, currentPosition, 0);
				break;
			default:
				throw new ArgumentOutOfRangeException();
			case NoteOperateType.Hidden:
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
				break;
			}
			}
		}
	}
}
