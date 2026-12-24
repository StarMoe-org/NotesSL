using System;
using UnityEngine;

namespace App.Live
{
	public static class LiveViewUtility
	{
		public static void DestroyAllChild(Transform obj)
		{
			if (Application.isPlaying)
			{
				if (obj.childCount < 1)
				{
					return;
				}
				int num = 0;
				while (true)
				{
					UnityEngine.Object.Destroy(obj.GetChild(num).gameObject);
					if (num + 1 >= obj.childCount)
					{
						break;
					}
					num++;
				}
			}
			else if (obj.childCount >= 1)
			{
				do
				{
					UnityEngine.Object.DestroyImmediate(obj.GetChild(0).gameObject);
				}
				while (obj.childCount > 0);
			}
		}

		public static void DestroyObj(UnityEngine.Object obj)
		{
			if (!(obj == null))
			{
				if (Application.isPlaying)
				{
					UnityEngine.Object.Destroy(obj);
				}
				else
				{
					UnityEngine.Object.DestroyImmediate(obj);
				}
			}
		}

		public static Vector2 ConvertLaneToUILocalPosition(IReadOnlyLiveNoteJudgementRoot judgementRoot, Camera laneRenderCamera, RectTransform laneAreaRect, RectTransform destinationRect, Camera uiRenderCamera, float laneCenter)
		{
			Vector3 vector = laneRenderCamera.WorldToViewportPoint(judgementRoot.GetNoteJudgementPosition(laneCenter));
			Rect rect = laneAreaRect.rect;
			bool flag = RectTransformUtility.ScreenPointToLocalPointInRectangle(destinationRect, RectTransformUtility.WorldToScreenPoint(uiRenderCamera, laneAreaRect.TransformPoint(new Vector3
			{
				x = (vector.x + -0.5f) * rect.width,
				y = (vector.y + -0.5f) * rect.height
			})), uiRenderCamera, out var localPoint);
			return localPoint;
		}

		public static Vector2 GetNoteSpawnPosition(Vector3[] vertices)
		{
			int num = vertices.Length;
			switch (num)
			{
			case 0:
				throw new IndexOutOfRangeException();
			case 1:
				throw new IndexOutOfRangeException();
			default:
			{
				if (2u >= (uint)num)
				{
					throw new IndexOutOfRangeException();
				}
				if (num == 3)
				{
					throw new IndexOutOfRangeException();
				}
				float x = vertices[0].x;
				float y = vertices[0].y;
				float x2 = vertices[2].x;
				float y2 = vertices[2].y;
				float num2 = y - x * ((y2 - y) / (x2 - x));
				float x3 = vertices[3].x;
				float y3 = vertices[3].y;
				float x4 = vertices[1].x;
				float y4 = vertices[1].y;
				float num3 = (y4 - x4 * ((y3 - y4) / (x3 - x4)) - num2) / ((y2 - y) / (x2 - x) - (y3 - y4) / (x3 - x4));
				return new Vector2
				{
					x = num3,
					y = num2 + (y2 - y) / (x2 - x) * num3
				};
			}
			}
		}
	}
}
