using System;
using Fwk.Master;

namespace App.Master
{
	[Serializable]
	public sealed class MasterLiveNoteSeBox : MasterDataModelBox<MasterLiveNoteSe, long>
	{
		public static MasterLiveNoteSeBox Load()
		{
			return MasterDataModelBox<MasterLiveNoteSe, long>.Load<MasterLiveNoteSeBox>("MasterLiveNoteSe");
		}
	}
}
