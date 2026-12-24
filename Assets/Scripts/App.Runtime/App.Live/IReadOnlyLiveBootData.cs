namespace App.Live
{
	public interface IReadOnlyLiveBootData
	{
		IReadOnlyLiveBootGameplayData Gameplay { get; }

		IReadOnlyLiveBootViewData View { get; }

		IReadOnlyLiveBootSoundData Sound { get; }

		IReadOnlyLiveBootMusicData Music { get; }
	}
}
