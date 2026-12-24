namespace App.LiveLogic.Skill
{
	public class ConditionSkillExecuteTrigger : ISkillExecuteTrigger
	{
		private readonly ISkillConditionChecker _conditionChecker;

		private SkillExecuteTriggerResult _UpdateTriggerCache;

		public int HitCountCache { get; private set; }

		public ConditionSkillExecuteTrigger(ISkillConditionChecker conditionChecker)
		{
			_conditionChecker = conditionChecker;
			_UpdateTriggerCache = default;
		}

		public SkillExecuteTriggerResult Update(IReadOnlySkillInput input)
		{
			ISkillConditionChecker conditionChecker = _conditionChecker;
			if (conditionChecker != null)
			{
				bool flag = conditionChecker.Check(out var hitCount);
				ISkillConditionChecker conditionChecker2 = _conditionChecker;
				HitCountCache = hitCount;
				if ((!flag) ? conditionChecker2.IsOverrideEndTimeMs : conditionChecker2.IsOverrideTimeMs)
				{
					ISkillConditionChecker conditionChecker3 = _conditionChecker;
					if (flag)
					{
						int overrideTimeMs = conditionChecker3.OverrideTimeMs;
						_UpdateTriggerCache = new SkillExecuteTriggerResult(flag, overrideTimeMs, hitCount, isOverrideTimeMs: true);
						return new SkillExecuteTriggerResult(flag, overrideTimeMs, hitCount, isOverrideTimeMs: true);
					}
					int overrideEndTimeMs = conditionChecker3.OverrideEndTimeMs;
					_UpdateTriggerCache = new SkillExecuteTriggerResult(flag, overrideEndTimeMs, hitCount, isOverrideTimeMs: true);
					return new SkillExecuteTriggerResult(flag, overrideEndTimeMs, hitCount, isOverrideTimeMs: true);
				}
				int timeMs = input.TimeMs;
				_UpdateTriggerCache = new SkillExecuteTriggerResult(flag, timeMs, hitCount);
				return new SkillExecuteTriggerResult(flag, timeMs, hitCount);
			}
			_UpdateTriggerCache = default;
			return default;
		}
	}
}
