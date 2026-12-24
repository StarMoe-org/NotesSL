using System;
using Fwk.Master;

namespace App.Master
{
	[Serializable]
	public sealed class MasterLiveCharacterBox : MasterDataModelBox<MasterLiveCharacter, long>
	{
		public static MasterLiveCharacterBox Load()
		{
			return MasterDataModelBox<MasterLiveCharacter, long>.Load<MasterLiveCharacterBox>("MasterLiveCharacter");
		}
	}
}
