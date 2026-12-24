namespace App.LiveBase
{
	public interface IReadOnlyLivePlaySettings
	{
		LiveMode LiveMode { get; }

		bool IsGekisouEnabled { get; }

		IReadOnlyLiveAutoSettings AutoSettings { get; }

		int FrameRate { get; }

		SoloLiveMode SoloLiveMode { get; }

		ChallengeAssistMode ChallengeAssistMode { get; }

		PauseActionType PauseActionType { get; }
	}
}
