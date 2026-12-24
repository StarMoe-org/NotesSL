using App.LiveLogic.Gekisou;
using LiveLogger;

namespace App.LiveLogic
{
	public class LiveLogRecorderContainer
	{
		public InputRecorder InputRecorder { get; set; }

		public NoteResultRecorder NoteResultRecorder { get; set; }

		public GekisouLogRecorder GekisouLogRecorder { get; set; }

		public GekisouRankBonusRecorder GekisouRankBonusRecorder { get; set; }

		public LivePerformanceLogger PerformanceLogger { get; set; }

		public LiveLogRecorderContainer(InputRecorder inputRecorder, NoteResultRecorder noteResultRecorder, GekisouLogRecorder gekisouLogRecorder, GekisouRankBonusRecorder gekisouRankBonusRecorder, LivePerformanceLogger performanceLogger)
		{
			InputRecorder = inputRecorder;
			NoteResultRecorder = noteResultRecorder;
			GekisouLogRecorder = gekisouLogRecorder;
			GekisouRankBonusRecorder = gekisouRankBonusRecorder;
			PerformanceLogger = performanceLogger;
		}
	}
}
