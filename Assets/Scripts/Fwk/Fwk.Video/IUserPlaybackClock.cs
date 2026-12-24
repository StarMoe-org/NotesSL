namespace Fwk.Video
{
	public interface IUserPlaybackClock
	{
		double TickMs(bool isVideoPlaying, double deltaTimeMs);
	}
}
