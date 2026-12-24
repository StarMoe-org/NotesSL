namespace App.Live
{
	public interface ICancelableLiveSequence
	{
		bool IsPlayingSequence();

		void CancelSequence();
	}
}
