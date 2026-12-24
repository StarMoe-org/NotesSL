using System;
using Fwk.Master;
using UnityEngine;

namespace App.Master
{
	[Serializable]
	public class MasterLiveDialogueFixedPair : MasterDataModel<long>
	{
		[Header("掛け合い種別")]
		[SerializeField]
		private LiveDialogueType _dialogueType;

		[Header("キャラクターID")]
		[SerializeField]
		private long _characterID01;

		[Header("コンボボイスのサウンドID")]
		[SerializeField]
		private long _character01ComboVoiceSoundID;

		[Header("キャラクターID2")]
		[SerializeField]
		private long _characterID02;

		[Header("コンボボイスのサウンドID")]
		[SerializeField]
		private long _character02ComboVoiceSoundID;

		public LiveDialogueType DialogueType => _dialogueType;

		public long CharacterID01 => _characterID01;

		public long Character01ComboVoiceSoundID => _character01ComboVoiceSoundID;

		public long CharacterID02 => _characterID02;

		public long Character02ComboVoiceSoundID => _character02ComboVoiceSoundID;
	}
}
