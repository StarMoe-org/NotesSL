using System;
using System.Collections.Generic;
using FTLiveSimulator;
using ZLinq;
using ZLinq.Linq;

namespace App.LiveLogic.Skill
{
	public class SkillConditionNoteJudgementContinueCountChecker : SkillConditionNoteJudgementCheckerBase, ICountResettableChecker
	{
		private int _targetCount;

		private int _count;

		protected override void OnInitialize(Func<ISkillConditionLiveFrameResult> judgementResultGetter, IReadOnlyList<int> conditionValues, IReadOnlyList<IReadOnlySkillTarget> targets)
		{
			_targetCount = conditionValues[0];
			_count = 0;
		}

		protected override bool Check(ISkillConditionLiveFrameResult liveFrameResult, IReadOnlyList<int> conditionValues, IReadOnlyList<NoteSimulateJudgement> targetJudgements, out int hitCount)
		{
			hitCount = 0;
			ReadOnlySpan<int> currentFrameJudgementNoteIdList = liveFrameResult.GetCurrentFrameJudgementNoteIdList();
			bool result;
			if (currentFrameJudgementNoteIdList.Length >= 1)
			{
				long num = 0L;
				result = false;
				while (true)
				{
					int num2 = currentFrameJudgementNoteIdList[(int)num];
					NoteSimulateJudgement noteJudgement = liveFrameResult.GetNoteJudgement(num2);
					ValueEnumerable<FromEnumerable<NoteSimulateJudgement>, NoteSimulateJudgement> valueEnumerable = targetJudgements.AsValueEnumerable();
					ValueEnumerator<FromEnumerable<NoteSimulateJudgement>, NoteSimulateJudgement> enumerator = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable);
					using (FromEnumerable<NoteSimulateJudgement> fromEnumerable = valueEnumerable.Enumerator)
					{
						NoteSimulateJudgement current;
						while (fromEnumerable.TryGetNext(out current))
						{
							if (noteJudgement == current)
							{
								int targetCount = _targetCount;
								int count = _count;
								_count = count + 1;
								if (targetCount <= count + 1)
								{
									hitCount++;
									_count = 0;
									_triggeredNoteId = num2;
									result = true;
								}
							}
							else
							{
								_count = 0;
							}
						}
					}
					if (num + 1L == (uint)currentFrameJudgementNoteIdList.Length)
					{
						break;
					}
					num++;
				}
			}
			else
			{
				result = false;
			}
			return result;
		}

		public override void Reset()
		{
			_count = 0;
		}

		public void ResetCount()
		{
			Reset();
		}
	}
}
