using App.LiveBase;
using FTLiveSimulator;

namespace App.Live
{
	public class LiveAutoSettings : IReadOnlyLiveAutoSettings
	{
		public bool IsAutoPlay { get; }

		public NoteSimulateJudgement AutoPlayJudgement { get; }

		public bool IsAutoOverrideJudgementDiffTimeMs { get; }

		public int AutoOverrideJudgementDiffTimeMs { get; }

		public LiveAutoSettings(bool isAutoPlay, NoteSimulateJudgement autoPlayJudgement, bool isAutoOverrideJudgementDiffTimeMs, int autoOverrideJudgementDiffTimeMs)
		{
			IsAutoPlay = isAutoPlay;
			AutoPlayJudgement = autoPlayJudgement;
			IsAutoOverrideJudgementDiffTimeMs = isAutoOverrideJudgementDiffTimeMs;
			AutoOverrideJudgementDiffTimeMs = autoOverrideJudgementDiffTimeMs;
		}
	}
}
