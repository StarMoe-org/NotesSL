using System;
using Fwk.Master;
using Fwk.Sound;
using UnityEngine;

namespace Common.Master
{
	[Serializable]
	public sealed class MasterSound : MasterDataModel<long>, IMasterSound, IMasterData
	{
		[Header("カテゴリ")]
		[SerializeField]
		private SoundCategory _category;

		[Header("SoundCueSheetID")]
		[SerializeField]
		private long _soundCueSheetID;

		[Header("キュー名")]
		[SerializeField]
		private string _cueName;

		[Header("キャッシュタイプ")]
		[SerializeField]
		private SoundCacheType _cacheType;

		[Header("音声同期タイマーの有効化")]
		[SerializeField]
		private bool _audioSyncedTimerEnabled;

		[Header("ピッチをランダムにずらすか")]
		[SerializeField]
		private bool _isRandomPitch;

		[Header("ランダムピッチ範囲 最小-800")]
		[SerializeField]
		private float _minPitch;

		[Header("ランダムピッチ範囲 最大800")]
		[SerializeField]
		private float _maxPitch;

		public SoundCategory Category => _category;

		public long SoundCueSheetID => _soundCueSheetID;

		public string CueName => _cueName;

		public SoundCacheType CacheType => _cacheType;

		public bool AudioSyncedTimerEnabled => _audioSyncedTimerEnabled;

		public bool IsRandomPitch => _isRandomPitch;

		public float MinPitch => _minPitch;

		public float MaxPitch => _maxPitch;
	}
}
