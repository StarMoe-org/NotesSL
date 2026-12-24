using System;
using FTLiveSimulator;
using UnityEngine;

namespace App.LiveLogic.Score
{
	[Serializable]
	public class LiveNoteScoreCommand
	{
		[SerializeField]
		private int _timeMs;

		[SerializeField]
		private int _currentCombo;

		[SerializeField]
		private int _currentLife;

		[SerializeField]
		private int _noteId;

		private NoteOperateType _noteOperateType;

		private LiveJudgementScoreType _scoreType;

		[SerializeField]
		private int _addedScore;

		public int TimeMs => _timeMs;

		public int CurrentLife => _currentLife;

		public int NoteId => _noteId;

		public NoteOperateType NoteOperateType => _noteOperateType;

		public LiveJudgementScoreType ScoreType => _scoreType;

		public int AddedScore => _addedScore;

		private LiveNoteScoreCommand()
		{
		}

		public void SetAddedScore(int addedScore)
		{
			_addedScore = addedScore;
		}

		public void SetCombo(int combo)
		{
			_currentCombo = combo;
		}

		public static LiveNoteScoreCommand Create(int timeMs, int currentLife, int noteId, NoteOperateType noteOperateType, LiveJudgementScoreType scoreType)
		{
			LiveNoteScoreCommand liveNoteScoreCommand = new LiveNoteScoreCommand();
			liveNoteScoreCommand._timeMs = timeMs;
			liveNoteScoreCommand._currentLife = currentLife;
			liveNoteScoreCommand._noteId = noteId;
			liveNoteScoreCommand._noteOperateType = noteOperateType;
			liveNoteScoreCommand._scoreType = scoreType;
			return liveNoteScoreCommand;
		}
	}
}
