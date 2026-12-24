using System;
using System.Collections.Generic;
using App.LiveLogic.Gekisou;

namespace App.LiveLogic.Skill
{
	public class SkillCumulativeConditionGekisouJustCountPerNChecker : SkillCumulativeConditionGekisouCheckerBase
	{
		public override void Reset()
		{
		}

		protected override int UpdateCumulativeCount(IReadOnlyGekisouFrameResult gekisouFrameResult, IReadOnlyList<int> conditionValues)
		{
			int currentPlayingGekisouRangeIndex = gekisouFrameResult.CurrentPlayingGekisouRangeIndex;
			if ((uint)currentPlayingGekisouRangeIndex >> 31 << 31 == 0)
			{
				int justJudgedNoteCount = gekisouFrameResult.GetGekisouRangeState(currentPlayingGekisouRangeIndex).JustJudgedNoteCount;
				int num = conditionValues[0];
				int result;
				if ((float)Math.Floor((float)justJudgedNoteCount / (float)num) == float.PositiveInfinity)
				{
					result = int.MinValue;
				}
				else
				{
					float num2 = (float)Math.Floor((float)justJudgedNoteCount / (float)num);
					result = ((num2 == num2) ? ((!(num2 < 2.1474836E+09f)) ? int.MaxValue : ((num2 > -2.1474836E+09f) ? ((int)num2) : int.MinValue)) : 0);
				}
				return result;
			}
			return 0;
		}
	}
}
