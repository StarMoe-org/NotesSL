using System;
using Cpp2CS;
using Fwk.UI;
using NaughtyAttributes;
using UnityEngine;

namespace App.Live
{
	public class UISpriteNumberView : UIPart
	{
		[SerializeField]
		private Sprite[] _sprites;

		[SerializeField]
		private UISpriteNumberUnit[] _units;

		private int _currentNumber = -1;

		public void SetSprites(Sprite[] sprites)
		{
			_sprites = sprites;
		}

		public void SetUnitSizeScale(float sizeScale)
		{
			UISpriteNumberUnit[] units = _units;
			int num = 0;
			long num2 = 0L;
			while (num < units.Length)
			{
				units[(nint)num2].SetSizeScale(sizeScale);
				units = _units;
				num++;
				num2++;
			}
		}

		public void Initialize()
		{
			UpdateView(0);
			OnInitialize();
		}

		protected void OnInitialize()
		{
		}

		public void UpdateView(int number)
		{
			if (_currentNumber == number)
			{
				return;
			}
			UISpriteNumberUnit[] units = _units;
			_currentNumber = number;
			int num = units.Length;
			int digitsSize = number.GetDigitsSize();
			if (num >= 1)
			{
				long num2 = 0L;
				int num3 = 0;
				uint num4 = (uint)(num + -1);
				uint num5 = (uint)(num + -1);
				int num6 = number;
				long num7 = (long)(((ulong)(uint)num << 3) + 24L);
				while (true)
				{
					int num11;
					if (num2 != 0L)
					{
						float num8 = NativeImports.powf(10f, num3);
						int num9;
						if (num8 == float.PositiveInfinity)
						{
							num9 = int.MinValue;
						}
						else
						{
							float num10 = num8;
							num9 = ((num10 == num10) ? ((!(num10 < 2.1474836E+09f)) ? int.MaxValue : ((num10 > -2.1474836E+09f) ? ((int)num10) : int.MinValue)) : 0);
						}
						num11 = num9;
					}
					else
					{
						num11 = 1;
					}
					UISpriteNumberUnit[] units2 = _units;
					if (num4 >= (uint)units2.Length)
					{
						throw new IndexOutOfRangeException();
					}
					UISpriteNumberUnit uISpriteNumberUnit = units2[num5];
					uISpriteNumberUnit.SetActive(num2 < digitsSize);
					int num12 = num6;
					int num13 = num11;
					int num14 = num12;
					uint num15 = num13 switch
					{
						0 => 0u, 
						-1 => (uint)(-num14), 
						_ => (uint)(num14 / num13), 
					};
					int num16 = num6;
					int num17 = num11;
					int num18 = num16;
					uint num19 = (uint)(((long)((ulong)(num17 switch
					{
						0 => 0, 
						-1 => -num18, 
						_ => num18 / num17, 
					} * 1717986919L) >> 34 << 34) >> 34) & 0xFFFFFFFFL);
					int num20 = num6;
					int num21 = num11;
					int num22 = num20;
					uISpriteNumberUnit.SetSprite(GetSprite((int)num15 - ((int)num19 + (int)((ulong)(num21 switch
					{
						0 => 0, 
						-1 => -num22, 
						_ => num22 / num21, 
					} * 1717986919L) >> 63)) * 10));
					if (num7 + -8L == 24L)
					{
						break;
					}
					long num23 = num2 + 1L;
					int num24 = num3 + 1;
					uint num25 = num4 + uint.MaxValue;
					uint num26 = num5 + uint.MaxValue;
					int num27 = num6;
					int num28 = num6;
					int num29 = num11;
					int num30 = num28;
					uint num31 = num29 switch
					{
						0 => 0u, 
						-1 => (uint)(-num30), 
						_ => (uint)(num30 / num29), 
					};
					int num32 = num6;
					int num33 = num11;
					int num34 = num32;
					uint num35 = (uint)(((long)((ulong)(num33 switch
					{
						0 => 0, 
						-1 => -num34, 
						_ => num34 / num33, 
					} * 1717986919L) >> 34 << 34) >> 34) & 0xFFFFFFFFL);
					int num36 = num6;
					int num37 = num11;
					int num38 = num36;
					int num39 = num27 - ((int)num31 - ((int)num35 + (int)((ulong)(num37 switch
					{
						0 => 0, 
						-1 => -num38, 
						_ => num38 / num37, 
					} * 1717986919L) >> 63)) * 10) * num11;
					num7 += -8L;
					num6 = num39;
					num5 = num26;
					num4 = num25;
					num3 = num24;
					num2 = num23;
				}
				OnUpdateView();
			}
			else
			{
				OnUpdateView();
			}
		}

		protected virtual void OnUpdateView()
		{
		}

		public virtual Sprite GetSprite(int num)
		{
			Sprite[] sprites = _sprites;
			if (sprites != null)
			{
				if (sprites.Length <= num)
				{
					return null;
				}
				return sprites[num];
			}
			return null;
		}
	}
}
