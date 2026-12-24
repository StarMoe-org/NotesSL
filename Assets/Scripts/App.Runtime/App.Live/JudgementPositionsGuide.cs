using System.Collections.Generic;
using UnityEngine;

namespace App.Live
{
	public class JudgementPositionsGuide : MonoBehaviour
	{
		[SerializeField]
		private Transform _noteSpawnRoot;

		[SerializeField]
		private List<GameObject> _guideObjects = new List<GameObject>();

		public void SetupGuideObjects(IReadOnlyLiveNoteJudgementRoot judgementRoot)
		{
			int count = _guideObjects.Count;
			int laneCount = judgementRoot.LaneCount;
			if (count < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				List<GameObject> guideObjects = _guideObjects;
				if (laneCount > num)
				{
					guideObjects[num].SetActive(value: true);
					_guideObjects[num].transform.localPosition = judgementRoot.GetNoteJudgementPosition(num);
				}
				else
				{
					guideObjects[num].SetActive(value: false);
				}
				if (num + 1 == count)
				{
					break;
				}
				num++;
			}
		}
	}
}
