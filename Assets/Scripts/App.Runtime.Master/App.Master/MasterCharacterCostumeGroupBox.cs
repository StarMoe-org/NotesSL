using System;
using System.Collections.Generic;
using App.Utility;
using Fwk.Master;
using ZLinq;

namespace App.Master
{
	[Serializable]
	public sealed class MasterCharacterCostumeGroupBox : MasterDataModelBox<MasterCharacterCostumeGroup, long>
	{
		private MasterCharacterCostumeGroup[] _changeableGroupsCache;

		private Dictionary<long, MasterCharacterCostumeGroup[]> _changeableGroups = new Dictionary<long, MasterCharacterCostumeGroup[]>();

		public static MasterCharacterCostumeGroupBox Load()
		{
			return MasterDataModelBox<MasterCharacterCostumeGroup, long>.Load<MasterCharacterCostumeGroupBox>("MasterCharacterCostumeGroup");
		}

		protected override void OnChange()
		{
			_changeableGroups.Clear();
			_changeableGroupsCache = null;
		}

		public MasterCharacterCostumeGroup[] GetChangeableGroups()
		{
			MasterCharacterCostumeGroup[] changeableGroupsCache = _changeableGroupsCache;
			if (changeableGroupsCache == null)
			{
				_changeableGroupsCache = (from x in this.AsValueEnumerable()
					where x.IsChangeable
					select x).ToArray();
				changeableGroupsCache = _changeableGroupsCache;
			}
			return changeableGroupsCache;
		}

		public MasterCharacterCostumeGroup[] GetDeliveredChangeableGroups(long characterId)
		{
			long characterId2 = characterId;
			MasterCharacterCostumeGroup[] array;
			if (_changeableGroups.TryGetValue(characterId, out MasterCharacterCostumeGroup[] value))
			{
				array = value;
			}
			else
			{
				array = (from x in GetChangeableGroups().AsValueEnumerable()
					where x.CharacterID == characterId2
					select x).ToArray();
				_changeableGroups.Add(characterId2, array);
			}
			DateTime nowUtc = AppTime.UtcNow;
			return (from x in array.AsValueEnumerable()
				where x.IsWithinPeriodUtc(nowUtc)
				select x).ToArray();
		}
	}
}
