using App.LiveBase;
using App.LiveLogic;
using App.LiveLogic.Score;
using FTLiveSimulator;

namespace App.Live.Data
{
	public sealed class LiveBootGameplayData : IReadOnlyLiveBootGameplayData
	{
		public IReadOnlyLivePlaySettings LivePlaySettings { get; }

		public IReadOnlyLiveSettings LiveSettings { get; }

		public IReadOnlyLiveScoreSettings LiveScoreSettings { get; }

		public IReadOnlyAssistLiveSettings AssistLiveSettings { get; }

		public IReadOnlyMultiLiveSettings MultiLiveSettings { get; }

		public LiveBootGameplayData(IReadOnlyLivePlaySettings livePlaySettings, IReadOnlyLiveSettings liveSettings, IReadOnlyLiveScoreSettings liveScoreSettings, IReadOnlyAssistLiveSettings assistLiveSettings, IReadOnlyMultiLiveSettings multiLiveSettings)
		{
			LivePlaySettings = livePlaySettings;
			LiveSettings = liveSettings;
			LiveScoreSettings = liveScoreSettings;
			AssistLiveSettings = assistLiveSettings;
			MultiLiveSettings = multiLiveSettings;
		}
	}
}
