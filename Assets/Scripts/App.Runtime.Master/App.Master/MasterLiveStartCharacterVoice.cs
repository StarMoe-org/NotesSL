using System;
using Fwk.Master;
using UnityEngine;

namespace App.Master
{
	[Serializable]
	public sealed class MasterLiveStartCharacterVoice : MasterDataModel<long>
	{
		[SerializeField]
		private long _characterId;

		[SerializeField]
		private long _voiceSoundId;

		[SerializeField]
		private int _unlockCharacterRank;

		public long CharacterId => _characterId;

		public long VoiceSoundId => _voiceSoundId;

		public int UnlockCharacterRank => _unlockCharacterRank;
	}
}
