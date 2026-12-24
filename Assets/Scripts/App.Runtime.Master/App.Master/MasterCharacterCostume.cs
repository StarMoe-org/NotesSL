using System;
using Fwk.Master;
using UnityEngine;

namespace App.Master
{
	[Serializable]
	public sealed class MasterCharacterCostume : MasterDataModel<long>
	{
		[Header("キャラID")]
		[SerializeField]
		private long _characterID;

		[Header("Live2dPath")]
		[SerializeField]
		private string _live2dPath;

		[Header("CostumeGroupID")]
		[SerializeField]
		private long _groupID;

		[Header("CostumeType")]
		[SerializeField]
		private CostumeType _costumeType;

		public long CharacterID => _characterID;

		public string Live2dPath => _live2dPath;

		public long GroupID => _groupID;

		public CostumeType CostumeType => _costumeType;
	}
}
