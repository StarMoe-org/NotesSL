using System;
using System.Collections.Generic;
using System.Linq;
using Fwk.Master;
using ZLinq;
using ZLinq.Linq;

namespace App.Master
{
	[Serializable]
	public sealed class MasterGekisouSupportSkillEffectBox : MasterDataModelBox<MasterGekisouSupportSkillEffect, long>
	{
		private Dictionary<long, MasterGekisouSupportSkillEffect[]> _gekisouSupportSkillEffectsByGekisouSkillId = new Dictionary<long, MasterGekisouSupportSkillEffect[]>();

		private Dictionary<long, Dictionary<int, List<MasterGekisouSupportSkillEffect>>> _gekisouSupportSkillEffectsByLevelLookup = new Dictionary<long, Dictionary<int, List<MasterGekisouSupportSkillEffect>>>();

		private Dictionary<long, MasterGekisouSupportSkillEffect> _maxLevelMap = new Dictionary<long, MasterGekisouSupportSkillEffect>();

		public static MasterGekisouSupportSkillEffectBox Load()
		{
			return MasterDataModelBox<MasterGekisouSupportSkillEffect, long>.Load<MasterGekisouSupportSkillEffectBox>("MasterGekisouSupportSkillEffect");
		}

		protected override void OnChange()
		{
			_gekisouSupportSkillEffectsByGekisouSkillId.Clear();
			_gekisouSupportSkillEffectsByLevelLookup.Clear();
			_maxLevelMap.Clear();
		}

		public IReadOnlyList<MasterGekisouSupportSkillEffect> GetByGekisouSupportSkillIdAndLevel(long gekisouSupportSkillId, int level)
		{
			Dictionary<int, List<MasterGekisouSupportSkillEffect>> dictionary;
			if (_gekisouSupportSkillEffectsByLevelLookup.TryGetValue(gekisouSupportSkillId, out var value))
			{
				dictionary = value;
			}
			else
			{
				dictionary = new Dictionary<int, List<MasterGekisouSupportSkillEffect>>();
				ValueEnumerable<FromEnumerable<MasterGekisouSupportSkillEffect>, MasterGekisouSupportSkillEffect> valueEnumerable = GetByGekisouSupportSkillId(gekisouSupportSkillId).AsValueEnumerable();
				ValueEnumerator<FromEnumerable<MasterGekisouSupportSkillEffect>, MasterGekisouSupportSkillEffect> enumerator = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable);
				using (FromEnumerable<MasterGekisouSupportSkillEffect> fromEnumerable = valueEnumerable.Enumerator)
				{
					MasterGekisouSupportSkillEffect current;
					while (fromEnumerable.TryGetNext(out current))
					{
						List<MasterGekisouSupportSkillEffect> list;
						if (dictionary.TryGetValue(current.Level, out var value2))
						{
							list = value2;
						}
						else
						{
							list = new List<MasterGekisouSupportSkillEffect>();
							dictionary.Add(current.Level, list);
						}
						list.Add(current);
					}
				}
				_gekisouSupportSkillEffectsByLevelLookup.Add(gekisouSupportSkillId, dictionary);
			}
			List<MasterGekisouSupportSkillEffect> valueOrDefault = dictionary.GetValueOrDefault(level);
			if (valueOrDefault != null)
			{
				return valueOrDefault;
			}
			throw new Exception(string.Format("Record not found: GekisouSupportSkill SkillId={0}, Level={1} (存在するLevel: {2})", gekisouSupportSkillId, level, (dictionary.Count <= 0) ? "なし（Effect行が存在しません）" : string.Join(", ", dictionary.Keys)));
		}

		public IReadOnlyList<MasterGekisouSupportSkillEffect> GetByGekisouSupportSkillId(long gekisouSkillId)
		{
			Dictionary<long, MasterGekisouSupportSkillEffect[]> gekisouSupportSkillEffectsByGekisouSkillId = _gekisouSupportSkillEffectsByGekisouSkillId;
			long gekisouSkillId2 = gekisouSkillId;
			MasterGekisouSupportSkillEffect[] array;
			if (gekisouSupportSkillEffectsByGekisouSkillId.TryGetValue(gekisouSkillId, out var value))
			{
				array = value;
			}
			else
			{
				array = this.Where((MasterGekisouSupportSkillEffect x) => x.GekisouSupportSkillID == gekisouSkillId2).ToArray();
				_gekisouSupportSkillEffectsByGekisouSkillId.Add(gekisouSkillId2, array);
			}
			return array;
		}
	}
}
