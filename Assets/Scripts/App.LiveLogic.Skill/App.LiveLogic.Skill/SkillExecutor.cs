using System;
using System.Collections.Generic;
using App.LiveBase;
using App.LiveLogic.Gekisou;
using ZLinq;
using ZLinq.Linq;

namespace App.LiveLogic.Skill
{
	public class SkillExecutor : ISkillDurationExtensionHandle
	{
		private class SkillUpdaterComparer : IComparer<ISkillUpdater>
		{
			public int Compare(ISkillUpdater a, ISkillUpdater b)
			{
				IReadOnlySkillState skillState = a.SkillState;
				IReadOnlySkillState skillState2 = b.SkillState;
				int num = 100.CompareTo(100);
				if (num == 0)
				{
					num = a.SkillState.SkillStateId.CompareTo(b.SkillState.SkillStateId);
				}
				return num;
			}
		}

		private readonly SkillStatus _status;

		private readonly SkillUpdaterInput _skillUpdaterInput = new SkillUpdaterInput();

		private readonly SkillFrameResult _frameResult;

		private readonly long[] _liveSkillIds;

		private readonly IReadOnlyDictionary<long, ISkillExecuteTrigger> _skillTriggers;

		private readonly long[] _sortedSkillTriggerIds;

		private readonly IReadOnlyDictionary<long, Queue<ISkillUpdater>> _skillUpdaterCacheDictionary;

		private readonly List<ISkillUpdater> _enableSkillUpdaters = new List<ISkillUpdater>(8);

		private readonly List<ISkillUpdater> _returnUpdaterCache = new List<ISkillUpdater>(8);

		private readonly List<ISkillUpdater> _supportSkillUpdaters = new List<ISkillUpdater>(8);

		private readonly SkillUpdaterComparer _updaterComparer = new SkillUpdaterComparer();

		private readonly SkillEffectPhaseResolver _phaseResolver;

		public SkillEffectPhaseResolver PhaseResolver => _phaseResolver;

