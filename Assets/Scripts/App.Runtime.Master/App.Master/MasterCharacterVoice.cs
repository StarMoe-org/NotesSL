using System;
using App.LiveBase;
using Common.Master;
using Fwk.Generic;
using Fwk.Master;
using UnityEngine;

namespace App.Master
{
	[Serializable]
	public sealed class MasterCharacterVoice : MasterDataModel<long>
	{
		[Header("キャラクターID")]
		[SerializeField]
		private long _characterId;

		[Header("ボイスの種類")]
		[SerializeField]
		private CharacterVoiceType _type;

		[Header("サウンドID")]
		[SerializeField]
		private long _soundId;

		public long CharacterId => _characterId;

		public CharacterVoiceType Type => _type;

		public long SoundId => _soundId;
	}
}
