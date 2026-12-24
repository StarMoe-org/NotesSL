using System;
using System.Collections.Generic;

namespace App.LiveLogic.Skill
{
	public sealed class GekisouReachRankChecker : ISkillConditionChecker
	{
		private readonly Func<IReadOnlySkillInput?> _inputGetter;

		private int _targetRank;

		private bool _triggered;

		public GekisouReachRankChecker(Func<IReadOnlySkillInput?> inputGetter, IReadOnlyList<int> conditionValues)
		{
			_inputGetter = inputGetter;
			int count = conditionValues.Count;
			int targetRank;
			GekisouReachRankChecker gekisouReachRankChecker;
			if (count >= 1)
			{
				targetRank = conditionValues[0];
				gekisouReachRankChecker = ((count <= 0) ? null : this);
			}
			else
			{
				gekisouReachRankChecker = this;
				targetRank = 1;
			}
			gekisouReachRankChecker._targetRank = targetRank;
		}

		public bool Check(out int hitCount)
		{
			bool triggered = _triggered;
			hitCount = 0;
			if (triggered)
			{
				return false;
			}
			IReadOnlySkillInput readOnlySkillInput = _inputGetter();
			if (readOnlySkillInput == null)
			{
				return false;
			}
			if (readOnlySkillInput.PrevFrameGekisouRankConfirmed)
			{
				int prevFrameConfirmedMyGekisouRank = readOnlySkillInput.PrevFrameConfirmedMyGekisouRank;
				if (prevFrameConfirmedMyGekisouRank < 1)
				{
					return false;
				}
				if (prevFrameConfirmedMyGekisouRank > _targetRank)
				{
					return false;
				}
				_triggered = true;
				hitCount = 1;
				return true;
			}
			return false;
		}

		public void Reset()
		{
			_triggered = false;
		}
	}
}
