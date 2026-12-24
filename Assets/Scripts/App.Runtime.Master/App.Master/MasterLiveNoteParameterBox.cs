using System;
using System.Collections.Generic;
using FTLiveSimulator;
using Fwk.Master;
using ZLinq;

namespace App.Master
{
	[Serializable]
	public sealed class MasterLiveNoteParameterBox : MasterDataModelBox<MasterLiveNoteParameter, long>
	{
		private Dictionary<string, IReadOnlyList<NoteOperateType>> _noteOperateTypesCache = new Dictionary<string, IReadOnlyList<NoteOperateType>>();

		public static MasterLiveNoteParameterBox Load()
		{
			return MasterDataModelBox<MasterLiveNoteParameter, long>.Load<MasterLiveNoteParameterBox>("MasterLiveNoteParameter");
		}

		protected override void OnChange()
		{
			_noteOperateTypesCache.Clear();
		}
	}
}
