using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using App.LiveBase;
using ZLinq;
using ZLinq.Linq;

namespace App.LiveLogic.Skill
{
	public class SkillStatus : IReadOnlySkillStatus
	{
		private static readonly int _stateCreateCount = 5;

		private static readonly int _supportSkillEffectStateCreateCount = 9;

		private readonly IReadOnlyDictionary<long, SkillState> _skillStateDictionary;

		private readonly IReadOnlyDictionary<long, SkillEffectState> _skillEffectStateDictionary;

		public IReadOnlyDictionary<long, IReadOnlySkill> SkillDictionary { get; }

		public IReadOnlySkill LeaderSkill { get; }

		public IReadOnlyDictionary<long, IReadOnlySkill> LiveSkillDictionary { get; }

		public IReadOnlyDictionary<long, IReadOnlySkill> SupportSkillDictionary { get; }

		public IReadOnlyList<IReadOnlySkill> LiveSkillOrderList { get; }

		public IReadOnlyList<IReadOnlySkill> GekisouSkillOrderList { get; }

		public IReadOnlyDictionary<GekisouMissionType, IReadOnlyList<IReadOnlySkill>> GekisouSkillDictionary { get; }

		public IReadOnlyDictionary<long, IReadOnlySkill> GekisouSupportSkillDictionary { get; }

		public IReadOnlyDictionary<long, IReadOnlySkillEffect> SkillEffectDictionary { get; }

		public IReadOnlyDictionary<long, IReadOnlySkillState> SkillStateDictionary { get; }

		public IReadOnlyDictionary<long, IReadOnlySkillEffectState> SkillEffectStateDictionary { get; }

