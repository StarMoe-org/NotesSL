using UnityEngine;

namespace FTLiveSimulator
{
	public interface IJudgementAreaOffsetProvider
	{
		Vector2 GetJudgementAreaOffset(JudgementAreaOffsetType offsetType, float noteWidth);
	}
}
