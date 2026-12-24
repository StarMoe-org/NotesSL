using System.Collections.Generic;
using App.LiveBase;

namespace App.Live
{
	public class LiveScoreRankTable : IReadOnlyLiveScoreRankTable
	{
		private LiveScoreRank[] _ranks = new LiveScoreRank[6]
		{
			LiveScoreRank.SS,
			LiveScoreRank.S,
			LiveScoreRank.A,
			LiveScoreRank.B,
			LiveScoreRank.C,
			LiveScoreRank.D
		};

		private IReadOnlyDictionary<LiveScoreRank, int> _dictionary { get; }

		public LiveScoreRankTable(IReadOnlyDictionary<LiveScoreRank, int> dictionary)
		{
			_dictionary = dictionary;
		}

		public int GetScoreThreshold(LiveScoreRank rank)
		{
			return _dictionary.GetValueOrDefault(rank, 0);
		}

		public LiveScoreRank GetRank(int score)
		{
			LiveScoreRank[] ranks = _ranks;
			LiveScoreRank liveScoreRank;
			if (ranks.Length >= 1)
			{
				long num = 0L;
				while (true)
				{
					liveScoreRank = ranks[(nint)num];
					if (GetScoreThreshold(liveScoreRank) <= score)
					{
						break;
					}
					if (num + 1L < ranks.Length)
					{
						num++;
						continue;
					}
					liveScoreRank = LiveScoreRank.D;
					break;
				}
			}
			else
			{
				liveScoreRank = LiveScoreRank.D;
			}
			return liveScoreRank;
		}
	}
}
