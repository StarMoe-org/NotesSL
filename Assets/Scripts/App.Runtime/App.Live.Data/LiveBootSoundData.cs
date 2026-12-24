using FTLiveSimulator;

namespace App.Live.Data
{
	public sealed class LiveBootSoundData : IReadOnlyLiveBootSoundData
	{
		public IReadOnlyLiveSoundEffectSet SoundEffectSet { get; }

		public IReadOnlyLiveHapticFeedbackParameter HapticFeedbackParameter { get; }

		public LiveBootSoundData(IReadOnlyLiveSoundEffectSet soundEffectSet, IReadOnlyLiveHapticFeedbackParameter hapticFeedbackParameter)
		{
			SoundEffectSet = soundEffectSet;
			HapticFeedbackParameter = hapticFeedbackParameter;
		}
	}
}
