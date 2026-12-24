using System;
using UnityEngine;

namespace Fwk.UI
{
	public static class UISafeAreaLayoutUtility
	{
		public static void ResetRectTransform(RectTransform rectTransform)
		{
			rectTransform.anchorMin = Vector2.zero;
			rectTransform.anchorMax = Vector2.one;
			rectTransform.pivot = new Vector2
			{
				x = 0.5f,
				y = 0.5f
			};
			rectTransform.anchoredPosition = Vector2.zero;
			rectTransform.sizeDelta = Vector2.zero;
			rectTransform.offsetMin = Vector2.zero;
			rectTransform.offsetMax = Vector2.zero;
			rectTransform.localRotation = Quaternion.identity;
			rectTransform.localScale = Vector3.one;
			rectTransform.localPosition = Vector3.zero;
		}

		public static void ApplyLegacySafeAreaWithoutRequiredMargin(RectTransform rectTransform, Rect safeArea, float screenWidth, float screenHeight)
		{
			Vector3 localScale = rectTransform.transform.localScale;
			float y;
			float num2;
			if (screenWidth / screenHeight > 1.7777778f)
			{
				rectTransform.transform.localScale = new Vector3
				{
					x = screenHeight / (safeArea.y + screenHeight) * localScale.x,
					y = screenHeight / (safeArea.y + screenHeight) * localScale.y,
					z = screenHeight / (safeArea.y + screenHeight) * localScale.z
				};
				Vector3 localPosition = rectTransform.transform.localPosition;
				Rect rect = rectTransform.rect;
				rectTransform.transform.localPosition = new Vector3
				{
					x = localPosition.x,
					y = localPosition.y + (1f - screenHeight / (safeArea.y + screenHeight)) * rect.height * 0.5f,
					z = localPosition.z
				};
				rectTransform.anchorMin = new Vector2
				{
					x = (safeArea.x - (safeArea.width / (screenHeight / (safeArea.y + screenHeight)) - safeArea.width) * 0.5f) / screenWidth
				};
				float num = safeArea.x + safeArea.width + (safeArea.width / (screenHeight / (safeArea.y + screenHeight)) - safeArea.width) * 0.5f;
				y = 1f;
				num2 = num;
			}
			else
			{
				rectTransform.anchorMin = new Vector2
				{
					x = safeArea.x / screenWidth,
					y = safeArea.y / screenHeight
				};
				float num3 = safeArea.x + safeArea.width;
				y = (safeArea.y + safeArea.height) / screenHeight;
				num2 = num3;
			}
			rectTransform.anchorMax = new Vector2
			{
				x = num2 / screenWidth,
				y = y
			};
		}

		public static void ApplyAspectFitArea(RectTransform rectTransform, Rect targetArea, Rect canvasRect)
		{
			float num = ((canvasRect.width >= canvasRect.height) ? (targetArea.width / canvasRect.width) : (targetArea.height / canvasRect.height));
			rectTransform.localScale = new Vector3
			{
				x = num,
				y = num,
				z = 1f
			};
			rectTransform.anchorMin = new Vector2
			{
				x = targetArea.x * num / canvasRect.width,
				y = targetArea.y * num / canvasRect.height
			};
			rectTransform.anchorMax = new Vector2
			{
				x = (targetArea.x * num + (targetArea.width + (targetArea.x - targetArea.x * num + (targetArea.x - targetArea.x * num)))) / canvasRect.width,
				y = (targetArea.y * num + (targetArea.height + (targetArea.y - targetArea.y * num + (targetArea.y - targetArea.y * num)))) / canvasRect.height
			};
			rectTransform.offsetMin = new Vector2
			{
				x = -((targetArea.width + (targetArea.x - targetArea.x * num + (targetArea.x - targetArea.x * num)) - num * (targetArea.width + (targetArea.x - targetArea.x * num + (targetArea.x - targetArea.x * num)))) * 0.5f),
				y = -((targetArea.height + (targetArea.y - targetArea.y * num + (targetArea.y - targetArea.y * num)) - num * (targetArea.height + (targetArea.y - targetArea.y * num + (targetArea.y - targetArea.y * num)))) * 0.5f)
			};
			rectTransform.offsetMax = new Vector2
			{
				x = (targetArea.width + (targetArea.x - targetArea.x * num + (targetArea.x - targetArea.x * num)) - num * (targetArea.width + (targetArea.x - targetArea.x * num + (targetArea.x - targetArea.x * num)))) * 0.5f,
				y = (targetArea.height + (targetArea.y - targetArea.y * num + (targetArea.y - targetArea.y * num)) - num * (targetArea.height + (targetArea.y - targetArea.y * num + (targetArea.y - targetArea.y * num)))) * 0.5f
			};
		}

		public static void DoLayoutEdgeAnchors(RectTransform safeAreaRectTransform)
		{
			Canvas componentInParent = safeAreaRectTransform.GetComponentInParent<Canvas>(includeInactive: true);
			if (componentInParent == null)
			{
				return;
			}
			UISafeAreaEdgeAnchor[] componentsInChildren = safeAreaRectTransform.GetComponentsInChildren<UISafeAreaEdgeAnchor>(includeInactive: true);
			int num = componentsInChildren.Length;
			if (num < 1)
			{
				return;
			}
			int num2 = 0;
			long num3 = 0L;
			while (true)
			{
				if ((uint)num2 >= (uint)num)
				{
					throw new IndexOutOfRangeException();
				}
				if (componentInParent is null)
				{
					throw new NullReferenceException();
				}
				UISafeAreaEdgeAnchor uISafeAreaEdgeAnchor = componentsInChildren[(nint)num3];
				Transform transform = componentInParent.transform;
				uISafeAreaEdgeAnchor.DoLayout(safeAreaRectTransform, (transform is null) ? null : (transform as RectTransform));
				num = componentsInChildren.Length;
				if (num2 + 1 >= num)
				{
					break;
				}
				num3 = (uint)(num2 + 1);
				num2++;
			}
		}
	}
}
