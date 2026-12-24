using System;
using System.Collections.Generic;
using Fwk.Master;
using ZLinq;
using ZLinq.Linq;

namespace App.Master
{
	[Serializable]
	public sealed class MasterLeaderSkillEffectBox : MasterDataModelBox<MasterLeaderSkillEffect, long>
	{
		private readonly Dictionary<long, MasterLeaderSkillEffect[]> _effectsBySkillId = new Dictionary<long, MasterLeaderSkillEffect[]>();

		private readonly Dictionary<long, Dictionary<int, List<MasterLeaderSkillEffect>>> _effectsByLevelLookupBySkillId = new Dictionary<long, Dictionary<int, List<MasterLeaderSkillEffect>>>();

		public static MasterLeaderSkillEffectBox Load()
		{
			return MasterDataModelBox<MasterLeaderSkillEffect, long>.Load<MasterLeaderSkillEffectBox>("MasterLeaderSkillEffect");
		}

		protected override void OnChange()
		{
			_effectsBySkillId.Clear();
			_effectsByLevelLookupBySkillId.Clear();
		}

		public IReadOnlyList<MasterLeaderSkillEffect> GetByLeaderSkillIdAndLevel(long skillId, int level)
		{
			Dictionary<int, List<MasterLeaderSkillEffect>> dictionary;
			if (_effectsByLevelLookupBySkillId.TryGetValue(skillId, out Dictionary<int, List<MasterLeaderSkillEffect>> value))
			{
				dictionary = value;
			}
			else
			{
				dictionary = new Dictionary<int, List<MasterLeaderSkillEffect>>();
				ValueEnumerable<FromEnumerable<MasterLeaderSkillEffect>, MasterLeaderSkillEffect> valueEnumerable = GetByLeaderSkillId(skillId).AsValueEnumerable();
				ValueEnumerator<FromEnumerable<MasterLeaderSkillEffect>, MasterLeaderSkillEffect> enumerator = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable);
				using (FromEnumerable<MasterLeaderSkillEffect> fromEnumerable = valueEnumerable.Enumerator)
				{
					MasterLeaderSkillEffect current;
					while (fromEnumerable.TryGetNext(out current))
					{
						List<MasterLeaderSkillEffect> list;
						if (dictionary.TryGetValue(current.Level, out var value2))
						{
							list = value2;
						}
						else
						{
							list = new List<MasterLeaderSkillEffect>();
							dictionary.Add(current.Level, list);
						}
						list.Add(current);
					}
				}
				_effectsByLevelLookupBySkillId.Add(skillId, dictionary);
			}
			List<MasterLeaderSkillEffect> valueOrDefault = dictionary.GetValueOrDefault(level);
			if (valueOrDefault != null)
			{
				return valueOrDefault;
			}
			throw new Exception(string.Format("Record not found: LeaderSkill SkillId={0}, Level={1} (存在するLevel: {2})", skillId, level, (dictionary.Count <= 0) ? "なし（Effect行が存在しません）" : string.Join(", ", dictionary.Keys)));
		}

		public IReadOnlyList<MasterLeaderSkillEffect> GetByLeaderSkillId(long skillId)
		{
			Dictionary<long, MasterLeaderSkillEffect[]> effectsBySkillId = _effectsBySkillId;
			long skillId2 = skillId;
			MasterLeaderSkillEffect[] array;
			if (effectsBySkillId.TryGetValue(skillId, out var value))
			{
				array = value;
			}
			else
			{
				array = (from x in this.AsValueEnumerable()
					where x.LeaderSkillID == skillId2
					select x).ToArray();
				_effectsBySkillId.Add(skillId2, array);
			}
			return array;
		}
	}
}
