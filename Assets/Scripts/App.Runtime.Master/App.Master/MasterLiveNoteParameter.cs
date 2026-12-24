using System;
using FTLiveSimulator;
using Fwk.Master;
using UnityEngine;

namespace App.Master
{
	[Serializable]
	public class MasterLiveNoteParameter : MasterDataModel<long>
	{
		[SerializeField]
		private NoteOperateType _noteOperateType;

		[SerializeField]
		private int _scorePercent;

		public NoteOperateType NoteOperateType => _noteOperateType;

		public int ScorePercent => _scorePercent;
	}
}
