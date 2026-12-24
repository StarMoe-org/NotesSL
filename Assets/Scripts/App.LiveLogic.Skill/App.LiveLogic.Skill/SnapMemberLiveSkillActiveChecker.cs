using System;
using FTLiveSimulator;

namespace App.LiveLogic.Skill
{
	public sealed class SnapMemberLiveSkillActiveChecker : ISkillConditionChecker
	{
		private readonly Func<ISkillConditionLiveFrameResult> _frameResultGetter;

		private readonly int _memberSkillIndex;

		public SnapMemberLiveSkillActiveChecker(Func<ISkillConditionLiveFrameResult> frameResultGetter, int memberSkillIndex)
		{
			_frameResultGetter = frameResultGetter;
			_memberSkillIndex = memberSkillIndex;
		}

		public bool Check(out int hitCount)
		{
			Func<ISkillConditionLiveFrameResult> frameResultGetter = _frameResultGetter;
			hitCount = 0;
			if (frameResultGetter != null)
			{
				ISkillConditionLiveFrameResult skillConditionLiveFrameResult = frameResultGetter();
				if (skillConditionLiveFrameResult == null)
				{
					return false;
				}
				ReadOnlySpan<SkillExecuteEvent> currentFrameExecuteLiveSkillEventList = skillConditionLiveFrameResult.GetCurrentFrameExecuteLiveSkillEventList();
				if (currentFrameExecuteLiveSkillEventList.Length < 1)
				{
					return false;
				}
				int memberSkillIndex = _memberSkillIndex;
				int num = currentFrameExecuteLiveSkillEventList.Length;
				int num2 = 0;
				while (memberSkillIndex != currentFrameExecuteLiveSkillEventList[num2].Index)
				{
					if (num != 1)
					{
						num2++;
						num += -1;
						continue;
					}
					return false;
				}
				hitCount = 1;
				return true;
			}
			return false;
		}

		public void Reset()
		{
		}
	}
}
