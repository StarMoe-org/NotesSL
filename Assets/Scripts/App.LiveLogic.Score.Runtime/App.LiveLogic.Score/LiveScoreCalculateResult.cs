using System.Collections.Generic;

namespace App.LiveLogic.Score
{
	public class LiveScoreCalculateResult : IReadOnlyLiveScoreCalculateResult
	{
		private readonly List<int> _currentFrameUpdateNoteIdList = new List<int>(2);

		private readonly Dictionary<int, LiveNoteScoreCommand> _noteScoreCommandMap = new Dictionary<int, LiveNoteScoreCommand>();

		public int SimulateTimeMs { get; set; }

		public int CurrentScore { get; set; }

		public int CurrentFrameAdjustScore { get; set; }

		public int CurrentBandTotalPower { get; set; }

		public float MusicDifficultyFactor { get; set; }

		public float CurrentNoteScoreUpFactor { get; set; }

		public float CurrentNoteJustJudgementScoreUpAdditionalFactor { get; set; }

		public float CurrentNotePerfectJudgementScoreUpAdditionalFactor { get; set; }

		public float CurrentNoteGreatJudgementScoreUpAdditionalFactor { get; set; }

		public float CurrentNoteGoodJudgementScoreUpAdditionalFactor { get; set; }

		public float CurrentComboScoreUpFactor { get; set; }

		public int LuckBonusScoreFactorPercent { get; set; }

		public int ConvertedNoteCount { get; set; }

		public float AssistModeScoreFactor { get; set; }

		public int GekisouRankBonusScore { get; set; }

		public int CurrentFrameGekisouRankBonusScore { get; set; }

		public LiveScoreCalculateResult(int noteCount)
		{
			_currentFrameUpdateNoteIdList = new List<int>(2);
			_noteScoreCommandMap = new Dictionary<int, LiveNoteScoreCommand>(noteCount);
		}

		public void AddCommand(LiveNoteScoreCommand command)
		{
			_noteScoreCommandMap[command.NoteId] = command;
			if (!_currentFrameUpdateNoteIdList.Contains(command.NoteId))
			{
				_currentFrameUpdateNoteIdList.Add(command.NoteId);
			}
		}

		public void Clear()
		{
			CurrentComboScoreUpFactor = 0f;
			LuckBonusScoreFactorPercent = 0;
			ConvertedNoteCount = 0;
			AssistModeScoreFactor = 1f;
			List<int> currentFrameUpdateNoteIdList = _currentFrameUpdateNoteIdList;
			CurrentNoteJustJudgementScoreUpAdditionalFactor = 0f;
			CurrentNotePerfectJudgementScoreUpAdditionalFactor = 0f;
			CurrentNoteGreatJudgementScoreUpAdditionalFactor = 0f;
			CurrentNoteGoodJudgementScoreUpAdditionalFactor = 0f;
			GekisouRankBonusScore = 0;
			CurrentFrameGekisouRankBonusScore = 0;
			MusicDifficultyFactor = 1f;
			CurrentNoteScoreUpFactor = 1f;
			SimulateTimeMs = 0;
			CurrentScore = 0;
			CurrentFrameAdjustScore = 0;
			CurrentBandTotalPower = 0;
			currentFrameUpdateNoteIdList.Clear();
		}
	}
}
