using System;
using System.Collections.Generic;
using App.Utility;
using Fwk.Generic;
using Fwk.Localization;
using Fwk.Master;
using UnityEngine;

namespace App.Master
{
	[Serializable]
	public sealed class MasterArenaLeague : MasterDataModel<long>, IPeriodMaster
	{
		[Header("バンドId")]
		[SerializeField]
		private long _bandId;

		public long BandId => _bandId;
	}
}
