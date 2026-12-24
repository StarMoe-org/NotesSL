using System;
using Fwk.Master;
using UnityEngine;

namespace App.Master
{
	[Serializable]
	public sealed class MasterLiveNoteSeGroup : MasterDataModel<long>
	{
		[Header("最初から所持")]
		[SerializeField]
		private bool _isInitialOwnership;

		public bool IsInitialOwnership => _isInitialOwnership;
	}
}
