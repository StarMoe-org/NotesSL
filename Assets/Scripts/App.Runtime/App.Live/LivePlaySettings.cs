using App.LiveBase;

namespace App.Live
{
	public class LivePlaySettings : IReadOnlyLivePlaySettings
	{
		public LiveMode LiveMode { get; }

		public bool IsGekisouEnabled { get; }

		public IReadOnlyLiveAutoSettings AutoSettings { get; }

		public int FrameRate { get; }

		public SoloLiveMode SoloLiveMode { get; }

		public ChallengeAssistMode ChallengeAssistMode { get; }

		public PauseActionType PauseActionType { get; }

		public LivePlaySettings(LiveMode liveMode, bool isGekisouEnabled, IReadOnlyLiveAutoSettings autoSettings, int frameRate, SoloLiveMode soloLiveMode = SoloLiveMode.None, ChallengeAssistMode challengeAssistMode = ChallengeAssistMode.None, PauseActionType pauseActionType = PauseActionType.Tap)
		{
			AutoSettings = autoSettings;
			LiveMode = liveMode;
			IsGekisouEnabled = isGekisouEnabled;
			FrameRate = frameRate;
			SoloLiveMode = soloLiveMode;
			ChallengeAssistMode = challengeAssistMode;
			PauseActionType = pauseActionType;
		}
	}
}
