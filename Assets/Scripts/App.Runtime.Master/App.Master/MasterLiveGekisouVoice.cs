using System;
using Fwk.Master;
using UnityEngine;

namespace App.Master
{
	[Serializable]
	public sealed class MasterLiveGekisouVoice : MasterDataModel<long>
	{
		[Header("キャラクターID")]
		[SerializeField]
		private long _characterID;

		[Header("撃奏ボイスタイプ")]
		[SerializeField]
		private GekisouVoiceType _gekisouVoiceType;

		[Header("ボイスID")]
		[SerializeField]
		private long _voiceID;

		public long CharacterID => _characterID;

		public GekisouVoiceType GekisouVoiceType => _gekisouVoiceType;

		public long VoiceID => _voiceID;
	}
}
