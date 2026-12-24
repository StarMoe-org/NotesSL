using System;
using System.Collections.Generic;
using App.LiveLogic.Gekisou;

namespace App.LiveLogic.Skill
{
	public sealed class GekisouLiveStartChecker : ISkillConditionChecker
	{
		private readonly Func<IReadOnlyGekisouFrameResult?> _gekisouFrameResultGetter;

		private bool _triggered;

		public GekisouLiveStartChecker(Func<IReadOnlyGekisouFrameResult?> gekisouFrameResultGetter, IReadOnlyList<int> conditionValues)
		{
			_gekisouFrameResultGetter = gekisouFrameResultGetter;
		}

		public bool Check(out int hitCount)
		{
			hitCount = 0;
			if (_triggered)
			{
				return false;
			}
			if (_gekisouFrameResultGetter() == null)
			{
				return false;
			}
			_triggered = true;
			hitCount = 1;
			return true;
		}

		public void Reset()
		{
			_triggered = false;
		}
	}
}
