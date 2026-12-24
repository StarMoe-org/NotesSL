using System;
using System.Collections.Generic;
using Fwk.Master;
using UnityEngine;

namespace App.Master
{
	[Serializable]
	public sealed class MasterLiveMusicPenLightColor : MasterDataModel<long>
	{
		[Header("メインペンライトカラー")]
		[SerializeField]
		private string _mainColor;

		[Header("メインペンライト個数割合")]
		[SerializeField]
		private int _mainQuantityRatio;

		[Header("サブ１ペンライトカラー")]
		[SerializeField]
		private string _sub1Color;

		[Header("サブ１ペンライト個数割合")]
		[SerializeField]
		private int _sub1QuantityRatio;

		[Header("サブ２ペンライトカラー")]
		[SerializeField]
		private string _sub2Color;

		[Header("サブ２ペンライト個数割合")]
		[SerializeField]
		private int _sub2QuantityRatio;

		[Header("サブ３ペンライトカラー")]
		[SerializeField]
		private string _sub3Color;

		[Header("サブ３ペンライト個数割合")]
		[SerializeField]
		private int _sub3QuantityRatio;

		[Header("サブ４ペンライトカラー")]
		[SerializeField]
		private string _sub4Color;

		[Header("サブ４ペンライト個数割合")]
		[SerializeField]
		private int _sub4QuantityRatio;

		private IEnumerable<(Color PenColor, int QuantityRatio)>? _penlightColorPairs;

		public IEnumerable<(Color PenColor, int QuantityRatio)> PenlightColorPairs
		{
			get
			{
				IEnumerable<(Color, int)> penlightColorPairs = _penlightColorPairs;
				if (penlightColorPairs == null)
				{
					List<(Color, int)> list = new List<(Color, int)>();
					float r;
					float g;
					float b;
					float a;
					if (!ColorUtility.TryParseHtmlString(_mainColor, out var color))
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
					int mainQuantityRatio = _mainQuantityRatio;
					(Color, int) item = default;
					item = (new Color
					{
						r = r,
						g = g,
						b = b,
						a = a
					}, mainQuantityRatio);
					list.Add(item);
					if (!string.IsNullOrEmpty(_sub1Color))
					{
						float r3;
						float g3;
						float b3;
						float a2;
						if (!ColorUtility.TryParseHtmlString(_sub1Color, out var color2))
						{
							r3 = 1f;
							g3 = 1f;
							b3 = 1f;
							a2 = 1f;
						}
						else
						{
							float r4 = color2.r;
							float g4 = color2.g;
							float b4 = color2.b;
							a2 = color2.a;
							b3 = b4;
							g3 = g4;
							r3 = r4;
						}
						int sub1QuantityRatio = _sub1QuantityRatio;
						(Color, int) item2 = default;
						item2 = (new Color
						{
							r = r3,
							g = g3,
							b = b3,
							a = a2
						}, sub1QuantityRatio);
						list.Add(item2);
					}
					if (!string.IsNullOrEmpty(_sub2Color))
					{
						float r5;
						float g5;
						float b5;
						float a3;
						if (!ColorUtility.TryParseHtmlString(_sub2Color, out var color3))
						{
							r5 = 1f;
							g5 = 1f;
							b5 = 1f;
							a3 = 1f;
						}
						else
						{
							float r6 = color3.r;
							float g6 = color3.g;
							float b6 = color3.b;
							a3 = color3.a;
							b5 = b6;
							g5 = g6;
							r5 = r6;
						}
						int sub2QuantityRatio = _sub2QuantityRatio;
						(Color, int) item3 = default;
						item3 = (new Color
						{
							r = r5,
							g = g5,
							b = b5,
							a = a3
						}, sub2QuantityRatio);
						list.Add(item3);
					}
					if (!string.IsNullOrEmpty(_sub3Color))
					{
						float r7;
						float g7;
						float b7;
						float a4;
						if (!ColorUtility.TryParseHtmlString(_sub3Color, out var color4))
						{
							r7 = 1f;
							g7 = 1f;
							b7 = 1f;
							a4 = 1f;
						}
						else
						{
							float r8 = color4.r;
							float g8 = color4.g;
							float b8 = color4.b;
							a4 = color4.a;
							b7 = b8;
							g7 = g8;
							r7 = r8;
						}
						int sub3QuantityRatio = _sub3QuantityRatio;
						(Color, int) item4 = default;
						item4 = (new Color
						{
							r = r7,
							g = g7,
							b = b7,
							a = a4
						}, sub3QuantityRatio);
						list.Add(item4);
					}
					if (!string.IsNullOrEmpty(_sub4Color))
					{
						float r9;
						float g9;
						float b9;
						float a5;
						if (!ColorUtility.TryParseHtmlString(_sub4Color, out var color5))
						{
							r9 = 1f;
							g9 = 1f;
							b9 = 1f;
							a5 = 1f;
						}
						else
						{
							float r10 = color5.r;
							float g10 = color5.g;
							float b10 = color5.b;
							a5 = color5.a;
							b9 = b10;
							g9 = g10;
							r9 = r10;
						}
						int sub4QuantityRatio = _sub4QuantityRatio;
						(Color, int) item5 = default;
						item5 = (new Color
						{
							r = r9,
							g = g9,
							b = b9,
							a = a5
						}, sub4QuantityRatio);
						list.Add(item5);
					}
					_penlightColorPairs = list.ToArray();
					penlightColorPairs = _penlightColorPairs;
				}
				return penlightColorPairs;
			}
		}
	}
}
