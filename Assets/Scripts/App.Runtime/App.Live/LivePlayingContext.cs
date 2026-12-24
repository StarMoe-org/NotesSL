using System;
using App.LiveLogic.Skill;

namespace App.Live
{
	public class LivePlayingContext : IDisposable
	{
		public SkillExecutor SkillExecutor { get; }

		public SkillInput SkillInput { get; }

		public SkillApplierController SkillApplierController { get; }

		public LivePresentationUpdater LivePresentationUpdater { get; }

		public SkillEffectPhaseResolver PhaseResolver { get; }

		public LivePlayingContext(SkillExecutor skillExecutor, SkillInput skillInput, SkillApplierController skillApplierController, LivePresentationUpdater livePresentationUpdater)
		{
			SkillExecutor = skillExecutor;
			SkillInput = skillInput;
			SkillApplierController = skillApplierController;
			LivePresentationUpdater = livePresentationUpdater;
			PhaseResolver = skillExecutor.PhaseResolver;
		}

		public void Dispose()
		{
			SkillApplierController?.Dispose();
			LivePresentationUpdater?.Dispose();
		}

		public void DisposePresentationOnly()
		{
			LivePresentationUpdater?.Dispose();
		}
	}
}
