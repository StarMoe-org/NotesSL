using System;
using Fwk.Master;
using UnityEngine;

namespace App.Master
{
	[Serializable]
	public sealed class MasterLiveNoteEffectSkin : MasterDataModel<long>
	{
		[Header("アセット名")]
		[SerializeField]
		private string _assetName;

		[Header("最初から所持")]
		[SerializeField]
		private bool _isInitialOwnership;

		public string AssetName => _assetName;

		public bool IsInitialOwnership => _isInitialOwnership;
	}
}
