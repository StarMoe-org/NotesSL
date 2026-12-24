using System;
using Fwk.Master;
using UnityEngine;

namespace App.Master
{
	[Serializable]
	public sealed class MasterLiveNoteSe : MasterDataModel<long>
	{
		[Header("グループID")]
		[SerializeField]
		private int _groupID;

		[Header("効果音の種類")]
		[SerializeField]
		private LiveNoteSeType _liveNoteSeType;

		[Header("効果音ID")]
		[SerializeField]
		private long _seId;

		public int GroupID => _groupID;

		public LiveNoteSeType LiveNoteSeType => _liveNoteSeType;

		public long SeId => _seId;
	}
}
