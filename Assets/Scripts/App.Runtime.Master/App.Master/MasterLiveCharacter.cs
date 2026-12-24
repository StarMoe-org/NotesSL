using System;
using App.LiveLogic;
using Fwk.Master;
using UnityEngine;

namespace App.Master
{
	[Serializable]
	public sealed class MasterLiveCharacter : MasterDataModel<long>, ILiveCharacter
	{
		[Header("キャラクターID")]
		[SerializeField]
		private long _characterID;

		[Header("ボイスのキューシートID")]
		[SerializeField]
		private long _liveVoiceCueSheetID;

		[Header("ライブスキルボイスサウンドID")]
		[SerializeField]
		private long _liveSkillVoiceSoundID;

		[Header("パフォーマンスタイムビデオID")]
		[SerializeField]
		private long _performanceTimeVideoId;

		[Header("演奏Live2DのアセットID")]
		[SerializeField]
		private long _characterAssetId;

		public long CharacterID => _characterID;

		public long LiveVoiceCueSheetID => _liveVoiceCueSheetID;

		public long LiveSkillVoiceSoundID => _liveSkillVoiceSoundID;

		public long PerformanceTimeVideoId => _performanceTimeVideoId;

		public long CharacterAssetId => _characterAssetId;
	}
}
