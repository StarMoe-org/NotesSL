using App.LiveBase;
using App.Master;

namespace App.Live
{
	public interface IReadOnlyLiveBootMusicData
	{
		IReadOnlyLiveMusic UseMusic { get; }

		IReadOnlyLiveMusicScore OverrideMusicScore { get; }

		LiveDifficulty MusicScoreDifficulty { get; }

		IReadOnlyLiveScoreRankTable ScoreRankTable { get; }

		float OffsetMilliseconds { get; }

		IReadOnlyLiveMusicData OverrideMusicData { get; }
	}
}
