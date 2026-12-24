using System;
using System.Collections.Generic;
using FTLiveSimulator;
using ZLinq;
using ZLinq.Linq;

namespace App.LiveLogic.Skill
{
	public class SkillCumulativeConditionNoteJudgementGreaterEqualsPerNChecker : SkillCumulativeConditionNoteJudgementCheckerBase
	{
		private int _judgementCount;

		public override void Reset()
		{
			_judgementCount = 0;
		}

		protected override int UpdateCumulativeCount(ISkillConditionLiveFrameResult liveFrameResult, IReadOnlyList<int> conditionValues, IReadOnlyList<NoteSimulateJudgement> targetJudgements)
		{
			ReadOnlySpan<int> currentFrameJudgementNoteIdList = liveFrameResult.GetCurrentFrameJudgementNoteIdList();
			if (currentFrameJudgementNoteIdList.Length >= 1)
			{
				long num = 0L;
				while (true)
				{
					NoteSimulateJudgement noteJudgement = liveFrameResult.GetNoteJudgement(currentFrameJudgementNoteIdList[(int)num]);
					ValueEnumerable<FromEnumerable<NoteSimulateJudgement>, NoteSimulateJudgement> valueEnumerable = targetJudgements.AsValueEnumerable();
					ValueEnumerator<FromEnumerable<NoteSimulateJudgement>, NoteSimulateJudgement> enumerator = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable);
					FromEnumerable<NoteSimulateJudgement> enumerator2 = valueEnumerable.Enumerator;
					Exception ex2;
					while (true)
					{
						bool flag;
						NoteSimulateJudgement current;
						int num2;
						try
						{
							flag = enumerator2.TryGetNext(out current);
						}
						catch (Exception ex)
						{
							ex2 = ex;
							num2 = 0;
							break;
						}
						if (flag)
						{
							if (noteJudgement < current)
							{
								continue;
							}
							_judgementCount++;
						}
						ex2 = null;
						num2 = 6;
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
			int num3 = conditionValues[0];
			int judgementCount = _judgementCount;
			int result;
			if ((float)Math.Floor((float)judgementCount / (float)num3) == float.PositiveInfinity)
			{
				result = int.MinValue;
			}
			else
			{
				float num4 = (float)Math.Floor((float)judgementCount / (float)num3);
				result = ((num4 == num4) ? ((!(num4 < 2.1474836E+09f)) ? int.MaxValue : ((num4 > -2.1474836E+09f) ? ((int)num4) : int.MinValue)) : 0);
			}
			return result;
		}
	}
}
