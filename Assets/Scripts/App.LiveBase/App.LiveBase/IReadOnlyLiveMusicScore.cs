using System.Collections.Generic;
using FTLiveSimulator;

namespace App.LiveBase
{
	public interface IReadOnlyLiveMusicScore : IReadOnlyMusicScore
	{
		LiveDifficulty LiveDifficulty { get; }

		IReadOnlyLiveScoreRankTable RankTable { get; }

		string MusicTitle { get; }

		string SingerName { get; }

		string LyricsWriter { get; }

		string Composer { get; }

		string Arranger { get; }

		int MusicLevel { get; }

		int HighScore { get; }

		SkillTargetMusicType MusicType { get; }

		int JudgementNoteTotalCount { get; }

		int ConvertedNoteCount { get; }

		IReadOnlyList<IReadOnlyGekisouRange> GetGekisouRanges();
	}
}
