using System;
using Fwk.Master;
using UnityEngine;

namespace App.Master
{
	[Serializable]
	public sealed class MasterLiveSe : MasterDataModel<long>
	{
		[Header("効果音の種類")]
		[SerializeField]
		private LiveSeType _liveSeType;

		[Header("効果音ID")]
		[SerializeField]
		private long _seId;

		public LiveSeType LiveSeType => _liveSeType;

		public long SeId => _seId;
	}
}
