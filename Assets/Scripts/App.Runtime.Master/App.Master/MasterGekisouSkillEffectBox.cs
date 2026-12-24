using System;
using System.Collections.Generic;
using System.Linq;
using Fwk.Master;
using ZLinq;
using ZLinq.Linq;

namespace App.Master
{
	[Serializable]
	public sealed class MasterGekisouSkillEffectBox : MasterDataModelBox<MasterGekisouSkillEffect, long>
	{
		private Dictionary<long, MasterGekisouSkillEffect[]> _gekisouSkillEffectsByGekisouSkillId = new Dictionary<long, MasterGekisouSkillEffect[]>();

		private Dictionary<long, Dictionary<int, List<MasterGekisouSkillEffect>>> _gekisouSkillEffectsByLevelLookup = new Dictionary<long, Dictionary<int, List<MasterGekisouSkillEffect>>>();

		private Dictionary<long, MasterGekisouSkillEffect> _maxLevelMap = new Dictionary<long, MasterGekisouSkillEffect>();

		public static MasterGekisouSkillEffectBox Load()
		{
			return MasterDataModelBox<MasterGekisouSkillEffect, long>.Load<MasterGekisouSkillEffectBox>("MasterGekisouSkillEffect");
		}

		protected override void OnChange()
		{
			_gekisouSkillEffectsByGekisouSkillId.Clear();
			_gekisouSkillEffectsByLevelLookup.Clear();
			_maxLevelMap.Clear();
		}

		public IReadOnlyList<MasterGekisouSkillEffect> GetByGekisouSkillIdAndLevel(long gekisouSkillId, int level)
		{
			Dictionary<int, List<MasterGekisouSkillEffect>> dictionary;
			if (_gekisouSkillEffectsByLevelLookup.TryGetValue(gekisouSkillId, out Dictionary<int, List<MasterGekisouSkillEffect>> value))
			{
				dictionary = value;
			}
			else
			{
				dictionary = new Dictionary<int, List<MasterGekisouSkillEffect>>();
				ValueEnumerable<FromEnumerable<MasterGekisouSkillEffect>, MasterGekisouSkillEffect> valueEnumerable = GetByGekisouSkillId(gekisouSkillId).AsValueEnumerable();
				ValueEnumerator<FromEnumerable<MasterGekisouSkillEffect>, MasterGekisouSkillEffect> enumerator = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable);
				using (FromEnumerable<MasterGekisouSkillEffect> fromEnumerable = valueEnumerable.Enumerator)
				{
					MasterGekisouSkillEffect current;
					while (fromEnumerable.TryGetNext(out current))
					{
						List<MasterGekisouSkillEffect> list;
						if (dictionary.TryGetValue(current.Level, out var value2))
						{
							list = value2;
						}
						else
						{
							list = new List<MasterGekisouSkillEffect>();
							dictionary.Add(current.Level, list);
						}
						list.Add(current);
					}
				}
				_gekisouSkillEffectsByLevelLookup.Add(gekisouSkillId, dictionary);
			}
			List<MasterGekisouSkillEffect> valueOrDefault = dictionary.GetValueOrDefault(level);
			if (valueOrDefault != null)
			{
				return valueOrDefault;
			}
			throw new Exception(string.Format("Record not found: GekisouSkill SkillId={0}, Level={1} (存在するLevel: {2})", gekisouSkillId, level, (dictionary.Count <= 0) ? "なし（Effect行が存在しません）" : string.Join(", ", dictionary.Keys)));
		}

		public IReadOnlyList<MasterGekisouSkillEffect> GetByGekisouSkillId(long gekisouSkillId)
		{
			Dictionary<long, MasterGekisouSkillEffect[]> gekisouSkillEffectsByGekisouSkillId = _gekisouSkillEffectsByGekisouSkillId;
			long gekisouSkillId2 = gekisouSkillId;
			MasterGekisouSkillEffect[] array;
			if (gekisouSkillEffectsByGekisouSkillId.TryGetValue(gekisouSkillId, out var value))
			{
				array = value;
			}
			else
			{
				array = this.Where((MasterGekisouSkillEffect x) => x.GekisouSkillID == gekisouSkillId2).ToArray();
				_gekisouSkillEffectsByGekisouSkillId.Add(gekisouSkillId2, array);
			}
			return array;
		}
	}
}
