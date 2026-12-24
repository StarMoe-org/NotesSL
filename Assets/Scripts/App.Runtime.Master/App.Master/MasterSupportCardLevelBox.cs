using System;
using System.Collections.Generic;
using Fwk.Master;
using ZLinq;

namespace App.Master
{
	[Serializable]
	public sealed class MasterSupportCardLevelBox : MasterDataModelBox<MasterSupportCardLevel, long>
	{
		private Dictionary<int, List<MasterSupportCardLevel>> _masterSupportCardLevelsGroupLookup = new Dictionary<int, List<MasterSupportCardLevel>>();

		public static MasterSupportCardLevelBox Load()
		{
			return MasterDataModelBox<MasterSupportCardLevel, long>.Load<MasterSupportCardLevelBox>("MasterSupportCardLevel");
		}

		protected override void OnChange()
		{
			_masterSupportCardLevelsGroupLookup.Clear();
		}

		public MasterSupportCardLevel GetByGroupAndExp(int group, int exp)
		{
			return GetByGroup(group).AsValueEnumerable().TakeWhile((MasterSupportCardLevel x) => x.Exp <= exp).LastOrDefault();
		}

		private List<MasterSupportCardLevel> GetByGroup(int group)
		{
			int group2 = group;
			List<MasterSupportCardLevel> list;
			if (_masterSupportCardLevelsGroupLookup.TryGetValue(group, out var value))
			{
				list = value;
			}
			else
			{
				list = (from x in this.AsValueEnumerable()
					where x.Group == group2
					orderby x.Exp
					select x).ToList();
				_masterSupportCardLevelsGroupLookup[group2] = list;
			}
			return list;
		}
	}
}
