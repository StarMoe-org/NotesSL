using System;
using System.Collections.Generic;
using Fwk.Master;
using ZLinq;

namespace App.Master
{
	[Serializable]
	public sealed class MasterMemberCardLevelBox : MasterDataModelBox<MasterMemberCardLevel, long>
	{
		private Dictionary<int, List<MasterMemberCardLevel>> _masterMemberCardLevelsGroupLookup = new Dictionary<int, List<MasterMemberCardLevel>>();

		private Dictionary<(int, int), MasterMemberCardLevel> _cardLevelByGroupAndLevel = new Dictionary<(int, int), MasterMemberCardLevel>();

		private Dictionary<(int, int), MasterMemberCardLevel?> _nextCardLevelByGroupAndLevel = new Dictionary<(int, int), MasterMemberCardLevel>();

		private Dictionary<int, MasterMemberCardLevel> _maxCardLevelByGroup = new Dictionary<int, MasterMemberCardLevel>();

		public static MasterMemberCardLevelBox Load()
		{
			return MasterDataModelBox<MasterMemberCardLevel, long>.Load<MasterMemberCardLevelBox>("MasterMemberCardLevel");
		}

		protected override void OnChange()
		{
			_masterMemberCardLevelsGroupLookup.Clear();
			_cardLevelByGroupAndLevel.Clear();
			_nextCardLevelByGroupAndLevel.Clear();
			_maxCardLevelByGroup.Clear();
		}

		public MasterMemberCardLevel GetMemberCardLevelByGroupAndExp(int group, int exp)
		{
			return GetByGroup(group).AsValueEnumerable().TakeWhile((MasterMemberCardLevel x) => x.Exp <= exp).LastOrDefault();
		}

		public List<MasterMemberCardLevel> GetByGroup(int group)
		{
			int group2 = group;
			List<MasterMemberCardLevel> list;
			if (_masterMemberCardLevelsGroupLookup.TryGetValue(group, out List<MasterMemberCardLevel> value))
			{
				list = value;
			}
			else
			{
				list = (from x in this.AsValueEnumerable()
					where x.Group == group2
					orderby x.Exp
					select x).ToList();
				_masterMemberCardLevelsGroupLookup[group2] = list;
			}
			return list;
		}
	}
}
