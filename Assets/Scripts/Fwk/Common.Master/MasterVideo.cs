using System;
using Fwk.Master;
using UnityEngine;

namespace Common.Master
{
	[Serializable]
	public sealed class MasterVideo : MasterDataModel<long>, IMasterVideo, IMasterData
	{
		[Header("アセット名")]
		[SerializeField]
		private string _assetName;

		[Header("再生後に自動終了するか")]
		[SerializeField]
		private bool _autoStop;

		[Header("動画の幅")]
		[SerializeField]
		private int _width;

		[Header("動画の高さ")]
		[SerializeField]
		private int _height;

		[Header("サウンド付き動画か")]
		[SerializeField]
		private bool _hasAudio;

		[Header("任意のシェーダーを使用するときに使用")]
		[SerializeField]
		private string _overrideShaderName;

		public string AssetName => _assetName;

		public bool AutoStop => _autoStop;

		public int Width => _width;

		public int Height => _height;

		public bool HasAudio => _hasAudio;

		public string OverrideShaderName => _overrideShaderName;
	}
}
