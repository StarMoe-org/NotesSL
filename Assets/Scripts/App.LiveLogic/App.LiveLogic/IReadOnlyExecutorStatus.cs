using App.LiveLogic.Score;
using FTLiveSimulator;

namespace App.LiveLogic
{
	public interface IReadOnlyExecutorStatus
	{
		IReadOnlyComboParameter ComboParameter { get; }

		IReadOnlyScoreParameter ScoreParameter { get; }

		IReadOnlyLifeParameter LifeParameter { get; }

		INoteSimulateResult GetNoteResultById(int noteId);
	}
}
