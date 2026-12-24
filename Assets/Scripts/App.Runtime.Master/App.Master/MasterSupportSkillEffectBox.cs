using System;
using System.Collections.Generic;
using Fwk.Master;
using ZLinq;

namespace App.Master
{
	[Serializable]
	public sealed class MasterSupportSkillEffectBox : MasterDataModelBox<MasterSupportSkillEffect, long>
	{
		private readonly Dictionary<long, MasterSupportSkillEffect[]> _effectsBySkillId = new Dictionary<long, MasterSupportSkillEffect[]>();

		private readonly Dictionary<long, Dictionary<int, List<MasterSupportSkillEffect>>> _effectsByLevelLookupBySkillId = new Dictionary<long, Dictionary<int, List<MasterSupportSkillEffect>>>();

		public static MasterSupportSkillEffectBox Load()
		{
			return MasterDataModelBox<MasterSupportSkillEffect, long>.Load<MasterSupportSkillEffectBox>("MasterSupportSkillEffect");
		}

		protected override void OnChange()
		{
			_effectsBySkillId.Clear();
			_effectsByLevelLookupBySkillId.Clear();
		}

		public IReadOnlyList<MasterSupportSkillEffect> GetBySupportSkillIdAndLevel(long skillId, int level)
		{
			Dictionary<int, List<MasterSupportSkillEffect>> dictionary;
			if (_effectsByLevelLookupBySkillId.TryGetValue(skillId, out Dictionary<int, List<MasterSupportSkillEffect>> value))
			{
				dictionary = value;
			}
			else
			{
				dictionary = new Dictionary<int, List<MasterSupportSkillEffect>>();
				foreach (MasterSupportSkillEffect item in GetBySupportSkillId(skillId))
				{
					List<MasterSupportSkillEffect> list;
					if (dictionary.TryGetValue(item.Level, out var value2))
					{
						list = value2;
					}
					else
					{
						list = new List<MasterSupportSkillEffect>();
						dictionary.Add(item.Level, list);
					}
					list.Add(item);
				}
				_effectsByLevelLookupBySkillId.Add(skillId, dictionary);
			}
			List<MasterSupportSkillEffect> valueOrDefault = dictionary.GetValueOrDefault(level);
			if (valueOrDefault != null)
			{
				return valueOrDefault;
			}
			throw new Exception(string.Format("Record not found: SupportSkill SkillId={0}, Level={1} (存在するLevel: {2})", skillId, level, (dictionary.Count <= 0) ? "なし（Effect行が存在しません）" : string.Join(", ", dictionary.Keys)));
		}

		public IReadOnlyList<MasterSupportSkillEffect> GetBySupportSkillId(long skillId)
		{
			Dictionary<long, MasterSupportSkillEffect[]> effectsBySkillId = _effectsBySkillId;
			long skillId2 = skillId;
			MasterSupportSkillEffect[] array;
			if (effectsBySkillId.TryGetValue(skillId, out var value))
			{
				array = value;
			}
			else
			{
				array = (from x in this.AsValueEnumerable()
					where x.SupportSkillID == skillId2
					select x).ToArray();
				_effectsBySkillId.Add(skillId2, array);
			}
			return array;
		}
	}
}