		public SkillExecutor(ISkillDataContainer skillDataContainer, SkillTargetMusicType targetMusicType = SkillTargetMusicType.None, IReadOnlyList<ISkillMember> indexSortList = null, IReadOnlyList<ISkillMember> skillSortList = null, IReadOnlyDictionary<long, ISkillMemberPower> memberCardPowers = null, Func<int> lifeGetter = null, Func<int> lifeLimitGetter = null, Func<ISkillConditionLiveFrameResult> frameResultGetter = null, bool gekisouEnabled = true, IReadOnlyLiveMusicScore musicScore = null, Func<float> randomProvider = null, SkillEffectPhaseResolver phaseResolver = null, Func<IReadOnlyGekisouFrameResult> gekisouFrameResultGetter = null)
		{
			IReadOnlyList<ISkillMember> memberIndexSortList = ((indexSortList == null) ? Array.Empty<ISkillMember>() : indexSortList);
			IReadOnlyList<ISkillMember> memberSkillOrderSortList = ((skillSortList == null) ? Array.Empty<ISkillMember>() : skillSortList);
			if (memberCardPowers == null)
			{
				Dictionary<long, ISkillMemberPower> dictionary = new Dictionary<long, ISkillMemberPower>();
			}
			if (musicScore != null)
			{
				IReadOnlyList<IReadOnlyGekisouRange> gekisouRanges = musicScore.GetGekisouRanges();
			}
			Dictionary<long, ISkillExecuteTrigger> dictionary2;
			Dictionary<long, Queue<ISkillUpdater>> dictionary3;
			ArgumentException ex;
			if (phaseResolver != null)
			{
				_phaseResolver = phaseResolver;
				_status = new SkillStatus(skillDataContainer, null, null, null);
				_frameResult = new SkillFrameResult(_status);
				SkillConditionCheckerFactory skillConditionCheckerFactory = new SkillConditionCheckerFactory(frameResultGetter, lifeGetter, memberIndexSortList, targetMusicType, null, (gekisouFrameResultGetter == null) ? ((Func<IReadOnlyGekisouFrameResult>)(() => _frameResult.SkillInput?.GekisouFrameResult)) : gekisouFrameResultGetter, () => _frameResult.SkillInput, memberSkillOrderSortList, _status);
				SkillCumulativeConditionCheckerFactory skillCumulativeConditionCheckerFactory = new SkillCumulativeConditionCheckerFactory(frameResultGetter, lifeGetter, lifeLimitGetter, memberSkillOrderSortList, (gekisouFrameResultGetter == null) ? ((Func<IReadOnlyGekisouFrameResult>)(() => _frameResult.SkillInput?.GekisouFrameResult)) : gekisouFrameResultGetter);
				Dictionary<long, ISkillEffectUpdater> effectUpdaterDictionary = new Dictionary<long, ISkillEffectUpdater>();
				ValueEnumerable<FromEnumerable<KeyValuePair<long, IReadOnlySkillEffectState>>, KeyValuePair<long, IReadOnlySkillEffectState>> valueEnumerable = _status.SkillEffectStateDictionary.AsValueEnumerable();
				ValueEnumerator<FromEnumerable<KeyValuePair<long, IReadOnlySkillEffectState>>, KeyValuePair<long, IReadOnlySkillEffectState>> enumerator = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable);
				using (FromEnumerable<KeyValuePair<long, IReadOnlySkillEffectState>> fromEnumerable = valueEnumerable.Enumerator)
				{
					KeyValuePair<long, IReadOnlySkillEffectState> current;
					while (fromEnumerable.TryGetNext(out current))
					{
						SkillEffectState skillEffectStateInstance = _status.GetSkillEffectStateInstance(current.Key);
						IReadOnlySkillState parentSkillState = skillEffectStateInstance.ParentSkillState;
						IReadOnlySkillEffect skillEffect = skillEffectStateInstance.SkillEffect;
						int memberSkillIndex = parentSkillState.Skill.MemberSkillIndex;
						ISkillEffectUpdater skillEffectUpdater = CreateEffectUpdater(skillEffectStateInstance, skillConditionCheckerFactory.CreateChecker(skillEffect.SkillConditions, memberSkillIndex, randomProvider, isExecuteLimitReset: false), skillCumulativeConditionCheckerFactory.CreateChecker(skillEffect.SkillCumulativeCondition, memberSkillIndex), skillConditionCheckerFactory.CreateChecker(skillEffect.SkillReleaseConditions, memberSkillIndex, randomProvider, isExecuteLimitReset: false));
						skillEffectUpdater.Phase = _phaseResolver.GetPhase(skillEffect.SkillEffectType);
						effectUpdaterDictionary.Add(current.Key, skillEffectUpdater);
					}
				}
				IReadOnlyList<IReadOnlySkill> liveSkillOrderList = _status.LiveSkillOrderList;
				int count = liveSkillOrderList.Count;
				_liveSkillIds = new long[count];
				if (count >= 1)
				{
					int num = 0;
					long num2 = 0L;
					while (true)
					{
						_liveSkillIds[(nint)num2] = liveSkillOrderList[num].Id;
						if (num2 + 1L == (uint)count)
						{
							break;
						}
						num++;
						num2++;
					}
				}
				dictionary2 = new Dictionary<long, ISkillExecuteTrigger>();
				dictionary3 = new Dictionary<long, Queue<ISkillUpdater>>();
				_supportSkillUpdaters = new List<ISkillUpdater>(8);
				Span<IReadOnlySkillState> span = _status.SkillStateDictionary.Values.AsValueEnumerable().OrderByDescending(GetTriggerPriority).ToArray()
					.AsSpan();
				if (span.Length < 1)
				{
					goto IL_0a68;
				}
				long num3 = 0L;
				while (true)
				{
					IReadOnlySkillState readOnlySkillState = span[(int)num3];
					long skillStateId = readOnlySkillState.SkillStateId;
					IReadOnlySkill skill = readOnlySkillState.Skill;
					long id = skill.Id;
					bool flag = dictionary3.TryAdd(id, new Queue<ISkillUpdater>(3));
					SkillState skillStateInstance = _status.GetSkillStateInstance(skillStateId);
					ISkillEffectUpdater[] effectUpdaters = (from u in readOnlySkillState.SkillEffectStateList.AsValueEnumerable()
						select effectUpdaterDictionary[u.StateId]).ToArray();
					SkillType type = skill.Type;
					Func<IReadOnlySkillInput, bool> triggerGate;
					if (type > (SkillType)2)
					{
						if (type == SkillType.Support)
						{
							triggerGate = null;
							goto IL_08f0;
						}
						GekisouMissionType gekisouMissionType;
						if (type != SkillType.Gekisou)
						{
							if (type != SkillType.GekisouSupport)
							{
								break;
							}
							if (gekisouEnabled && _status.GekisouSkillOrderList.AsValueEnumerable().Any((IReadOnlySkill u) => u.MemberSkillIndex == skill.MemberSkillIndex))
							{
								gekisouMissionType = skill.GekisouMissionType;
								triggerGate = CreateGekisouTriggerGate(gekisouMissionType);
								goto IL_08f0;
							}
						}
						else if (gekisouEnabled)
						{
							gekisouMissionType = skill.GekisouMissionType;
							triggerGate = CreateGekisouTriggerGate(gekisouMissionType);
							goto IL_08f0;
						}
					}
					else if (type != SkillType.Leader)
					{
						if (type != SkillType.Live)
						{
							ex = new ArgumentOutOfRangeException();
							throw ex;
						}
						LiveSkillUpdater item = new LiveSkillUpdater(skillStateInstance, effectUpdaters);
						if (!dictionary2.ContainsKey(id))
						{
							dictionary2.Add(id, new LiveSkillExecuteTrigger(skill));
						}
						dictionary3[id].Enqueue(item);
					}
					IL_0a1f:
					if (num3 + 1L == (uint)span.Length)
					{
						goto IL_0a68;
					}
					num3++;
					continue;
					IL_08f0:
					ConditionSkillUpdater item2 = new ConditionSkillUpdater(skillStateInstance, effectUpdaters, skillConditionCheckerFactory, randomProvider, triggerGate);
					_supportSkillUpdaters.Add(item2);
					goto IL_0a1f;
				}
				ex = new ArgumentOutOfRangeException();
			}
			else
			{
				ex = new ArgumentNullException("phaseResolver");
			}
			throw ex;
			IL_0a68:
			_skillTriggers = dictionary2;
			_sortedSkillTriggerIds = (from result in dictionary2.Keys.AsValueEnumerable()
				orderby result
				select result).ToArray();
			_skillUpdaterCacheDictionary = dictionary3;
			static int GetTriggerPriority(IReadOnlySkillState skillState)
			{
				return 10;
			}
		}

