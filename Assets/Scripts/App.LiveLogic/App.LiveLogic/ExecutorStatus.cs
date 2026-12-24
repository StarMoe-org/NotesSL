using System.Collections.Generic;
using App.LiveLogic.Score;
using FTLiveSimulator;

namespace App.LiveLogic
{
	public class ExecutorStatus : IReadOnlyExecutorStatus
	{
		private readonly IReadOnlySimulatorStatus _simulatorStatus;

		public IReadOnlyComboParameter ComboParameter { get; }

		public IReadOnlyScoreParameter ScoreParameter { get; }

		public IReadOnlyLifeParameter LifeParameter { get; }

		public INoteSimulateResult GetNoteResultById(int noteId)
		{
			return _simulatorStatus.NoteSimulateResultDictionary.GetValueOrDefault(noteId);
		}

		public ExecutorStatus(IReadOnlySimulatorStatus simulatorStatus, IReadOnlyComboParameter comboParameter, IReadOnlyScoreParameter scoreParameter, IReadOnlyLifeParameter lifeParameter)
		{
			_simulatorStatus = simulatorStatus;
			ComboParameter = comboParameter;
			ScoreParameter = scoreParameter;
			LifeParameter = lifeParameter;
		}
	}
}
