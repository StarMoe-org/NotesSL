using System;
using System.Collections.Generic;
using Fwk.Master;
using ZLinq;

namespace App.Master
{
	[Serializable]
	public sealed class MasterCharacterCostumeBox : MasterDataModelBox<MasterCharacterCostume, long>
	{
		private readonly Dictionary<long, MasterCharacterCostume?> _defaultCostumeByCharacterId = new Dictionary<long, MasterCharacterCostume>();

		private readonly Dictionary<(long characterId, long costumeId), MasterCharacterCostume?> _costumeByCharacterIdAndCostumeId = new Dictionary<(long, long), MasterCharacterCostume>();

		private readonly Dictionary<(long CharacterId, long CostumeGroupId, CostumeType CostumeType), MasterCharacterCostume?> _costumeByCharacterAndGroupAndTypeCache = new Dictionary<(long, long, CostumeType), MasterCharacterCostume>();

		public static MasterCharacterCostumeBox Load()
		{
			return MasterDataModelBox<MasterCharacterCostume, long>.Load<MasterCharacterCostumeBox>("MasterCharacterCostume");
		}

		protected override void OnChange()
		{
			_defaultCostumeByCharacterId.Clear();
			_costumeByCharacterIdAndCostumeId.Clear();
			_costumeByCharacterAndGroupAndTypeCache.Clear();
		}

		public MasterCharacterCostume? GetByGroupAndType(long characterId, long costumeGroupId, CostumeType costumeType)
		{
			MasterCharacterCostume masterCharacterCostume;
			if (costumeGroupId != 0L)
			{
				(long, long, CostumeType) tuple = default;
				tuple = (characterId, costumeGroupId, costumeType);
				if (_costumeByCharacterAndGroupAndTypeCache.TryGetValue(tuple, out MasterCharacterCostume value))
				{
					masterCharacterCostume = value;
				}
				else
				{
					masterCharacterCostume = BuildCostume(characterId, costumeGroupId, costumeType);
					_costumeByCharacterAndGroupAndTypeCache.Add(tuple, masterCharacterCostume);
				}
			}
			else
			{
				masterCharacterCostume = null;
			}
			return masterCharacterCostume;
		}

		private MasterCharacterCostume? BuildCostume(long characterId, long costumeGroupId, CostumeType costumeType)
		{
			return (from costume in this.AsValueEnumerable()
				where costume.CharacterID == characterId && costume.GroupID == costumeGroupId && costume.CostumeType == costumeType
				select costume).FirstOrDefault();
		}
	}
}
