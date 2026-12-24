using System;
using UnityEngine;

namespace App.LiveLogic.Score
{
	[Serializable]
	public class LiveFixedScoreCommand
	{
		[SerializeField]
		private int _scoreOwnerId;

		[SerializeField]
		private int _timeMs;

		[SerializeField]
		private int _addedScore;

		public int TimeMs => _timeMs;

		public int AddedScore => _addedScore;

		public static LiveFixedScoreCommand CreateFixedScoreCommand(int ownerId, int timeMs, int score)
		{
			LiveFixedScoreCommand liveFixedScoreCommand = new LiveFixedScoreCommand();
			liveFixedScoreCommand._scoreOwnerId = ownerId;
			liveFixedScoreCommand._timeMs = timeMs;
			liveFixedScoreCommand._addedScore = score;
			return liveFixedScoreCommand;
		}
	}
}
