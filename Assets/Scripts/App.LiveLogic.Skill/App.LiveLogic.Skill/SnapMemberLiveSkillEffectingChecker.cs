using System;
using System.Collections.Generic;
using FTLiveSimulator;

namespace App.LiveLogic.Skill
{
	public sealed class SnapMemberLiveSkillEffectingChecker : ISkillConditionChecker
	{
		private readonly Func<ISkillConditionLiveFrameResult> _frameResultGetter;

		private readonly Func<IReadOnlySkillInput> _skillInputGetter;

		private readonly IReadOnlySkillStatus _skillStatus;

		private readonly int _memberSkillIndex;

		private List<IReadOnlySkillEffectState> _liveSkillEffectStates;

		public bool IsOverrideTimeMs { get; private set; }

		public int OverrideTimeMs { get; private set; }

		public SnapMemberLiveSkillEffectingChecker(Func<ISkillConditionLiveFrameResult> frameResultGetter, Func<IReadOnlySkillInput> skillInputGetter, IReadOnlySkillStatus skillStatus, int memberSkillIndex)
		{
			_frameResultGetter = frameResultGetter;
			_skillInputGetter = skillInputGetter;
			_skillStatus = skillStatus;
			_memberSkillIndex = memberSkillIndex;
		}

		public bool Check(out int hitCount)
		{
			hitCount = 0;
			Func<ISkillConditionLiveFrameResult> frameResultGetter = _frameResultGetter;
			IsOverrideTimeMs = false;
			bool flag;
			if (frameResultGetter != null)
			{
				ISkillConditionLiveFrameResult skillConditionLiveFrameResult = frameResultGetter();
				if (skillConditionLiveFrameResult != null)
				{
					ReadOnlySpan<SkillExecuteEvent> currentFrameExecuteLiveSkillEventList = skillConditionLiveFrameResult.GetCurrentFrameExecuteLiveSkillEventList();
					if (currentFrameExecuteLiveSkillEventList.Length < 1)
					{
						goto IL_0162;
					}
					int memberSkillIndex = _memberSkillIndex;
					int num = currentFrameExecuteLiveSkillEventList.Length;
					int num2 = 0;
					SkillExecuteEvent skillExecuteEvent;
					while (true)
					{
						skillExecuteEvent = currentFrameExecuteLiveSkillEventList[num2];
						if (memberSkillIndex == skillExecuteEvent.Index)
						{
							break;
						}
						if (num == 1)
						{
							goto IL_0162;
						}
						num2++;
						num += -1;
					}
					IsOverrideTimeMs = true;
					OverrideTimeMs = skillExecuteEvent.TimeMs;
					hitCount = 1;
					flag = true;
					return flag;
				}
			}
			flag = false;
			return flag;
			IL_0162:
			Func<IReadOnlySkillInput> skillInputGetter = _skillInputGetter;
			if (skillInputGetter != null)
			{
				IReadOnlySkillInput readOnlySkillInput = skillInputGetter();
				if (readOnlySkillInput != null)
				{
					List<IReadOnlySkillEffectState> liveSkillEffectStates = _liveSkillEffectStates;
					if (liveSkillEffectStates == null)
					{
						_liveSkillEffectStates = CollectLiveSkillEffectStates();
						liveSkillEffectStates = _liveSkillEffectStates;
					}
					using (List<IReadOnlySkillEffectState>.Enumerator enumerator = liveSkillEffectStates.GetEnumerator())
					{
						while (true)
						{
							flag = enumerator.MoveNext();
							if (!flag)
							{
								break;
							}
							IReadOnlySkillEffectState current = enumerator.Current;
							if ((uint)current.SimulateState >> 1 << 1 != 2 || SkillEffectUpdater.IsActivationTimeExpired(current, readOnlySkillInput.TimeMs))
							{
								continue;
							}
							hitCount = 1;
							break;
						}
					}
					return flag;
				}
			}
			flag = false;
			return flag;
		}

		public void Reset()
		{
		}

		private List<IReadOnlySkillEffectState> CollectLiveSkillEffectStates()
		{
			List<IReadOnlySkillEffectState> list = new List<IReadOnlySkillEffectState>();
			foreach (IReadOnlySkillEffectState value in _skillStatus.SkillEffectStateDictionary.Values)
			{
				IReadOnlySkill skill = value.ParentSkillState.Skill;
				if (skill.Type == SkillType.Live && skill.MemberSkillIndex == _memberSkillIndex)
				{
					list.Add(value);
				}
			}
			return list;
		}
	}
}
