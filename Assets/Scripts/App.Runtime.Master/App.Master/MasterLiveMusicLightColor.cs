using System;
using Fwk.Master;
using UnityEngine;
using ZLinq;

namespace App.Master
{
	[Serializable]
	public sealed class MasterLiveMusicLightColor : MasterDataModel<long>
	{
		[Header("ライトカラー設定")]
		[SerializeField]
		private string _mainTrussTopSp1;

		[SerializeField]
		private string _mainTrussHangSpot1;

		[SerializeField]
		private string _mainTrussHangSpot2;

		[SerializeField]
		private string _mainTrussHangSpot3;

		[SerializeField]
		private string _mainTrussHangSpot4;

		[SerializeField]
		private string _mainTrussHangSpot5;

		[SerializeField]
		private string _mainTrussHangSpot6;

		[SerializeField]
		private string _mainTrussHangSpot7;

		[SerializeField]
		private string _mainTrussGridSpot1;

		[SerializeField]
		private string _mainTrussGridSpot2;

		[SerializeField]
		private string _mainTrussGridSpot3;

		[SerializeField]
		private string _mainTrussGridSpot4;

		[SerializeField]
		private string _mainTrussGridSpot5;

		[SerializeField]
		private string _mainTrussGridSpot6;

		[SerializeField]
		private string _mainTrussGridSpot7;

		[SerializeField]
		private string _mainTrussMidSpot1;

		[SerializeField]
		private string _mainTrussMidSpot2;

		[SerializeField]
		private string _mainTrussMidSpot3;

		[SerializeField]
		private string _mainTrussMidSpot4;

		[SerializeField]
		private string _mainTrussMidSpot5;

		[SerializeField]
		private string _mainTrussMidSpot6;

		[SerializeField]
		private string _mainTrussMidSpot7;

		[SerializeField]
		private string _mainTrussMidSpot8;

		[SerializeField]
		private string _mainPillarHighSpot1;

		[SerializeField]
		private string _mainPillarHighSpot2;

		[SerializeField]
		private string _mainPillarHighSpot3;

		[SerializeField]
		private string _mainPillarHighSpot4;

		[SerializeField]
		private string _mainPillarHighSpot5;

		[SerializeField]
		private string _mainPillarLowSpot;

		[SerializeField]
		private string _mainFloorBackSpot1;

		[SerializeField]
		private string _mainFloorBackSpot2;

		[SerializeField]
		private string _mainFloorBackSpot3;

		[SerializeField]
		private string _mainFloorBackSpot4;

		[SerializeField]
		private string _mainFloorBackSpot5;

		[SerializeField]
		private string _mainFloorBackSpot6;

		[SerializeField]
		private string _mainFloorBackSpot7;

		[SerializeField]
		private string _mainFloorFrontSpot1;

		[SerializeField]
		private string _mainFloorFrontSpot2;

		[SerializeField]
		private string _mainFloorFrontSpot3;

		[SerializeField]
		private string _mainFloorFrontSpot4;

		[SerializeField]
		private string _mainFloorFrontSpot5;

		[SerializeField]
		private string _mainStageRimSpot;

		[SerializeField]
		private string _subScreenTopLargeSpot;

		[SerializeField]
		private string _subScreenTopSmallSpot;

		[SerializeField]
		private string _subScreenBtmSpot;

		[SerializeField]
		private string _subScreenWallSpot;

		[SerializeField]
		private string _subFloorSideSpot;

		public static int AllBlinkLightColorCount => 47;

		public Color[] GetAllColorArray
		{
			get
			{
				string[] array = new string[47];
				array[0] = _mainTrussTopSp1;
				if ((uint)array.Length >> 1 << 1 == 0)
				{
					throw new IndexOutOfRangeException();
				}
				array[1] = _mainTrussHangSpot1;
				array[2] = _mainTrussHangSpot2;
				if ((uint)array.Length >> 2 << 2 == 0)
				{
					throw new IndexOutOfRangeException();
				}
				array[3] = _mainTrussHangSpot3;
				array[4] = _mainTrussHangSpot4;
				array[5] = _mainTrussHangSpot5;
				array[6] = _mainTrussHangSpot6;
				if ((uint)array.Length >> 3 << 3 == 0)
				{
					throw new IndexOutOfRangeException();
				}
				array[7] = _mainTrussHangSpot7;
				array[8] = _mainTrussGridSpot1;
				array[9] = _mainTrussGridSpot2;
				array[10] = _mainTrussGridSpot3;
				array[11] = _mainTrussGridSpot4;
				array[12] = _mainTrussGridSpot5;
				array[13] = _mainTrussGridSpot6;
				array[14] = _mainTrussGridSpot7;
				if ((uint)array.Length >> 4 << 4 == 0)
				{
					throw new IndexOutOfRangeException();
				}
				array[15] = _mainTrussMidSpot1;
				array[16] = _mainTrussMidSpot2;
				array[17] = _mainTrussMidSpot3;
				array[18] = _mainTrussMidSpot4;
				array[19] = _mainTrussMidSpot5;
				array[20] = _mainTrussMidSpot6;
				array[21] = _mainTrussMidSpot7;
				array[22] = _mainTrussMidSpot8;
				array[23] = _mainPillarHighSpot1;
				array[24] = _mainPillarHighSpot2;
				array[25] = _mainPillarHighSpot3;
				array[26] = _mainPillarHighSpot4;
				array[27] = _mainPillarHighSpot5;
				array[28] = _mainPillarLowSpot;
				array[29] = _mainFloorBackSpot1;
				array[30] = _mainFloorBackSpot2;
				if ((uint)array.Length >> 5 << 5 == 0)
				{
					throw new IndexOutOfRangeException();
				}
				array[31] = _mainFloorBackSpot3;
				array[32] = _mainFloorBackSpot4;
				array[33] = _mainFloorBackSpot5;
				array[34] = _mainFloorBackSpot6;
				array[35] = _mainFloorBackSpot7;
				array[36] = _mainFloorFrontSpot1;
				array[37] = _mainFloorFrontSpot2;
				array[38] = _mainFloorFrontSpot3;
				array[39] = _mainFloorFrontSpot4;
				array[40] = _mainFloorFrontSpot5;
				array[41] = _mainStageRimSpot;
				array[42] = _subScreenTopLargeSpot;
				array[43] = _subScreenTopSmallSpot;
				array[44] = _subScreenBtmSpot;
				array[45] = _subScreenWallSpot;
				array[46] = _subFloorSideSpot;
				return ToColor(array);
			}
		}

		private static Color[] ToColor(string[] htmlColors)
		{
			return htmlColors.AsValueEnumerable().Select((string x) =>
			{
				float r;
				float g;
				float b;
				float a;
				if (!ColorUtility.TryParseHtmlString(x, out var color))
				{
					r = 1f;
					g = 1f;
					b = 1f;
					a = 1f;
				}
				else
				{
					float r2 = color.r;
					float g2 = color.g;
					float b2 = color.b;
					a = color.a;
					b = b2;
					g = g2;
					r = r2;
				}
				return new Color
				{
					r = r,
					g = g,
					b = b,
					a = a
				};
			}).ToArray();
		}
	}
}
