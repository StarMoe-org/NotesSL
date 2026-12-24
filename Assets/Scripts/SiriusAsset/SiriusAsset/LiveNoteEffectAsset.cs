using System;
using UnityEngine;

namespace SiriusAsset
{
	public class LiveNoteEffectAsset : MonoBehaviour
	{
		[Serializable]
		public class ParticleShapeScaleXSetParam
		{
			public float scaleOffset;

			public ParticleSystem particleSystem;
		}

		[Serializable]
		public class SpriteRendererSizeXSetParam
		{
			public float sizeOffset;

			public SpriteRenderer spriteRenderer;
		}

		[Serializable]
		public class TransformScaleXSetParam
		{
			public float scaleOffset;

			public Transform transform;
		}

		[Serializable]
		public class TransformScaleXSetRangeParam
		{
			public float min;

			public float max;

			public Transform transform;
		}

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

		public enum AnimType
		{
			None,
			Perfect,
			Great,
			Good,
			Bad
		}

		[Serializable]
		public class AnimSet
		{
			public AnimType animType;

			public string stateName;

			public string clipName;
		}

		[SerializeField]
		private Animator _animator;

		[Header("一時停止時にPauseする対象のParticleSystem")]
		[SerializeField]
		private ParticleSystem[] _particleSystems;

		[SerializeField]
		private AnimSet[] _animSetArray;

		[Header("ParticleSystem/ShapeのlocalScale.xを幅に合わせて変更するパラメータ")]
		[SerializeField]
		private ParticleShapeScaleXSetParam[] _particleShapeWidthSetParams;

		[Header("SpriteRendererのsize.xを幅に合わせて変更するパラメータ")]
		[SerializeField]
		private SpriteRendererSizeXSetParam[] _spriteRendererWidthSetParams;

		[Header("TransformのlocalScale.xを幅に合わせて変更するパラメータ")]
		[SerializeField]
		private TransformScaleXSetParam[] _transformWidthSetParams;

		[Header("TransformのlocalScale.xを幅に合わせて範囲で変更するパラメータ")]
		[SerializeField]
		private TransformScaleXSetRangeParam[] _transformWidthSetRangeParams;

		[Header("TransformのlocalPosition.xを幅に合わせて左端に変更するパラメータ")]
		[SerializeField]
		private LeftCenterPosXSetParam[] _leftCenterWidthSetParams;

		[Header("TransformのlocalPosition.xを幅に合わせて右端に変更するパラメータ")]
		[SerializeField]
		private RightCenterPosXSetParam[] _rightCenterWidthSetParams;

		public Animator Animator => _animator;

		public ParticleSystem[] ParticleSystems => _particleSystems;

		public AnimSet[] AnimSetArray => _animSetArray;

		public ParticleShapeScaleXSetParam[] ParticleShapeWidthSetParams => _particleShapeWidthSetParams;

		public SpriteRendererSizeXSetParam[] SpriteRendererWidthSetParams => _spriteRendererWidthSetParams;

		public TransformScaleXSetParam[] TransformWidthSetParams => _transformWidthSetParams;

		public TransformScaleXSetRangeParam[] TransformWidthSetRangeParams => _transformWidthSetRangeParams;

		public LeftCenterPosXSetParam[] LeftCenterWidthSetParams => _leftCenterWidthSetParams;

		public RightCenterPosXSetParam[] RightCenterWidthSetParams => _rightCenterWidthSetParams;
	}
}
