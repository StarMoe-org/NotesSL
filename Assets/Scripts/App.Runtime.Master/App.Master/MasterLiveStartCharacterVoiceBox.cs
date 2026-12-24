using System;
using Fwk.Master;

namespace App.Master
{
	[Serializable]
	public sealed class MasterLiveStartCharacterVoiceBox : MasterDataModelBox<MasterLiveStartCharacterVoice, long>
	{
		public static MasterLiveStartCharacterVoiceBox Load()
		{
			return MasterDataModelBox<MasterLiveStartCharacterVoice, long>.Load<MasterLiveStartCharacterVoiceBox>("MasterLiveStartCharacterVoice");
		}
	}
}
