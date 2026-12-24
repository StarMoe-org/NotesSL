using FTLiveSimulator;

namespace App.LiveBase
{
	public interface INoteJudgementHandle
	{
		int EnhanceJudgementTiming(IJudgementTimingChangeParameter parameter, bool isGekisouSkill = false);

		void DisableEnhanceJudgementTiming(int uniqueId);

		int EnableJudgementRelaxPercentGreaterEquals(float factor, NoteSimulateJudgement minimumJudgement, bool isGekisouSkill = false);

		void DisableJudgementRelaxPercentGreaterEquals(int uniqueId);
	}
}
