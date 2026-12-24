namespace App.Live
{
	public interface IReadOnlyLiveMusicScoreData
	{
		string MusicScoreTextFileName { get; }

		int MusicScoreLevel { get; }
	}
}
