namespace App.Live
{
	public static class ICancelableLiveSequenceExtensions
	{
		public static void CancelIfPlaying(this ICancelableLiveSequence sequence)
		{
			if (sequence.IsPlayingSequence())
			{
				sequence.CancelSequence();
			}
		}
	}
}
