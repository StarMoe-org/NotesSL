namespace FTLiveSimulator
{
	public class DefaultLiveSimulateAutoInput : ILiveSimulateAutoInput
	{
		private bool _isControllableAutoJudgement;

		private readonly NoteSimulateJudgement _initialNoteSimulateJudgement;

		private NoteSimulateJudgement _controllableNoteSimulateJudgement = NoteSimulateJudgement.Pass;

		public bool IsAutoJudgement => _isControllableAutoJudgement;

		public NoteSimulateJudgement Judgement
		{
			get
			{
				NoteSimulateJudgement controllableNoteSimulateJudgement = _controllableNoteSimulateJudgement;
				NoteSimulateJudgement initialNoteSimulateJudgement = _initialNoteSimulateJudgement;
				NoteSimulateJudgement controllableNoteSimulateJudgement2 = _controllableNoteSimulateJudgement;
				return (controllableNoteSimulateJudgement != NoteSimulateJudgement.Pass) ? controllableNoteSimulateJudgement2 : initialNoteSimulateJudgement;
			}
		}

		public bool IsAutoOverrideJudgementDiffTimeMs { get; set; }

		public int AutoOverrideJudgementDiffTimeMs { get; set; }

		public bool IsEasyFlick { get; set; }

		public NoteSimulateJudgement MinimumJudgement { get; private set; } = NoteSimulateJudgement.None;

		public DefaultLiveSimulateAutoInput(bool isAutoJudgement = false, NoteSimulateJudgement initialNoteSimulateJudgement = NoteSimulateJudgement.Perfect, bool isAutoOverrideJudgementDiffTimeMs = false, int autoOverrideJudgementDiffTimeMs = 0)
		{
			_isControllableAutoJudgement = isAutoJudgement;
			_initialNoteSimulateJudgement = initialNoteSimulateJudgement;
			IsAutoOverrideJudgementDiffTimeMs = isAutoOverrideJudgementDiffTimeMs;
			AutoOverrideJudgementDiffTimeMs = autoOverrideJudgementDiffTimeMs;
		}
	}
}
