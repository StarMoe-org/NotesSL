using System.Collections.Generic;
using ZLinq;
using ZLinq.Linq;

namespace App.LiveLogic.Skill
{
	public class LiveSkillUpdater : ISkillUpdater
	{
		private readonly SkillUpdaterResult _result = new SkillUpdaterResult();

		private readonly SkillState _skillState;

		private readonly IReadOnlyList<ISkillEffectUpdater> _effectUpdaters;

		private bool _executeFrame;

		private SkillExecuteTriggerResult _triggerResultCache;

		public IReadOnlySkillState SkillState => _skillState;

		public LiveSkillUpdater(SkillState skillState, IReadOnlyList<ISkillEffectUpdater> effectUpdaters)
		{
			_skillState = skillState;
			_effectUpdaters = effectUpdaters;
		}

		public void BeginFrame()
		{
			_executeFrame = false;
		}

		public void Execute(SkillExecuteTriggerResult triggerResult, IReadOnlySkillInput input)
		{
			IReadOnlyList<ISkillEffectUpdater> effectUpdaters = _effectUpdaters;
			_executeFrame = true;
			_triggerResultCache = triggerResult;
			using ValueEnumerator<FromEnumerable<ISkillEffectUpdater>, ISkillEffectUpdater> valueEnumerator = effectUpdaters.AsValueEnumerable().GetEnumerator<FromEnumerable<ISkillEffectUpdater>, ISkillEffectUpdater>();
			while (true)
			{
				bool flag = valueEnumerator.MoveNext();
				ISkillEffectUpdater current = valueEnumerator.Current;
				if (!flag)
				{
					break;
				}
				current.Stay();
			}
		}

		public IReadOnlySkillUpdaterResult Update(float deltaTime, IReadOnlySkillUpdaterInput input)
		{
			_result.Clear();
			SkillState skillState = _skillState;
			if (skillState.SimulateState == SkillSimulateState.EndFrame)
			{
				skillState.SetSimulateState(SkillSimulateState.Stay);
				ValueEnumerable<FromEnumerable<ISkillEffectUpdater>, ISkillEffectUpdater> valueEnumerable = _effectUpdaters.AsValueEnumerable();
				ValueEnumerator<FromEnumerable<ISkillEffectUpdater>, ISkillEffectUpdater> enumerator = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable);
				using FromEnumerable<ISkillEffectUpdater> fromEnumerable = valueEnumerable.Enumerator;
				ISkillEffectUpdater current;
				while (fromEnumerable.TryGetNext(out current))
				{
					current.Stay();
				}
			}
			else
			{
				SkillExecuteTriggerResult triggerResult;
				if (_executeFrame)
				{
					bool isTrigger = ((SkillExecuteTriggerResult)_triggerResultCache).IsTrigger;
					int timeMs = ((SkillExecuteTriggerResult)_triggerResultCache).TimeMs;
					int hitCount = ((SkillExecuteTriggerResult)_triggerResultCache).HitCount;
					bool isOverrideTimeMs = ((SkillExecuteTriggerResult)_triggerResultCache).IsOverrideTimeMs;
					triggerResult = _triggerResultCache;
				}
				else
				{
					triggerResult = default;
				}
				int phase = input.Phase;
				ValueEnumerable<FromEnumerable<ISkillEffectUpdater>, ISkillEffectUpdater> valueEnumerable2 = _effectUpdaters.AsValueEnumerable();
				ValueEnumerator<FromEnumerable<ISkillEffectUpdater>, ISkillEffectUpdater> enumerator2 = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable2);
				FromEnumerable<ISkillEffectUpdater> enumerator3 = valueEnumerable2.Enumerator;
				bool flag = false;
				using (FromEnumerable<ISkillEffectUpdater> fromEnumerable2 = enumerator3)
				{
					ISkillEffectUpdater current2;
					while (fromEnumerable2.TryGetNext(out current2))
					{
						int phase2 = current2.Phase;
						if (phase < 1 || phase2 == phase)
						{
							IReadOnlySkillInput skillInput = input.SkillInput;
							flag = current2.Update(deltaTime, skillInput, triggerResult) || flag;
						}
					}
				}
				if (!flag)
				{
					return _result;
				}
				SkillSimulateState simulateState = SkillUpdaterUtility.GetSimulateState(_skillState.SkillEffectStateList);
				SkillState skillState2 = _skillState;
				if (skillState2.SimulateState == simulateState)
				{
					return _result;
				}
				skillState2.SetSimulateState(simulateState);
			}
			return _result;
		}
	}
}
