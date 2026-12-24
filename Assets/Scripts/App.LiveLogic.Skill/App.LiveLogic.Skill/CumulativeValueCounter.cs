namespace App.LiveLogic.Skill
{
	public class CumulativeValueCounter
	{
		private readonly ISkillCumulativeConditionChecker _conditionChecker;

		private int _cumulativeValue;

		public CumulativeValueCounter(ISkillCumulativeConditionChecker checker)
		{
			_conditionChecker = checker;
			_cumulativeValue = checker.InitCumulativeValue;
		}

		public void Update()
		{
			_cumulativeValue = _conditionChecker.UpdateCumulativeCount();
		}

		public int GetCumulativeValue()
		{
			return _cumulativeValue;
		}

		public void ResetCumulativeValue()
		{
			int initCumulativeValue = _conditionChecker.InitCumulativeValue;
			ISkillCumulativeConditionChecker conditionChecker = _conditionChecker;
			_cumulativeValue = initCumulativeValue;
			conditionChecker.Reset();
		}
	}
}
