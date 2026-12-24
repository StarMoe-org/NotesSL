using System;
using System.Collections.Generic;

namespace App.LiveLogic.Skill
{
	public class SkillConditionElapsedTimeChecker : SkillConditionTimeCheckerBase, ICountResettableChecker
	{
		private int _timeMsSpawn;

		private int _timeMsCounter;

		private int _checkTimeMs;

		protected override void OnInitialize(int currentTimeMs, IReadOnlyList<int> conditionValues)
		{
			int num = conditionValues[0];
			_checkTimeMs = currentTimeMs;
			_timeMsSpawn = num * 1000;
			_timeMsCounter = 0;
		}

		protected override bool Check(int currentTime, IReadOnlyList<int> conditionValues, out int hitCount)
		{
			hitCount = 0;
			int timeMsCounter = _timeMsCounter;
			int checkTimeMs = _checkTimeMs;
			int timeMsSpawn = _timeMsSpawn;
			_timeMsCounter = currentTime - checkTimeMs + timeMsCounter;
			_checkTimeMs = currentTime;
			if (currentTime - checkTimeMs + timeMsCounter >= timeMsSpawn)
			{
				_timeMsCounter = currentTime - checkTimeMs + timeMsCounter - timeMsSpawn;
				hitCount = 1;
			}
			return currentTime - checkTimeMs + timeMsCounter >= timeMsSpawn;
		}

		public override void Reset()
		{
			Func<ISkillConditionLiveFrameResult> frameResultGetter = _frameResultGetter;
			_timeMsCounter = 0;
			int checkTimeMs;
			if (frameResultGetter == null)
			{
				checkTimeMs = 0;
			}
			else
			{
				ISkillConditionLiveFrameResult skillConditionLiveFrameResult = frameResultGetter();
				if (skillConditionLiveFrameResult != null)
				{
					int currentSimulateTimeMs = skillConditionLiveFrameResult.GetCurrentSimulateTimeMs();
					int? num = null;
					checkTimeMs = new int?(currentSimulateTimeMs).GetValueOrDefault();
				}
				else
				{
					checkTimeMs = 0;
				}
			}
			_checkTimeMs = checkTimeMs;
		}

		public void ResetCount()
		{
			Reset();
		}
	}
}
