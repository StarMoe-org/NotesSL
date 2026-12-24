using FTLiveSimulator;

namespace App.LiveBase
{
	public interface IReadOnlyLiveAutoSettings
	{
		bool IsAutoPlay { get; }

		NoteSimulateJudgement AutoPlayJudgement { get; }

		bool IsAutoOverrideJudgementDiffTimeMs { get; }

		int AutoOverrideJudgementDiffTimeMs { get; }
	}
}
