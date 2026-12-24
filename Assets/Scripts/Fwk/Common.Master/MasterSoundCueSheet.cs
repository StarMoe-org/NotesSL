using System;
using Fwk.Master;
using UnityEngine;

namespace Common.Master
{
	[Serializable]
	public sealed class MasterSoundCueSheet : MasterDataModel<long>
	{
		[Header("キューシート名")]
		[SerializeField]
		private string _cueSheetName;

		public string CueSheetName => _cueSheetName;
	}
}
