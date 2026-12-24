using System.Collections.Generic;

namespace FTLiveSimulator
{
	public abstract class TraceUpdaterBase : UpdaterBase
	{
		private bool _isFastJudgeReserved;

		protected TraceUpdaterBase(INote note, NoteSimulateResult noteSimulateResult, IReadOnlyDictionary<NoteJudgementType, IJudgementTimingParameter> judgementParameterDictionary, INoteBeforePlayingTimeGetter noteBeforePlayingTimeGetter, IJudgementAreaOffsetProvider offsetProvider, IInputTimingProvider inputTimingProvider)
			: base(note, noteSimulateResult, judgementParameterDictionary, noteBeforePlayingTimeGetter, offsetProvider, inputTimingProvider)
		{
		}

		protected override bool IsJudgementDerivation(ILiveSimulateFrameResult frameResult, LiveSimulateInputUnit targetInputUnit, LiveSimulateFlickInputUnit flickInputUnit, int inputMusicTimeMs, ILiveSimulateAutoInput autoInput, out int judgementTimeMs)
		{
			NoteSimulateResult noteSimulateResult = _noteSimulateResult;
			NoteSimulateState state = noteSimulateResult.State;
			if (state != NoteSimulateState.PlayingBefore)
			{
				if (state == NoteSimulateState.PlayingFirst)
				{
					_isFastJudgeReserved = false;
				}
				else if (_isFastJudgeReserved && NoteJudgementLogic.IsJudgementReservedTraceNote(targetInputUnit, noteSimulateResult))
				{
					if (targetInputUnit.InputState != InputState.PressExit)
					{
						judgementTimeMs = _note.MusicScorePosition.TimeMs;
						return true;
					}
					judgementTimeMs = inputMusicTimeMs;
					return true;
				}
				judgementTimeMs = ((targetInputUnit.InputState != InputState.PressExit) ? _note.MusicScorePosition.TimeMs : inputMusicTimeMs);
				return IsJudgementTraceFallback(targetInputUnit);
			}
			InputState inputState = targetInputUnit.InputState;
			if ((uint)(inputState + -1) <= 2u)
			{
				_isFastJudgeReserved = true;
				if (inputState == InputState.PressExit)
				{
					judgementTimeMs = inputMusicTimeMs;
					return true;
				}
				judgementTimeMs = -1;
				return false;
			}
			judgementTimeMs = -1;
			return false;
		}

		protected virtual bool IsJudgementTraceFallback(LiveSimulateInputUnit targetInputUnit)
		{
			return NoteJudgementLogic.IsJudgementTraceNote(targetInputUnit, _noteSimulateResult);
		}
	}
}
