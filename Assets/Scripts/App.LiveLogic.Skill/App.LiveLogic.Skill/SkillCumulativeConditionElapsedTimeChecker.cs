using System.Collections.Generic;

namespace App.LiveLogic.Skill
{
	public class SkillCumulativeConditionElapsedTimeChecker : SkillCumulativeConditionTimeCheckerBase
	{
		private int _timeMsSpawn;

		private int _timeMsCounter;

		private int _checkTimeMs;

		private int _cumulativeCount;

		protected override void OnInitialize(int currentTimeMs, IReadOnlyList<int> conditionValues)
		{
			int num = conditionValues[0];
			_checkTimeMs = currentTimeMs;
			_timeMsSpawn = num * 1000;
			Reset();
		}

		protected override int UpdateCumulativeCount(int currentTime, IReadOnlyList<int> conditionValues)
		{
			int timeMsCounter = _timeMsCounter;
			int checkTimeMs = _checkTimeMs;
			int timeMsSpawn = _timeMsSpawn;
			_timeMsCounter = currentTime - checkTimeMs + timeMsCounter;
			_checkTimeMs = currentTime;
			int num;
			if (currentTime - checkTimeMs + timeMsCounter < timeMsSpawn)
			{
				num = 0;
			}
			else
			{
				_timeMsCounter = currentTime - checkTimeMs + timeMsCounter - timeMsSpawn;
				num = 1;
			}
			int cumulativeCount = _cumulativeCount;
			_cumulativeCount = cumulativeCount + num;
			return cumulativeCount + num;
		}

		public override void Reset()
		{
			_timeMsCounter = 0;
			_cumulativeCount = 0;
		}
	}
}
