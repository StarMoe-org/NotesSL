using System;
using System.Collections.Generic;
using FTLiveSimulator;

namespace App.LiveLogic.Skill
{
	public class SkillConditionSameMemberLiveSkillActivatedChecker : SkillConditionSkillIndexCheckerBase
	{
		protected override bool Check(int skillIndex, ISkillConditionLiveFrameResult liveFrameResult, IReadOnlyList<int> conditionValues, out int hitCount)
		{
			hitCount = 0;
			ReadOnlySpan<SkillExecuteEvent> currentFrameExecuteLiveSkillEventList = liveFrameResult.GetCurrentFrameExecuteLiveSkillEventList();
			int num;
			bool result;
			if (currentFrameExecuteLiveSkillEventList.Length >= 1)
			{
				if (currentFrameExecuteLiveSkillEventList[0].Index == skillIndex)
				{
					num = 1;
					result = true;
				}
				else
				{
					int num2 = 1;
					long num3 = 1L;
					while (true)
					{
						if (currentFrameExecuteLiveSkillEventList.Length != num2)
						{
							if (currentFrameExecuteLiveSkillEventList[(int)num3].Index != skillIndex)
							{
								num2++;
								num3++;
								continue;
							}
							num = 1;
							break;
						}
						num = 0;
						break;
					}
					result = num2 < currentFrameExecuteLiveSkillEventList.Length;
				}
			}
			else
			{
				num = 0;
				result = false;
			}
			hitCount = num;
			return result;
		}
	}
}
