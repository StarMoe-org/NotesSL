namespace FTLiveSimulator
{
	public class BarChangeEvent
	{
		public float ChangeBar { get; }

		public IReadOnlyMusicScorePosition MusicScorePosition { get; }

		public BarChangeEvent(BarChangeInfoData infoData, int timeMillSeconds)
		{
			int bar = infoData.Bar;
			int rhythm = infoData.Rhythm;
			int rhythmicUnit = infoData.RhythmicUnit;
			float barProgress = infoData.BarProgress;
			((MusicScorePosition)(MusicScorePosition = new MusicScorePosition())).Apply(bar, rhythm, rhythmicUnit, barProgress, timeMillSeconds);
			ChangeBar = infoData.ChangeBar;
		}
	}
}
