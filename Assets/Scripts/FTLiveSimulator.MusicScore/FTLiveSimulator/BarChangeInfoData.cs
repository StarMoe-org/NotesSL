namespace FTLiveSimulator
{
	public class BarChangeInfoData
	{
		public float ChangeBar { get; }

		public int Bar { get; }

		public int Rhythm { get; }

		public int RhythmicUnit { get; }

		public float BarProgress { get; }

		public BarChangeInfoData(float changeBar, int bar, int rhythm, int beat, float barProgress)
		{
			ChangeBar = changeBar;
			Bar = bar;
			Rhythm = rhythm;
			RhythmicUnit = beat;
			BarProgress = barProgress;
		}
	}
}
