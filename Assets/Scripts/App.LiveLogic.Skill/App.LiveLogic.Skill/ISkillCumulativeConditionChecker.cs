namespace App.LiveLogic.Skill
{
	public interface ISkillCumulativeConditionChecker
	{
		int InitCumulativeValue { get; }

		int CumulativeUnitCount => 0;

		int CumulativeMaxCount => 0;

		int UpdateCumulativeCount();

		void Reset();
	}
}
