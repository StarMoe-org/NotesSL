namespace App.LiveLogic.Skill
{
	public class SkillConditionNotChecker : ISkillConditionChecker, ICountResettableChecker
	{
		private readonly ISkillConditionChecker _inner;

		public bool IsOverrideTimeMs => _inner.IsOverrideTimeMs;

		public int OverrideTimeMs => _inner.OverrideTimeMs;

		public bool IsOverrideEndTimeMs => false;

		public int OverrideEndTimeMs => 0;

		public SkillConditionNotChecker(ISkillConditionChecker inner)
		{
			_inner = inner;
		}

		public bool Check(out int hitCount)
		{
			return !_inner.Check(out hitCount);
		}

		public void Reset()
		{
			_inner.Reset();
		}

		public void ResetCount()
		{
			if (_inner is ICountResettableChecker countResettableChecker)
			{
				countResettableChecker.ResetCount();
			}
		}
	}
}
