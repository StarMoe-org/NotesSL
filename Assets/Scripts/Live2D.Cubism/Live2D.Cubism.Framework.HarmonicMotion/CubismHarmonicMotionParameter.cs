using System;
using Cpp2CS;
using Live2D.Cubism.Core;
using UnityEngine;

namespace Live2D.Cubism.Framework.HarmonicMotion
{
	public sealed class CubismHarmonicMotionParameter : MonoBehaviour
	{
		[SerializeField]
		public int Channel;

		[SerializeField]
		public CubismHarmonicMotionDirection Direction;

		[SerializeField]
		[Range(0f, 1f)]
		public float NormalizedOrigin = 0.5f;

		[SerializeField]
		[Range(0f, 1f)]
		public float NormalizedRange = 0.5f;

		[SerializeField]
		[Range(0.01f, 10f)]
		public float Duration = 3f;

		private float MaximumValue { get; set; }

		private float MinimumValue { get; set; }

		private float ValueRange { get; set; }

		private float T { get; set; }

		private void Initialize()
		{
			CubismParameter component = GetComponent<CubismParameter>();
			MaximumValue = component.MaximumValue;
			float minimumValue = component.MinimumValue;
			float num = MaximumValue;
			MinimumValue = minimumValue;
			ValueRange = num - minimumValue;
		}

		internal void Play(float[] channelTimescales)
		{
			float num = T;
			float deltaTime = Time.deltaTime;
			float num2 = channelTimescales[Channel];
			float duration = Duration;
			float num3;
			for (num3 = num + deltaTime * num2; num3 > duration; num3 -= duration)
			{
			}
			T = num3;
		}

		internal float Evaluate()
		{
			float num = ValueRange;
			float epsilon = Mathf.Epsilon;
			if (!(Math.Abs(num) >= epsilon))
			{
				Initialize();
				num = ValueRange;
			}
			float normalizedOrigin = NormalizedOrigin;
			float normalizedRange = NormalizedRange;
			float origin = MinimumValue + normalizedOrigin * num;
			float range = num * normalizedRange;
			Clamp(ref origin, ref range);
			float num2 = NativeImports.sinf(T * (MathF.PI * 2f) / Duration);
			return origin + range * num2;
		}

		private void Clamp(ref float origin, ref float range)
		{
			CubismHarmonicMotionDirection direction = Direction;
			float num4;
			if (direction != CubismHarmonicMotionDirection.Right)
			{
				if (direction == CubismHarmonicMotionDirection.Left)
				{
					float num = origin;
					float num2 = range;
					float num3 = MinimumValue;
					if (!(num - num2 >= num3))
					{
						range = (num - num3) * 0.5f;
						num4 = (num - num3) * 0.5f + MinimumValue;
						goto IL_019b;
					}
					range = num2 * 0.5f;
					origin -= num2 * 0.5f;
				}
			}
			else
			{
				float num5 = origin;
				float num6 = range;
				float num7 = MaximumValue;
				if (!(num5 + num6 <= num7))
				{
					range = (num7 - num5) * 0.5f;
					num4 = MaximumValue - (num7 - num5) * 0.5f;
					goto IL_019b;
				}
				range = num6 * 0.5f;
				origin = num6 * 0.5f + origin;
			}
			goto IL_023d;
			IL_019b:
			origin = num4;
			float num8 = range;
			NormalizedRange = (num8 + num8) / ValueRange;
			IL_023d:
			float num9 = origin;
			float num10 = range;
			float num11 = MinimumValue;
			if (!(num9 - num10 < num11))
			{
				float num12 = MaximumValue;
				if (num9 + num10 > num12)
				{
					NormalizedRange = (range = num12 - num9) / ValueRange;
				}
			}
			else
			{
				NormalizedRange = (range = num9 - num11) / ValueRange;
			}
		}
	}
}
