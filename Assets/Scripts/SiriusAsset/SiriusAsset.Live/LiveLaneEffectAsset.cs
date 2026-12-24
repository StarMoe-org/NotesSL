using System;
using App.Live.GameView;
using UnityEngine;

namespace SiriusAsset.Live
{
	public class LiveLaneEffectAsset : MonoBehaviour
	{
		[Serializable]
		public class LeftCenterPosXSetParam
		{
			public float posOffset;

			public Transform transform;
		}

		[Serializable]
		public class RightCenterPosXSetParam
		{
			public float posOffset;

			public Transform transform;
		}

		[SerializeField]
		private ParticleSystem _parentParticleSystem;

		[SerializeField]
		private LiveGameParticleCallback _parentParticleCallback;

		[SerializeField]
		private ParticleSystem _setupWidthParticleSystem;

		[Header("TransformのlocalPosition.xを幅に合わせて左端に変更するパラメータ")]
		[SerializeField]
		private LeftCenterPosXSetParam[] _leftCenterWidthSetParams;

		[Header("TransformのlocalPosition.xを幅に合わせて右端に変更するパラメータ")]
		[SerializeField]
		private RightCenterPosXSetParam[] _rightCenterWidthSetParams;

		public ParticleSystem ParentParticleSystem => _parentParticleSystem;

		public LiveGameParticleCallback ParentParticleCallback => _parentParticleCallback;

		public ParticleSystem SetupWidthParticleSystem => _setupWidthParticleSystem;

		public LeftCenterPosXSetParam[] LeftCenterWidthSetParams => _leftCenterWidthSetParams;

		public RightCenterPosXSetParam[] RightCenterWidthSetParams => _rightCenterWidthSetParams;
	}
}
