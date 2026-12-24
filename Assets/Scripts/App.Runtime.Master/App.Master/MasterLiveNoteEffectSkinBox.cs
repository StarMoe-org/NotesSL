using System;
using Fwk.Master;

namespace App.Master
{
	[Serializable]
	public sealed class MasterLiveNoteEffectSkinBox : MasterDataModelBox<MasterLiveNoteEffectSkin, long>
	{
		public static MasterLiveNoteEffectSkinBox Load()
		{
			return MasterDataModelBox<MasterLiveNoteEffectSkin, long>.Load<MasterLiveNoteEffectSkinBox>("MasterLiveNoteEffectSkin");
		}
	}
}
