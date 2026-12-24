using System;
using System.Collections.Generic;
using Fwk.Master;
using ZLinq;
using ZLinq.Linq;

namespace App.Master
{
	[Serializable]
	public sealed class MasterSkillConditionSetBox : MasterDataModelBox<MasterSkillConditionSet, long>
	{
		private readonly Dictionary<int, List<MasterSkillCondition>> _conditionsByGroup = new Dictionary<int, List<MasterSkillCondition>>();

		private readonly Dictionary<int, List<List<MasterSkillCondition>>> _groupedConditionsByGroup = new Dictionary<int, List<List<MasterSkillCondition>>>();

		public static MasterSkillConditionSetBox Load()
		{
			return MasterDataModelBox<MasterSkillConditionSet, long>.Load<MasterSkillConditionSetBox>("MasterSkillConditionSet");
		}

		protected override void OnChange()
		{
			_conditionsByGroup.Clear();
			_groupedConditionsByGroup.Clear();
		}

		public IReadOnlyList<MasterSkillCondition> GetSkillConditionsByGroup(int group)
		{
			int group2 = group;
			List<MasterSkillCondition> list;
			if (_conditionsByGroup.TryGetValue(group, out List<MasterSkillCondition> value))
			{
				list = value;
			}
			else
			{
				list = new List<MasterSkillCondition>();
				using (ValueEnumerator<Where<FromEnumerable<MasterSkillConditionSet>, MasterSkillConditionSet>, MasterSkillConditionSet> valueEnumerator = (from x in this.AsValueEnumerable()
					where x.Group == group2
					select x).GetEnumerator<Where<FromEnumerable<MasterSkillConditionSet>, MasterSkillConditionSet>, MasterSkillConditionSet>())
				{
					while (true)
					{
						bool flag = valueEnumerator.MoveNext();
						MasterSkillConditionSet current = valueEnumerator.Current;
						if (!flag)
						{
							break;
						}
						ValueEnumerable<FromList<int>, int> valueEnumerable = current.ConditionIds.AsValueEnumerable();
						ValueEnumerator<FromList<int>, int> enumerator = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable);
						using FromList<int> fromList = valueEnumerable.Enumerator;
						int current2;
						while (fromList.TryGetNext(out current2))
						{
							MasterSkillCondition masterSkillCondition = MasterLoader.LoadSkillCondition(current2);
							if (masterSkillCondition != null)
							{
								list.Add(masterSkillCondition);
							}
						}
					}
				}
				_conditionsByGroup.Add(group2, list);
			}
			return list;
		}

		public IReadOnlyList<IReadOnlyList<MasterSkillCondition>> GetGroupedSkillConditionsByGroup(int group)
		{
			int group2 = group;
			List<List<MasterSkillCondition>> list;
			if (_groupedConditionsByGroup.TryGetValue(group, out List<List<MasterSkillCondition>> value))
			{
				list = value;
			}
			else
			{
				list = new List<List<MasterSkillCondition>>();
				using (ValueEnumerator<Where<FromEnumerable<MasterSkillConditionSet>, MasterSkillConditionSet>, MasterSkillConditionSet> valueEnumerator = (from x in this.AsValueEnumerable()
					where x.Group == group2
					select x).GetEnumerator<Where<FromEnumerable<MasterSkillConditionSet>, MasterSkillConditionSet>, MasterSkillConditionSet>())
				{
					while (true)
					{
						bool flag = valueEnumerator.MoveNext();
						MasterSkillConditionSet current = valueEnumerator.Current;
						if (!flag)
						{
							break;
						}
						List<MasterSkillCondition> list2 = new List<MasterSkillCondition>();
						ValueEnumerable<FromList<int>, int> valueEnumerable = current.ConditionIds.AsValueEnumerable();
						ValueEnumerator<FromList<int>, int> enumerator = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable);
						using (FromList<int> fromList = valueEnumerable.Enumerator)
						{
							int current2;
							while (fromList.TryGetNext(out current2))
							{
								MasterSkillCondition masterSkillCondition = MasterLoader.LoadSkillCondition(current2);
								if (masterSkillCondition != null)
								{
									list2.Add(masterSkillCondition);
								}
							}
						}
						if (list2.Count >= 1)
						{
							list.Add(list2);
						}
					}
				}
				_groupedConditionsByGroup.Add(group2, list);
			}
			return list;
		}
	}
}
