namespace App.Live.GameView
{
	public interface ILiveNoteLineViewContainer
	{
		LiveNoteLineViewBase Rent();

		void Return(LiveNoteLineViewBase view);
	}
}
