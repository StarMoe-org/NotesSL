namespace FTLiveSimulator
{
	public class BpmInfoData
	{
		public float BPM { get; }

		public int Bar { get; }

		public int Rhythm { get; }

		public int RhythmicUnit { get; }

		public float BarProgress { get; }

		public BpmInfoData(float bpm, int bar, int rhythm, int beat, float barProgress)
		{
			BPM = bpm;
			Bar = bar;
			Rhythm = rhythm;
			RhythmicUnit = beat;
			BarProgress = barProgress;
		}
	}
}
