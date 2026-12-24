using System;
using FTLiveSimulator;

namespace App.LiveLogic.Skill
{
	public class LiveSkillExecuteTrigger : ISkillExecuteTrigger
	{
		private readonly int _skillIndex;

		public SkillExecuteTriggerResult UpdateTriggerCache { get; private set; }

		public LiveSkillExecuteTrigger(IReadOnlySkill skill)
		{
			_skillIndex = skill.MemberSkillIndex;
		}

		public SkillExecuteTriggerResult Update(IReadOnlySkillInput input)
		{
			ReadOnlySpan<SkillExecuteEvent> currentFrameExecuteLiveSkillEventList = input.GetCurrentFrameExecuteLiveSkillEventList();
			SkillExecuteTriggerResult skillExecuteTriggerResult;
			if (currentFrameExecuteLiveSkillEventList.Length >= 1)
			{
				int skillIndex = _skillIndex;
				ulong num = (uint)currentFrameExecuteLiveSkillEventList.Length;
				int num2 = 0;
				int num3 = 0;
				long num4 = (long)num;
				int num5 = 0;
				SkillExecuteEvent skillExecuteEvent;
				while (true)
				{
					skillExecuteEvent = currentFrameExecuteLiveSkillEventList[num5];
					if (num4 == 1L)
					{
						break;
					}
					int num6 = num5 + 1;
					long num7 = num4 + -1L;
					int num8 = ((skillIndex == skillExecuteEvent.Index) ? 1 : num3);
					num2 = ((skillIndex != skillExecuteEvent.Index) ? num2 : skillExecuteEvent.TimeMs);
					num3 = num8;
					num4 = num7;
					num5 = num6;
				}
				skillExecuteTriggerResult = new SkillExecuteTriggerResult((((skillIndex == skillExecuteEvent.Index) ? 1 : num3) & 0xFF) != 0, (skillIndex != skillExecuteEvent.Index) ? num2 : skillExecuteEvent.TimeMs, 0);
			}
			else
			{
				skillExecuteTriggerResult = default;
			}
			UpdateTriggerCache = skillExecuteTriggerResult;
			return skillExecuteTriggerResult;
		}
	}
}
