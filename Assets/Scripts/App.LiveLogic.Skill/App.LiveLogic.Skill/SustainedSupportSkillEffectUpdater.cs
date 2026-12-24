using System.Collections.Generic;

namespace App.LiveLogic.Skill
{
	public sealed class SustainedSupportSkillEffectUpdater
	{
		private readonly Queue<ISkillEffectUpdater> _effectUpdaterQueue = new Queue<ISkillEffectUpdater>(4);

		private readonly SustainedSupportSkillEffectUpdateResult _result;

		private readonly ISkillConditionChecker _conditionChecker;

		private bool _isEnabled;

		private ISkillEffectUpdater _currentEffectUpdater;

		public int Phase { get; private set; }

		public void AddEffectUpdater(ISkillEffectUpdater updater)
		{
			int phase = updater.Phase;
			Queue<ISkillEffectUpdater> effectUpdaterQueue = _effectUpdaterQueue;
			Phase = phase;
			effectUpdaterQueue.Enqueue(updater);
		}

		public SustainedSupportSkillEffectUpdater(ISkillConditionChecker conditionChecker)
		{
			_result = new SustainedSupportSkillEffectUpdateResult();
			_conditionChecker = conditionChecker;
			_isEnabled = false;
		}

		public ISustainedSupportSkillEffectUpdateResult Update(float deltaTime, IReadOnlySkillInput input, SkillExecuteTriggerResult executeResult)
		{
			((List<long>)_result.UpdateSkillEffectStateIds)?.Clear();
			ISkillEffectUpdater currentEffectUpdater;
			int timeMs;
			int num2;
			if (executeResult.IsTrigger)
			{
				currentEffectUpdater = _currentEffectUpdater;
				if (currentEffectUpdater != null)
				{
					uint num = ((currentEffectUpdater != null) ? 1u : 0u) & 1u;
					timeMs = executeResult.TimeMs;
					num2 = (int)num;
					goto IL_0104;
				}
				timeMs = executeResult.TimeMs;
			}
			else
			{
				timeMs = input.TimeMs;
				currentEffectUpdater = _currentEffectUpdater;
				if (currentEffectUpdater != null)
				{
					num2 = ((currentEffectUpdater != null) ? 1 : 0) & 1;
					goto IL_0104;
				}
				if (!executeResult.IsTrigger)
				{
					_isEnabled = false;
					return _result;
				}
			}
			goto IL_04e2;
			IL_03fc:
			ISkillEffectUpdater currentEffectUpdater2 = _currentEffectUpdater;
			if (currentEffectUpdater2 != null)
			{
				IReadOnlySkillEffectState effectState = currentEffectUpdater2.EffectState;
				bool flag = _currentEffectUpdater.Update(deltaTime, input, executeResult, finishFrame: true);
				_result.AddUpdateEffectId(effectState.StateId);
				_isEnabled = false;
			}
			else
			{
				_isEnabled = false;
			}
			return _result;
			IL_0104:
			SkillSimulateState simulateState = currentEffectUpdater.EffectState.SimulateState;
			bool flag2;
			int num4;
			if (simulateState != SkillSimulateState.EndFrame)
			{
				int num3 = (executeResult.IsTrigger ? num2 : 0);
				flag2 = ((executeResult.IsTrigger ? num2 : 0) & 1) != 0;
				num4 = num3;
			}
			else
			{
				bool flag3 = _currentEffectUpdater.Update(deltaTime, input, default);
				_effectUpdaterQueue.Enqueue(_currentEffectUpdater);
				_currentEffectUpdater = null;
				int num5 = ((simulateState == SkillSimulateState.EndFrame) ? (executeResult.IsTrigger ? num2 : 0) : 0);
				flag2 = (((simulateState == SkillSimulateState.EndFrame) ? (executeResult.IsTrigger ? num2 : 0) : 0) & 1) != 0;
				num4 = num5;
			}
			ISkillEffectUpdater currentEffectUpdater3 = _currentEffectUpdater;
			if (currentEffectUpdater3 != null)
			{
				SkillSimulateState simulateState2 = currentEffectUpdater3.EffectState.SimulateState;
				if (simulateState2 == SkillSimulateState.ExecuteFrame)
				{
					((SkillEffectState)_currentEffectUpdater.EffectState).SetSimulateState(SkillSimulateState.Executing);
					if ((((simulateState2 == SkillSimulateState.ExecuteFrame) ? ((currentEffectUpdater3 != null) ? num4 : 0) : 0) & 1) == 0)
					{
						goto IL_03fc;
					}
					goto IL_04e2;
				}
				flag2 = (((currentEffectUpdater3 != null) ? num4 : 0) & 1) != 0;
			}
			if (!flag2)
			{
				goto IL_03fc;
			}
			IL_04e2:
			if (!_isEnabled)
			{
				_conditionChecker?.Reset();
				_isEnabled = true;
			}
			ISkillConditionChecker conditionChecker = _conditionChecker;
			ISkillEffectUpdater currentEffectUpdater4;
			if (conditionChecker != null)
			{
				bool flag4 = conditionChecker.Check(out var _);
				currentEffectUpdater4 = _currentEffectUpdater;
				if (!flag4)
				{
					if (currentEffectUpdater4 != null)
					{
						goto IL_06a0;
					}
					return _result;
				}
			}
			else
			{
				currentEffectUpdater4 = _currentEffectUpdater;
			}
			if (currentEffectUpdater4 == null)
			{
				_currentEffectUpdater = _effectUpdaterQueue.Dequeue();
				if (!_currentEffectUpdater.Update(deltaTime, input, new SkillExecuteTriggerResult(isTrigger: true, timeMs, 0)))
				{
					return _result;
				}
				ISkillEffectUpdater currentEffectUpdater5 = _currentEffectUpdater;
				_result.AddUpdateEffectId(currentEffectUpdater5.EffectState.StateId);
				return _result;
			}
			IL_06a0:
			if (!currentEffectUpdater4.UpdateCumulativeValueOnly())
			{
				return _result;
			}
			ISkillEffectUpdater currentEffectUpdater6 = _currentEffectUpdater;
			_result.AddUpdateEffectId(currentEffectUpdater6.EffectState.StateId);
			return _result;
		}
	}
}
