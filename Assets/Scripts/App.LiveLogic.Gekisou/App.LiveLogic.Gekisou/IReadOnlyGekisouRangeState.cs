using App.LiveBase;

namespace App.LiveLogic.Gekisou
{
	public interface IReadOnlyGekisouRangeState
	{
		IReadOnlyGekisouRange GekisouRange { get; }

		GekisouRangeSimulateState SimulateState { get; }

		int TimeToGekisouRangeMs { get; }

		int JustJudgedNoteCount { get; }

		int RawJustJudgementCount { get; }

		LuckScore LuckScore { get; }

		int Combo { get; }

		int LastJustJudgedNoteTimeMs => -1;

		int LastComboJudgedNoteTimeMs => -1;

		bool TryGetComboReachedNoteTimeMsInLastUpdate(int threshold, out int noteTimeMs)
		{
			noteTimeMs = -1;
			return false;
		}
	}
}
