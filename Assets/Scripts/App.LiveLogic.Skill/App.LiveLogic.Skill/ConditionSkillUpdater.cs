using System;
using System.Collections.Generic;
using ZLinq;
using ZLinq.Linq;

namespace App.LiveLogic.Skill
{
	public class ConditionSkillUpdater : ISkillUpdater
	{
		private readonly Dictionary<long, ConditionSkillExecuteTrigger> _triggerDictionary;

		private long[] _sortedTriggerIds;

		private readonly Dictionary<long, ISkillConditionChecker> _oneShotConditionCheckerDictionary;

		private readonly Dictionary<long, Stack<ISkillEffectUpdater>> _oneShotEffectUpdaterStackDictionary;

		private readonly Dictionary<long, SustainedSupportSkillEffectUpdater> _sustainedEffectUpdaterDictionary;

		private readonly Dictionary<long, IReadOnlySkillEffect> _effectDictionary;

		private readonly Dictionary<long, IReadOnlySkillEffectState> _effectStateDictionary;

		private readonly Dictionary<long, int> _executeCountByEffectId = new Dictionary<long, int>();

		private readonly Dictionary<long, ISkillConditionChecker> _executeLimitResetCheckerDictionary = new Dictionary<long, ISkillConditionChecker>();

		private readonly List<ISkillEffectUpdater> _executingOneShotEffectUpdaters = new List<ISkillEffectUpdater>();

		private readonly List<ISkillEffectUpdater> _tmpEffectUpdaters = new List<ISkillEffectUpdater>();

		private readonly SkillUpdaterResult _result;

		private bool _triggerCheckedThisFrame;

		private readonly Dictionary<long, SkillExecuteTriggerResult> _triggerResultCache = new Dictionary<long, SkillExecuteTriggerResult>();

		private readonly SkillState _skillState;

		private readonly Func<IReadOnlySkillInput, bool> _triggerGate;

		public IReadOnlySkillState SkillState => _skillState;

		public ConditionSkillUpdater(SkillState state, IReadOnlyList<ISkillEffectUpdater> effectUpdaters, SkillConditionCheckerFactory conditionCheckerFactory, Func<float> randomProvider, Func<IReadOnlySkillInput, bool> triggerGate = null)
		{
			_triggerGate = triggerGate;
			if (state != null)
			{
				_skillState = state;
				_result = new SkillUpdaterResult();
				_triggerDictionary = new Dictionary<long, ConditionSkillExecuteTrigger>();
				_oneShotConditionCheckerDictionary = new Dictionary<long, ISkillConditionChecker>();
				_oneShotEffectUpdaterStackDictionary = new Dictionary<long, Stack<ISkillEffectUpdater>>();
				_executingOneShotEffectUpdaters = new List<ISkillEffectUpdater>();
				_tmpEffectUpdaters = new List<ISkillEffectUpdater>(effectUpdaters.Count);
				_sustainedEffectUpdaterDictionary = new Dictionary<long, SustainedSupportSkillEffectUpdater>();
				_effectDictionary = new Dictionary<long, IReadOnlySkillEffect>();
				_effectStateDictionary = new Dictionary<long, IReadOnlySkillEffectState>();
				int memberSkillIndex = state.Skill.MemberSkillIndex;
				ValueEnumerable<FromEnumerable<ISkillEffectUpdater>, ISkillEffectUpdater> valueEnumerable = effectUpdaters.AsValueEnumerable();
				ValueEnumerator<FromEnumerable<ISkillEffectUpdater>, ISkillEffectUpdater> enumerator = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable);
				using (FromEnumerable<ISkillEffectUpdater> fromEnumerable = valueEnumerable.Enumerator)
				{
					ISkillEffectUpdater current;
					while (fromEnumerable.TryGetNext(out current))
					{
						IReadOnlySkillEffectState effectState = current.EffectState;
						IReadOnlySkillEffect skillEffect = effectState.SkillEffect;
						_effectDictionary[skillEffect.EffectId] = skillEffect;
						_effectStateDictionary[effectState.StateId] = effectState;
						long effectId = skillEffect.EffectId;
						if (!_triggerDictionary.TryGetValue(effectId, out var _))
						{
							ConditionSkillExecuteTrigger value2 = new ConditionSkillExecuteTrigger(conditionCheckerFactory.CreateChecker(skillEffect.SkillTriggerConditions, memberSkillIndex, randomProvider, isExecuteLimitReset: false));
							_triggerDictionary[effectId] = value2;
						}
						if (skillEffect.EffectExecuteLimitCount >= 1 && skillEffect.EffectExecuteLimitResetConditions != null && skillEffect.EffectExecuteLimitResetConditions.Count >= 1 && !_executeLimitResetCheckerDictionary.ContainsKey(effectId))
						{
							ISkillConditionChecker skillConditionChecker = conditionCheckerFactory.CreateChecker(skillEffect.EffectExecuteLimitResetConditions, memberSkillIndex, randomProvider, isExecuteLimitReset: true);
							if (skillConditionChecker != null)
							{
								_executeLimitResetCheckerDictionary[effectId] = skillConditionChecker;
							}
						}
						switch (skillEffect.SkillTriggerType)
						{
						case SkillTriggerType.Sustained:
							if (!_sustainedEffectUpdaterDictionary.ContainsKey(effectId))
							{
								SustainedSupportSkillEffectUpdater value4 = new SustainedSupportSkillEffectUpdater(conditionCheckerFactory.CreateChecker(skillEffect.SkillConditions, memberSkillIndex, randomProvider, isExecuteLimitReset: false));
								_sustainedEffectUpdaterDictionary[effectId] = value4;
							}
							_sustainedEffectUpdaterDictionary[effectId].AddEffectUpdater(current);
							break;
						default:
							throw new ArgumentOutOfRangeException();
						case SkillTriggerType.OneShot:
						{
							Stack<ISkillEffectUpdater> stack;
							if (_oneShotEffectUpdaterStackDictionary.TryGetValue(effectId, out var value3))
							{
								stack = value3;
							}
							else
							{
								stack = new Stack<ISkillEffectUpdater>();
								_oneShotEffectUpdaterStackDictionary[effectId] = stack;
							}
							if (!_oneShotConditionCheckerDictionary.ContainsKey(effectId))
							{
								ISkillConditionChecker skillConditionChecker2 = conditionCheckerFactory.CreateChecker(skillEffect.SkillConditions, memberSkillIndex, randomProvider, isExecuteLimitReset: false);
								if (skillConditionChecker2 != null)
								{
									_oneShotConditionCheckerDictionary[effectId] = skillConditionChecker2;
								}
							}
							stack.Push(current);
							break;
						}
						}
					}
				}
				_sortedTriggerIds = (from id in _triggerDictionary.Keys.AsValueEnumerable()
					orderby id
					select id).ToArray();
				return;
			}
			throw new ArgumentNullException("state");
		}

