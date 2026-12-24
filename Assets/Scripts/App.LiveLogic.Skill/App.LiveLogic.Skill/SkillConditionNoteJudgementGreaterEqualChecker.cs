using System;
using System.Collections.Generic;
using FTLiveSimulator;
using ZLinq;
using ZLinq.Linq;

namespace App.LiveLogic.Skill
{
	public class SkillConditionNoteJudgementGreaterEqualChecker : SkillConditionNoteJudgementCheckerBase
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
					ValueEnumerable<FromEnumerable<NoteSimulateJudgement>, NoteSimulateJudgement> valueEnumerable = targetJudgements.AsValueEnumerable();
					ValueEnumerator<FromEnumerable<NoteSimulateJudgement>, NoteSimulateJudgement> enumerator = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable);
					FromEnumerable<NoteSimulateJudgement> enumerator2 = valueEnumerable.Enumerator;
					Exception ex2;
					while (true)
					{
						bool flag;
						int num3;
						try
						{
							if (enumerator2.TryGetNext(out var current))
							{
								flag = current.GreaterEqual(noteJudgement);
								goto IL_0106;
							}
						}
						catch (Exception ex)
						{
							ex2 = ex;
							num3 = 0;
							break;
						}
						ex2 = null;
						num3 = 6;
						break;
						IL_0106:
						if (!flag)
						{
							continue;
						}
						hitCount++;
						_triggeredNoteId = num2;
						ex2 = null;
						num3 = 6;
						result = true;
						break;
					}
					enumerator2.Dispose();
					if (ex2 == null)
					{
						if (num + 1L == (uint)currentFrameJudgementNoteIdList.Length)
						{
							break;
						}
						num++;
						continue;
					}
					throw ex2;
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
