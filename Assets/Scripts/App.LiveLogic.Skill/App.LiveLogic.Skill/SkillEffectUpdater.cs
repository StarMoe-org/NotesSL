using System;

namespace App.LiveLogic.Skill
{
	public class SkillEffectUpdater : ISkillEffectUpdater
	{
		private readonly IReadOnlySkillEffect _effect;

		private readonly SkillEffectState _state;

		private readonly ISkillConditionChecker _conditionChecker;

		private readonly ISkillConditionChecker _skillReleaseConditionChecker;

		private readonly CumulativeValueCounter _cumulativeValueCounter;

		public IReadOnlySkillEffectState EffectState => _state;

		public int Phase { get; set; }

		public SkillEffectUpdater(SkillEffectState state, ISkillConditionChecker conditionChecker, ISkillCumulativeConditionChecker cumulativeConditionChecker, ISkillConditionChecker skillReleaseConditionChecker)
		{
			_effect = state.SkillEffect;
			_state = state;
			_conditionChecker = conditionChecker;
			_skillReleaseConditionChecker = skillReleaseConditionChecker;
			if (cumulativeConditionChecker != null)
			{
				_cumulativeValueCounter = new CumulativeValueCounter(cumulativeConditionChecker);
				CumulativeValueCounter cumulativeValueCounter = _cumulativeValueCounter;
				SkillEffectState state2 = _state;
				state2.SetCumulativeCount(cumulativeValueCounter.GetCumulativeValue());
				state2.SetCumulativeConditionInfo(cumulativeConditionChecker.CumulativeUnitCount, cumulativeConditionChecker.CumulativeMaxCount);
			}
		}

		public void Stay()
		{
			_state.SetSimulateState(SkillSimulateState.Stay);
		}

		public bool Update(float deltaTime, IReadOnlySkillInput input, SkillExecuteTriggerResult triggerResult, bool finishFrame = false)
		{
			SkillSimulateState simulateState = _state.SimulateState;
			if (simulateState <= SkillSimulateState.ExecuteFrame)
			{
				if (simulateState == SkillSimulateState.Stay)
				{
					return UpdateStay(deltaTime, input, triggerResult.IsTrigger, triggerResult.TimeMs);
				}
				if (simulateState == SkillSimulateState.ExecuteFrame)
				{
					bool flag = UpdateExecuteFrame(0f, input, finishFrame, GetFinishTimeMs(input, triggerResult));
					return true;
				}
			}
			else
			{
				if (simulateState == SkillSimulateState.Executing)
				{
					return UpdateExecuting(0f, input, finishFrame, GetFinishTimeMs(input, triggerResult));
				}
				if (simulateState == SkillSimulateState.EndFrame)
				{
					bool flag2 = UpdateEndFrame(deltaTime, input);
					return true;
				}
			}
			throw new ArgumentOutOfRangeException();
		}

		private static int GetFinishTimeMs(IReadOnlySkillInput input, SkillExecuteTriggerResult triggerResult)
		{
			if ((triggerResult.IsOverrideTimeMs ? 1uL : 0uL) << 32 != 0L)
			{
				return triggerResult.TimeMs;
			}
			return input.TimeMs;
		}

		private bool UpdateStay(float deltaTime, IReadOnlySkillInput input, bool executeFrame, int executeTimeMs)
		{
			bool flag = _conditionChecker?.Check(out var _) ?? true;
			if (flag && executeFrame)
			{
				SkillEffectState state = _state;
				state.SetSimulateState(SkillSimulateState.ExecuteFrame);
				state.SetExecuteTimeMs(executeTimeMs);
				UpdateCumulativeValue();
			}
			return flag && executeFrame;
		}

		private bool UpdateExecuteFrame(float deltaTime, IReadOnlySkillInput input, bool finishFrame, int finishFrameTimeMs)
		{
			int timeMs = input.TimeMs;
			SkillEffectState state = _state;
			if (finishFrame)
			{
				state.SetFinishTimeMs(finishFrameTimeMs);
				state.SetSimulateState(SkillSimulateState.EndFrame);
			}
			else if (_skillReleaseConditionChecker == null)
			{
				IReadOnlySkillEffect effect = _effect;
				int executeTimeMs = state.ExecuteTimeMs;
				float activationTimeSecond = effect.ActivationTimeSecond;
				state = _state;
				if (activationTimeSecond * 1000f + state.ExtendedTimeMs > (float)(timeMs - executeTimeMs))
				{
					state.SetSimulateState(SkillSimulateState.Executing);
				}
				else
				{
					state.SetSimulateState(SkillSimulateState.EndFrame);
					state.SetFinishTimeMs(input.TimeMs);
				}
			}
			else
			{
				state.SetSimulateState(SkillSimulateState.Executing);
			}
			UpdateCumulativeValue();
			return true;
		}