		public void BeginFrame(float deltaTime, IReadOnlySkillInput input)
		{
			_frameResult.Clear();
			SkillUpdaterInput skillUpdaterInput = _skillUpdaterInput;
			skillUpdaterInput.SkillInput = null;
			skillUpdaterInput.Phase = 0;
			_skillUpdaterInput.SkillInput = input;
			_frameResult.SkillInput = input;
			_frameResult.CurrentMusicTimeMillSeconds = input.TimeMs;
			foreach (ISkillUpdater enableSkillUpdater in _enableSkillUpdaters)
			{
				enableSkillUpdater.BeginFrame();
			}
			foreach (ISkillUpdater supportSkillUpdater in _supportSkillUpdaters)
			{
				supportSkillUpdater.BeginFrame();
			}
			long[] sortedSkillTriggerIds = _sortedSkillTriggerIds;
			int num = sortedSkillTriggerIds.Length;
			if (num >= 1)
			{
				long num2 = 0L;
				uint num3 = (uint)num;
				while (true)
				{
					if ((uint)num2 >= num3)
					{
						throw new IndexOutOfRangeException();
					}
					IReadOnlyDictionary<long, ISkillExecuteTrigger> skillTriggers = _skillTriggers;
					if (skillTriggers == null)
					{
						throw new NullReferenceException();
					}
					long num4 = sortedSkillTriggerIds[(nint)num2];
					SkillExecuteTriggerResult triggerResult = skillTriggers[num4].Update(input);
					if (triggerResult.IsTrigger)
					{
						ISkillUpdater skillUpdater = ExecuteUpdater(num4, triggerResult, input);
					}
					int num5 = sortedSkillTriggerIds.Length;
					if (num2 + 1L >= num5)
					{
						break;
					}
					num2++;
					num3 = (uint)num5;
				}
				SortEnableUpdaters();
			}
			else
			{
				SortEnableUpdaters();
			}
		}

