using System;
using Fwk.Master;
using UnityEngine;

namespace App.Master
{
	[Serializable]
	public class MasterLiveStageVideo : MasterDataModel<long>
	{
		[Header("StageID")]
		[SerializeField]
		private long _stageID;

		[Header("VJVideoPattern")]
		[SerializeField]
		private LiveVideoPattern _vjVideoPattern;

		[Header("VideoID")]
		[SerializeField]
		private long _videoID;

		public long StageID => _stageID;

		public LiveVideoPattern VjVideoPattern => _vjVideoPattern;

		public long VideoID => _videoID;
	}
}
