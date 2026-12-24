using NaughtyAttributes;
using UnityEngine;

namespace App.Live
{
	public class WorldHorizontalLayoutGroup : MonoBehaviour
	{
		private enum Anchor
		{
			Left,
			Center,
			Right
		}

		[SerializeField]
		private int _pixelsPerUnit;

		[SerializeField]
		private Vector2 _layoutPixelSize;

		[SerializeField]
		private float _spacing;

		[SerializeField]
		private Anchor _anchor;

		[SerializeField]
		private WorldLayoutGroupElement[] _elements;

		[Header("要素の右端に追従させる接尾オブジェクト（レイアウト幅には含めない）")]
		[SerializeField]
		private WorldLayoutSuffixElement[] _suffixElements;

		[Button(null, EButtonEnableMode.Always)]
		public void Layout()
		{
			WorldLayoutGroupElement[] elements = _elements;
			int num = 0;
			long num2 = 0L;
			float num3 = 0f;
			while (num < elements.Length)
			{
				WorldLayoutGroupElement worldLayoutGroupElement = elements[(nint)num2];
				if (worldLayoutGroupElement.IsActive)
				{
					Vector2 pixelSize = worldLayoutGroupElement.PixelSize;
					float spacing = _spacing;
					num3 += pixelSize.x + spacing;
				}
				elements = _elements;
				num2 = (uint)(num + 1);
				num++;
			}
			float spacing2 = _spacing;
			float x = _layoutPixelSize.x;
			float num6;
			float num5;
			float num4;
			switch (_anchor)
			{
			case Anchor.Left:
				num6 = -(x * 0.5f);
				num5 = 0f;
				num4 = 1f;
				break;
			default:
			{
				Anchor anchor = _anchor;
				num6 = Vector2.zero.x;
				num5 = Vector2.zero.y;
				num4 = (((uint)anchor >= 2u) ? ((anchor != Anchor.Right) ? 0f : (-1f)) : 1f);
				break;
			}
			case Anchor.Center:
				num6 = -((num3 - spacing2) * 0.5f);
				num5 = 0f;
				num4 = 1f;
				break;
			case Anchor.Right:
				num4 = -1f;
				num5 = 0f;
				num6 = x * 0.5f;
				break;
			}
			WorldLayoutGroupElement[] elements2 = _elements;
			int num7 = 0;
			long num8 = 0L;
			while (num7 < elements2.Length)
			{
				WorldLayoutGroupElement worldLayoutGroupElement2 = elements2[(nint)num8];
				if (worldLayoutGroupElement2.IsActive)
				{
					Vector2 pixelSize2 = worldLayoutGroupElement2.PixelSize;
					Transform transform = worldLayoutGroupElement2.transform;
					int pixelsPerUnit = _pixelsPerUnit;
					transform.localPosition = new Vector3
					{
						x = (num6 + num4 * (pixelSize2.x * 0.5f)) / (float)pixelsPerUnit,
						y = num5 / (float)pixelsPerUnit
					};
					worldLayoutGroupElement2.ApplyLayoutedRange(num6 + num4 * (pixelSize2.x * 0.5f) - pixelSize2.x * 0.5f, pixelSize2.x * 0.5f + (num6 + num4 * (pixelSize2.x * 0.5f)), _pixelsPerUnit);
					float spacing3 = _spacing;
					num6 += num4 * (pixelSize2.x + spacing3);
				}
				elements2 = _elements;
				num8 = (uint)(num7 + 1);
				num7++;
			}
			float contentRightPixelX = _anchor switch
			{
				Anchor.Right => x * 0.5f, 
				Anchor.Center => (num3 - spacing2) * 0.5f, 
				Anchor.Left => num3 - spacing2 - x * 0.5f, 
				_ => 0f, 
			};
			WorldLayoutSuffixElement[] suffixElements = _suffixElements;
			int num9 = 0;
			long num10 = 0L;
			while (num9 < suffixElements.Length)
			{
				suffixElements[(nint)num10].ApplyPosition(contentRightPixelX, _pixelsPerUnit);
				suffixElements = _suffixElements;
				num9++;
				num10++;
			}
		}
	}
}
