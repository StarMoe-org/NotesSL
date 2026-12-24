namespace App.LiveLogic.Skill
{
	public interface ISkillConditionChecker
	{
		bool IsOverrideTimeMs => false;

		int OverrideTimeMs => 0;

		bool IsOverrideEndTimeMs => false;

		int OverrideEndTimeMs => 0;

		bool Check(out int hitCount);

		void Reset();
	}
}
