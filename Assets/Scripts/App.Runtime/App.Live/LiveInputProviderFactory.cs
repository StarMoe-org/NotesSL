using App.Live.Presenter;
using App.LiveLogic;
using FTLiveSimulator;

namespace App.Live
{
	public static class LiveInputProviderFactory
	{
		public static ILiveInputProvider CreateScreenTouchInputProvider(LiveStateProperty property)
		{
			IReadOnlyLiveBootData bootData = property.BootData;
			IReadOnlyLiveSettings liveSettings = bootData.Gameplay.LiveSettings;
			LiveViewPresenter liveViewPresenter = property.LiveViewPresenter;
			LiveLaneInputBlockAreaRegistry laneInputBlockAreaRegistry = property.LaneInputBlockAreaRegistry;
			liveViewPresenter.LiveView.LiveUIView.RegisterLaneInputBlockAreas(laneInputBlockAreaRegistry);
			return new ScreenTouchInputProvider(liveSettings.LaneCountMax, liveSettings.FlickDistance, bootData.View.LaneViewViewSettings.JudgementPositions, liveSettings.JudgementAreaOffsetSettings, bootData.Gameplay.LivePlaySettings.AutoSettings, laneInputBlockAreaRegistry, bootData.Gameplay.AssistLiveSettings.IsEnableAssistLive, LiveiOS.GetIOSOffsetMs() - liveSettings.TimingAdjustmentMs);
		}
	}
}