		public SkillStatus(ISkillDataContainer skillDataContainer, IReadOnlyList<ISkillMember> indexSortMemberList, IReadOnlyDictionary<long, ISkillMemberPower> memberCardPowers, IReadOnlyList<IReadOnlyGekisouRange> performanceRanges)
		{
			IReadOnlyList<ILiveSkillData> readOnlyList = skillDataContainer.LiveSkillOrder;
			if (readOnlyList == null)
			{
				readOnlyList = Array.Empty<ILiveSkillData>();
			}
			IReadOnlyDictionary<SkillType, IReadOnlyDictionary<long, IReadOnlyDictionary<int, IReadOnlyList<long>>>> skillEffectIdsDictionary = skillDataContainer.SkillEffectIdsDictionary;
			IReadOnlyDictionary<SkillType, IReadOnlyDictionary<long, ISkillEffectData>> effectDictionary = skillDataContainer.EffectDictionary;
			IReadOnlyDictionary<int, IReadOnlyList<IReadOnlyList<long>>> skillConditionIdsDictionary = skillDataContainer.SkillConditionIdsDictionary;
			IReadOnlyDictionary<long, ISkillConditionData> skillConditionDictionary = skillDataContainer.SkillConditionDictionary;
			IReadOnlyDictionary<long, ISkillCumulativeConditionData> skillCumulativeConditionDictionary = skillDataContainer.SkillCumulativeConditionDictionary;
			IReadOnlyDictionary<long, IReadOnlySkillTarget> skillTargetDictionary = skillDataContainer.SkillTargetDictionary;
			Dictionary<long, IReadOnlySkillEffect> dictionary = new Dictionary<long, IReadOnlySkillEffect>();
			Dictionary<long, IReadOnlySkill> dictionary2 = new Dictionary<long, IReadOnlySkill>();
			Dictionary<long, SkillEffectState> effectStateDictionary = new Dictionary<long, SkillEffectState>();
			(IReadOnlyDictionary<long, IReadOnlySkill>, IReadOnlyList<IReadOnlySkill>) tuple = CreateLiveSkillDictionary(readOnlyList, skillEffectIdsDictionary[SkillType.Live], effectDictionary[SkillType.Live], skillConditionIdsDictionary, skillConditionDictionary, skillCumulativeConditionDictionary, dictionary, skillTargetDictionary);
			IReadOnlyDictionary<long, IReadOnlySkill> readOnlyDictionary = ((!skillEffectIdsDictionary.ContainsKey(SkillType.Support)) ? new Dictionary<long, IReadOnlySkill>() : CreateSupportSkillDictionary(skillDataContainer.SupportSkillOrder, skillEffectIdsDictionary[SkillType.Support], effectDictionary[SkillType.Support], skillConditionIdsDictionary, skillConditionDictionary, skillCumulativeConditionDictionary, dictionary, skillTargetDictionary));
			(IReadOnlyDictionary<GekisouMissionType, IReadOnlyList<IReadOnlySkill>>, IReadOnlyList<IReadOnlySkill>) tuple2 = CreateGekisouSkillDictionary(skillDataContainer.GekisouSkillOrder, skillEffectIdsDictionary[SkillType.Gekisou], effectDictionary[SkillType.Gekisou], skillConditionIdsDictionary, skillConditionDictionary, skillCumulativeConditionDictionary, dictionary, skillTargetDictionary);
			IReadOnlyDictionary<long, IReadOnlySkill> readOnlyDictionary2 = ((!skillEffectIdsDictionary.ContainsKey(SkillType.GekisouSupport)) ? new Dictionary<long, IReadOnlySkill>() : CreateGekisouSupportSkillDictionary(skillDataContainer.GekisouSupportSkillOrder, skillEffectIdsDictionary[SkillType.GekisouSupport], effectDictionary[SkillType.GekisouSupport], skillConditionIdsDictionary, skillConditionDictionary, skillCumulativeConditionDictionary, dictionary, skillTargetDictionary));
			foreach (KeyValuePair<long, IReadOnlySkill> item in tuple.Item1)
			{
				item.Deconstruct(out var key, out var value);
				dictionary2.Add(key, value);
			}
			foreach (KeyValuePair<long, IReadOnlySkill> item2 in readOnlyDictionary)
			{
				item2.Deconstruct(out var key2, out var value2);
				dictionary2.Add(key2, value2);
			}
			foreach (KeyValuePair<GekisouMissionType, IReadOnlyList<IReadOnlySkill>> item3 in tuple2.Item1)
			{
				item3.Deconstruct(out var _, out var value3);
				ValueEnumerable<FromEnumerable<IReadOnlySkill>, IReadOnlySkill> valueEnumerable = value3.AsValueEnumerable();
				ValueEnumerator<FromEnumerable<IReadOnlySkill>, IReadOnlySkill> enumerator4 = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable);
				using FromEnumerable<IReadOnlySkill> fromEnumerable = valueEnumerable.Enumerator;
				IReadOnlySkill current;
				while (fromEnumerable.TryGetNext(out current))
				{
					bool flag = dictionary2.TryAdd(current.Id, current);
				}
			}
			foreach (KeyValuePair<long, IReadOnlySkill> item4 in readOnlyDictionary2)
			{
				item4.Deconstruct(out var key4, out var value4);
				dictionary2.Add(key4, value4);
			}
			foreach (KeyValuePair<long, IReadOnlySkillEffect> item5 in dictionary)
			{
				item5.Deconstruct(out var key5, out var value5);
				int num = (((uint)(value5.SkillType + -3) >= 3u) ? _stateCreateCount : _supportSkillEffectStateCreateCount);
				if (num < 1)
				{
					continue;
				}
				int num2 = 0;
				while (true)
				{
					long num3 = SkillIdUtility.CreateSkillEffectStateUniqueId(key5, num2);
					effectStateDictionary.Add(num3, new SkillEffectState(num3, value5, num2));
					if (num == num2 + 1)
					{
						break;
					}
					num2++;
				}
			}
			Dictionary<long, SkillState> dictionary3 = new Dictionary<long, SkillState>();
			foreach (IReadOnlySkill value6 in dictionary2.Values)
			{
				if ((uint)(value6.Type + -3) < 3u)
				{
					long num4 = SkillIdUtility.CreateSkillStateUniqueId(value6.Id, 0);
					List<SkillEffectState> list = new List<SkillEffectState>(_supportSkillEffectStateCreateCount);
					int i = 0;
					int num5 = 0;
					while (num5 < _supportSkillEffectStateCreateCount)
					{
						list.AddRange(value6.Effects.AsValueEnumerable().Select((IReadOnlySkillEffect effect) =>
						{
							long key6 = SkillIdUtility.CreateSkillEffectStateUniqueId(effect.EffectId, i);
							return effectStateDictionary[key6];
						}).ToArray());
						int num6 = i;
						i = num6 + 1;
						num5 = num6 + 1;
					}
					dictionary3.Add(num4, new SkillState(num4, value6, list));
					continue;
				}
				int num7 = 0;
				int i2;
				while (true)
				{
					i2 = num7;
					if (num7 >= _stateCreateCount)
					{
						break;
					}
					long num8 = SkillIdUtility.CreateSkillStateUniqueId(value6.Id, i2);
					dictionary3.Add(num8, new SkillState(num8, value6, value6.Effects.AsValueEnumerable().Select((IReadOnlySkillEffect effect) =>
					{
						long key6 = SkillIdUtility.CreateSkillEffectStateUniqueId(effect.EffectId, i2);
						return effectStateDictionary[key6];
					}).ToArray()));
					num7 = i2 + 1;
				}
			}
			SkillDictionary = dictionary2;
			LeaderSkill = null;
			LiveSkillDictionary = tuple.Item1;
			LiveSkillOrderList = tuple.Item2;
			SupportSkillDictionary = readOnlyDictionary;
			GekisouSkillOrderList = tuple2.Item2;
			GekisouSkillDictionary = tuple2.Item1;
			GekisouSupportSkillDictionary = readOnlyDictionary2;
			SkillEffectDictionary = dictionary;
			_skillStateDictionary = dictionary3;
			_skillEffectStateDictionary = effectStateDictionary;
			ValueEnumerable<FromDictionary<long, SkillState>, KeyValuePair<long, SkillState>> source = dictionary3.AsValueEnumerable();
			Func<KeyValuePair<long, SkillState>, long> keySelector = (KeyValuePair<long, SkillState> x) => x.Key;
			SkillStateDictionary = source.ToDictionary(keySelector, (KeyValuePair<long, SkillState> x) => (global::App.LiveLogic.Skill.IReadOnlySkillState)x.Value);
			ValueEnumerable<FromDictionary<long, SkillEffectState>, KeyValuePair<long, SkillEffectState>> source2 = effectStateDictionary.AsValueEnumerable();
			Func<KeyValuePair<long, SkillEffectState>, long> keySelector2 = (KeyValuePair<long, SkillEffectState> x) => x.Key;
			SkillEffectStateDictionary = source2.ToDictionary(keySelector2, (KeyValuePair<long, SkillEffectState> x) => (global::App.LiveLogic.Skill.IReadOnlySkillEffectState)x.Value);
		}

