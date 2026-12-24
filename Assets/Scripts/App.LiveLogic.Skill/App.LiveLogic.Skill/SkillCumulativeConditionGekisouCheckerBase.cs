using System;
using System.Collections.Generic;
using App.LiveLogic.Gekisou;

namespace App.LiveLogic.Skill
{
	public abstract class SkillCumulativeConditionGekisouCheckerBase : ISkillCumulativeConditionChecker
	{
		private Func<IReadOnlyGekisouFrameResult> _gekisouFrameResultGetter;

		private IReadOnlyList<int> _conditionValues;

		private int _maxCount;

		public int InitCumulativeValue { get; }

		public int CumulativeUnitCount
		{
			get
			{
				IReadOnlyList<int> conditionValues = _conditionValues;
				if (conditionValues != null)
				{
					if (conditionValues.Count < 1)
					{
						return 0;
					}
					return _conditionValues[0];
				}
				return 0;
			}
		}

		public int CumulativeMaxCount => _maxCount;

		public void Initialize(Func<IReadOnlyGekisouFrameResult> gekisouFrameResultGetter, IReadOnlyList<int> conditionValues, int maxCount)
		{
			if (gekisouFrameResultGetter != null)
			{
				_gekisouFrameResultGetter = gekisouFrameResultGetter;
				_conditionValues = conditionValues;
				_maxCount = maxCount;
				return;
			}
			throw new ArgumentNullException("gekisouFrameResultGetter");
		}

		public int UpdateCumulativeCount()
		{
			IReadOnlyGekisouFrameResult readOnlyGekisouFrameResult = _gekisouFrameResultGetter();
			if (readOnlyGekisouFrameResult == null)
			{
				return 0;
			}
			int num = UpdateCumulativeCount(readOnlyGekisouFrameResult, _conditionValues);
			int maxCount = _maxCount;
			return (num >= maxCount) ? maxCount : num;
		}

		protected abstract int UpdateCumulativeCount(IReadOnlyGekisouFrameResult gekisouFrameResult, IReadOnlyList<int> conditionValues);

		public abstract void Reset();
	}
}
