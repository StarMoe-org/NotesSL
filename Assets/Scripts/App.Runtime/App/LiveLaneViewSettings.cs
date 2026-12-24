using System.Collections.Generic;
using App.Live;
using UnityEngine;

namespace App
{
	public sealed class LiveLaneViewSettings : IReadOnlyLaneViewSettings
	{
		public float PixelPerUnit { get; }

		public Vector2 Size { get; }

		public float TopRange { get; }

		public float BottomRange { get; }

		public Vector3[] LaneBaseVertices { get; }

		public float LaneJudgementPosOffset { get; }

		public bool ShowJudgementLine { get; }

		public IReadOnlyList<Vector3> JudgementPositions { get; }

		public float JudgementScreenBottomPosition { get; }

		public float LaneTopPosition { get; }

		public bool IsShowJudgementArea { get; }

		public LiveLaneViewSettings(float pixelPerUnit, Vector2 size, float topRange, float bottomRange, Vector3[] laneBaseVertices, float judgementScreenBottomPosition, IReadOnlyList<Vector3> judgementPositions, float laneTopPosition, bool isShowJudgementArea, float laneJudgementPosOffset, bool showJudgementLine = false)
		{
			PixelPerUnit = pixelPerUnit;
			Size = size;
			TopRange = topRange;
			BottomRange = bottomRange;
			LaneBaseVertices = laneBaseVertices;
			JudgementPositions = judgementPositions;
			JudgementScreenBottomPosition = judgementScreenBottomPosition;
			LaneTopPosition = laneTopPosition;
			IsShowJudgementArea = isShowJudgementArea;
			LaneJudgementPosOffset = laneJudgementPosOffset;
			ShowJudgementLine = showJudgementLine;
		}
	}
}
