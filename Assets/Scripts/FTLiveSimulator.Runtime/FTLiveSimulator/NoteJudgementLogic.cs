using UnityEngine;

namespace FTLiveSimulator
{
	public static class NoteJudgementLogic
	{
		public static bool IsJudgementNormalNote(LiveSimulateInputUnit laneInputUnit, INoteSimulateResult noteResult)
		{
			if (noteResult.State == NoteSimulateState.Done)
			{
				return false;
			}
			return laneInputUnit.InputState == InputState.PressEnter;
		}

		public static bool IsJudgementSlideEndNote(LiveSimulateInputUnit laneInputUnit, INoteSimulateResult noteResult, int beforeOffsetTimeMs, int afterOffsetTimeMs)
		{
			InputState inputState = laneInputUnit.InputState;
			if (noteResult.State == NoteSimulateState.Done)
			{
				return false;
			}
			int offsetJudgementTimeMs = noteResult.OffsetJudgementTimeMs;
			if (offsetJudgementTimeMs > 0 || offsetJudgementTimeMs < 0 - beforeOffsetTimeMs || inputState != InputState.PressExit)
			{
				return offsetJudgementTimeMs >= 0 && offsetJudgementTimeMs <= afterOffsetTimeMs && (uint)inputState >> 1 << 1 == 2;
			}
			return true;
		}

		public static bool IsNearPositionFlickNote(LiveSimulateFlickInputUnit flickInputUnit, INoteSimulateResult noteResult)
		{
			if (flickInputUnit.IsFlickedCurrentFrame)
			{
				return noteResult.State != NoteSimulateState.Done;
			}
			return false;
		}

		public static bool IsJudgementFlickNote(float flickLane, LiveSimulateInputUnit targetInputUnit, INote note, INoteSimulateResult noteResult, IJudgementAreaOffsetProvider offsetProvider)
		{
			if (noteResult.State != NoteSimulateState.Done)
			{
				if (!IsTargetLane(flickLane, note, offsetProvider))
				{
					return false;
				}
				switch (targetInputUnit.InputState)
				{
				default:
					return false;
				case InputState.Press:
					if ((uint)(noteResult.State + -3) < 3u)
					{
						return true;
					}
					return false;
				case InputState.PressExit:
					return true;
				}
			}
			return false;
		}

		public static bool IsJudgementTraceNote(LiveSimulateInputUnit laneInputUnit, INoteSimulateResult noteResult)
		{
			InputState inputState = laneInputUnit.InputState;
			if (noteResult.State != NoteSimulateState.Done)
			{
				switch (noteResult.State)
				{
				default:
					return false;
				case NoteSimulateState.PlayingJust:
				case NoteSimulateState.PlayingAfter:
					if (inputState != InputState.Press)
					{
						return ((int)(inputState & InputState.PressEnter) | (int)((uint)inputState >> 2 << 2)) == 1;
					}
					return true;
				case NoteSimulateState.PlayingBefore:
					return ((int)(inputState & InputState.PressEnter) | (int)((uint)inputState >> 2 << 2)) == 1;
				}
			}
			return false;
		}

		public static bool IsJudgementReservedTraceNote(LiveSimulateInputUnit laneInputUnit, INoteSimulateResult noteResult)
		{
			if (noteResult.State != NoteSimulateState.Done)
			{
				InputState inputState = laneInputUnit.InputState;
				if ((uint)(noteResult.State + -3) > 1u)
				{
					return false;
				}
				if (inputState == InputState.Press)
				{
					return true;
				}
				return ((int)(inputState & InputState.PressEnter) | (int)((uint)inputState >> 2 << 2)) == 1;
			}
			return false;
		}

		public static JudgementResultInfo NoteJudgement(INote note, NoteJudgementType judgementType, int inputMusicTimeMs, IJudgementTimingParameter judgementTimingParameter)
		{
			int timeMs = note.MusicScorePosition.TimeMs;
			IJudgementTimingUnit[] judgementTimingSortedUnits = judgementTimingParameter.JudgementTimingSortedUnits;
			NoteSimulateJudgement judgement;
			int timing;
			if (judgementTimingSortedUnits.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					IJudgementTimingUnit judgementTimingUnit = judgementTimingSortedUnits[(nint)num];
					int beforeJudgeTimeMs = judgementTimingUnit.BeforeJudgeTimeMs;
					int afterJudgeTimeMs = judgementTimingUnit.AfterJudgeTimeMs;
					if (beforeJudgeTimeMs >= 0 - (inputMusicTimeMs - timeMs) && inputMusicTimeMs - timeMs <= afterJudgeTimeMs)
					{
						judgement = judgementTimingUnit.Judgement;
						timing = ((((inputMusicTimeMs - timeMs < 0) ? (-(inputMusicTimeMs - timeMs)) : (inputMusicTimeMs - timeMs)) > 1) ? ((inputMusicTimeMs - timeMs < 1) ? 1 : 2) : 0);
						break;
					}
					if (num2 + 1 < judgementTimingSortedUnits.Length)
					{
						num = (uint)(num2 + 1);
						num2++;
						continue;
					}
					judgement = NoteSimulateJudgement.Miss;
					timing = 4;
					break;
				}
			}
			else
			{
				judgement = NoteSimulateJudgement.Miss;
				timing = 4;
			}
			return new JudgementResultInfo
			{
				JudgementType = judgementType,
				Judgement = judgement,
				JudgementTimeMs = inputMusicTimeMs,
				Timing = (NoteSimulateJudgementTiming)timing,
				JudgementDiffMs = inputMusicTimeMs - timeMs
			};
		}

		public static bool IsTargetLane(float lane, INote note, IJudgementAreaOffsetProvider offsetProvider)
		{
			Vector2 judgementAreaOffset = offsetProvider.GetJudgementAreaOffset(note.JudgementAreaOffsetType, note.Width);
			int musicScoreLaneCount = note.MusicScoreLaneCount;
			float laneStartFloat = note.LaneStartFloat;
			float laneEndFloat = note.LaneEndFloat;
			return judgementAreaOffset.x * ((float)musicScoreLaneCount / 24f) + laneEndFloat + 0.5f >= lane && laneStartFloat - judgementAreaOffset.x * ((float)musicScoreLaneCount / 24f) + -0.5f <= lane;
		}
	}
}
