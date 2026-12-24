using System;
using System.Collections.Generic;
using System.Linq;
using Fwk.Master;
using ZLinq;
using ZLinq.Linq;

namespace App.Master
{
	[Serializable]
	public sealed class MasterLiveSkillEffectBox : MasterDataModelBox<MasterLiveSkillEffect, long>
	{
		private Dictionary<long, MasterLiveSkillEffect[]> _liveSkillEffectsByLiveSkillId = new Dictionary<long, MasterLiveSkillEffect[]>();

		private Dictionary<long, Dictionary<int, List<MasterLiveSkillEffect>>> _liveSkillEffectsByLevelLookup = new Dictionary<long, Dictionary<int, List<MasterLiveSkillEffect>>>();

		private Dictionary<long, MasterLiveSkillEffect> _maxLevelMap = new Dictionary<long, MasterLiveSkillEffect>();

		public static MasterLiveSkillEffectBox Load()
		{
			return MasterDataModelBox<MasterLiveSkillEffect, long>.Load<MasterLiveSkillEffectBox>("MasterLiveSkillEffect");
		}

		protected override void OnChange()
		{
			_liveSkillEffectsByLiveSkillId.Clear();
			_liveSkillEffectsByLevelLookup.Clear();
			_maxLevelMap.Clear();
		}

		public IReadOnlyList<MasterLiveSkillEffect> GetByLiveSkillIdAndLevel(long liveSkillId, int level)
		{
			Dictionary<int, List<MasterLiveSkillEffect>> dictionary;
			if (_liveSkillEffectsByLevelLookup.TryGetValue(liveSkillId, out Dictionary<int, List<MasterLiveSkillEffect>> value))
			{
				dictionary = value;
			}
			else
			{
				dictionary = new Dictionary<int, List<MasterLiveSkillEffect>>();
				ValueEnumerable<FromEnumerable<MasterLiveSkillEffect>, MasterLiveSkillEffect> valueEnumerable = GetByLiveSkillId(liveSkillId).AsValueEnumerable();
				ValueEnumerator<FromEnumerable<MasterLiveSkillEffect>, MasterLiveSkillEffect> enumerator = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable);
				using (FromEnumerable<MasterLiveSkillEffect> fromEnumerable = valueEnumerable.Enumerator)
				{
					MasterLiveSkillEffect current;
					while (fromEnumerable.TryGetNext(out current))
					{
						List<MasterLiveSkillEffect> list;
						if (dictionary.TryGetValue(current.Level, out var value2))
						{
							list = value2;
						}
						else
						{
							list = new List<MasterLiveSkillEffect>();
							dictionary.Add(current.Level, list);
						}
						list.Add(current);
					}
				}
				_liveSkillEffectsByLevelLookup.Add(liveSkillId, dictionary);
			}
			List<MasterLiveSkillEffect> valueOrDefault = dictionary.GetValueOrDefault(level);
			if (valueOrDefault != null)
			{
				return valueOrDefault;
			}
			throw new Exception(string.Format("Record not found: LiveSkill SkillId={0}, Level={1} (存在するLevel: {2})", liveSkillId, level, (dictionary.Count <= 0) ? "なし（Effect行が存在しません）" : string.Join(", ", dictionary.Keys)));
		}

		public IReadOnlyList<MasterLiveSkillEffect> GetByLiveSkillId(long liveSkillId)
		{
			Dictionary<long, MasterLiveSkillEffect[]> liveSkillEffectsByLiveSkillId = _liveSkillEffectsByLiveSkillId;
			long liveSkillId2 = liveSkillId;
			MasterLiveSkillEffect[] array;
			if (liveSkillEffectsByLiveSkillId.TryGetValue(liveSkillId, out var value))
			{
				array = value;
			}
			else
			{
				array = this.Where((MasterLiveSkillEffect x) => x.LiveSkillID == liveSkillId2).ToArray();
				_liveSkillEffectsByLiveSkillId.Add(liveSkillId2, array);
			}
			return array;
		}

		public MasterLiveSkillEffect GetMaxLevelEffect(long bySkillId)
		{
			MasterLiveSkillEffect masterLiveSkillEffect;
			if (_maxLevelMap.TryGetValue(bySkillId, out MasterLiveSkillEffect value))
			{
				masterLiveSkillEffect = value;
			}
			else
			{
				masterLiveSkillEffect = (from x in GetByLiveSkillId(bySkillId)
					orderby x.Level descending
					select x).FirstOrDefault();
				if (masterLiveSkillEffect == null)
				{
					throw new Exception($"Max level record not found: LiveSkillId:{bySkillId}");
				}
				_maxLevelMap.Add(bySkillId, masterLiveSkillEffect);
			}
			return masterLiveSkillEffect;
		}
	}
}
