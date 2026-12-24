using System;
using App.LiveBase;
using Fwk.Master;
using UnityEngine;

namespace App.Master
{
	[Serializable]
	public class MasterLiveQualitySettings : MasterDataModel<long>, ILiveQualitySetting
	{
		[SerializeField]
		private LiveQuality _quality;

		[SerializeField]
		private float _liveBackgroundResolutionScale;

		[SerializeField]
		private int _live2DFPS;

		[SerializeField]
		private bool _live2DPhysics;

		[SerializeField]
		private int _backgroundCameraFPS;

		[SerializeField]
		private int _comboCameraFPS;

		[SerializeField]
		private float _effectRenderingScale;

		[SerializeField]
		private float _comboCameraRenderingScale;

		public LiveQuality Quality => _quality;

		public float LiveBackgroundResolutionScale => _liveBackgroundResolutionScale;

		public int Live2DFPS => _live2DFPS;

		public bool Live2DPhysics => _live2DPhysics;

		public int BackgroundCameraFPS => _backgroundCameraFPS;

		public int ComboCameraFPS => _comboCameraFPS;

		public float EffectRenderingScale => _effectRenderingScale;

		public float ComboCameraRenderingScale => _comboCameraRenderingScale;
	}
}
