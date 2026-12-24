using System;
using System.Collections.Generic;
using FTLiveSimulator;
using ZLinq;
using ZLinq.Linq;

namespace App.LiveLogic.Skill
{
	public class SkillConditionNoteJudgementLessEqualChecker : SkillConditionNoteJudgementCheckerBase
	{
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
					if (noteJudgement != NoteSimulateJudgement.None && noteJudgement != NoteSimulateJudgement.Pass)
					{
						ValueEnumerable<FromEnumerable<NoteSimulateJudgement>, NoteSimulateJudgement> valueEnumerable = targetJudgements.AsValueEnumerable();
						ValueEnumerator<FromEnumerable<NoteSimulateJudgement>, NoteSimulateJudgement> enumerator = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable);
						FromEnumerable<NoteSimulateJudgement> enumerator2 = valueEnumerable.Enumerator;
						Exception ex2;
						while (true)
						{
							bool flag;
							try
							{
								if (enumerator2.TryGetNext(out var current))
								{
									flag = current.LessEqual(noteJudgement);
									goto IL_0135;
								}
							}
							catch (Exception ex)
							{
								ex2 = ex;
								break;
							}
							ex2 = null;
							break;
							IL_0135:
							if (!flag)
							{
								continue;
							}
							hitCount++;
							_triggeredNoteId = num2;
							ex2 = null;
							result = true;
							break;
						}
						enumerator2.Dispose();
						if (ex2 != null)
						{
							throw ex2;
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
	}
}
