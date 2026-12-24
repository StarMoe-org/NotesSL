using FTLiveSimulator;

namespace App.LiveBase
{
	public interface IJudgementNoteScoreUpFactorHandle
	{
		int AddJudgementNoteScoreUpFactor(int ownerId, int timeMs, NoteSimulateJudgement judgement, float factor, bool isGekisouSkill = false);

		void DisableJudgementNoteScoreUpFactor(int timeMs, int factorId, bool isGekisouSkill = false);
	}
}
