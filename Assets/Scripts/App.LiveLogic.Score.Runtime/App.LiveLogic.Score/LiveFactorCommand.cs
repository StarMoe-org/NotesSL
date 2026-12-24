using System;
using App.LiveBase;
using FTLiveSimulator;
using UnityEngine;

namespace App.LiveLogic.Score
{
	[Serializable]
	public class LiveFactorCommand
	{
		[SerializeField]
		private int _factorOwnerId;

		[SerializeField]
		private int _timeMs;

		[SerializeField]
		private int _bandTotalPowerDiff;

		[SerializeField]
		private int _comboScoreUpFactorDiffMillPercent;

		[SerializeField]
		private int _noteScoreUpFactorDiffMillPercent;

		[SerializeField]
		private NoteSimulateJudgement _targetNoteJudgement;

		[SerializeField]
		private int _judgementNoteScoreUpAdditionalFactorDiffMillPercent;

		[SerializeField]
		private int _luckBonus;

		public int FactorOwnerId => _factorOwnerId;

		public int TimeMs => _timeMs;

		public int BandTotalPowerDiff => _bandTotalPowerDiff;

		public int NoteScoreUpFactorDiffMillPercent => _noteScoreUpFactorDiffMillPercent;

		public NoteSimulateJudgement NoteJudgement => _targetNoteJudgement;

		public int JudgementNoteScoreUpFactorDiffMillPercent => _judgementNoteScoreUpAdditionalFactorDiffMillPercent;

		public int ComboScoreUpFactorDiffMillPercent => _comboScoreUpFactorDiffMillPercent;

		public int LuckBonus => _luckBonus;

		private LiveFactorCommand()
		{
		}

		public static LiveFactorCommand CreateComboScoreUpFactorCommand(int ownerId, int timeMs, int comboScoreUpFactorDiffMillPercent)
		{
			LiveFactorCommand liveFactorCommand = new LiveFactorCommand();
			liveFactorCommand._factorOwnerId = ownerId;
			liveFactorCommand._timeMs = timeMs;
			liveFactorCommand._comboScoreUpFactorDiffMillPercent = comboScoreUpFactorDiffMillPercent;
			return liveFactorCommand;
		}

		public static LiveFactorCommand CreateNoteScoreUpFactorCommand(int ownerId, int timeMs, int scoreUpFactorDiffMillPercent)
		{
			LiveFactorCommand liveFactorCommand = new LiveFactorCommand();
			liveFactorCommand._factorOwnerId = ownerId;
			liveFactorCommand._timeMs = timeMs;
			liveFactorCommand._noteScoreUpFactorDiffMillPercent = scoreUpFactorDiffMillPercent;
			return liveFactorCommand;
		}

		public static LiveFactorCommand CreateJudgementNoteScoreUpFactorCommand(int ownerId, int timeMs, NoteSimulateJudgement judgement, int scoreUpFactorDiffMillPercent)
		{
			LiveFactorCommand liveFactorCommand = new LiveFactorCommand();
			liveFactorCommand._targetNoteJudgement = judgement;
			liveFactorCommand._judgementNoteScoreUpAdditionalFactorDiffMillPercent = scoreUpFactorDiffMillPercent;
			liveFactorCommand._factorOwnerId = ownerId;
			liveFactorCommand._timeMs = timeMs;
			return liveFactorCommand;
		}

		public static LiveFactorCommand CreateLuckBonusCommand(int timeMs, int luckBonus)
		{
			LiveFactorCommand liveFactorCommand = new LiveFactorCommand();
			liveFactorCommand._factorOwnerId = App.LiveBase.FactorOwnerId.UndefinedOwnerId;
			liveFactorCommand._timeMs = timeMs;
			liveFactorCommand._luckBonus = luckBonus;
			return liveFactorCommand;
		}
	}
}
