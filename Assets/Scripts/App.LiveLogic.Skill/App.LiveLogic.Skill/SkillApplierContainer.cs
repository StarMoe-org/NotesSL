using System;
using System.Collections;
using System.Collections.Generic;
using ZLinq;
using ZLinq.Linq;

namespace App.LiveLogic.Skill
{
	public class SkillApplierContainer : IEnumerable<ISkillApplier>, IEnumerable, IDisposable
	{
		private readonly IReadOnlyDictionary<SkillEffectType, ISkillApplier> _skillApplierDictionary;

		public SkillApplierContainer(IReadOnlyDictionary<SkillEffectType, ISkillApplier> skillApplierDictionary)
		{
			_skillApplierDictionary = skillApplierDictionary;
		}

		public bool TryGetApplier(SkillEffectType skillEffectType, out ISkillApplier applier)
		{
			return _skillApplierDictionary.TryGetValue(skillEffectType, out applier);
		}

		public IEnumerator<ISkillApplier> GetEnumerator()
		{
			return _skillApplierDictionary.Values.GetEnumerator();
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return GetEnumerator();
		}

		public void Dispose()
		{
			using ValueEnumerator<FromEnumerable<ISkillApplier>, ISkillApplier> valueEnumerator = _skillApplierDictionary.Values.AsValueEnumerable().GetEnumerator<FromEnumerable<ISkillApplier>, ISkillApplier>();
			while (true)
			{
				bool flag = valueEnumerator.MoveNext();
				ISkillApplier current = valueEnumerator.Current;
				if (!flag)
				{
					break;
				}
				current.Dispose();
			}
		}
	}
}