		public void BeginFrame()
		{
			_triggerCheckedThisFrame = false;
		}

		public void Execute(SkillExecuteTriggerResult triggerResult, IReadOnlySkillInput input)
		{
			throw new NotImplementedException();
		}

		public IReadOnlySkillUpdaterResult Update(float deltaTime, IReadOnlySkillUpdaterInput input)
		{
			_result.Clear();
			IReadOnlySkillInput skillInput = input.SkillInput;
			int phase = input.Phase;
			_tmpEffectUpdaters.Clear();
			foreach (ISkillEffectUpdater executingOneShotEffectUpdater in _executingOneShotEffectUpdaters)
			{
				int phase2 = executingOneShotEffectUpdater.Phase;
				if (phase < 1 || phase2 == phase)
				{
					bool flag = executingOneShotEffectUpdater.Update(deltaTime, skillInput, default);
					IReadOnlySkillEffectState effectState = executingOneShotEffectUpdater.EffectState;
					if (effectState.SimulateState != SkillSimulateState.Stay)
					{
						_result.AddUpdatedEffectState(effectState);
					}
					if (effectState.SimulateState == SkillSimulateState.Stay)
					{
						_tmpEffectUpdaters.Add(executingOneShotEffectUpdater);
					}
				}
			}
			if (!_triggerCheckedThisFrame)
			{
				Dictionary<long, SkillExecuteTriggerResult> triggerResultCache = _triggerResultCache;
				_triggerCheckedThisFrame = true;
				triggerResultCache.Clear();
				if (!skillInput.IsLiveFinished)
				{
					Func<IReadOnlySkillInput, bool> triggerGate = _triggerGate;
					Dictionary<long, ISkillConditionChecker>.Enumerator enumerator2;
					if (triggerGate != null)
					{
						if (!triggerGate(skillInput))
						{
							goto IL_048f;
						}
						enumerator2 = _executeLimitResetCheckerDictionary.GetEnumerator();
					}
					else
					{
						enumerator2 = _executeLimitResetCheckerDictionary.GetEnumerator();
					}
					try
					{
						while (enumerator2.MoveNext())
						{
							KeyValuePair<long, ISkillConditionChecker> current2 = enumerator2.Current;
							if (current2.Value.Check(out var _))
							{
								bool flag2 = _executeCountByEffectId.Remove(current2.Key);
							}
						}
					}
					finally
					{
						enumerator2.Dispose();
					}
					long[] sortedTriggerIds = _sortedTriggerIds;
					int num = sortedTriggerIds.Length;
					if (num >= 1)
					{
						int num2 = 0;
						long num3 = 0L;
						int num4 = 0;
						while (true)
						{
							if ((uint)num2 >= (uint)num)
							{
								throw new IndexOutOfRangeException();
							}
							Dictionary<long, ConditionSkillExecuteTrigger> triggerDictionary = _triggerDictionary;
							if (triggerDictionary == null)
							{
								throw new NullReferenceException();
							}
							long key = sortedTriggerIds[(nint)num3];
							ConditionSkillExecuteTrigger conditionSkillExecuteTrigger = triggerDictionary[key];
							_triggerResultCache[key] = conditionSkillExecuteTrigger.Update(skillInput);
							num = sortedTriggerIds.Length;
							if (num4 + 1 >= num)
							{
								break;
							}
							num2 = num4 + 1;
							num3 = (uint)(num4 + 1);
							num4++;
						}
					}
				}
			}
			IL_048f:
			long[] sortedTriggerIds2 = _sortedTriggerIds;
			int num5 = sortedTriggerIds2.Length;
			if (num5 >= 1)
			{
				int num6 = 0;
				long num7 = 0L;
				int num8 = 0;
				while (true)
				{
					if ((uint)num6 >= (uint)num5)
					{
						throw new IndexOutOfRangeException();
					}
					Dictionary<long, SkillExecuteTriggerResult> triggerResultCache2 = _triggerResultCache;
					if (triggerResultCache2 == null)
					{
						throw new NullReferenceException();
					}
					long key2 = sortedTriggerIds2[(nint)num7];
					if (triggerResultCache2.TryGetValue(key2, out var value))
					{
						IReadOnlySkillEffect readOnlySkillEffect = _effectDictionary[key2];
						switch (readOnlySkillEffect.SkillTriggerType)
						{
						case SkillTriggerType.OneShot:
						{
							if (!value.IsTrigger)
							{
								break;
							}
							Stack<ISkillEffectUpdater> stack = _oneShotEffectUpdaterStackDictionary[key2];
							if (stack.Count == 0)
							{
								break;
							}
							int phase3 = stack.Peek().Phase;
							if (phase >= 1 && phase3 != phase)
							{
								break;
							}
							if (readOnlySkillEffect.EffectExecuteLimitCount >= 1 && _executeCountByEffectId.TryGetValue(key2, out var value2))
							{
								int effectExecuteLimitCount = readOnlySkillEffect.EffectExecuteLimitCount;
								if (value2 >= effectExecuteLimitCount)
								{
									break;
								}
							}
							if (!_oneShotConditionCheckerDictionary.TryGetValue(key2, out var value3) || value3 == null || value3.Check(out var _))
							{
								ISkillEffectUpdater skillEffectUpdater = stack.Pop();
								bool flag3 = skillEffectUpdater.Update(deltaTime, skillInput, new SkillExecuteTriggerResult(isTrigger: true, value.TimeMs, 0));
								_executingOneShotEffectUpdaters.Add(skillEffectUpdater);
								_result.AddUpdatedEffectState(skillEffectUpdater.EffectState);
								if (readOnlySkillEffect.EffectExecuteLimitCount >= 1)
								{
									Dictionary<long, int> executeCountByEffectId = _executeCountByEffectId;
									executeCountByEffectId[key2] = ((!executeCountByEffectId.TryGetValue(key2, out var value4)) ? 1 : (value4 + 1));
								}
							}
							break;
						}
						case SkillTriggerType.Sustained:
						{
							SustainedSupportSkillEffectUpdater sustainedSupportSkillEffectUpdater = _sustainedEffectUpdaterDictionary[key2];
							if (phase >= 1 && sustainedSupportSkillEffectUpdater.Phase != phase)
							{
								break;
							}
							ValueEnumerable<FromEnumerable<long>, long> valueEnumerable = sustainedSupportSkillEffectUpdater.Update(deltaTime, skillInput, value).UpdateSkillEffectStateIds.AsValueEnumerable();
							ValueEnumerator<FromEnumerable<long>, long> enumerator3 = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable);
							using (FromEnumerable<long> fromEnumerable = valueEnumerable.Enumerator)
							{
								long current3;
								while (fromEnumerable.TryGetNext(out current3))
								{
									IReadOnlySkillEffectState skillEffectState = _effectStateDictionary[current3];
									_result.AddUpdatedEffectState(skillEffectState);
								}
							}
							break;
						}
						default:
							throw new ArgumentOutOfRangeException();
						}
					}
					num5 = sortedTriggerIds2.Length;
					if (num8 + 1 >= num5)
					{
						break;
					}
					num6 = num8 + 1;
					num7 = (uint)(num8 + 1);
					num8++;
				}
			}
			SkillSimulateState simulateState = SkillUpdaterUtility.GetSimulateState(_skillState.SkillEffectStateList);
			SkillState skillState = _skillState;
			if (skillState.SimulateState != simulateState)
			{
				skillState.SetSimulateState(simulateState);
			}
			foreach (ISkillEffectUpdater tmpEffectUpdater in _tmpEffectUpdaters)
			{
				long effectId = tmpEffectUpdater.EffectState.SkillEffect.EffectId;
				_oneShotEffectUpdaterStackDictionary[effectId].Push(tmpEffectUpdater);
				bool flag4 = _executingOneShotEffectUpdaters.Remove(tmpEffectUpdater);
			}
			return _result;
		}
	}
}
