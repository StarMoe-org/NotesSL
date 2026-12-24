using System;
using Fwk.Master;
using UnityEngine;

namespace App.Master
{
	[Serializable]
	public class MasterLiveDialogueCommon : MasterDataModel<long>
	{
		[Header("掛け合い種別")]
		[SerializeField]
		private LiveDialogueType _dialogueType;

		[Header("キャラクターID")]
		[SerializeField]
		private long _characterID;

		[Header("コンボボイスのサウンドID")]
		[SerializeField]
		private long _comboVoiceSoundID;

		[Header("掛け合い区分")]
		[SerializeField]
		private LiveDialogueCallType _dialogueCallType;

		public LiveDialogueType DialogueType => _dialogueType;

		public long CharacterID => _characterID;

		public long ComboVoiceSoundID => _comboVoiceSoundID;

		public LiveDialogueCallType DialogueCallType => _dialogueCallType;
	}
}
