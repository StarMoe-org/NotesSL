using System.Collections.Generic;
using UnityEngine;

namespace App.Live
{
	public static class JudgementPositionLogic
	{
		public static IReadOnlyList<Vector3> GetJudgementPositions(Vector3 leftTop, Vector3 rightTop, Vector3 leftBottom, Vector3 rightBottom, float bottomPosition, int laneCount)
		{
			List<Vector3> list = new List<Vector3>(laneCount);
			if (laneCount >= 1)
			{
				int num = 0;
				while (true)
				{
					float num2 = (float)num / (float)laneCount;
					float num3 = ((num2 < 0f) ? 0f : ((!(num2 > 1f)) ? num2 : 1f));
					list.Add(new Vector3
					{
						x = (rightBottom.x - leftBottom.x) / (float)laneCount * 0.5f + (leftBottom.x + (rightBottom.x - leftBottom.x) * num3) + ((bottomPosition / (leftTop.y - leftBottom.y) < 0f) ? 0f : ((!(bottomPosition / (leftTop.y - leftBottom.y) > 1f)) ? (bottomPosition / (leftTop.y - leftBottom.y)) : 1f)) * ((rightTop.x - leftTop.x) / (float)laneCount * 0.5f + (leftTop.x + (rightTop.x - leftTop.x) * num3) - ((rightBottom.x - leftBottom.x) / (float)laneCount * 0.5f + (leftBottom.x + (rightBottom.x - leftBottom.x) * num3))),
						y = leftBottom.y + (rightBottom.y - leftBottom.y) * num3 + (leftTop.y + (rightTop.y - leftTop.y) * num3 - (leftBottom.y + (rightBottom.y - leftBottom.y) * num3)) * ((bottomPosition / (leftTop.y - leftBottom.y) < 0f) ? 0f : ((!(bottomPosition / (leftTop.y - leftBottom.y) > 1f)) ? (bottomPosition / (leftTop.y - leftBottom.y)) : 1f)),
						z = leftBottom.z + (rightBottom.z - leftBottom.z) * num3 + (leftTop.z + (rightTop.z - leftTop.z) * num3 - (leftBottom.z + (rightBottom.z - leftBottom.z) * num3)) * ((bottomPosition / (leftTop.y - leftBottom.y) < 0f) ? 0f : ((!(bottomPosition / (leftTop.y - leftBottom.y) > 1f)) ? (bottomPosition / (leftTop.y - leftBottom.y)) : 1f))
					});
					if (laneCount == num + 1)
					{
						break;
					}
					num++;
				}
				return list;
			}
			return list;
		}
	}
}
