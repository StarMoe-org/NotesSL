using System;
using System.Collections.Generic;
using FTLiveSimulator;
using ZLinq;
using ZLinq.Linq;

namespace App.LiveLogic.Skill
{
	public abstract class SkillCumulativeConditionNoteJudgementCheckerBase : ISkillCumulativeConditionChecker
	{
		private Func<ISkillConditionLiveFrameResult> _liveFrameResultGetter;

		private IReadOnlyList<int> _conditionValues;

		private readonly List<NoteSimulateJudgement> _targetJudgements = new List<NoteSimulateJudgement>(1);

		private int _countMax;

		public virtual int InitCumulativeValue { get; protected set; }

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

		public int CumulativeMaxCount => _countMax;

		public void Initialize(Func<ISkillConditionLiveFrameResult> judgementResultGetter, IReadOnlyList<int> conditionValues, IReadOnlyList<IReadOnlySkillTarget> targets, int countMax)
		{
			_liveFrameResultGetter = judgementResultGetter;
			_conditionValues = conditionValues;
			List<NoteSimulateJudgement> targetJudgements = _targetJudgements;
			_countMax = countMax;
			targetJudgements.Clear();
			ValueEnumerable<FromEnumerable<IReadOnlySkillTarget>, IReadOnlySkillTarget> valueEnumerable = targets.AsValueEnumerable();
			ValueEnumerator<FromEnumerable<IReadOnlySkillTarget>, IReadOnlySkillTarget> enumerator = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable);
			using (FromEnumerable<IReadOnlySkillTarget> fromEnumerable = valueEnumerable.Enumerator)
			{
				IReadOnlySkillTarget current;
				while (fromEnumerable.TryGetNext(out current))
				{
					if (current.Judgement != NoteSimulateJudgement.None)
					{
						_targetJudgements.Add(current.Judgement);
					}
				}
			}
			int num = OnInitialize(judgementResultGetter, conditionValues);
		}

		protected virtual int OnInitialize(Func<ISkillConditionLiveFrameResult> judgementResultGetter, IReadOnlyList<int> conditionValues)
		{
			return 0;
		}

		public int UpdateCumulativeCount()
		{
			Func<ISkillConditionLiveFrameResult> liveFrameResultGetter = _liveFrameResultGetter;
			if (liveFrameResultGetter != null)
			{
				ISkillConditionLiveFrameResult skillConditionLiveFrameResult = liveFrameResultGetter();
				if (skillConditionLiveFrameResult == null)
				{
					throw new InvalidOperationException("Judgement result getter returned null.");
				}
				int num = UpdateCumulativeCount(skillConditionLiveFrameResult, _conditionValues, _targetJudgements);
				int countMax = _countMax;
				return (num >= countMax) ? countMax : num;
			}
			throw new InvalidOperationException("Judgement result getter returned null.");
		}

		public abstract void Reset();

		protected abstract int UpdateCumulativeCount(ISkillConditionLiveFrameResult liveFrameResult, IReadOnlyList<int> conditionValues, IReadOnlyList<NoteSimulateJudgement> targetJudgements);

		internal SkillCumulativeConditionNoteJudgementCheckerBase()
		{
		}
	}
}
