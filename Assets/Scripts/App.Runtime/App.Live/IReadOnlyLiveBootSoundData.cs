using FTLiveSimulator;

namespace App.Live
{
	public interface IReadOnlyLiveBootSoundData
	{
		IReadOnlyLiveSoundEffectSet SoundEffectSet { get; }

		IReadOnlyLiveHapticFeedbackParameter HapticFeedbackParameter { get; }
	}
}
