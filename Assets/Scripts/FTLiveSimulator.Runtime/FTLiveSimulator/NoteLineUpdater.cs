using System;
using System.Collections.Generic;

namespace FTLiveSimulator
{
	public class NoteLineUpdater : IUpdaterElement, INoteLineJudgement
	{
		private readonly INoteLine _noteLine;

		private readonly NoteLineState _noteLineState;

		private readonly NoteSimulateResult _startNoteSimulateResult;

		private readonly INoteBeforePlayingTimeGetter _noteBeforePlayingTimeGetter;

		private readonly IReadOnlyDictionary<int, INoteLineState> _noteLineStateDictionary;

		private Action<INoteLine> _onUpdate;

		private Action<INoteLine> _onUpdateState;

		private Action<INoteLine> _onUpdateEnable;

		private Action<INote> _onUpdateNote;

		private Action<INote> _onUpdateNoteState;

		private Action<INote, NoteSimulateJudgement> _onStartNoteForceJudgement;

		public int UpdatePriority => 0;

		public NoteLineUpdater(INoteLine noteLine, NoteLineState noteLineState, INoteBeforePlayingTimeGetter noteBeforePlayingTimeGetter, NoteSimulateResult startNoteSimulateResult, IReadOnlyDictionary<int, INoteLineState> noteLineStateDictionary)
		{
			_noteLine = noteLine;
			_noteLineState = noteLineState;
			_noteBeforePlayingTimeGetter = noteBeforePlayingTimeGetter;
			_startNoteSimulateResult = startNoteSimulateResult;
			_noteLineStateDictionary = noteLineStateDictionary;
		}

		public void RegisterOnUpdate(Action<INoteLine> onUpdate)
		{
			_onUpdate = onUpdate;
		}

		public void RegisterOnUpdateState(Action<INoteLine> onUpdate)
		{
			_onUpdateState = onUpdate;
		}

		public void RegisterOnUpdateEnable(Action<INoteLine> onUpdate)
		{
			_onUpdateEnable = onUpdate;
		}

		public void RegisterOnUpdateNote(Action<INote> onUpdate)
		{
			_onUpdateNote = onUpdate;
		}

		public void RegisterOnUpdateNoteState(Action<INote> onUpdate)
		{
			_onUpdateNoteState = onUpdate;
		}

		public void RegisterOnStartNoteForceJudgement(Action<INote, NoteSimulateJudgement> onForceJudgement)
		{
			_onStartNoteForceJudgement = onForceJudgement;
		}

		public void Update(IReadOnlyMusicScorePosition currentFrameMusicScorePosition, ILiveSimulateInput input)
		{
			int lineId = _noteLine.LineId;
			INoteLineState noteLineState = _noteLineStateDictionary[lineId];
			NoteLineSimulateState state = noteLineState.State;
			if (state != NoteLineSimulateState.Done)
			{
				int timeMs = currentFrameMusicScorePosition.TimeMs;
				int timeMs2 = _noteLine.StartPosition.TimeMs;
				if (_noteBeforePlayingTimeGetter.NoteBeforePlayingTimeMsOffset + timeMs > timeMs2)
				{
					UpdatePlayingLongLine(_noteLine, noteLineState, timeMs);
				}
				else if (state != NoteLineSimulateState.Wait)
				{
					UpdateState(NoteLineSimulateState.Wait);
				}
			}
		}

		private void UpdatePlayingLongLine(INoteLine line, INoteLineState state, int currentTimeMs)
		{
			if (line.EndPosition.TimeMs < currentTimeMs)
			{
				UpdateState(NoteLineSimulateState.Done);
				NoteSimulateResult startNoteSimulateResult = _startNoteSimulateResult;
				NoteSimulateJudgementResult noteSimulateJudgementResult = (NoteSimulateJudgementResult)startNoteSimulateResult.JudgementResult;
				INote note = startNoteSimulateResult.Note;
				if ((uint)(((INoteSimulateJudgementResult)noteSimulateJudgementResult).Judgement + 1) <= 1u)
				{
					bool flag = NoteOperateTypeUtility.IsJudgementNote(note.NoteOperateType);
					_onStartNoteForceJudgement?.Invoke(note, flag ? NoteSimulateJudgement.Miss : NoteSimulateJudgement.Pass);
				}
				else
				{
					UpdateStartNoteState(NoteSimulateState.Done);
				}
			}
			else
			{
				switch (state.State)
				{
				case NoteLineSimulateState.Wait:
					UpdateState(NoteLineSimulateState.Playing);
					break;
				case NoteLineSimulateState.Playing:
					_onUpdate(_noteLine);
					break;
				}
			}
		}

