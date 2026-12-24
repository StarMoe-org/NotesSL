using System;
using System.Collections.Generic;
using UnityEngine;

namespace ManualLayout
{
	public abstract class ManualLayoutGroupBase : ManualLayoutUIBehaviour
	{
		[SerializeField]
		protected bool _isActiveObjectOnly;

		[SerializeField]
		private Vector2 _elementPivot;

		[SerializeField]
		protected RectOffset _padding;

		[SerializeField]
		private float _space;

		[SerializeField]
		protected List<ManualLayoutElement> _layoutElements;

		public new RectTransform RectTransform => base.RectTransform;

		protected virtual float _alignmentAnchor => 0.5f;

		public void SetSpace(float space)
		{
			_space = space;
		}

		public abstract void SetLayout();

		protected void SetLayout(Vector2Axis vector2Axis, bool useObjectSize = true)
		{
			float space = _space;
			float num;
			if (useObjectSize)
			{
				Rect rect = base.RectTransform.rect;
				num = vector2Axis switch
				{
					Vector2Axis.X => rect.width, 
					Vector2Axis.Y => rect.height, 
					_ => throw new IndexOutOfRangeException("Invalid Vector2 index!"), 
				};
			}
			else
			{
				num = GetElementAndSpaceSize(vector2Axis, space);
			}
			List<ManualLayoutElement>.Enumerator enumerator = _layoutElements.GetEnumerator();
			int num2 = 0;
			int num3 = 0;
			float num4 = num;
			float num5 = num;
			int num6;
			try
			{
				while (true)
				{
					num6 = num3;
					if (!enumerator.MoveNext())
					{
						break;
					}
					ManualLayoutElement current = enumerator.Current;
					num6 = num3;
					if (current == null)
					{
						num6 = num3;
						GameObject gameObject = base.gameObject;
						num6 = num3;
						num6 = num3;
						string text = gameObject.name;
						num6 = num3;
						string message = "nullのelementが設定されているのでprefabを見直してください objectName = " + text;
						num6 = num3;
						Debug.LogWarning(message);
						continue;
					}
					if (_isActiveObjectOnly)
					{
						num6 = num3;
						num6 = num3;
						if (!current.IsActive())
						{
							continue;
						}
					}
					else
					{
						num6 = num3 + 1;
					}
					if (!current.ControlSize)
					{
						num6 = num3 + 1;
						Vector2 size = current.Size;
						float num7;
						switch (vector2Axis)
						{
						case Vector2Axis.X:
							num7 = size.x;
							break;
						default:
						{
							num6 = num3 + 1;
							num4 = num5;
							num6 = num3 + 1;
							num4 = num5;
							num6 = num3 + 1;
							num4 = num5;
							IndexOutOfRangeException ex = new IndexOutOfRangeException("Invalid Vector2 index!");
							num6 = num3 + 1;
							num4 = num5;
							num6 = num3 + 1;
							num4 = num5;
							num6 = num3 + 1;
							num4 = num5;
							throw ex;
						}
						case Vector2Axis.Y:
							num7 = size.y;
							break;
						}
						num3++;
						num4 -= num7;
					}
					else
					{
						num2++;
						num3++;
						num5 = num4;
					}
				}
				num6 = num3;
			}
			finally
			{
				enumerator.Dispose();
			}
			if (num6 > 0)
			{
				RectOffset padding = _padding;
				int num8;
				int num9;
				if (vector2Axis != Vector2Axis.X)
				{
					num8 = padding.top;
					num9 = _padding.bottom;
				}
				else
				{
					num8 = padding.left;
					num9 = _padding.right;
				}
				float alignmentAnchor = _alignmentAnchor;
				float childElementSize;
				float startPos;
				if (num2 > 0)
				{
					childElementSize = (num4 - (float)num8 - (float)num9 - space * (float)(num6 + -1)) / (float)num2;
					startPos = num8;
					alignmentAnchor = (float)vector2Axis;
				}
				else
				{
					startPos = GetStartPosition(num - (num4 - (float)num8 - (float)num9 - space * (float)(num6 + -1)), num8, num9);
					childElementSize = 0f;
				}
				SetTransformElements((int)vector2Axis, childElementSize, startPos, alignmentAnchor, space);
			}
		}

		protected virtual float GetStartPosition(float elementsSize, float minOffset, float maxOffset)
		{
			return minOffset - maxOffset + elementsSize * -0.5f;
		}

		private void SetTransformElements(int axis, float childElementSize, float startPos, float alignmentAnchor, float space)
		{
			List<ManualLayoutElement>.Enumerator enumerator = _layoutElements.GetEnumerator();
			float num = startPos;
			try
			{
				while (enumerator.MoveNext())
				{
					ManualLayoutElement current = enumerator.Current;
					if (!_isActiveObjectOnly || current.IsActive())
					{
						float num2;
						if (current.ControlSize)
						{
							num2 = childElementSize;
						}
						else
						{
							Vector2 size = current.Size;
							num2 = axis switch
							{
								1 => size.y, 
								0 => size.x, 
								_ => throw new IndexOutOfRangeException("Invalid Vector2 index!"), 
							};
						}
						SetChildTransformAlongAxis(current.RectTransform, axis, num, num2, alignmentAnchor, alignmentAnchor, _elementPivot);
						num += num2 + space;
					}
				}
			}
			finally
			{
				enumerator.Dispose();
			}
		}

