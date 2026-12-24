using System.Collections;
using System.Collections.Generic;
using App.LiveLogic.Skill;

namespace App.Live
{
	public sealed class SkillEffectDictionary : IEnumerable<KeyValuePair<SkillType, Dictionary<long, Dictionary<int, IReadOnlyList<ISkillEffectData>>>>>, IEnumerable
	{
		private Dictionary<SkillType, Dictionary<long, Dictionary<int, IReadOnlyList<ISkillEffectData>>>> _skillEffectDictionary = new Dictionary<SkillType, Dictionary<long, Dictionary<int, IReadOnlyList<ISkillEffectData>>>>();

		public Dictionary<long, Dictionary<int, IReadOnlyList<ISkillEffectData>>> this[SkillType skillType] => _skillEffectDictionary[skillType];

		public bool ContainsKey(SkillType skillType)
		{
			return _skillEffectDictionary.ContainsKey(skillType);
		}

		public void Add(SkillType skillType, Dictionary<long, Dictionary<int, IReadOnlyList<ISkillEffectData>>> skillEffectDataDictionary)
		{
			_skillEffectDictionary.Add(skillType, skillEffectDataDictionary);
		}

		public Dictionary<SkillType, IReadOnlyDictionary<long, ISkillEffectData>> ConvertEffectIdDictionary()
		{
			Dictionary<SkillType, IReadOnlyDictionary<long, ISkillEffectData>> dictionary = new Dictionary<SkillType, IReadOnlyDictionary<long, ISkillEffectData>>();
			foreach (KeyValuePair<SkillType, Dictionary<long, Dictionary<int, IReadOnlyList<ISkillEffectData>>>> item in _skillEffectDictionary)
			{
				Dictionary<long, ISkillEffectData> dictionary2 = new Dictionary<long, ISkillEffectData>();
				foreach (KeyValuePair<long, Dictionary<int, IReadOnlyList<ISkillEffectData>>> item2 in item.Value)
				{
					foreach (KeyValuePair<int, IReadOnlyList<ISkillEffectData>> item3 in item2.Value)
					{
						foreach (ISkillEffectData item4 in item3.Value)
						{
							dictionary2[item4.ID] = item4;
						}
					}
				}
				dictionary[item.Key] = dictionary2;
			}
			return dictionary;
		}

		public IEnumerator<KeyValuePair<SkillType, Dictionary<long, Dictionary<int, IReadOnlyList<ISkillEffectData>>>>> GetEnumerator()
		{
			return _skillEffectDictionary.GetEnumerator();
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return GetEnumerator();
		}
	}
}
