using System;
using Fwk.Master;
using UnityEngine;

namespace App.Master
{
	[Serializable]
	public sealed class MasterLiveHapticRecipe : MasterDataModel<long>
	{
		[Header("iOSの鳴らし方")]
		[SerializeField]
		private HapticIosPlayType _iosPlayType;

		[Header("iOSプリセット種別 (IosPlayTypeがPresetの時のみ)")]
		[SerializeField]
		private int _iosPresetType;

		[Header("iOS強度 0-1")]
		[SerializeField]
		private float _iosIntensity;

		[Header("iOS鋭さ 0-1 (CoreHapticsの時のみ)")]
		[SerializeField]
		private float _iosSharpness;

		[Header("iOS長さms (CoreHapticsの時のみ)")]
		[SerializeField]
		private int _iosDurationMs;

		[Header("iOS瞬間か (falseで持続)")]
		[SerializeField]
		private bool _iosIsTransient;

		[Header("Androidの鳴らし方")]
		[SerializeField]
		private HapticAndroidPlayType _androidPlayType;

		[Header("Android効果ID (鳴らし方により定数/プリセット/プリミティブを指す)")]
		[SerializeField]
		private int _androidEffect;

		[Header("Android振幅 0-1 (OneShotの時のみ)")]
		[SerializeField]
		private float _androidAmplitude;

		[Header("Android長さms (OneShotの時のみ)")]
		[SerializeField]
		private int _androidDurationMs;

		[Header("Android強度 0-1 (Primitiveの時のみ)")]
		[SerializeField]
		private float _androidScale;

		public HapticIosPlayType IosPlayType => _iosPlayType;

		public int IosPresetType => _iosPresetType;

		public float IosIntensity => _iosIntensity;

		public float IosSharpness => _iosSharpness;

		public int IosDurationMs => _iosDurationMs;

		public bool IosIsTransient => _iosIsTransient;

		public HapticAndroidPlayType AndroidPlayType => _androidPlayType;

		public int AndroidEffect => _androidEffect;

		public float AndroidAmplitude => _androidAmplitude;

		public int AndroidDurationMs => _androidDurationMs;

		public float AndroidScale => _androidScale;
	}
}