		public SkillState GetSkillStateInstance(long id)
		{
			return _skillStateDictionary[id];
		}

		public SkillEffectState GetSkillEffectStateInstance(long id)
		{
			return _skillEffectStateDictionary[id];
		}

		public void ExtendMemberLiveSkillDuration(int memberSkillIndex, float extensionMs)
		{
			foreach (SkillEffectState value in _skillEffectStateDictionary.Values)
			{
				if ((uint)value.SimulateState >> 1 << 1 == 2 && value.SkillEffect.SkillType == SkillType.Live)
				{
					IReadOnlySkillState parentSkillState = value.ParentSkillState;
					if (parentSkillState != null && parentSkillState.Skill.MemberSkillIndex == memberSkillIndex)
					{
						value.AddExtendedTimeMs(extensionMs);
					}
				}
			}
		}

		private static (IReadOnlyDictionary<long, IReadOnlySkill> dictionary, IReadOnlyList<IReadOnlySkill> sortedList) CreateLiveSkillDictionary(IReadOnlyList<ISkillData> liveSkillDataOrderList, IReadOnlyDictionary<long, IReadOnlyDictionary<int, IReadOnlyList<long>>> effectIdsDictionary, IReadOnlyDictionary<long, ISkillEffectData> effectDataDictionary, IReadOnlyDictionary<int, IReadOnlyList<IReadOnlyList<long>>> conditionIdsDictionary, IReadOnlyDictionary<long, ISkillConditionData> skillConditionDictionary, IReadOnlyDictionary<long, ISkillCumulativeConditionData> skillCumulativeConditionDictionary, Dictionary<long, IReadOnlySkillEffect> effectDictionary, IReadOnlyDictionary<long, IReadOnlySkillTarget> skillTargetDictionary)
		{
			Dictionary<long, IReadOnlySkill> dictionary = new Dictionary<long, IReadOnlySkill>();
			List<IReadOnlySkill> list = new List<IReadOnlySkill>();
			ValueEnumerable<FromEnumerable<ISkillData>, ISkillData> valueEnumerable = liveSkillDataOrderList.AsValueEnumerable();
			ValueEnumerator<FromEnumerable<ISkillData>, ISkillData> enumerator = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable);
			FromEnumerable<ISkillData> enumerator2 = valueEnumerable.Enumerator;
			int num = 0;
			using (FromEnumerable<ISkillData> fromEnumerable = enumerator2)
			{
				ISkillData current;
				while (fromEnumerable.TryGetNext(out current))
				{
					List<IReadOnlySkillEffect> list2 = new List<IReadOnlySkillEffect>();
					(int, ISkillEffectData)[] array = CreateIndexEffectArray(num, current, effectIdsDictionary, effectDataDictionary);
					long num2 = SkillIdUtility.CreateSkillUniqueId(num, 0, current.Id, current.SkillType);
					if (array.Length >= 1)
					{
						long num3 = 0L;
						int num4 = 0;
						while (true)
						{
							ISkillEffectData item = array[(nint)num3].Item2;
							long num5 = SkillIdUtility.CreateSkillEffectUniqueId(num, 0, current.SkillType, item.ID);
							SkillEffect skillEffect = CreateSkillEffect(num2, current.SkillType, num5, item, conditionIdsDictionary, skillConditionDictionary, skillCumulativeConditionDictionary, skillTargetDictionary);
							list2.Add(skillEffect);
							effectDictionary.Add(num5, skillEffect);
							if (num4 + 1 >= array.Length)
							{
								break;
							}
							num3 = (uint)(num4 + 1);
							num4++;
						}
					}
					LiveSkill liveSkill = new LiveSkill(num2, current.Id, current.NameText, list2, num);
					dictionary.Add(num2, liveSkill);
					list.Add(liveSkill);
					num++;
				}
			}
			(IReadOnlyDictionary<long, IReadOnlySkill>, IReadOnlyList<IReadOnlySkill>) tuple = default;
			return (dictionary: dictionary, sortedList: list);
		}

		private static IReadOnlyDictionary<long, IReadOnlySkill> CreateSupportSkillDictionary(IReadOnlyList<IReadOnlyList<ISupportSkillData>> supportSkillDataOrderList, IReadOnlyDictionary<long, IReadOnlyDictionary<int, IReadOnlyList<long>>> effectIdsDictionary, IReadOnlyDictionary<long, ISkillEffectData> effectDataDictionary, IReadOnlyDictionary<int, IReadOnlyList<IReadOnlyList<long>>> conditionIdsDictionary, IReadOnlyDictionary<long, ISkillConditionData> skillConditionDictionary, IReadOnlyDictionary<long, ISkillCumulativeConditionData> skillCumulativeConditionDictionary, Dictionary<long, IReadOnlySkillEffect> effectDictionary, IReadOnlyDictionary<long, IReadOnlySkillTarget> skillTargetDictionary)
		{
			Dictionary<long, IReadOnlySkill> dictionary = new Dictionary<long, IReadOnlySkill>();
			ValueEnumerable<FromEnumerable<IReadOnlyList<ISupportSkillData>>, IReadOnlyList<ISupportSkillData>> valueEnumerable = supportSkillDataOrderList.AsValueEnumerable();
			ValueEnumerator<FromEnumerable<IReadOnlyList<ISupportSkillData>>, IReadOnlyList<ISupportSkillData>> enumerator = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable);
			FromEnumerable<IReadOnlyList<ISupportSkillData>> enumerator2 = valueEnumerable.Enumerator;
			int num = 0;
			using FromEnumerable<IReadOnlyList<ISupportSkillData>> fromEnumerable = enumerator2;
			IReadOnlyList<ISupportSkillData> current;
			while (fromEnumerable.TryGetNext(out current))
			{
				for (int num2 = 0; num2 < current.Count; num2++)
				{
					ISupportSkillData supportSkillData = current[num2];
					if (supportSkillData != null)
					{
						List<IReadOnlySkillEffect> list = new List<IReadOnlySkillEffect>();
						IReadOnlyList<IReadOnlyList<ISkillConditionData>> conditions = ((supportSkillData.SkillConditionGroupId < 1) ? Array.Empty<IReadOnlyList<ISkillConditionData>>() : ExpandGroupedConditions(conditionIdsDictionary[supportSkillData.SkillConditionGroupId], skillConditionDictionary));
						(int, ISkillEffectData)[] array = CreateIndexEffectArray(SkillIdUtility.CreateSupportSkillEffectIndex(num, num2), supportSkillData, effectIdsDictionary, effectDataDictionary);
						long num3 = SkillIdUtility.CreateSkillUniqueId(num, num2, supportSkillData.Id, supportSkillData.SkillType);
						if (array.Length >= 1)
						{
							long num4 = 0L;
							int num5 = 0;
							while (true)
							{
								ISkillEffectData item = array[(nint)num4].Item2;
								long num6 = SkillIdUtility.CreateSkillEffectUniqueId(num, num2, supportSkillData.SkillType, item.ID);
								SkillEffect skillEffect = CreateSkillEffect(num3, supportSkillData.SkillType, num6, item, conditionIdsDictionary, skillConditionDictionary, skillCumulativeConditionDictionary, skillTargetDictionary);
								list.Add(skillEffect);
								effectDictionary.Add(num6, skillEffect);
								if (num5 + 1 >= array.Length)
								{
									break;
								}
								num4 = (uint)(num5 + 1);
								num5++;
							}
						}
						dictionary.Add(num3, new SupportSkill(num3, supportSkillData.Id, supportSkillData.NameText, supportSkillData.GetEffectDescriptionByLevel(1), list, conditions, num, num2));
					}
				}
				num++;
			}
			return dictionary;
		}

		private static (IReadOnlyDictionary<GekisouMissionType, IReadOnlyList<IReadOnlySkill>> dictionary, IReadOnlyList<IReadOnlySkill> sortedList) CreateGekisouSkillDictionary(IReadOnlyList<IGekisouSkillData> gekisouSkillDataOrderList, IReadOnlyDictionary<long, IReadOnlyDictionary<int, IReadOnlyList<long>>> effectIdsDictionary, IReadOnlyDictionary<long, ISkillEffectData> effectDataDictionary, IReadOnlyDictionary<int, IReadOnlyList<IReadOnlyList<long>>> conditionIdsDictionary, IReadOnlyDictionary<long, ISkillConditionData> skillConditionDictionary, IReadOnlyDictionary<long, ISkillCumulativeConditionData> skillCumulativeConditionDictionary, Dictionary<long, IReadOnlySkillEffect> effectDictionary, IReadOnlyDictionary<long, IReadOnlySkillTarget> skillTargetDictionary)
		{
			Dictionary<GekisouMissionType, List<IReadOnlySkill>> dictionary = new Dictionary<GekisouMissionType, List<IReadOnlySkill>>();
			dictionary.Add(GekisouMissionType.Combo, new List<IReadOnlySkill>());
			dictionary.Add(GekisouMissionType.Luck, new List<IReadOnlySkill>());
			dictionary.Add(GekisouMissionType.JustCount, new List<IReadOnlySkill>());
			List<IReadOnlySkill> list = new List<IReadOnlySkill>();
			ValueEnumerable<FromEnumerable<IGekisouSkillData>, IGekisouSkillData> valueEnumerable = gekisouSkillDataOrderList.AsValueEnumerable();
			ValueEnumerator<FromEnumerable<IGekisouSkillData>, IGekisouSkillData> enumerator = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable);
			FromEnumerable<IGekisouSkillData> enumerator2 = valueEnumerable.Enumerator;
			int num = 0;
			using (FromEnumerable<IGekisouSkillData> fromEnumerable = enumerator2)
			{
				IGekisouSkillData current;
				while (fromEnumerable.TryGetNext(out current))
				{
					if (current != null)
					{
						GekisouMissionType gekisouMissionType = current.GekisouMissionType;
						if (gekisouMissionType != GekisouMissionType.None)
						{
							List<IReadOnlySkillEffect> list2 = new List<IReadOnlySkillEffect>();
							(int, ISkillEffectData)[] array = CreateIndexEffectArray(num, current, effectIdsDictionary, effectDataDictionary);
							long num2 = SkillIdUtility.CreateSkillUniqueId(num, 0, current.Id, current.SkillType);
							if (array.Length >= 1)
							{
								long num3 = 0L;
								int num4 = 0;
								while (true)
								{
									ISkillEffectData item = array[(nint)num3].Item2;
									long num5 = SkillIdUtility.CreateSkillEffectUniqueId(num, 0, current.SkillType, item.ID);
									SkillEffect skillEffect = CreateSkillEffect(num2, current.SkillType, num5, item, conditionIdsDictionary, skillConditionDictionary, skillCumulativeConditionDictionary, skillTargetDictionary);
									list2.Add(skillEffect);
									effectDictionary.Add(num5, skillEffect);
									if (num4 + 1 >= array.Length)
									{
										break;
									}
									num3 = (uint)(num4 + 1);
									num4++;
								}
							}
							GekisouSkill item2 = new GekisouSkill(num2, current.Id, current.NameText, num, list2, gekisouMissionType);
							if (gekisouMissionType == GekisouMissionType.All)
							{
								dictionary[GekisouMissionType.Combo].Add(item2);
								dictionary[GekisouMissionType.Luck].Add(item2);
								dictionary[GekisouMissionType.JustCount].Add(item2);
							}
							else
							{
								dictionary[gekisouMissionType].Add(item2);
							}
							list.Add(item2);
							num++;
							continue;
						}
					}
					num++;
				}
			}
			ValueEnumerable<FromDictionary<GekisouMissionType, List<IReadOnlySkill>>, KeyValuePair<GekisouMissionType, List<IReadOnlySkill>>> source = dictionary.AsValueEnumerable();
			Func<KeyValuePair<GekisouMissionType, List<IReadOnlySkill>>, GekisouMissionType> keySelector = (KeyValuePair<GekisouMissionType, List<IReadOnlySkill>> kvp) => kvp.Key;
			Dictionary<GekisouMissionType, IReadOnlyList<IReadOnlySkill>> item3 = source.ToDictionary(keySelector, (KeyValuePair<GekisouMissionType, List<IReadOnlySkill>> kvp) => (global::System.Collections.Generic.IReadOnlyList<global::App.LiveLogic.Skill.IReadOnlySkill>)kvp.Value.AsReadOnly());
			(IReadOnlyDictionary<GekisouMissionType, IReadOnlyList<IReadOnlySkill>>, IReadOnlyList<IReadOnlySkill>) tuple = default;
			return (dictionary: item3, sortedList: list);
		}

		private static IReadOnlyDictionary<long, IReadOnlySkill> CreateGekisouSupportSkillDictionary(IReadOnlyList<IReadOnlyList<IGekisouSupportSkillData>> gekisouSupportSkillDataOrderList, IReadOnlyDictionary<long, IReadOnlyDictionary<int, IReadOnlyList<long>>> effectIdsDictionary, IReadOnlyDictionary<long, ISkillEffectData> effectDataDictionary, IReadOnlyDictionary<int, IReadOnlyList<IReadOnlyList<long>>> conditionIdsDictionary, IReadOnlyDictionary<long, ISkillConditionData> skillConditionDictionary, IReadOnlyDictionary<long, ISkillCumulativeConditionData> skillCumulativeConditionDictionary, Dictionary<long, IReadOnlySkillEffect> effectDictionary, IReadOnlyDictionary<long, IReadOnlySkillTarget> skillTargetDictionary)
		{
			Dictionary<long, IReadOnlySkill> dictionary = new Dictionary<long, IReadOnlySkill>();
			ValueEnumerable<FromEnumerable<IReadOnlyList<IGekisouSupportSkillData>>, IReadOnlyList<IGekisouSupportSkillData>> valueEnumerable = gekisouSupportSkillDataOrderList.AsValueEnumerable();
			ValueEnumerator<FromEnumerable<IReadOnlyList<IGekisouSupportSkillData>>, IReadOnlyList<IGekisouSupportSkillData>> enumerator = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable);
			FromEnumerable<IReadOnlyList<IGekisouSupportSkillData>> enumerator2 = valueEnumerable.Enumerator;
			int num = 0;
			using FromEnumerable<IReadOnlyList<IGekisouSupportSkillData>> fromEnumerable = enumerator2;
			IReadOnlyList<IGekisouSupportSkillData> current;
			while (fromEnumerable.TryGetNext(out current))
			{
				for (int num2 = 0; num2 < current.Count; num2++)
				{
					IGekisouSupportSkillData gekisouSupportSkillData = current[num2];
					if (gekisouSupportSkillData != null)
					{
						long num3 = SkillIdUtility.CreateSkillUniqueId(num, num2, gekisouSupportSkillData.Id, gekisouSupportSkillData.SkillType);
						List<IReadOnlySkillEffect> list = new List<IReadOnlySkillEffect>();
						(int, ISkillEffectData)[] array = CreateIndexEffectArray(SkillIdUtility.CreateSupportSkillEffectIndex(num, num2), gekisouSupportSkillData, effectIdsDictionary, effectDataDictionary);
						if (array.Length >= 1)
						{
							long num4 = 0L;
							int num5 = 0;
							while (true)
							{
								ISkillEffectData item = array[(nint)num4].Item2;
								long num6 = SkillIdUtility.CreateSkillEffectUniqueId(num, num2, gekisouSupportSkillData.SkillType, item.ID);
								SkillEffect skillEffect = CreateSkillEffect(num3, gekisouSupportSkillData.SkillType, num6, item, conditionIdsDictionary, skillConditionDictionary, skillCumulativeConditionDictionary, skillTargetDictionary);
								list.Add(skillEffect);
								effectDictionary.Add(num6, skillEffect);
								if (num5 + 1 >= array.Length)
								{
									break;
								}
								num4 = (uint)(num5 + 1);
								num5++;
							}
						}
						dictionary.Add(num3, new GekisouSupportSkill(num3, gekisouSupportSkillData.Id, gekisouSupportSkillData.NameText, list, gekisouSupportSkillData.GekisouMissionType, num, num2));
					}
				}
				num++;
			}
			return dictionary;
		}

		private static SkillEffect CreateSkillEffect(long skillUniqueId, SkillType skillType, long uniqueEffectId, ISkillEffectData effectData, IReadOnlyDictionary<int, IReadOnlyList<IReadOnlyList<long>>> conditionIdsDictionary, IReadOnlyDictionary<long, ISkillConditionData> skillConditionDictionary, IReadOnlyDictionary<long, ISkillCumulativeConditionData> skillCumulativeConditionDictionary, IReadOnlyDictionary<long, IReadOnlySkillTarget> skillTargetDictionary)
		{
			return CreateSkillEffect(skillTriggerConditions: (effectData.SkillTriggerConditionGroup < 1) ? Array.Empty<IReadOnlyList<ISkillConditionData>>() : ExpandGroupedConditions(conditionIdsDictionary[effectData.SkillTriggerConditionGroup], skillConditionDictionary), skillConditions: (effectData.SkillConditionGroup < 1) ? Array.Empty<IReadOnlyList<ISkillConditionData>>() : ExpandGroupedConditions(conditionIdsDictionary[effectData.SkillConditionGroup], skillConditionDictionary), skillReleaseConditions: (effectData.SkillReleaseConditionGroup < 1) ? Array.Empty<IReadOnlyList<ISkillConditionData>>() : ExpandGroupedConditions(conditionIdsDictionary[effectData.SkillReleaseConditionGroup], skillConditionDictionary), effectExecuteLimitResetConditions: (effectData.EffectExecuteLimitResetConditionGroup < 1) ? Array.Empty<IReadOnlyList<ISkillConditionData>>() : ExpandGroupedConditions(conditionIdsDictionary[effectData.EffectExecuteLimitResetConditionGroup], skillConditionDictionary), skillCumulativeConditions: (effectData.SkillCumulativeConditionID < 1L) ? null : skillCumulativeConditionDictionary[effectData.SkillCumulativeConditionID], skillTargets: (effectData.SkillTargetIds == null) ? Array.Empty<IReadOnlySkillTarget>() : (from id in effectData.SkillTargetIds.AsValueEnumerable()
				select skillTargetDictionary[id]).ToArray(), id: uniqueEffectId, skillType: skillType, parentSkillUniqueId: skillUniqueId, effectData: effectData, skillTriggerType: effectData.SkillTriggerType);
		}

		private static IReadOnlyList<IReadOnlyList<ISkillConditionData>> ExpandGroupedConditions(IReadOnlyList<IReadOnlyList<long>> groupedIds, IReadOnlyDictionary<long, ISkillConditionData> conditionDictionary)
		{
			return groupedIds.AsValueEnumerable().Select((Func<IReadOnlyList<long>, IReadOnlyList<ISkillConditionData>>)((IReadOnlyList<long> orGroup) => (from id in orGroup.AsValueEnumerable()
				select conditionDictionary[id]).ToArray())).ToArray();
		}

		private static SkillEffect CreateSkillEffect(long id, SkillType skillType, long parentSkillUniqueId, ISkillEffectData effectData, IReadOnlyList<IReadOnlyList<ISkillConditionData>> skillTriggerConditions, SkillTriggerType skillTriggerType, IReadOnlyList<IReadOnlyList<ISkillConditionData>> skillConditions, IReadOnlyList<IReadOnlySkillTarget> skillTargets, IReadOnlyList<IReadOnlyList<ISkillConditionData>> skillReleaseConditions, IReadOnlyList<IReadOnlyList<ISkillConditionData>> effectExecuteLimitResetConditions, ISkillCumulativeConditionData skillCumulativeConditions)
		{
			return new SkillEffect(id, skillType, parentSkillUniqueId, effectData, skillTriggerConditions, skillTriggerType, skillConditions, skillTargets, skillReleaseConditions, effectExecuteLimitResetConditions, skillCumulativeConditions);
		}

		private static (int index, ISkillEffectData)[] CreateIndexEffectArray(int skillIndex, ISkillData skillData, IReadOnlyDictionary<long, IReadOnlyDictionary<int, IReadOnlyList<long>>> effectIdsDictionary, IReadOnlyDictionary<long, ISkillEffectData> effectDataDictionary)
		{
			if (effectIdsDictionary.TryGetValue(skillData.Id, out var value))
			{
				return value.AsValueEnumerable().SelectMany((KeyValuePair<int, IReadOnlyList<long>> indexEffectIds) => from indexEffectData in ((KeyValuePair<int, IReadOnlyList<long>>)indexEffectIds).Value.AsValueEnumerable().Select((long id) =>
					{
						IReadOnlyDictionary<long, ISkillEffectData> readOnlyDictionary = effectDataDictionary;
						int key = ((KeyValuePair<int, IReadOnlyList<long>>)indexEffectIds).Key;
						ISkillEffectData item = readOnlyDictionary[id];
						(int, ISkillEffectData) tuple = default;
						return (Key: key, item);
					})
					where skillIndex == indexEffectData.Key && indexEffectData.Item2.Level > 0
					select indexEffectData).ToArray();
			}
			return Array.Empty<(int, ISkillEffectData)>();
		}
	}
}
