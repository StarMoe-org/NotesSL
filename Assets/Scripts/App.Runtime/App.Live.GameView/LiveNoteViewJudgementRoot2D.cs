using System;
using System.Collections.Generic;
using FTLiveSimulator;
using Fwk.Utility;
using UnityEngine;
using ZLinq;

namespace App.Live.GameView
{
	public class LiveNoteViewJudgementRoot2D : IReadOnlyLiveNoteJudgementRoot
	{
		private readonly Vector3 _spawnPosition;

		private readonly IReadOnlyList<Vector3> _baseJudgementPositions;

		private IReadOnlyList<Vector3> _judgementPositions;

		private IReadOnlyList<Vector3> _exJudgementPositionLeft;

		private IReadOnlyList<Vector3> _exJudgementPositionRight;

		public int LaneCount { get; }

		public LiveNoteViewJudgementRoot2D(Vector3 spawnPosition, IReadOnlyList<Vector3> judgementPositions, float offsetProgress)
		{
			LiveNoteViewJudgementRoot2D liveNoteViewJudgementRoot2D = this;
			LaneCount = judgementPositions.Count;
			Vector3 spawnPosition2 = spawnPosition;
			_baseJudgementPositions = judgementPositions;
			_spawnPosition = spawnPosition2;
			_judgementPositions = (from jPos in judgementPositions.AsValueEnumerable()
				select LiveCalculator.EarlyVector3Lerp(spawnPosition, jPos, offsetProgress + 1f, isClamp: false)).ToArray();
			_exJudgementPositionLeft = (from i in ValueEnumerable.Range(1, 12)
				select LiveCalculator.EarlyVector3Lerp(liveNoteViewJudgementRoot2D._judgementPositions[1], liveNoteViewJudgementRoot2D._judgementPositions[0], i + 1, isClamp: false)).ToArray();
			_exJudgementPositionRight = ValueEnumerable.Range(1, 12).Select((int i) =>
			{
				LiveNoteViewJudgementRoot2D liveNoteViewJudgementRoot2D2 = liveNoteViewJudgementRoot2D;
				Vector3 a = liveNoteViewJudgementRoot2D2._judgementPositions[liveNoteViewJudgementRoot2D2.LaneCount + -2];
				LiveNoteViewJudgementRoot2D liveNoteViewJudgementRoot2D3 = liveNoteViewJudgementRoot2D;
				return LiveCalculator.EarlyVector3Lerp(a, liveNoteViewJudgementRoot2D3._judgementPositions[liveNoteViewJudgementRoot2D3.LaneCount + -1], i + 1, isClamp: false);
			}).ToArray();
		}

		public Vector3 GetNoteJudgementPosition(int laneIndex)
		{
			if ((uint)laneIndex >> 31 << 31 == 0)
			{
				int num = LaneCount;
				if (laneIndex < num)
				{
					return _judgementPositions[laneIndex];
				}
				int count = _exJudgementPositionRight.Count;
				return _exJudgementPositionRight[(laneIndex - num >= count + -1) ? (count + -1) : (laneIndex - num)];
			}
			int count2 = _exJudgementPositionLeft.Count;
			return _exJudgementPositionLeft[~((laneIndex <= 0 - count2) ? (-count2) : laneIndex)];
		}

		public Vector3 GetNoteJudgementPosition(int leftLane, int rightLane)
		{
			Vector3 noteJudgementPosition = GetNoteJudgementPosition(leftLane);
			Vector3 noteJudgementPosition2 = GetNoteJudgementPosition(rightLane);
			float x = MathUtility.EarlyFloatLerp(noteJudgementPosition.x, noteJudgementPosition2.x, 0.5f);
			return new Vector3
			{
				x = x,
				y = noteJudgementPosition.y,
				z = noteJudgementPosition.z
			};
		}

		public Vector3 GetNoteJudgementPosition(float lane)
		{
			int laneIndex;
			if ((float)Math.Floor(lane) == float.PositiveInfinity)
			{
				laneIndex = int.MinValue;
			}
			else
			{
				float num = (float)Math.Floor(lane);
				laneIndex = ((num == num) ? ((!(num < 2.1474836E+09f)) ? int.MaxValue : ((num > -2.1474836E+09f) ? ((int)num) : int.MinValue)) : 0);
			}
			Vector3 noteJudgementPosition = GetNoteJudgementPosition(laneIndex);
			int num2;
			if ((float)Math.Floor(lane) == float.PositiveInfinity)
			{
				num2 = int.MinValue;
			}
			else
			{
				float num3 = (float)Math.Floor(lane);
				num2 = ((num3 == num3) ? ((!(num3 < 2.1474836E+09f)) ? int.MaxValue : ((num3 > -2.1474836E+09f) ? ((int)num3) : int.MinValue)) : 0);
			}
			int num4;
			if ((float)Math.Ceiling(lane) == float.PositiveInfinity)
			{
				num4 = int.MinValue;
			}
			else
			{
				float num5 = (float)Math.Ceiling(lane);
				num4 = ((num5 == num5) ? ((!(num5 < 2.1474836E+09f)) ? int.MaxValue : ((num5 > -2.1474836E+09f) ? ((int)num5) : int.MinValue)) : 0);
			}
			float x;
			if (num2 == num4)
			{
				x = noteJudgementPosition.x;
			}
			else
			{
				int laneIndex2;
				if ((float)Math.Ceiling(lane) == float.PositiveInfinity)
				{
					laneIndex2 = int.MinValue;
				}
				else
				{
					float num6 = (float)Math.Ceiling(lane);
					laneIndex2 = ((num6 == num6) ? ((!(num6 < 2.1474836E+09f)) ? int.MaxValue : ((num6 > -2.1474836E+09f) ? ((int)num6) : int.MinValue)) : 0);
				}
				Vector3 noteJudgementPosition2 = GetNoteJudgementPosition(laneIndex2);
				float x2 = noteJudgementPosition.x;
				float x3 = noteJudgementPosition2.x;
				int num7;
				if ((float)Math.Floor(lane) == float.PositiveInfinity)
				{
					num7 = int.MinValue;
				}
				else
				{
					float num8 = (float)Math.Floor(lane);
					num7 = ((num8 == num8) ? ((!(num8 < 2.1474836E+09f)) ? int.MaxValue : ((num8 > -2.1474836E+09f) ? ((int)num8) : int.MinValue)) : 0);
				}
				x = MathUtility.EarlyFloatLerp(x2, x3, lane - (float)num7);
			}
			return new Vector3
			{
				x = x,
				y = noteJudgementPosition.y,
				z = noteJudgementPosition.z
			};
		}
	}
}