		private bool UpdateExecuting(float deltaTime, IReadOnlySkillInput input, bool finishFrame, int finishFrameTimeMs)
		{
			int timeMs = input.TimeMs;
			SkillEffectState state = _state;
			int executeTimeMs = state.ExecuteTimeMs;
			ISkillConditionChecker skillReleaseConditionChecker = _skillReleaseConditionChecker;
			state.SetElapsedTimeMs(timeMs - executeTimeMs);
			bool flag;
			if (skillReleaseConditionChecker == null)
			{
				flag = false;
			}
			else
			{
				flag = skillReleaseConditionChecker.Check(out var _);
				state = _state;
			}
			bool flag2 = IsActivationTimeExpired(state, input.TimeMs);
			if (flag || finishFrame || flag2)
			{
				SkillEffectState state2 = _state;
				state2.SetSimulateState(SkillSimulateState.EndFrame);
				int num;
				if (flag)
				{
					ISkillConditionChecker skillReleaseConditionChecker2 = _skillReleaseConditionChecker;
					num = ((skillReleaseConditionChecker2 != null && skillReleaseConditionChecker2.IsOverrideTimeMs) ? _skillReleaseConditionChecker.OverrideTimeMs : ((!finishFrame) ? input.TimeMs : finishFrameTimeMs));
				}
				else if (finishFrame)
				{
					num = finishFrameTimeMs;
				}
				else
				{
					IReadOnlySkillEffect effect = _effect;
					int executeTimeMs2 = state2.ExecuteTimeMs;
					float num2 = (float)Math.Ceiling(effect.ActivationTimeSecond * 1000f + _state.ExtendedTimeMs);
					int num3;
					if (num2 == float.PositiveInfinity)
					{
						num3 = int.MinValue;
					}
					else
					{
						float num4 = num2;
						num3 = ((num4 == num4) ? ((!(num4 < 2.1474836E+09f)) ? int.MaxValue : ((num4 > -2.1474836E+09f) ? ((int)num4) : int.MinValue)) : 0);
					}
					num = num3 + executeTimeMs2;
				}
				if (input.MusicLengthMs >= 1)
				{
					int musicLengthMs = input.MusicLengthMs;
					num = ((num >= musicLengthMs) ? musicLengthMs : num);
				}
				_state.SetFinishTimeMs(num);
			}
			else
			{
				UpdateCumulativeValue();
			}
			return flag || finishFrame || flag2;
		}

		private bool UpdateEndFrame(float deltaTime, IReadOnlySkillInput input)
		{
			SkillEffectState state = _state;
			CumulativeValueCounter cumulativeValueCounter = _cumulativeValueCounter;
			state.SetSimulateState(SkillSimulateState.Stay);
			cumulativeValueCounter?.ResetCumulativeValue();
			return true;
		}

		internal static bool IsActivationTimeExpired(IReadOnlySkillEffectState state, int timeMs)
		{
			IReadOnlySkillEffect skillEffect = state.SkillEffect;
			int executeTimeMs = state.ExecuteTimeMs;
			float activationTimeSecond = skillEffect.ActivationTimeSecond;
			float extendedTimeMs = state.ExtendedTimeMs;
			return skillEffect.ActivationTimeSecond > 0f && activationTimeSecond * 1000f + extendedTimeMs < (float)(timeMs - executeTimeMs);
		}

		public bool UpdateCumulativeValueOnly()
		{
			CumulativeValueCounter cumulativeValueCounter = _cumulativeValueCounter;
			if (cumulativeValueCounter != null)
			{
				UpdateCumulativeValue();
			}
			return cumulativeValueCounter != null;
		}

		private void UpdateCumulativeValue()
		{
			CumulativeValueCounter cumulativeValueCounter = _cumulativeValueCounter;
			if (cumulativeValueCounter != null)
			{
				cumulativeValueCounter.Update();
				CumulativeValueCounter cumulativeValueCounter2 = _cumulativeValueCounter;
				_state.SetCumulativeCount(cumulativeValueCounter2.GetCumulativeValue());
			}
		}
	}
}
