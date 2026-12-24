using System;
using Fwk.Master;

namespace App.Master
{
	[Serializable]
	public sealed class MasterLiveNoteSeGroupBox : MasterDataModelBox<MasterLiveNoteSeGroup, long>
	{
		public static MasterLiveNoteSeGroupBox Load()
		{
			return MasterDataModelBox<MasterLiveNoteSeGroup, long>.Load<MasterLiveNoteSeGroupBox>("MasterLiveNoteSeGroup");
		}
	}
}
