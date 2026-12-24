using System;

namespace App.LiveLogic.Skill
{
	public class SkillApplierController : IDisposable
	{
		private readonly SkillApplierContainer _skillApplierContainer;

		private readonly LimitFinishedHandler _limitFinishedHandler;

		private IReadOnlySkillEffectState _currentEffectState;

		public SkillApplierController(SkillApplierContainer container)
		{
			_skillApplierContainer = container;
			_limitFinishedHandler = OnLimitFinished;
		}

		public void Update(IReadOnlySkillFrameResult skillFrameResult)
		{
			ReadOnlySpan<IReadOnlySkillEffectState> currentFrameUpdateSkillEffect = skillFrameResult.GetCurrentFrameUpdateSkillEffect();
			if (currentFrameUpdateSkillEffect.Length >= 1)
			{
				long num = 0L;
				while (true)
				{
					IReadOnlySkillEffectState readOnlySkillEffectState = currentFrameUpdateSkillEffect[(int)num];
					IReadOnlySkillEffect skillEffect = readOnlySkillEffectState.SkillEffect;
					if (_skillApplierContainer.TryGetApplier(skillEffect.SkillEffectType, out var applier))
					{
						if (readOnlySkillEffectState.SimulateState == SkillSimulateState.ExecuteFrame)
						{
							int executeTimeMs = readOnlySkillEffectState.ExecuteTimeMs;
						}
						_currentEffectState = readOnlySkillEffectState;
						LimitFinishedHandler limitFinishedHandler = _limitFinishedHandler;
						applier.Update(readOnlySkillEffectState, skillFrameResult, limitFinishedHandler);
					}
					if (num + 1L == (uint)currentFrameUpdateSkillEffect.Length)
					{
						break;
					}
					num++;
				}
				_currentEffectState = null;
			}
			else
			{
				_currentEffectState = null;
			}
		}

		private void OnLimitFinished(long stateId, int finishTimeMs)
		{
			IReadOnlySkillEffectState currentEffectState = _currentEffectState;
			if (currentEffectState != null && currentEffectState.StateId == stateId)
			{
				SkillEffectState skillEffectState = (SkillEffectState)_currentEffectState;
				skillEffectState.SetFinishTimeMs(finishTimeMs);
				skillEffectState.SetSimulateState(SkillSimulateState.EndFrame);
			}
		}

		public void Dispose()
		{
			_skillApplierContainer.Dispose();
		}
	}
}
