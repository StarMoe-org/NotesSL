using System;
using System.Collections.Generic;
using App.LiveBase;
using Fwk.Master;
using ZLinq;

namespace App.Master
{
	[Serializable]
	public sealed class MasterCharacterVoiceBox : MasterDataModelBox<MasterCharacterVoice, long>
	{
		private readonly Dictionary<long, Dictionary<CharacterVoiceType, MasterCharacterVoice>> _voicesByCharacterIdAndVoiceType = new Dictionary<long, Dictionary<CharacterVoiceType, MasterCharacterVoice>>();

		private readonly Dictionary<(long characterId, CharacterVoiceType voiceType, LiveScoreRank scoreRank), MasterCharacterVoice?> _voicesByCharacterIdAndVoiceTypeAndScoreRank = new Dictionary<(long, CharacterVoiceType, LiveScoreRank), MasterCharacterVoice>();

		public static MasterCharacterVoiceBox Load()
		{
			return MasterDataModelBox<MasterCharacterVoice, long>.Load<MasterCharacterVoiceBox>("MasterCharacterVoice");
		}

		protected override void OnChange()
		{
			_voicesByCharacterIdAndVoiceType.Clear();
			_voicesByCharacterIdAndVoiceTypeAndScoreRank.Clear();
		}
	}
}
