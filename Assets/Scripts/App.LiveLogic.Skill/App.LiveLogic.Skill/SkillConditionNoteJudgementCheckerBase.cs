using System;
using System.Collections.Generic;
using FTLiveSimulator;
using ZLinq;
using ZLinq.Linq;

namespace App.LiveLogic.Skill
{
	public abstract class SkillConditionNoteJudgementCheckerBase : ISkillConditionChecker
	{
		private Func<ISkillConditionLiveFrameResult> _liveFrameResultGetter;

		private IReadOnlyList<int> _conditionValues;

		private readonly List<NoteSimulateJudgement> _targetJudgements = new List<NoteSimulateJudgement>(1);

		protected int _triggeredNoteId;

		public bool IsOverrideTimeMs { get; private set; }

		public int OverrideTimeMs { get; private set; }

		public void Initialize(Func<ISkillConditionLiveFrameResult> judgementResultGetter, IReadOnlyList<int> conditionValues, IReadOnlyList<IReadOnlySkillTarget> targets)
		{
			_liveFrameResultGetter = judgementResultGetter;
			_conditionValues = conditionValues;
			_targetJudgements.Clear();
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
			OnInitialize(judgementResultGetter, conditionValues, targets);
		}

		protected virtual void OnInitialize(Func<ISkillConditionLiveFrameResult> judgementResultGetter, IReadOnlyList<int> conditionValues, IReadOnlyList<IReadOnlySkillTarget> targets)
		{
		}

		public bool Check(out int hitCount)
		{
			Func<ISkillConditionLiveFrameResult> liveFrameResultGetter = _liveFrameResultGetter;
			IsOverrideTimeMs = false;
			_triggeredNoteId = -1;
			if (liveFrameResultGetter != null)
			{
				ISkillConditionLiveFrameResult skillConditionLiveFrameResult = liveFrameResultGetter();
				if (skillConditionLiveFrameResult == null)
				{
					throw new InvalidOperationException("Judgement result getter returned null.");
				}
				if (Check(skillConditionLiveFrameResult, _conditionValues, _targetJudgements, out hitCount))
				{
					int triggeredNoteId = _triggeredNoteId;
					if ((uint)triggeredNoteId >> 31 << 31 == 0)
					{
						IsOverrideTimeMs = true;
						OverrideTimeMs = skillConditionLiveFrameResult.GetNoteTimeMs(triggeredNoteId);
						return (uint)triggeredNoteId >> 31 == 0;
					}
					return true;
				}
				return false;
			}
			throw new InvalidOperationException("Judgement result getter returned null.");
		}

		public virtual void Reset()
		{
			IsOverrideTimeMs = false;
			OverrideTimeMs = 0;
			_triggeredNoteId = -1;
		}

		protected abstract bool Check(ISkillConditionLiveFrameResult liveFrameResult, IReadOnlyList<int> conditionValues, IReadOnlyList<NoteSimulateJudgement> targetJudgements, out int hitCount);
	}
}
