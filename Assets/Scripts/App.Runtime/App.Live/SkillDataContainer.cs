using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using App.LiveLogic.Skill;
using ZLinq;
using ZLinq.Linq;

namespace App.Live
{
	public class SkillDataContainer : ISkillDataContainer
	{
		public ILeaderSkillData LeaderSkillData { get; }

		public IReadOnlyList<ILiveSkillData> LiveSkillOrder { get; }

		public IReadOnlyList<IReadOnlyList<ISupportSkillData>> SupportSkillOrder { get; }

		public IReadOnlyList<IGekisouSkillData> GekisouSkillOrder { get; }

		public IReadOnlyList<IReadOnlyList<IGekisouSupportSkillData>> GekisouSupportSkillOrder { get; }

		public IReadOnlyDictionary<SkillType, IReadOnlyDictionary<long, IReadOnlyDictionary<int, IReadOnlyList<long>>>> SkillEffectIdsDictionary { get; }

		public IReadOnlyDictionary<SkillType, IReadOnlyDictionary<long, ISkillEffectData>> EffectDictionary { get; }

		public IReadOnlyDictionary<long, IReadOnlySkillTarget> SkillTargetDictionary { get; }

		public IReadOnlyDictionary<int, IReadOnlyList<IReadOnlyList<long>>> SkillConditionIdsDictionary { get; }

		public IReadOnlyDictionary<long, ISkillConditionData> SkillConditionDictionary { get; }

		public IReadOnlyDictionary<long, ISkillCumulativeConditionData> SkillCumulativeConditionDictionary { get; }

		public SkillDataContainer(ILeaderSkillData leaderSkillData, IReadOnlyList<ILiveSkillData> liveSkillOrder, IReadOnlyList<IReadOnlyList<ISupportSkillData>> supportSkillOrder, IReadOnlyList<IGekisouSkillData> gekisouSkillOrder, IReadOnlyList<IReadOnlyList<IGekisouSupportSkillData>> gekisouSupportSkillOrder, Dictionary<SkillType, Dictionary<long, Dictionary<int, IReadOnlyList<long>>>> skillEffectIdsDictionary, IReadOnlyDictionary<SkillType, IReadOnlyDictionary<long, ISkillEffectData>> effectDictionary, IReadOnlyDictionary<long, IReadOnlySkillTarget> skillTargetDictionary, IReadOnlyDictionary<int, IReadOnlyList<IReadOnlyList<long>>> skillConditionIdsDictionary, IReadOnlyDictionary<long, ISkillConditionData> skillConditionDictionary, IReadOnlyDictionary<long, ISkillCumulativeConditionData> skillCumulativeConditionDictionary)
		{
			LeaderSkillData = leaderSkillData;
			LiveSkillOrder = liveSkillOrder;
			SupportSkillOrder = supportSkillOrder;
			GekisouSkillOrder = gekisouSkillOrder;
			GekisouSupportSkillOrder = gekisouSupportSkillOrder;
			SkillEffectIdsDictionary = ToImmutableSkillEffectIdsDictionary(skillEffectIdsDictionary);
			EffectDictionary = effectDictionary;
			SkillTargetDictionary = skillTargetDictionary;
			SkillConditionIdsDictionary = skillConditionIdsDictionary;
			SkillConditionDictionary = skillConditionDictionary;
			SkillCumulativeConditionDictionary = skillCumulativeConditionDictionary;
		}

		private IReadOnlyDictionary<SkillType, IReadOnlyDictionary<long, IReadOnlyDictionary<int, IReadOnlyList<long>>>> ToImmutableSkillEffectIdsDictionary(Dictionary<SkillType, Dictionary<long, Dictionary<int, IReadOnlyList<long>>>> source)
		{
			Dictionary<SkillType, IReadOnlyDictionary<long, IReadOnlyDictionary<int, IReadOnlyList<long>>>> result = new Dictionary<SkillType, IReadOnlyDictionary<long, IReadOnlyDictionary<int, IReadOnlyList<long>>>>();
			foreach (KeyValuePair<SkillType, Dictionary<long, Dictionary<int, IReadOnlyList<long>>>> item in source)
			{
				Dictionary<long, IReadOnlyDictionary<int, IReadOnlyList<long>>> dictionary = new Dictionary<long, IReadOnlyDictionary<int, IReadOnlyList<long>>>();
				foreach (KeyValuePair<long, Dictionary<int, IReadOnlyList<long>>> item2 in item.Value)
				{
					dictionary.Add(item2.Key, new Dictionary<int, IReadOnlyList<long>>(item2.Value));
				}
				result.Add(item.Key, dictionary);
			}
			return result;
		}
	}
}
