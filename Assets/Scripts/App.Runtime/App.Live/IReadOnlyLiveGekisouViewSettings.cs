namespace App.Live
{
	public interface IReadOnlyLiveGekisouViewSettings
	{
		bool IsGekisouDisplayPositionChanged { get; }

		float GekisouLaneViewScale { get; }

		GekisouEffectMode GekisouEffectMode { get; }
	}
}
