using System;
using UnityEngine;

namespace App.Local
{
	[Serializable]
	public class PlayerCurrentCostume
	{
		[SerializeField]
		private long _characterId;

		[SerializeField]
		private long _costumeGroupId;

		public long CharacterId => _characterId;

		public long CostumeGroupId => _costumeGroupId;
	}
}