		private static void SetChildTransformAlongAxis(RectTransform childRect, int axis, float pos, float size, float anchorMin, float anchorMax, Vector2 pivot)
		{
			float x3 = default;
			if (childRect == null)
			{
				return;
			}
			Vector2 anchorMin2 = childRect.anchorMin;
			float x;
			float y;
			if (axis != 0)
			{
				if (axis != 1)
				{
					throw new IndexOutOfRangeException("Invalid Vector2 index!");
				}
				childRect.anchorMin = new Vector2
				{
					x = anchorMin2.x,
					y = anchorMin
				};
				Vector2 anchorMax2 = childRect.anchorMax;
				if (axis != 0)
				{
					x = anchorMax2.x;
					goto IL_0162;
				}
				y = anchorMax2.y;
			}
			else
			{
				childRect.anchorMin = new Vector2
				{
					x = anchorMin,
					y = anchorMin2.y
				};
				Vector2 anchorMax3 = childRect.anchorMax;
				if (axis != 0)
				{
					x = anchorMax3.x;
					goto IL_0162;
				}
				y = anchorMax3.y;
			}
			childRect.anchorMax = new Vector2
			{
				x = anchorMax,
				y = y
			};
			Vector2 sizeDelta = childRect.sizeDelta;
			float x2;
			if (axis != 0)
			{
				x2 = sizeDelta.x;
				goto IL_027d;
			}
			float y2 = sizeDelta.y;
			goto IL_0345;
			IL_03c6:
			childRect.anchoredPosition = new Vector2
			{
				x = x3,
				y = -pos - (1f - pivot.y) * size
			};
			return;
			IL_027d:
			if (axis != 1)
			{
				throw new IndexOutOfRangeException("Invalid Vector2 index!");
			}
			childRect.sizeDelta = new Vector2
			{
				x = x2,
				y = size
			};
			childRect.pivot = pivot;
			Vector2 anchoredPosition = childRect.anchoredPosition;
			if (axis != 0)
			{
				x3 = anchoredPosition.x;
				goto IL_03c6;
			}
			float y3 = anchoredPosition.y;
			IL_0413:
			childRect.anchoredPosition = new Vector2
			{
				x = pivot.x * size + pos,
				y = y3
			};
			return;
			IL_0345:
			childRect.sizeDelta = new Vector2
			{
				x = size,
				y = y2
			};
			childRect.pivot = pivot;
			Vector2 anchoredPosition2 = childRect.anchoredPosition;
			if (axis != 0)
			{
				x3 = anchoredPosition2.x;
				goto IL_03c6;
			}
			y3 = anchoredPosition2.y;
			goto IL_0413;
			IL_0162:
			if (axis != 1)
			{
				throw new IndexOutOfRangeException("Invalid Vector2 index!");
			}
			childRect.anchorMax = new Vector2
			{
				x = x,
				y = anchorMax
			};
			Vector2 sizeDelta2 = childRect.sizeDelta;
			if (axis != 0)
			{
				x2 = sizeDelta2.x;
				goto IL_027d;
			}
			y2 = sizeDelta2.y;
			goto IL_0345;
		}

		private float GetElementAndSpaceSize(Vector2Axis vector2Axis, float space)
		{
			List<ManualLayoutElement>.Enumerator enumerator = _layoutElements.GetEnumerator();
			float num = 0f;
			try
			{
				while (enumerator.MoveNext())
				{
					ManualLayoutElement current = enumerator.Current;
					if (!(current == null) && (!_isActiveObjectOnly || current.IsActive()))
					{
						Vector2 size = current.Size;
						float num2;
						switch (vector2Axis)
						{
						case Vector2Axis.X:
							num2 = size.x;
							break;
						default:
						{
							num = 0f;
							num = 0f;
							num = 0f;
							IndexOutOfRangeException ex = new IndexOutOfRangeException("Invalid Vector2 index!");
							num = 0f;
							num = 0f;
							num = 0f;
							throw ex;
						}
						case Vector2Axis.Y:
							num2 = size.y;
							break;
						}
						num += num2 + space;
					}
				}
			}
			finally
			{
				enumerator.Dispose();
			}
			RectOffset padding = _padding;
			return num - space + (float)((vector2Axis == Vector2Axis.X) ? padding.horizontal : padding.vertical);
		}

		protected ManualLayoutGroupBase()
		{
			Vector2 one = Vector2.one;
			_elementPivot = new Vector2
			{
				x = one.x * 0.5f,
				y = one.y * 0.5f
			};
			_padding = new RectOffset();
			_layoutElements = new List<ManualLayoutElement>();
		}
	}
}
