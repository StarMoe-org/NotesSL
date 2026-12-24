namespace App.LiveLogic
{
	public interface IMusicSyncTimeProvider
	{
		long GetMusicSyncTimeMillSeconds();

		bool IsPlayingMusic();
	}
}
