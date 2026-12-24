using System;
using System.Collections.Generic;

namespace App.LiveLogic.Skill
{
	public class SkillApplierContainerBuilder : IDisposable
	{
		private readonly Dictionary<SkillEffectType, ISkillApplier> _skillApplierDictionary;

		public SkillApplierContainerBuilder(int capacity)
		{
			_skillApplierDictionary = new Dictionary<SkillEffectType, ISkillApplier>(capacity);
		}

		public SkillApplierContainerBuilder Append(SkillEffectType skillEffectType, ISkillApplier applier)
		{
			if (applier != null)
			{
				_skillApplierDictionary[skillEffectType] = applier;
			}
			return this;
		}

		public SkillApplierContainer ToContainer()
		{
			if (_skillApplierDictionary.Count != 0)
			{
				return new SkillApplierContainer(_skillApplierDictionary);
			}
			return null;
		}

		public void Dispose()
		{
			foreach (ISkillApplier value in _skillApplierDictionary.Values)
			{
				value.Dispose();
			}
			_skillApplierDictionary.Clear();
		}
	}
}
