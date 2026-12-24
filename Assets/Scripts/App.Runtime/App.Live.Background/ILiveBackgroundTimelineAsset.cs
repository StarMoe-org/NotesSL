namespace App.Live.Background
{
	public interface ILiveBackgroundTimelineAsset
	{
		LiveBackgroundTimelineDirector LowPlayableDirectorPrefab { get; }

		LiveBackgroundTimelineDirector MidPlayableDirectorPrefab { get; }

		LiveBackgroundTimelineDirector HighPlayableDirectorPrefab { get; }
	}
}
