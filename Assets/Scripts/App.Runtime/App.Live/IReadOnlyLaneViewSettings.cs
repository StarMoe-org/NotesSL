using System.Collections.Generic;
using UnityEngine;

namespace App.Live
{
	public interface IReadOnlyLaneViewSettings
	{
		Vector3[] LaneBaseVertices { get; }

		float LaneJudgementPosOffset { get; }

		bool ShowJudgementLine { get; }

		IReadOnlyList<Vector3> JudgementPositions { get; }

		float JudgementScreenBottomPosition { get; }
	}
}
