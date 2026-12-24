namespace App.Live
{
	public interface ILiveDebugConfig
	{
		bool IsVisibleLiveEdit();

		bool ShouldUseWavFromGoogleDrive();

		bool IsNoteOffsetDebugEnabled();
	}
}
