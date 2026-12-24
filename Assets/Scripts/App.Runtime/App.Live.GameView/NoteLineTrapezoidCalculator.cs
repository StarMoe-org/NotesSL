using System;
using UnityEngine;

namespace App.Live.GameView
{
	public static class NoteLineTrapezoidCalculator
	{
		public struct XReferenceRange
		{
			public float TopLeft;

			public float TopRight;

			public float BottomLeft;

			public float BottomRight;
		}

		public static readonly Vector2 OffsetValueLeft = new Vector2
		{
			y = 0.125f
		};

		public static readonly Vector2 OffsetValueRight = new Vector2
		{
			x = 0.875f,
			y = 1f
		};

		public static void Calculate(in NoteLineMeshUnitParam startMeshParam, in NoteLineMeshUnitParam endMeshParam, float laneXMin, float laneXMax, float glowRangeScale, Trapezium[] trapeziumResults, XReferenceRange[] xReferenceResults, Vector2[] uvOffsetTopResults, Vector2[] uvOffsetBottomResults)
		{
			float currentViewProgress = endMeshParam.CurrentViewProgress;
			float num = currentViewProgress * 0.5f * glowRangeScale;
			float num2 = currentViewProgress * laneXMin;
			float x = endMeshParam.Right.x;
			float x2 = endMeshParam.Left.x;
			float num3 = (x - x2) * 0.5f;
			float num4 = ((!(num < num3)) ? num3 : num);
			float num5 = x2 + num4;
			float num6 = ((num5 < num2) ? num2 : ((!(num5 > currentViewProgress * laneXMax)) ? num5 : (currentViewProgress * laneXMax)));
			float num7 = ((x2 < num2) ? num2 : ((!(x2 > currentViewProgress * laneXMax)) ? x2 : (currentViewProgress * laneXMax)));
			float num8 = ((!(num7 > num6)) ? num6 : num7);
			float num9 = ((!(num7 > num6)) ? num7 : num6);
			float currentViewProgress2 = startMeshParam.CurrentViewProgress;
			float num10 = currentViewProgress2 * 0.5f * glowRangeScale;
			float num11 = currentViewProgress2 * laneXMin;
			float x3 = startMeshParam.Right.x;
			float x4 = startMeshParam.Left.x;
			float num12 = (x3 - x4) * 0.5f;
			float num13 = ((!(num10 < num12)) ? num12 : num10);
			float num14 = x3 - num13;
			float num15 = ((num14 < num11) ? num11 : ((!(num14 > currentViewProgress2 * laneXMax)) ? num14 : (currentViewProgress2 * laneXMax)));
			float num16 = x4 + num13;
			float num17 = ((num16 < num11) ? num11 : ((!(num16 > currentViewProgress2 * laneXMax)) ? num16 : (currentViewProgress2 * laneXMax)));
			float num18 = ((x4 < num11) ? num11 : ((!(x4 > currentViewProgress2 * laneXMax)) ? x4 : (currentViewProgress2 * laneXMax)));
			float num19 = ((!(num18 > num17)) ? num17 : num18);
			float num20 = ((!(num18 > num17)) ? num18 : num17);
			int num21 = xReferenceResults.Length;
			xReferenceResults[0] = new XReferenceRange
			{
				TopLeft = num9,
				TopRight = num8,
				BottomLeft = num20,
				BottomRight = num19
			};
			if (num21 == 1)
			{
				throw new IndexOutOfRangeException();
			}
			float num22 = x - num4;
			float num23 = ((num22 < num2) ? num2 : ((!(num22 > currentViewProgress * laneXMax)) ? num22 : (currentViewProgress * laneXMax)));
			float num24 = ((x < num2) ? num2 : ((!(x > currentViewProgress * laneXMax)) ? x : (currentViewProgress * laneXMax)));
			float num25 = ((!(num23 > num24)) ? num24 : num23);
			float num26 = ((!(num23 > num24)) ? num23 : num24);
			float num27 = ((x3 < num11) ? num11 : ((!(x3 > currentViewProgress2 * laneXMax)) ? x3 : (currentViewProgress2 * laneXMax)));
			float num28 = ((!(num15 > num27)) ? num27 : num15);
			float num29 = ((!(num15 > num27)) ? num15 : num27);
			xReferenceResults[1] = new XReferenceRange
			{
				TopLeft = num26,
				TopRight = num25,
				BottomLeft = num29,
				BottomRight = num28
			};
			uvOffsetTopResults[0] = LerpBorderUv(num8 - num9, num4, OffsetValueLeft);
			uvOffsetBottomResults[0] = LerpBorderUv(num19 - num20, num13, OffsetValueLeft);
			Vector2 vector = LerpBorderUv(num25 - num26, num4, OffsetValueRight);
			if ((uint)uvOffsetTopResults.Length >> 1 << 1 == 0)
			{
				throw new IndexOutOfRangeException();
			}
			uvOffsetTopResults[1] = vector;
			Vector2 vector2 = LerpBorderUv(num28 - num29, num13, OffsetValueRight);
			if ((uint)uvOffsetBottomResults.Length >> 1 << 1 == 0)
			{
				throw new IndexOutOfRangeException();
			}
			uvOffsetBottomResults[1] = vector2;
			int num30 = trapeziumResults.Length;
			float y = endMeshParam.Left.y;
			trapeziumResults[0].TopLeft = new Vector3
			{
				x = num9,
				y = y
			};
			float y2 = endMeshParam.Left.y;
			trapeziumResults[0].TopRight = new Vector3
			{
				x = num8,
				y = y2
			};
			float y3 = startMeshParam.Left.y;
			trapeziumResults[0].BottomLeft = new Vector3
			{
				x = num20,
				y = y3
			};
			float y4 = startMeshParam.Left.y;
			trapeziumResults[0].BottomRight = new Vector3
			{
				x = num19,
				y = y4
			};
			if (num30 == 1)
			{
				throw new IndexOutOfRangeException();
			}
			float y5 = endMeshParam.Right.y;
			trapeziumResults[1].TopLeft = new Vector3
			{
				x = num26,
				y = y5
			};
			float y6 = endMeshParam.Right.y;
			trapeziumResults[1].TopRight = new Vector3
			{
				x = num25,
				y = y6
			};
			float y7 = startMeshParam.Right.y;
			trapeziumResults[1].BottomLeft = new Vector3
			{
				x = num29,
				y = y7
			};
			float y8 = startMeshParam.Right.y;
			trapeziumResults[1].BottomRight = new Vector3
			{
				x = num28,
				y = y8
			};
		}

		private static Vector2 LerpBorderUv(float actualWidth, float intendedWidth, Vector2 normalOffset)
		{
			float x;
			float y;
			if (intendedWidth < 1E-06f)
			{
				x = 0.5f;
				y = 0.5f;
			}
			else
			{
				float num = actualWidth / intendedWidth;
				float num2 = ((num < 0f) ? 0f : ((!(num > 1f)) ? num : 1f));
				float num3 = ((!(num2 < 0f)) ? num2 : 0f);
				float num4 = (normalOffset.x + -0.5f) * num3 + 0.5f;
				y = (normalOffset.y + -0.5f) * num3 + 0.5f;
				x = num4;
			}
			return new Vector2
			{
				x = x,
				y = y
			};
		}
	}
}
