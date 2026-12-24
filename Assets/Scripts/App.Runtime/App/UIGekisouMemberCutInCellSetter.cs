using System;
using ManualLayout;
using UnityEngine;

namespace App
{
	public class UIGekisouMemberCutInCellSetter : MonoBehaviour
	{
		[SerializeField]
		private float _baseWidth = 1920f;

		[SerializeField]
		private int[] _paddings = new int[5];

		[SerializeField]
		private float _cellMaxWidth;

		[SerializeField]
		private ManualHorizontalLayoutGroup _layoutGroup;

		[SerializeField]
		private RectTransform[] _cellRects = new RectTransform[5];

		public void Setup(int cellCount)
		{
			Rect rect = _layoutGroup.RectTransform.rect;
			int[] paddings = _paddings;
			float baseWidth = _baseWidth;
			ManualHorizontalLayoutGroup layoutGroup = _layoutGroup;
			int num = paddings[cellCount + -1];
			double num4;
			if (!(rect.width / baseWidth * (float)num >= 0f))
			{
				if ((((double)(rect.width / baseWidth * (float)num) != Math.Truncate(rect.width / baseWidth * (float)num)) ? ((double)(rect.width / baseWidth * (float)num) - Math.Truncate(rect.width / baseWidth * (float)num)) : (((double)(rect.width / baseWidth * (float)num) == 0.0) ? ((double)(rect.width / baseWidth * (float)num)) : ((!((double)(rect.width / baseWidth * (float)num) < 0.0)) ? 0.0 : -0.0))) == -0.5)
				{
					double num2 = -1.0;
					double num3 = Math.Truncate(rect.width / baseWidth * (float)num);
					num4 = (((((num3 != num3) ? 0L : ((!(num3 < 9.223372036854776E+18)) ? long.MaxValue : ((num3 > -9.223372036854776E+18) ? ((long)num3) : long.MinValue))) & 1L) != 0L) ? (Math.Truncate(rect.width / baseWidth * (float)num) + num2) : Math.Truncate(rect.width / baseWidth * (float)num));
				}
				else
				{
					num4 = Math.Ceiling((double)(rect.width / baseWidth * (float)num) + -0.5);
				}
			}
			else if ((((double)(rect.width / baseWidth * (float)num) != Math.Truncate(rect.width / baseWidth * (float)num)) ? ((double)(rect.width / baseWidth * (float)num) - Math.Truncate(rect.width / baseWidth * (float)num)) : (((double)(rect.width / baseWidth * (float)num) == 0.0) ? ((double)(rect.width / baseWidth * (float)num)) : ((!((double)(rect.width / baseWidth * (float)num) < 0.0)) ? 0.0 : -0.0))) == 0.5)
			{
				double num2 = 1.0;
				double num5 = Math.Truncate(rect.width / baseWidth * (float)num);
				num4 = (((((num5 != num5) ? 0L : ((!(num5 < 9.223372036854776E+18)) ? long.MaxValue : ((num5 > -9.223372036854776E+18) ? ((long)num5) : long.MinValue))) & 1L) != 0L) ? (Math.Truncate(rect.width / baseWidth * (float)num) + num2) : Math.Truncate(rect.width / baseWidth * (float)num));
			}
			else
			{
				num4 = Math.Floor((double)(rect.width / baseWidth * (float)num) + 0.5);
			}
			double num8;
			if (!(rect.width / baseWidth * (float)num >= 0f))
			{
				if ((((double)(rect.width / baseWidth * (float)num) != Math.Truncate(rect.width / baseWidth * (float)num)) ? ((double)(rect.width / baseWidth * (float)num) - Math.Truncate(rect.width / baseWidth * (float)num)) : (((double)(rect.width / baseWidth * (float)num) == 0.0) ? ((double)(rect.width / baseWidth * (float)num)) : ((!((double)(rect.width / baseWidth * (float)num) < 0.0)) ? 0.0 : -0.0))) == -0.5)
				{
					double num6 = -1.0;
					double num7 = Math.Truncate(rect.width / baseWidth * (float)num);
					num8 = (((((num7 != num7) ? 0L : ((!(num7 < 9.223372036854776E+18)) ? long.MaxValue : ((num7 > -9.223372036854776E+18) ? ((long)num7) : long.MinValue))) & 1L) != 0L) ? (Math.Truncate(rect.width / baseWidth * (float)num) + num6) : Math.Truncate(rect.width / baseWidth * (float)num));
				}
				else
				{
					num8 = Math.Ceiling((double)(rect.width / baseWidth * (float)num) + -0.5);
				}
			}
			else if ((((double)(rect.width / baseWidth * (float)num) != Math.Truncate(rect.width / baseWidth * (float)num)) ? ((double)(rect.width / baseWidth * (float)num) - Math.Truncate(rect.width / baseWidth * (float)num)) : (((double)(rect.width / baseWidth * (float)num) == 0.0) ? ((double)(rect.width / baseWidth * (float)num)) : ((!((double)(rect.width / baseWidth * (float)num) < 0.0)) ? 0.0 : -0.0))) == 0.5)
			{
				double num6 = 1.0;
				double num9 = Math.Truncate(rect.width / baseWidth * (float)num);
				num8 = (((((num9 != num9) ? 0L : ((!(num9 < 9.223372036854776E+18)) ? long.MaxValue : ((num9 > -9.223372036854776E+18) ? ((long)num9) : long.MinValue))) & 1L) != 0L) ? (Math.Truncate(rect.width / baseWidth * (float)num) + num6) : Math.Truncate(rect.width / baseWidth * (float)num));
			}
			else
			{
				num8 = Math.Floor((double)(rect.width / baseWidth * (float)num) + 0.5);
			}
			int left;
			if (num4 == double.PositiveInfinity)
			{
				left = int.MinValue;
			}
			else
			{
				double num10 = num4;
				left = ((num10 == num10) ? ((!(num10 < 2147483648.0)) ? int.MaxValue : ((num10 > -2147483648.0) ? ((int)num10) : int.MinValue)) : 0);
			}
			int right;
			if (num8 == double.PositiveInfinity)
			{
				right = int.MinValue;
			}
			else
			{
				double num11 = num8;
				right = ((num11 == num11) ? ((!(num11 < 2147483648.0)) ? int.MaxValue : ((num11 > -2147483648.0) ? ((int)num11) : int.MinValue)) : 0);
			}
			layoutGroup.SetPadding(left, right);
			ManualHorizontalLayoutGroup layoutGroup2 = _layoutGroup;
			float baseWidth2 = _baseWidth;
			float num12 = baseWidth2 - (float)num - (float)num;
			float cellMaxWidth = _cellMaxWidth;
			float num13 = num12 - cellMaxWidth * (float)cellCount;
			layoutGroup2.SetSpace(rect.width / baseWidth * ((!(num13 < 0f)) ? num13 : 0f));
			RectTransform[] cellRects = _cellRects;
			int num14 = 0;
			long num15 = 0L;
			while (num14 < cellRects.Length)
			{
				float num16 = baseWidth2 - (float)num - (float)num;
				float num17 = num16 - cellMaxWidth * (float)cellCount;
				float num18 = ((!(num17 < 0f)) ? num17 : 0f);
				RectTransform rectTransform = cellRects[(nint)num15];
				rectTransform.gameObject.SetActive(num14 < cellCount);
				Vector2 sizeDelta = rectTransform.sizeDelta;
				rectTransform.sizeDelta = new Vector2
				{
					x = rect.width / baseWidth * ((num16 - num18) / (float)cellCount),
					y = sizeDelta.y
				};
				cellRects = _cellRects;
				num14++;
				num15++;
			}
			_layoutGroup.SetLayout();
		}
	}
}
