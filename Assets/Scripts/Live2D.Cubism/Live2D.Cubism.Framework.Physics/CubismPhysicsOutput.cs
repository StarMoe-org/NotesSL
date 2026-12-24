using System;
using Live2D.Cubism.Core;
using UnityEngine;

namespace Live2D.Cubism.Framework.Physics
{
	[Serializable]
	public struct CubismPhysicsOutput
	{
		public delegate float ValueGetter(Vector2 translation, CubismPhysicsParticle[] particles, int particleIndex, Vector2 gravity);

		public delegate float ScaleGetter();

		[SerializeField]
		public string DestinationId;

		[SerializeField]
		public int ParticleIndex;

		[SerializeField]
		public Vector2 TranslationScale;

		[SerializeField]
		public float AngleScale;

		[SerializeField]
		public float Weight;

		[SerializeField]
		public CubismPhysicsSourceComponent SourceComponent;

		[SerializeField]
		public bool IsInverted;

		[NonSerialized]
		public float ValueBelowMinimum;

		[NonSerialized]
		public float ValueExceededMaximum;

		[NonSerialized]
		public CubismParameter Destination;

		[NonSerialized]
		public int DestinationIndex;

		[NonSerialized]
		public ValueGetter GetValue;

		[NonSerialized]
		public ScaleGetter GetScale;

		private float GetOutputTranslationX(Vector2 translation, CubismPhysicsParticle[] particles, int particleIndex, Vector2 gravity)
		{
			return IsInverted ? (-translation.x) : translation.x;
		}

		private float GetOutputTranslationY(Vector2 translation, CubismPhysicsParticle[] particles, int particleIndex, Vector2 gravity)
		{
			return IsInverted ? (-translation.y) : translation.y;
		}

		private float GetOutputAngle(Vector2 translation, CubismPhysicsParticle[] particles, int particleIndex, Vector2 gravity)
		{
			float x3;
			float y3;
			if (CubismPhysics.UseAngleCorrection && particleIndex > 1)
			{
				int num = particles.Length;
				if ((uint)(particleIndex + -1) >= (uint)num)
				{
					throw new IndexOutOfRangeException();
				}
				if ((uint)(particleIndex + -2) >= (uint)num)
				{
					throw new IndexOutOfRangeException();
				}
				float x = particles[particleIndex + -1].Position.x;
				float y = particles[particleIndex + -1].Position.y;
				float x2 = particles[particleIndex + -2].Position.x;
				float y2 = particles[particleIndex + -2].Position.y;
				x3 = x - x2;
				y3 = y - y2;
			}
			else
			{
				float x4 = gravity.x;
				y3 = -gravity.y;
				x3 = x4;
			}
			float num2 = CubismPhysicsMath.DirectionToRadian(new Vector2
			{
				x = x3,
				y = y3
			}, translation);
			return IsInverted ? (-num2) : num2;
		}

		private float GetOutputScaleTranslationX()
		{
			return TranslationScale.x;
		}

		private float GetOutputScaleTranslationY()
		{
			return TranslationScale.y;
		}

		private float GetOutputScaleAngle()
		{
			return AngleScale;
		}

		public void InitializeGetter()
		{
			switch (SourceComponent)
			{
			case CubismPhysicsSourceComponent.X:
				GetScale = GetOutputScaleTranslationX;
				GetValue = GetOutputTranslationX;
				break;
			case CubismPhysicsSourceComponent.Y:
				GetScale = GetOutputScaleTranslationY;
				GetValue = GetOutputTranslationY;
				break;
			case CubismPhysicsSourceComponent.Angle:
				GetScale = GetOutputScaleAngle;
				GetValue = GetOutputAngle;
				break;
			}
		}
	}
}
