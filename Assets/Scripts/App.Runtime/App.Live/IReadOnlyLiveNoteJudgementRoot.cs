using UnityEngine;

namespace App.Live
{
	public interface IReadOnlyLiveNoteJudgementRoot
	{
		int LaneCount { get; }

		Vector3 GetNoteJudgementPosition(int laneIndex);

		Vector3 GetNoteJudgementPosition(int leftLane, int rightLane);

		Vector3 GetNoteJudgementPosition(float lane);
	}
}
