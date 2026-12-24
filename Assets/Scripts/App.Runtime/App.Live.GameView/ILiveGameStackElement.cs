namespace App.Live.GameView
{
	public interface ILiveGameStackElement
	{
		void Initialize();

		void OnRent();

		void OnReturn();
	}
}