		public IReadOnlySkillFrameResult UpdatePhase(float deltaTime, int phase)
		{
			_frameResult.ClearEffectStates();
			_skillUpdaterInput.Phase = phase;
			foreach (ISkillUpdater enableSkillUpdater in _enableSkillUpdaters)
			{
				IReadOnlySkillState skillState = enableSkillUpdater.SkillState;
				IReadOnlySkillUpdaterResult readOnlySkillUpdaterResult = enableSkillUpdater.Update(deltaTime, _skillUpdaterInput);
				_frameResult.AddCurrentFrameUpdateSkillState(skillState);
				ValueEnumerable<FromEnumerable<IReadOnlySkillEffectState>, IReadOnlySkillEffectState> valueEnumerable = skillState.SkillEffectStateList.AsValueEnumerable();
				ValueEnumerator<FromEnumerable<IReadOnlySkillEffectState>, IReadOnlySkillEffectState> enumerator2 = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable);
				using FromEnumerable<IReadOnlySkillEffectState> fromEnumerable = valueEnumerable.Enumerator;
				IReadOnlySkillEffectState current2;
				while (fromEnumerable.TryGetNext(out current2))
				{
					if (current2.SimulateState != SkillSimulateState.Stay)
					{
						int phase2 = _phaseResolver.GetPhase(current2.SkillEffect.SkillEffectType);
						if (phase < 1 || phase2 == phase)
						{
							_frameResult.AddCurrentFrameUpdateSkillEffectState(current2);
						}
					}
				}
			}
			foreach (ISkillUpdater supportSkillUpdater in _supportSkillUpdaters)
			{
				IReadOnlySkillState skillState2 = supportSkillUpdater.SkillState;
				IReadOnlySkillUpdaterResult readOnlySkillUpdaterResult2 = supportSkillUpdater.Update(deltaTime, _skillUpdaterInput);
				_frameResult.AddCurrentFrameUpdateSkillState(skillState2);
				ValueEnumerable<FromEnumerable<IReadOnlySkillEffectState>, IReadOnlySkillEffectState> valueEnumerable2 = readOnlySkillUpdaterResult2.UpdatedSkillEffectStateList.AsValueEnumerable();
				ValueEnumerator<FromEnumerable<IReadOnlySkillEffectState>, IReadOnlySkillEffectState> enumerator4 = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable2);
				using FromEnumerable<IReadOnlySkillEffectState> fromEnumerable2 = valueEnumerable2.Enumerator;
				IReadOnlySkillEffectState current4;
				while (fromEnumerable2.TryGetNext(out current4))
				{
					if (current4.SimulateState != SkillSimulateState.Stay)
					{
						int phase3 = _phaseResolver.GetPhase(current4.SkillEffect.SkillEffectType);
						if (phase < 1 || phase3 == phase)
						{
							_frameResult.AddCurrentFrameUpdateSkillEffectState(current4);
						}
					}
				}
			}
			return _frameResult;
		}

		public void EndFrame()
		{
			_returnUpdaterCache.Clear();
			foreach (ISkillUpdater enableSkillUpdater in _enableSkillUpdaters)
			{
				if (enableSkillUpdater.SkillState.SimulateState == SkillSimulateState.Stay)
				{
					_returnUpdaterCache.Add(enableSkillUpdater);
				}
			}
			foreach (ISkillUpdater item in _returnUpdaterCache)
			{
				ReturnUpdater(item);
			}
		}

		public IReadOnlySkillFrameResult CollectAllEffectStates()
		{
			_frameResult.ClearEffectStates();
			_frameResult.ClearSkillStates();
			foreach (ISkillUpdater enableSkillUpdater in _enableSkillUpdaters)
			{
				IReadOnlySkillState skillState = enableSkillUpdater.SkillState;
				_frameResult.AddCurrentFrameUpdateSkillState(skillState);
				ValueEnumerable<FromEnumerable<IReadOnlySkillEffectState>, IReadOnlySkillEffectState> valueEnumerable = skillState.SkillEffectStateList.AsValueEnumerable();
				ValueEnumerator<FromEnumerable<IReadOnlySkillEffectState>, IReadOnlySkillEffectState> enumerator2 = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable);
				using FromEnumerable<IReadOnlySkillEffectState> fromEnumerable = valueEnumerable.Enumerator;
				IReadOnlySkillEffectState current;
				while (fromEnumerable.TryGetNext(out current))
				{
					if (current.SimulateState != SkillSimulateState.Stay)
					{
						_frameResult.AddCurrentFrameUpdateSkillEffectState(current);
					}
				}
			}
			foreach (ISkillUpdater supportSkillUpdater in _supportSkillUpdaters)
			{
				IReadOnlySkillState skillState2 = supportSkillUpdater.SkillState;
				_frameResult.AddCurrentFrameUpdateSkillState(skillState2);
				ValueEnumerable<FromEnumerable<IReadOnlySkillEffectState>, IReadOnlySkillEffectState> valueEnumerable2 = skillState2.SkillEffectStateList.AsValueEnumerable();
				ValueEnumerator<FromEnumerable<IReadOnlySkillEffectState>, IReadOnlySkillEffectState> enumerator4 = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable2);
				using FromEnumerable<IReadOnlySkillEffectState> fromEnumerable2 = valueEnumerable2.Enumerator;
				IReadOnlySkillEffectState current2;
				while (fromEnumerable2.TryGetNext(out current2))
				{
					if (current2.SimulateState != SkillSimulateState.Stay)
					{
						_frameResult.AddCurrentFrameUpdateSkillEffectState(current2);
					}
				}
			}
			return _frameResult;
		}

		private ISkillUpdater ExecuteUpdater(long skillId, SkillExecuteTriggerResult triggerResult, IReadOnlySkillInput input)
		{
			ISkillUpdater skillUpdater = _skillUpdaterCacheDictionary[skillId].Dequeue();
			skillUpdater.Execute(triggerResult, input);
			_enableSkillUpdaters.Add(skillUpdater);
			return skillUpdater;
		}

		private void ReturnUpdater(ISkillUpdater updater)
		{
			long skillId = updater.SkillState.SkillId;
			bool flag = _enableSkillUpdaters.Remove(updater);
			_skillUpdaterCacheDictionary[skillId].Enqueue(updater);
		}

		private void SortEnableUpdaters()
		{
			InsertionSort(_enableSkillUpdaters, _updaterComparer);
		}

		private ISkillEffectUpdater CreateEffectUpdater(SkillEffectState state, ISkillConditionChecker conditionChecker, ISkillCumulativeConditionChecker cumulativeConditionChecker, ISkillConditionChecker skillReleaseConditionChecker)
		{
			return new SkillEffectUpdater(state, ((uint)(state.ParentSkillState.Skill.Type + -3) >= 3u) ? conditionChecker : null, cumulativeConditionChecker, skillReleaseConditionChecker);
		}

		public static void InsertionSort<T>(List<T> list, IComparer<T> comparer)
		{
			int count = list.Count;
			if (count < 2)
			{
				return;
			}
			int num = 1;
			while (true)
			{
				T val = list[num];
				int num2 = num;
				while (comparer.Compare(list[num2 + -1], val) >= 1)
				{
					list[num2] = list[num2 + -1];
					if (num2 > 1)
					{
						num2 += -1;
						continue;
					}
					num2 = 0;
					break;
				}
				list[num2] = val;
				if (num + 1 == count)
				{
					break;
				}
				num++;
			}
		}

		private static Func<IReadOnlySkillInput, bool> CreateGekisouTriggerGate(GekisouMissionType missionType)
		{
			return (IReadOnlySkillInput input) =>
			{
				IReadOnlyGekisouFrameResult gekisouFrameResult = input.GekisouFrameResult;
				if (gekisouFrameResult == null)
				{
					return false;
				}
				if (missionType == GekisouMissionType.All)
				{
					return true;
				}
				ReadOnlySpan<int> currentFrameStateUpdateRangeIndexList = gekisouFrameResult.CurrentFrameStateUpdateRangeIndexList;
				if (currentFrameStateUpdateRangeIndexList.Length >= 1)
				{
					long num = 0L;
					while (true)
					{
						if (gekisouFrameResult.GetGekisouMissionType(currentFrameStateUpdateRangeIndexList[(int)num]) == missionType)
						{
							return true;
						}
						if (num + 1L == (uint)currentFrameStateUpdateRangeIndexList.Length)
						{
							break;
						}
						num++;
					}
				}
				int currentPlayingGekisouRangeIndex = gekisouFrameResult.CurrentPlayingGekisouRangeIndex;
				return (uint)currentPlayingGekisouRangeIndex >> 31 << 31 == 0 && ((gekisouFrameResult.GetGekisouMissionType(currentPlayingGekisouRangeIndex) == missionType) ? true : false);
			};
		}

		public void ExtendMemberLiveSkillDuration(int memberSkillIndex, float extensionMs)
		{
			_status.ExtendMemberLiveSkillDuration(memberSkillIndex, extensionMs);
		}
	}
}
