using System;
using FTLiveSimulator;
using UnityEngine;

namespace App.Live
{
	public class LiveNoteJudgementRoot3D : MonoBehaviour, IReadOnlyLiveNoteJudgementRoot
	{
		[SerializeField]
		private Transform _judgementPositionRoot;

		[SerializeField]
		private Transform[] _judgementPositionArray;

		[SerializeField]
		private int _laneCount;

		[SerializeField]
		private float _laneWidth;

		public int LaneCount => _laneCount;

		public void Initialize(int laneCount, float laneWidth)
		{
			_laneCount = laneCount;
			InstantiateObjects(laneCount);
			UpdateProperties(laneWidth);
		}

		private void InstantiateObjects(int laneCount)
		{
			if (_judgementPositionArray.Length == laneCount)
			{
				return;
			}
			LiveViewUtility.DestroyAllChild(_judgementPositionRoot);
			_judgementPositionArray = new Transform[laneCount];
			if (laneCount < 1)
			{
				return;
			}
			int num = 0;
			long num2 = 0L;
			while (true)
			{
				Transform transform = new GameObject($"JudgementPosition{num}").transform;
				transform.SetParent(_judgementPositionRoot);
				Transform[] judgementPositionArray = _judgementPositionArray;
				object obj = transform;
				if (((!judgementPositionArray.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
				{
					break;
				}
				judgementPositionArray[(nint)num2] = transform;
				if ((uint)laneCount == num2 + 1L)
				{
					return;
				}
				num++;
				num2++;
			}
			throw new ArrayTypeMismatchException();
		}

		public void UpdateProperties(float laneWidth)
		{
			Transform[] judgementPositionArray = _judgementPositionArray;
			_laneWidth = laneWidth;
			if (judgementPositionArray == null)
			{
				return;
			}
			int laneCount = _laneCount;
			if (laneCount > judgementPositionArray.Length || laneCount < 1)
			{
				return;
			}
			long num = 0L;
			float num2 = laneWidth / (float)laneCount * 0.5f - laneWidth * 0.5f;
			int num3 = 0;
			while (true)
			{
				_judgementPositionArray[(nint)num].localPosition = new Vector3
				{
					x = num2
				};
				if (num3 + 1 >= _laneCount)
				{
					break;
				}
				num++;
				num2 = laneWidth / (float)laneCount + num2;
				num3++;
			}
		}

		public Vector3 GetNoteJudgementPosition(int laneIndex)
		{
			if ((uint)laneIndex >> 31 << 31 == 0)
			{
				Transform[] judgementPositionArray = _judgementPositionArray;
				if (judgementPositionArray.Length <= laneIndex)
				{
					return Vector3.zero;
				}
				return judgementPositionArray[laneIndex].position;
			}
			return Vector3.zero;
		}

		public Vector3 GetNoteJudgementPosition(int leftLane, int rightLane)
		{
			return LiveCalculator.EarlyVector3Lerp(GetNoteJudgementPosition(leftLane), GetNoteJudgementPosition(rightLane), 0.5f);
		}

		public Vector3 GetNoteJudgementPosition(float lane)
		{
			float num = (float)Math.Floor(lane);
			int num2;
			if (num == float.PositiveInfinity)
			{
				num2 = int.MinValue;
			}
			else
			{
				float num3 = num;
				num2 = ((num3 == num3) ? ((!(num3 < 2.1474836E+09f)) ? int.MaxValue : ((num3 > -2.1474836E+09f) ? ((int)num3) : int.MinValue)) : 0);
			}
			int num4 = num2;
			float num5 = lane - (float)num4;
			float num6 = ((num5 < 0f) ? 0f : ((!(num5 > 1f)) ? num5 : 1f));
			int num7 = num4 + 1;
			int num8 = _judgementPositionArray.Length;
			Vector3 noteJudgementPosition = GetNoteJudgementPosition((num4 >= 0) ? ((num4 >= num8 + -1) ? (num8 + -1) : num4) : 0);
			Vector3 noteJudgementPosition2 = GetNoteJudgementPosition((num7 >= 0) ? ((num7 < num8 + -1) ? num7 : (num8 + -1)) : 0);
			return new Vector3
			{
				x = noteJudgementPosition.x + num6 * (noteJudgementPosition2.x - noteJudgementPosition.x),
				y = noteJudgementPosition.y + num6 * (noteJudgementPosition2.y - noteJudgementPosition.y),
				z = noteJudgementPosition.z + num6 * (noteJudgementPosition2.z - noteJudgementPosition.z)
			};
		}
	}
}
