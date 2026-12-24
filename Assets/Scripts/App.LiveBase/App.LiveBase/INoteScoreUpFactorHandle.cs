namespace App.LiveBase
{
	public interface INoteScoreUpFactorHandle
	{
		int AddNoteScoreUpFactor(int ownerId, int timeMs, float factor, bool isGekisouSkill = false);

		float GetScoreUpFactor(int factorId);

		void DisableNoteScoreUpFactor(int timeMs, int factorId, bool isGekisouSkill = false);
	}
}
