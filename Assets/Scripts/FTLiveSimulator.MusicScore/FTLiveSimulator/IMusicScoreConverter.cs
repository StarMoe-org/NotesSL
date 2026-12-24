namespace FTLiveSimulator
{
	public interface IMusicScoreConverter
	{
		public class Result
		{
			public readonly IReadOnlyMusicScore MusicScore;

			public readonly string Log;

			public readonly bool IsError;

			public Result(IReadOnlyMusicScore musicScore, string log, bool isError)
			{
				MusicScore = musicScore;
				Log = log;
				IsError = isError;
			}
		}
	}
}
