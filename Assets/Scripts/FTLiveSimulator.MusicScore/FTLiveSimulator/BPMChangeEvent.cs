namespace FTLiveSimulator
{
	public class BPMChangeEvent
	{
		public float ChangeBPM { get; }

		public IReadOnlyMusicScorePosition MusicScorePosition { get; }

		public BPMChangeEvent(BpmInfoData bpmInfoData, int timeMillSeconds)
		{
			int bar = bpmInfoData.Bar;
			int rhythm = bpmInfoData.Rhythm;
			int rhythmicUnit = bpmInfoData.RhythmicUnit;
			float barProgress = bpmInfoData.BarProgress;
			((MusicScorePosition)(MusicScorePosition = new MusicScorePosition())).Apply(bar, rhythm, rhythmicUnit, barProgress, timeMillSeconds);
			ChangeBPM = bpmInfoData.BPM;
		}
	}
}
