using UnityEngine;

namespace App.Live.Background
{
	public class LiveBackgroundTimelineAsset : ScriptableObject, ILiveBackgroundTimelineAsset
	{
		[SerializeField]
		private LiveBackgroundTimelineDirector _lowPlayableDirectorPrefab;

		[SerializeField]
		private LiveBackgroundTimelineDirector _midPlayableDirectorPrefab;

		[SerializeField]
		private LiveBackgroundTimelineDirector _hightPlayableDirectorPrefab;

		public LiveBackgroundTimelineDirector LowPlayableDirectorPrefab => _lowPlayableDirectorPrefab;

		public LiveBackgroundTimelineDirector MidPlayableDirectorPrefab => _midPlayableDirectorPrefab;

		public LiveBackgroundTimelineDirector HighPlayableDirectorPrefab => _hightPlayableDirectorPrefab;
	}
}
