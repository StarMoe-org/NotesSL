using System;
using UnityEngine;

namespace Fwk.UI
{
	[ExecuteAlways]
	public class UISafeAreaEdgeAnchor : MonoBehaviour
	{
		private enum AnchorTarget
		{
			SafeArea,
			Canvas
		}

		[Serializable]
		private class AnchorX
		{
			public enum AnchorType
			{
				Left,
				Center,
				Right
			}

			[SerializeField]
			private AnchorTarget _target;

			[SerializeField]
			private AnchorType _anchor;

			[SerializeField]
			private float _offset;

			public AnchorX(AnchorType anchor)
			{
				_anchor = anchor;
			}

			public float GetAnchorWorldPos(RectTransform safeAreaRectTransform, RectTransform canvasRectTransform)
			{
				AnchorTarget target = _target;
				float num;
				switch (_anchor)
				{
				case AnchorType.Left:
				{
					Rect rect2 = ((target != AnchorTarget.SafeArea) ? canvasRectTransform : safeAreaRectTransform).rect;
					float offset2 = _offset;
					num = rect2.x + offset2;
					break;
				}
				default:
					throw new ArgumentOutOfRangeException("_anchor");
				case AnchorType.Center:
				{
					Rect rect3 = ((target != AnchorTarget.SafeArea) ? canvasRectTransform : safeAreaRectTransform).rect;
					Rect rect4 = ((target != AnchorTarget.SafeArea) ? canvasRectTransform : safeAreaRectTransform).rect;
					num = _offset + (rect3.width + rect3.x + rect4.x) * 0.5f;
					break;
				}
				case AnchorType.Right:
				{
					Rect rect = ((target != AnchorTarget.SafeArea) ? canvasRectTransform : safeAreaRectTransform).rect;
					float offset = _offset;
					num = rect.width + rect.x - offset;
					break;
				}
				}
				Matrix4x4 localToWorldMatrix = ((target != AnchorTarget.SafeArea) ? canvasRectTransform : safeAreaRectTransform).localToWorldMatrix;
				return (localToWorldMatrix.m03 + (num * localToWorldMatrix.m00 + localToWorldMatrix.m01 * 0f + localToWorldMatrix.m02 * 0f)) * (1f / (localToWorldMatrix.m33 + (num * localToWorldMatrix.m30 + localToWorldMatrix.m31 * 0f + localToWorldMatrix.m32 * 0f)));
			}
		}

		[Serializable]
		private class AnchorY
		{
			public enum AnchorType
			{
				Bottom,
				Center,
				Top
			}

			[SerializeField]
			private AnchorTarget _target;

			[SerializeField]
			private AnchorType _anchor;

			[SerializeField]
			private float _offset;

			public AnchorY(AnchorType anchor)
			{
				_anchor = anchor;
			}

			public float GetAnchorWorldPos(RectTransform safeAreaRectTransform, RectTransform canvasRectTransform)
			{
				AnchorTarget target = _target;
				float num;
				switch (_anchor)
				{
				case AnchorType.Bottom:
				{
					Rect rect2 = ((target != AnchorTarget.SafeArea) ? canvasRectTransform : safeAreaRectTransform).rect;
					float offset2 = _offset;
					num = rect2.y + offset2;
					break;
				}
				default:
					throw new ArgumentOutOfRangeException("_anchor");
				case AnchorType.Center:
				{
					Rect rect3 = ((target != AnchorTarget.SafeArea) ? canvasRectTransform : safeAreaRectTransform).rect;
					Rect rect4 = ((target != AnchorTarget.SafeArea) ? canvasRectTransform : safeAreaRectTransform).rect;
					num = _offset + (rect3.height + rect3.y + rect4.y) * 0.5f;
					break;
				}
				case AnchorType.Top:
				{
					Rect rect = ((target != AnchorTarget.SafeArea) ? canvasRectTransform : safeAreaRectTransform).rect;
					float offset = _offset;
					num = rect.height + rect.y - offset;
					break;
				}
				}
				Matrix4x4 localToWorldMatrix = ((target != AnchorTarget.SafeArea) ? canvasRectTransform : safeAreaRectTransform).localToWorldMatrix;
				return (localToWorldMatrix.m13 + (localToWorldMatrix.m10 * 0f + num * localToWorldMatrix.m11 + localToWorldMatrix.m12 * 0f)) * (1f / (localToWorldMatrix.m33 + (localToWorldMatrix.m30 * 0f + num * localToWorldMatrix.m31 + localToWorldMatrix.m32 * 0f)));
			}
		}

		[SerializeField]
		private AnchorX _left = new AnchorX(AnchorX.AnchorType.Left);

		[SerializeField]
		private AnchorX _right = new AnchorX(AnchorX.AnchorType.Right);

		[SerializeField]
		private AnchorY _top = new AnchorY(AnchorY.AnchorType.Top);

		[SerializeField]
		private AnchorY _bottom = new AnchorY(AnchorY.AnchorType.Bottom);

		public void DoLayout(RectTransform safeAreaRectTransform, RectTransform canvasRectTransform)
		{
			if (!(safeAreaRectTransform == null) && !(canvasRectTransform == null))
			{
				RectTransform rectTransform = transform as RectTransform;
				if (rectTransform.lossyScale.x != 0f && rectTransform.lossyScale.y != 0f)
				{
					float anchorWorldPos = _left.GetAnchorWorldPos(safeAreaRectTransform, canvasRectTransform);
					float anchorWorldPos2 = _right.GetAnchorWorldPos(safeAreaRectTransform, canvasRectTransform);
					float anchorWorldPos3 = _top.GetAnchorWorldPos(safeAreaRectTransform, canvasRectTransform);
					float anchorWorldPos4 = _bottom.GetAnchorWorldPos(safeAreaRectTransform, canvasRectTransform);
					rectTransform.pivot = new Vector2
					{
						x = 0.5f,
						y = 0.5f
					};
					Vector3 position = rectTransform.position;
					rectTransform.position = new Vector3
					{
						x = (anchorWorldPos + anchorWorldPos2) * 0.5f,
						y = (anchorWorldPos3 + anchorWorldPos4) * 0.5f,
						z = position.z
					};
					rectTransform.rotation = Quaternion.identity;
					rectTransform.localScale = Vector3.one;
					Vector3 lossyScale = rectTransform.lossyScale;
					Vector3 lossyScale2 = rectTransform.lossyScale;
					rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, (anchorWorldPos2 - anchorWorldPos) / lossyScale.x);
					rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, (anchorWorldPos3 - anchorWorldPos4) / lossyScale2.y);
				}
			}
		}
	}
}
