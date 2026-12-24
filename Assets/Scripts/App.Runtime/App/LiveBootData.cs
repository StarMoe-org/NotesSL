using App.Live;

namespace App
{
	public sealed class LiveBootData : IReadOnlyLiveBootData
	{
		public IReadOnlyLiveBootGameplayData Gameplay { get; }

		public IReadOnlyLiveBootViewData View { get; }

		public IReadOnlyLiveBootSoundData Sound { get; }

		public IReadOnlyLiveBootMusicData Music { get; }

		public LiveBootData(IReadOnlyLiveBootGameplayData gameplay, IReadOnlyLiveBootViewData view, IReadOnlyLiveBootSoundData sound, IReadOnlyLiveBootMusicData music)
		{
			Gameplay = gameplay;
			View = view;
			Sound = sound;
			Music = music;
		}
	}
}
