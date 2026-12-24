using System;
using UnityEngine;
using UnityEngine.UI;

namespace App.Live
{
	[DisallowMultipleComponent]
	public sealed class LiveLaneInputBlockArea : MonoBehaviour
	{
		[Tooltip("GraphicRaycaster と同じ規則で評価する Graphic。Graphic を持たない親パネルに付ける場合のみ未配線にする")]
		[SerializeField]
		private Graphic _graphic;

		[Tooltip("判定に使う矩形。_graphic を未配線にした場合のみ使う（配線時は Graphic の rectTransform を使う）")]
		[SerializeField]
		private RectTransform _rectTransform;

		[Tooltip("_graphic を未配線にした場合のみ使う。自身に近い順で親方向の CanvasGroup を並べる")]
		[SerializeField]
		private CanvasGroup[] _parentCanvasGroups = Array.Empty<CanvasGroup>();

		public bool IsValid
		{
			get
			{
				if (_graphic != null)
				{
					return true;
				}
				return _rectTransform != null;
			}
		}

		public bool Contains(Vector2 screenPosition, Camera eventCamera)
		{
			if (_graphic != null)
			{
				return IsGraphicRaycastHit(screenPosition, eventCamera);
			}
			if (RectTransformUtility.RectangleContainsScreenPoint(_rectTransform, screenPosition, eventCamera))
			{
				return IsCanvasGroupBlocking();
			}
			return false;
		}

		private bool IsGraphicRaycastHit(Vector2 screenPosition, Camera eventCamera)
		{
			if (_graphic.raycastTarget)
			{
				if (_graphic.canvasRenderer.cull)
				{
					return false;
				}
				if (_graphic.depth == -1)
				{
					return false;
				}
				if (!RectTransformUtility.RectangleContainsScreenPoint(_graphic.rectTransform, screenPosition, eventCamera, _graphic.raycastPadding))
				{
					return false;
				}
				return _graphic.Raycast(screenPosition, eventCamera);
			}
			return false;
		}

		private bool IsCanvasGroupBlocking()
		{
			if (gameObject.activeInHierarchy)
			{
				CanvasGroup[] parentCanvasGroups = _parentCanvasGroups;
				for (long num = 0L; num < parentCanvasGroups.Length; num++)
				{
					CanvasGroup canvasGroup = parentCanvasGroups[(nint)num];
					if (!(canvasGroup == null))
					{
						if (!canvasGroup.blocksRaycasts)
						{
							return false;
						}
						if (canvasGroup.ignoreParentGroups)
						{
							return true;
						}
					}
					parentCanvasGroups = _parentCanvasGroups;
				}
				return true;
			}
			return false;
		}
	}
}
