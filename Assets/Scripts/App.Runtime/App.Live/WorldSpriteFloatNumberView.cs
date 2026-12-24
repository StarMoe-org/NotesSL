using System;
using Cpp2CS;
using UnityEngine;

namespace App.Live
{
	public class WorldSpriteFloatNumberView : MonoBehaviour
	{
		[SerializeField]
		private Sprite[] _sprites;

		[SerializeField]
		private WorldSpriteNumberUnit[] _units;

		[SerializeField]
		private GameObject _decimalSeparator;

		[SerializeField]
		private WorldSpriteNumberUnit[] _decimalUnits;

		[SerializeField]
		private int _decimalPlaces = 2;

		[SerializeField]
		private WorldHorizontalLayoutGroup _horizontalLayoutGroup;

		private float _currentNumber = -1f;

		public void SetSprites(Sprite[] sprites, Sprite decimalPointSprite)
		{
			_sprites = sprites;
			if (decimalPointSprite != null && _decimalSeparator != null && _decimalSeparator.TryGetComponent<SpriteRenderer>(out var component))
			{
				component.sprite = decimalPointSprite;
			}
		}

		public void Initialize()
		{
			UpdateView(0f);
		}

		public void UpdateView(float number)
		{
			float currentNumber = _currentNumber;
			float num = ((!(Math.Abs(currentNumber) > Math.Abs(number))) ? Math.Abs(number) : Math.Abs(currentNumber)) * 1E-06f;
			float epsilon = Mathf.Epsilon;
			if (Math.Abs(number - currentNumber) < ((!(num > epsilon * 8f)) ? (epsilon * 8f) : num))
			{
				return;
			}
			_currentNumber = number;
			int num2 = _units.Length;
			int self;
			if ((float)Math.Floor(number) == float.PositiveInfinity)
			{
				self = int.MinValue;
			}
			else
			{
				float num3 = (float)Math.Floor(number);
				self = ((num3 == num3) ? ((!(num3 < 2.1474836E+09f)) ? int.MaxValue : ((num3 > -2.1474836E+09f) ? ((int)num3) : int.MinValue)) : 0);
			}
			int digitsSize = self.GetDigitsSize();
			if (num2 >= 1)
			{
				int num4 = num2 + -1;
				int num5 = num2 + -1;
				int num6;
				if ((float)Math.Floor(number) == float.PositiveInfinity)
				{
					num6 = int.MinValue;
				}
				else
				{
					float num7 = (float)Math.Floor(number);
					num6 = ((num7 == num7) ? ((!(num7 < 2.1474836E+09f)) ? int.MaxValue : ((num7 > -2.1474836E+09f) ? ((int)num7) : int.MinValue)) : 0);
				}
				long num8 = (long)(((ulong)(uint)num2 << 3) + 24L);
				int num9 = num6;
				uint num10 = (uint)num5;
				uint num11 = (uint)num4;
				int num12 = 0;
				long num13 = 0L;
				while (true)
				{
					int num17;
					if (num13 != 0L)
					{
						float num14 = NativeImports.powf(10f, num12);
						int num15;
						if (num14 == float.PositiveInfinity)
						{
							num15 = int.MinValue;
						}
						else
						{
							float num16 = num14;
							num15 = ((num16 == num16) ? ((!(num16 < 2.1474836E+09f)) ? int.MaxValue : ((num16 > -2.1474836E+09f) ? ((int)num16) : int.MinValue)) : 0);
						}
						num17 = num15;
					}
					else
					{
						num17 = 1;
					}
					WorldSpriteNumberUnit[] units = _units;
					if (num11 >= (uint)units.Length)
					{
						throw new IndexOutOfRangeException();
					}
					WorldSpriteNumberUnit worldSpriteNumberUnit = units[num10];
					worldSpriteNumberUnit.SetActive(num13 < digitsSize);
					int num18 = num9;
					int num19 = num17;
					int num20 = num18;
					uint num21 = num19 switch
					{
						0 => 0u, 
						-1 => (uint)(-num20), 
						_ => (uint)(num20 / num19), 
					};
					int num22 = num9;
					int num23 = num17;
					int num24 = num22;
					uint num25 = (uint)(((long)((ulong)(num23 switch
					{
						0 => 0, 
						-1 => -num24, 
						_ => num24 / num23, 
					} * 1717986919L) >> 34 << 34) >> 34) & 0xFFFFFFFFL);
					int num26 = num9;
					int num27 = num17;
					int num28 = num26;
					worldSpriteNumberUnit.SetSprite(GetSprite((int)num21 - ((int)num25 + (int)((ulong)(num27 switch
					{
						0 => 0, 
						-1 => -num28, 
						_ => num28 / num27, 
					} * 1717986919L) >> 63)) * 10));
					if (num8 + -8L == 24L)
					{
						break;
					}
					long num29 = num13 + 1L;
					int num30 = num12 + 1;
					uint num31 = num11 + uint.MaxValue;
					uint num32 = num10 + uint.MaxValue;
					int num33 = num9;
					int num34 = num9;
					int num35 = num17;
					int num36 = num34;
					uint num37 = num35 switch
					{
						0 => 0u, 
						-1 => (uint)(-num36), 
						_ => (uint)(num36 / num35), 
					};
					int num38 = num9;
					int num39 = num17;
					int num40 = num38;
					uint num41 = (uint)(((long)((ulong)(num39 switch
					{
						0 => 0, 
						-1 => -num40, 
						_ => num40 / num39, 
					} * 1717986919L) >> 34 << 34) >> 34) & 0xFFFFFFFFL);
					int num42 = num9;
					int num43 = num17;
					int num44 = num42;
					int num45 = num33 - ((int)num37 - ((int)num41 + (int)((ulong)(num43 switch
					{
						0 => 0, 
						-1 => -num44, 
						_ => num44 / num43, 
					} * 1717986919L) >> 63)) * 10) * num17;
					num8 += -8L;
					num9 = num45;
					num10 = num32;
					num11 = num31;
					num12 = num30;
					num13 = num29;
				}
			}
			float num46 = NativeImports.powf(10f, _decimalPlaces);
			int num47;
			if ((float)Math.Floor(number) == float.PositiveInfinity)
			{
				num47 = int.MinValue;
			}
			else
			{
				float num48 = (float)Math.Floor(number);
				num47 = ((num48 == num48) ? ((!(num48 < 2.1474836E+09f)) ? int.MaxValue : ((num48 > -2.1474836E+09f) ? ((int)num48) : int.MinValue)) : 0);
			}
			float num49 = (number - (float)num47) * num46;
			double num53;
			if (!(num49 >= 0f))
			{
				double num50 = Math.Truncate(num49);
				if ((((double)num49 != num50) ? ((double)num49 - num50) : (((double)num49 == 0.0) ? ((double)num49) : ((!((double)num49 < 0.0)) ? 0.0 : -0.0))) == -0.5)
				{
					double num51 = num50 + -1.0;
					double num52 = num50;
					num53 = (((((num52 != num52) ? 0L : ((!(num52 < 9.223372036854776E+18)) ? long.MaxValue : ((num52 > -9.223372036854776E+18) ? ((long)num52) : long.MinValue))) & 1L) != 0L) ? num51 : num50);
				}
				else
				{
					num53 = Math.Ceiling((double)num49 + -0.5);
				}
			}
			else
			{
				double num54 = Math.Truncate(num49);
				if ((((double)num49 != num54) ? ((double)num49 - num54) : (((double)num49 == 0.0) ? ((double)num49) : ((!((double)num49 < 0.0)) ? 0.0 : -0.0))) == 0.5)
				{
					double num55 = num54 + 1.0;
					double num56 = num54;
					num53 = (((((num56 != num56) ? 0L : ((!(num56 < 9.223372036854776E+18)) ? long.MaxValue : ((num56 > -9.223372036854776E+18) ? ((long)num56) : long.MinValue))) & 1L) != 0L) ? num55 : num54);
				}
				else
				{
					num53 = Math.Floor((double)num49 + 0.5);
				}
			}
			GameObject decimalSeparator = _decimalSeparator;
			int num57;
			if (num53 == double.PositiveInfinity)
			{
				num57 = int.MinValue;
			}
			else
			{
				double num58 = num53;
				num57 = ((num58 == num58) ? ((!(num58 < 2147483648.0)) ? int.MaxValue : ((num58 > -2147483648.0) ? ((int)num58) : int.MinValue)) : 0);
			}
			decimalSeparator.SetActive(num57 > 0);
			int num59 = _decimalUnits.Length;
			int self2;
			if (num53 == double.PositiveInfinity)
			{
				self2 = int.MinValue;
			}
			else
			{
				double num60 = num53;
				self2 = ((num60 == num60) ? ((!(num60 < 2147483648.0)) ? int.MaxValue : ((num60 > -2147483648.0) ? ((int)num60) : int.MinValue)) : 0);
			}
			int digitsSize2 = self2.GetDigitsSize();
			if (num59 >= 1)
			{
				int num61 = num59 + -1;
				int num62 = num59 + -1;
				int num63;
				if (num53 == double.PositiveInfinity)
				{
					num63 = int.MinValue;
				}
				else
				{
					double num64 = num53;
					num63 = ((num64 == num64) ? ((!(num64 < 2147483648.0)) ? int.MaxValue : ((num64 > -2147483648.0) ? ((int)num64) : int.MinValue)) : 0);
				}
				long num65 = (long)(((ulong)(uint)num59 << 3) + 24L);
				int num66 = num63;
				sbyte b = 0;
				uint num67 = (uint)num62;
				uint num68 = (uint)num61;
				int num69 = 0;
				long num70 = 0L;
				while (true)
				{
					int num74;
					if (num70 != 0L)
					{
						float num71 = NativeImports.powf(10f, num69);
						int num72;
						if (num71 == float.PositiveInfinity)
						{
							num72 = int.MinValue;
						}
						else
						{
							float num73 = num71;
							num72 = ((num73 == num73) ? ((!(num73 < 2.1474836E+09f)) ? int.MaxValue : ((num73 > -2.1474836E+09f) ? ((int)num73) : int.MinValue)) : 0);
						}
						num74 = num72;
					}
					else
					{
						num74 = 1;
					}
					WorldSpriteNumberUnit[] decimalUnits = _decimalUnits;
					if (num68 >= (uint)decimalUnits.Length)
					{
						throw new IndexOutOfRangeException();
					}
					WorldSpriteNumberUnit worldSpriteNumberUnit2 = decimalUnits[num67];
					if (worldSpriteNumberUnit2 is null)
					{
						throw new NullReferenceException();
					}
					byte b2 = (byte)b;
					int num75 = num66;
					int num76 = num74;
					int num77 = num75;
					uint num78 = num76 switch
					{
						0 => 0u, 
						-1 => (uint)(-num77), 
						_ => (uint)(num77 / num76), 
					};
					int num79 = num66;
					int num80 = num74;
					int num81 = num79;
					uint num82 = (uint)(((long)((ulong)(num80 switch
					{
						0 => 0, 
						-1 => -num81, 
						_ => num81 / num80, 
					} * 1717986919L) >> 34 << 34) >> 34) & 0xFFFFFFFFL);
					int num83 = num66;
					int num84 = num74;
					int num85 = num83;
					worldSpriteNumberUnit2.SetActive((byte)(sbyte)((byte)(sbyte)(b2 | (byte)((((int)num78 - ((int)num82 + (int)((ulong)(num84 switch
					{
						0 => 0, 
						-1 => -num85, 
						_ => num85 / num84, 
					} * 1717986919L) >> 63)) * 10 > 0) ? 1 : 0) & 1)) & (byte)(((num70 < digitsSize2) ? 1 : 0) & 1)) != 0);
					int num86 = num66;
					int num87 = num74;
					int num88 = num86;
					uint num89 = num87 switch
					{
						0 => 0u, 
						-1 => (uint)(-num88), 
						_ => (uint)(num88 / num87), 
					};
					int num90 = num66;
					int num91 = num74;
					int num92 = num90;
					uint num93 = (uint)(((long)((ulong)(num91 switch
					{
						0 => 0, 
						-1 => -num92, 
						_ => num92 / num91, 
					} * 1717986919L) >> 34 << 34) >> 34) & 0xFFFFFFFFL);
					int num94 = num66;
					int num95 = num74;
					int num96 = num94;
					worldSpriteNumberUnit2.SetSprite(GetSprite((int)num89 - ((int)num93 + (int)((ulong)(num95 switch
					{
						0 => 0, 
						-1 => -num96, 
						_ => num96 / num95, 
					} * 1717986919L) >> 63)) * 10));
					if (num65 + -8L == 24L)
					{
						break;
					}
					long num97 = num70 + 1L;
					int num98 = num69 + 1;
					uint num99 = num68 + uint.MaxValue;
					uint num100 = num67 + uint.MaxValue;
					byte b3 = (byte)b;
					int num101 = num66;
					int num102 = num74;
					int num103 = num101;
					uint num104 = num102 switch
					{
						0 => 0u, 
						-1 => (uint)(-num103), 
						_ => (uint)(num103 / num102), 
					};
					int num105 = num66;
					int num106 = num74;
					int num107 = num105;
					uint num108 = (uint)(((long)((ulong)(num106 switch
					{
						0 => 0, 
						-1 => -num107, 
						_ => num107 / num106, 
					} * 1717986919L) >> 34 << 34) >> 34) & 0xFFFFFFFFL);
					int num109 = num66;
					int num110 = num74;
					int num111 = num109;
					sbyte b4 = (sbyte)(b3 | (byte)((((int)num104 - ((int)num108 + (int)((ulong)(num110 switch
					{
						0 => 0, 
						-1 => -num111, 
						_ => num111 / num110, 
					} * 1717986919L) >> 63)) * 10 > 0) ? 1 : 0) & 1));
					int num112 = num66;
					int num113 = num66;
					int num114 = num74;
					int num115 = num113;
					uint num116 = num114 switch
					{
						0 => 0u, 
						-1 => (uint)(-num115), 
						_ => (uint)(num115 / num114), 
					};
					int num117 = num66;
					int num118 = num74;
					int num119 = num117;
					uint num120 = (uint)(((long)((ulong)(num118 switch
					{
						0 => 0, 
						-1 => -num119, 
						_ => num119 / num118, 
					} * 1717986919L) >> 34 << 34) >> 34) & 0xFFFFFFFFL);
					int num121 = num66;
					int num122 = num74;
					int num123 = num121;
					int num124 = num112 - ((int)num116 - ((int)num120 + (int)((ulong)(num122 switch
					{
						0 => 0, 
						-1 => -num123, 
						_ => num123 / num122, 
					} * 1717986919L) >> 63)) * 10) * num74;
					num65 += -8L;
					num66 = num124;
					b = b4;
					num67 = num100;
					num68 = num99;
					num69 = num98;
					num70 = num97;
				}
				_horizontalLayoutGroup.Layout();
			}
			else
			{
				_horizontalLayoutGroup.Layout();
			}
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
