namespace App.LiveLogic.Skill
{
	public struct SkillExecuteTriggerResult
	{
		public bool IsTrigger { get; }

		public int TimeMs { get; }

		public int HitCount { get; }

		public bool IsOverrideTimeMs { get; }

		public SkillExecuteTriggerResult(bool isTrigger, int timeMs, int hitCount, bool isOverrideTimeMs = false)
		{
			IsTrigger = isTrigger;
			TimeMs = timeMs;
			HitCount = hitCount;
			IsOverrideTimeMs = isOverrideTimeMs;
		}
	}
}
