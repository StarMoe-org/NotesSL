using System;
using UnityEngine;

namespace FTLiveSimulator
{
	[Serializable]
	public class NoteSimulateResult : INoteSimulateResult
	{
		[SerializeField]
		private int _noteId;

		[SerializeReference]
		private INote _note;

		[SerializeField]
		private NoteSimulateState _state;

		[SerializeField]
		private NoteSimulateJudgementResult _judgementResult;

		[SerializeField]
		private float _progress;

		[SerializeField]
		private int _offsetJudgementTimeMs;

		[SerializeReference]
		private NoteOperateType _overrideNoteOperateType;

		public int NoteId => _noteId;

		public INote Note => _note;

		public NoteSimulateState State => _state;

		public INoteSimulateJudgementResult JudgementResult => _judgementResult;

		public float Progress => _progress;

		public int OffsetJudgementTimeMs => _offsetJudgementTimeMs;

		public NoteOperateType GetNoteOperateType()
		{
			NoteOperateType overrideNoteOperateType = _overrideNoteOperateType;
			if (overrideNoteOperateType != NoteOperateType.None)
			{
				return overrideNoteOperateType;
			}
			return _note.NoteOperateType;
		}

		public NoteSimulateResult(INote note)
		{
			_noteId = note.Id;
			_note = note;
			_state = NoteSimulateState.Wait;
			_judgementResult = new NoteSimulateJudgementResult(note, NoteJudgementType.None, NoteSimulateJudgement.Wait, -1, NoteSimulateJudgementTiming.None);
		}

		public void SetState(NoteSimulateState state)
		{
			_state = state;
		}

		public void SetProgress(float progress)
		{
			_progress = progress;
		}

		public void SetOffsetJudgementTimeMs(int offsetJudgementTimeMs)
		{
			_offsetJudgementTimeMs = offsetJudgementTimeMs;
		}

		public void Reset()
		{
			NoteSimulateJudgementResult judgementResult = _judgementResult;
			_state = NoteSimulateState.Wait;
			judgementResult.SetInfo(NoteJudgementType.None, NoteSimulateJudgement.Wait, -1, NoteSimulateJudgementTiming.None);
			_progress = 0f;
			_offsetJudgementTimeMs = 0;
		}
	}
}
