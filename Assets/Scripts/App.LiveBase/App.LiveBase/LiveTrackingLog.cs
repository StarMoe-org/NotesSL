namespace App.LiveBase
{
	public class LiveTrackingLog
	{
		private static LiveTrackingLog _instance;

		public static LiveTrackingLog Instance
		{
			get
			{
				LiveTrackingLog liveTrackingLog = _instance;
				if (liveTrackingLog == null)
				{
					liveTrackingLog = (_instance = new LiveTrackingLog());
				}
				return liveTrackingLog;
			}
		}

		public LiveTrackingDataMap Map { get; private set; } = new LiveTrackingDataMap();

		public void Clear()
		{
			Map = new LiveTrackingDataMap();
		}

		public void Retry()
		{
			LiveTrackingDataMap liveTrackingDataMap = Map;
			int assistLevelAtStart = liveTrackingDataMap.AssistLevelAtStart;
			int assistLevelMode = liveTrackingDataMap.AssistLevelMode;
			LiveOptionSnapshot optionSnapshot = liveTrackingDataMap.OptionSnapshot;
			LiveTrackingDataMap liveTrackingDataMap2 = new LiveTrackingDataMap();
			liveTrackingDataMap2.AssistLevelAtStart = assistLevelAtStart;
			liveTrackingDataMap2.AssistLevelMode = assistLevelMode;
			liveTrackingDataMap2.OptionSnapshot = optionSnapshot;
			Map = liveTrackingDataMap2;
		}
	}
}
