using App.LiveBase;
using App.Master;

namespace App.Live.Data
{
	public sealed class LiveBootMusicData : IReadOnlyLiveBootMusicData
	{
		public IReadOnlyLiveMusic UseMusic { get; }

		public IReadOnlyLiveMusicScore OverrideMusicScore { get; }

		public LiveDifficulty MusicScoreDifficulty { get; }

		public IReadOnlyLiveScoreRankTable ScoreRankTable { get; }

		public float OffsetMilliseconds { get; }

		public IReadOnlyLiveMusicData OverrideMusicData { get; }

		public LiveBootMusicData(IReadOnlyLiveMusic useMusic, IReadOnlyLiveMusicScore overrideMusicScore, LiveDifficulty musicScoreDifficulty, IReadOnlyLiveScoreRankTable scoreRankTable, float offsetMilliseconds, IReadOnlyLiveMusicData overrideMusicData = null)
		{
			UseMusic = useMusic;
			OverrideMusicScore = overrideMusicScore;
			MusicScoreDifficulty = musicScoreDifficulty;
			OffsetMilliseconds = offsetMilliseconds;
			ScoreRankTable = scoreRankTable;
			OverrideMusicData = overrideMusicData;
		}
	}
}