		public void UpdateJudgement(ILiveSimulateFrameResult frameResult, ILiveSimulateInput input, IReadOnlyMusicScorePosition currentPosition)
		{
			int lineId = _noteLine.LineId;
			INoteLineState noteLineState = _noteLineStateDictionary[lineId];
			if (noteLineState.State != NoteLineSimulateState.Playing)
			{
				return;
			}
			int timeMs = _noteLine.StartPosition.TimeMs;
			bool missed2;
			if (currentPosition.TimeMs + -100 < timeMs)
			{
				if ((uint)(((INoteSimulateJudgementResult)(NoteSimulateJudgementResult)_startNoteSimulateResult.JudgementResult).Judgement + -3) <= 3u)
				{
					goto IL_018c;
				}
				if (!TryGetEnableLine(noteLineState, input, frameResult, out var enable, out var missed))
				{
					return;
				}
				UpdateEnable(enable);
				missed2 = missed;
			}
			else
			{
				if (input.AutoInput.IsAutoJudgement)
				{
					goto IL_018c;
				}
				if (!TryGetEnableLine(noteLineState, input, frameResult, out var enable2, out var missed3))
				{
					return;
				}
				UpdateEnable(enable2);
				missed2 = missed3;
			}
			goto IL_0227;
			IL_018c:
			UpdateEnable(enabled: true);
			missed2 = false;
			IL_0227:
			UpdateMissed(missed2);
		}

		private static bool TryGetEnableLine(INoteLineState longLineState, ILiveSimulateInput input, ILiveSimulateFrameResult frameResult, out bool enable, out bool missed)
		{
			enable = true;
			missed = false;
			IReadOnlyList<INote> noteSortedList = longLineState.NoteSortedList;
			int count = noteSortedList.Count;
			bool result;
			if (count >= 1)
			{
				int num = 0;
				result = false;
				while (true)
				{
					int id = noteSortedList[num].Id;
					ReadOnlySpan<int> currentFrameJudgementNoteIdList = frameResult.CurrentFrameJudgementNoteIdList;
					if (currentFrameJudgementNoteIdList.Length >= 1)
					{
						long num2 = 0L;
						while (true)
						{
							if (id == currentFrameJudgementNoteIdList[(int)num2] && (uint)(longLineState.NoteResultDictionary[id].JudgementResult.Judgement + -1) <= 1u)
							{
								enable = false;
								missed = true;
								result = true;
							}
							if (num2 + 1L == (uint)currentFrameJudgementNoteIdList.Length)
							{
								break;
							}
							num2++;
						}
					}
					if (num + 1 == count)
					{
						break;
					}
					num++;
				}
			}
			else
			{
				result = false;
			}
			Span<LiveSimulateInputUnit> span = input.InputStateArray.AsSpan();
			if (span.Length >= 1)
			{
				long num3 = 0L;
				while (true)
				{
					LiveSimulateInputUnit liveSimulateInputUnit = span[(int)num3];
					if ((uint)(liveSimulateInputUnit.InputState + -1) <= 1u)
					{
						int laneStart = longLineState.Line.LaneStart;
						float lane = liveSimulateInputUnit.Lane;
						if (lane >= (float)laneStart && lane <= (float)longLineState.Line.LaneEnd)
						{
							enable = true;
							missed = false;
							result = true;
						}
					}
					if (num3 + 1L == (uint)span.Length)
					{
						break;
					}
					num3++;
				}
				return result;
			}
			return result;
		}

		private void UpdateState(NoteLineSimulateState state)
		{
			NoteLineState noteLineState = _noteLineState;
			Action<INoteLine> onUpdate = _onUpdate;
			noteLineState.State = state;
			onUpdate(_noteLine);
			_onUpdateState(_noteLine);
		}

		private void UpdateStartNoteState(NoteSimulateState state)
		{
			NoteSimulateResult startNoteSimulateResult = _startNoteSimulateResult;
			Action<INote> onUpdateNote = _onUpdateNote;
			startNoteSimulateResult.SetState(state);
			onUpdateNote(startNoteSimulateResult.Note);
			NoteSimulateResult startNoteSimulateResult2 = _startNoteSimulateResult;
			_onUpdateNoteState(startNoteSimulateResult2.Note);
		}

		private void UpdateEnable(bool enabled)
		{
			NoteLineState noteLineState = _noteLineState;
			if (noteLineState.Enabled != enabled)
			{
				Action<INoteLine> onUpdate = _onUpdate;
				noteLineState.Enabled = enabled;
				onUpdate(_noteLine);
				_onUpdateEnable(_noteLine);
			}
		}

		private void UpdateMissed(bool missed)
		{
			NoteLineState noteLineState = _noteLineState;
			if (noteLineState.Missed != missed)
			{
				Action<INoteLine> onUpdate = _onUpdate;
				noteLineState.Missed = missed;
				onUpdate(_noteLine);
			}
		}
	}
}
