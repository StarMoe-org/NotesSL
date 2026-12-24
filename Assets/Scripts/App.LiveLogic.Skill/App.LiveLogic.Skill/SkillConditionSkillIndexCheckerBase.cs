using System;
using System.Collections.Generic;

namespace App.LiveLogic.Skill
{
	public abstract class SkillConditionSkillIndexCheckerBase : ISkillConditionChecker
	{
		private Func<ISkillConditionLiveFrameResult> _liveFrameResultGetter;

		private int _skillIndex;

		private IReadOnlyList<int> _conditionValues;

		public void Initialize(int skillIndex, Func<ISkillConditionLiveFrameResult> judgementResultGetter, IReadOnlyList<int> conditionValues)
		{
			_liveFrameResultGetter = judgementResultGetter;
			_skillIndex = skillIndex;
			_conditionValues = conditionValues;
			OnInitialize(skillIndex, judgementResultGetter, conditionValues);
		}

		protected virtual void OnInitialize(int skillIndex, Func<ISkillConditionLiveFrameResult> judgementResultGetter, IReadOnlyList<int> conditionValues)
		{
		}

		public bool Check(out int hitCount)
		{
			Func<ISkillConditionLiveFrameResult> liveFrameResultGetter = _liveFrameResultGetter;
			if (liveFrameResultGetter != null)
			{
				ISkillConditionLiveFrameResult skillConditionLiveFrameResult = liveFrameResultGetter();
				if (skillConditionLiveFrameResult == null)
				{
					throw new InvalidOperationException("Judgement result getter returned null.");
				}
				return Check(_skillIndex, skillConditionLiveFrameResult, _conditionValues, out hitCount);
			}
			throw new InvalidOperationException("Judgement result getter returned null.");
		}

		public virtual void Reset()
		{
		}

		protected abstract bool Check(int skillIndex, ISkillConditionLiveFrameResult liveFrameResult, IReadOnlyList<int> conditionValues, out int hitCount);
	}
}
