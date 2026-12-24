using System;
using FTLiveSimulator;

namespace App
{
	public sealed class LiveJudgementTimingParameters : IJudgementTimingParameter
	{
		public IJudgementTimingUnit[] JudgementTimingSortedUnits { get; }

		public int BeforeMaxTimeMs { get; }

		public int AfterMaxTimeMs { get; }

		public LiveJudgementTimingParameters(IJudgementTimingUnit[] judgementTimingUnits)
		{
			JudgementTimingSortedUnits = judgementTimingUnits;
			IJudgementTimingUnit[] array = JudgementTimingSortedUnits;
			int num = array.Length;
			if ((long)(uint)num == 0L)
			{
				throw new IndexOutOfRangeException();
			}
			int beforeJudgeTimeMs = array[num + -1].BeforeJudgeTimeMs;
			IJudgementTimingUnit[] array2 = JudgementTimingSortedUnits;
			BeforeMaxTimeMs = beforeJudgeTimeMs;
			int num2 = array2.Length;
			if ((long)(uint)num2 == 0L)
			{
				throw new IndexOutOfRangeException();
			}
			AfterMaxTimeMs = array2[num2 + -1].AfterJudgeTimeMs;
		}
	}
}
