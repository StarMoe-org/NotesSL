using System;

public static class NumberToCharArrayExtensions
{
	private static readonly char[] s_digitPairs = CreateDigitPairs();

	public static int GetDigitsSize(this int self)
	{
		if ((uint)((self < 0) ? (-self) : self) >= 10u)
		{
			if ((uint)((self < 0) ? (-self) : self) >= 100u)
			{
				if ((uint)((self < 0) ? (-self) : self) >= 1000u)
				{
					if ((uint)((self < 0) ? (-self) : self) >> 4 >= 625)
					{
						if ((uint)((self < 0) ? (-self) : self) >> 5 >= 3125)
						{
							if ((uint)((self < 0) ? (-self) : self) >= 1000000u)
							{
								if ((uint)((self < 0) ? (-self) : self) >= 10000000u)
								{
									if ((uint)((self < 0) ? (-self) : self) >= 100000000u)
									{
										return ((uint)((self < 0) ? (-self) : self) > 999999999u) ? 10 : 9;
									}
									return 8;
								}
								return 7;
							}
							return 6;
						}
						return 5;
					}
					return 4;
				}
				return 3;
			}
			return 2;
		}
		return 1;
	}

	private static char[] CreateDigitPairs()
	{
		char[] array = new char[200];
		int num = array.Length;
		long num2 = 0L;
		int num3 = 1;
		int num4 = 0;
		short num5 = 0;
		while (true)
		{
			if ((uint)(num2 * 2L) >= (uint)num)
			{
				throw new IndexOutOfRangeException();
			}
			array[(nint)(num3 + -1L)] = (char)((ushort)(((ulong)((long)(uint)num4 * 3435973837L) >> 35) & 0xFFFFL) | (ushort)0x30);
			if ((uint)(num2 * 2L + 1L) >= (uint)num)
			{
				throw new IndexOutOfRangeException();
			}
			array[num3] = (char)((ushort)((ushort)num5 - (ushort)((ushort)(((ulong)((long)(uint)num4 * 3435973837L) >> 35) & 0xFFFFL) * (ushort)10)) | (ushort)0x30);
			if (num2 + 1L == 100L)
			{
				break;
			}
			num2++;
			num3 += 2;
			num4++;
			num5 = (short)((ushort)num5 + (ushort)1);
		}
		return array;
	}

	public static int ToCharsNonAlloc(this int self, char[] output, int start = 0)
	{
		int num;
		long num2;
		if ((uint)self >> 31 << 31 == 0)
		{
			num = start;
			num2 = (uint)start;
		}
		else
		{
			output[start] = '-';
			num = start + 1;
			num2 = (uint)(start + 1);
		}
		int digitsSize = self.GetDigitsSize();
		ushort num66;
		long num77;
		int num78;
		if ((uint)((self < 0) ? (-self) : self) >= 100u)
		{
			ulong num3 = (uint)((self < 0) ? (-self) : self);
			int num4 = digitsSize + num + -2;
			ulong num5 = (uint)(digitsSize + num + -2);
			int num6 = digitsSize + -1;
			long num7 = (long)num5;
			int num8 = num4;
			long num9 = (long)num3;
			while (true)
			{
				char[] array = s_digitPairs;
				int num10 = array.Length;
				uint num11 = 1u;
				uint num12 = (uint)(num9 & 0x7FFFFFFFL);
				ulong num13 = (ulong)num9 >> 2;
				ulong num14 = 2951479051793528259uL;
				ulong num15 = num13;
				ulong num16 = num15 & 0xFFFFFFFFL;
				ulong num17 = num15 >> 32;
				ulong num18 = num14 & 0xFFFFFFFFL;
				ulong num19 = num14 >> 32;
				ulong num20 = num16 * num18;
				ulong num21 = num17 * num18;
				ulong num22 = num16 * num19;
				if ((uint)((int)num11 | ((((int)num12 - (((int)((num17 * num19 + (num21 >> 32) + (num22 >> 32) + ((num20 >> 32) + (num21 & 0xFFFFFFFFL) + (num22 & 0xFFFFFFFFL) >> 32) >> 2) & 0x7FFFFFFFL) * 100) & 0x7FFFFFFF)) & 0x7FFFFFFF) << 1)) >= (uint)num10)
				{
					throw new IndexOutOfRangeException();
				}
				int num23 = output.Length;
				if ((uint)(num8 + 1) >= (uint)num23)
				{
					throw new IndexOutOfRangeException();
				}
				uint num24 = (uint)(num9 & 0x7FFFFFFFL);
				ulong num25 = (ulong)num9 >> 2;
				ulong num26 = 2951479051793528259uL;
				ulong num27 = num25;
				ulong num28 = num27 & 0xFFFFFFFFL;
				ulong num29 = num27 >> 32;
				ulong num30 = num26 & 0xFFFFFFFFL;
				ulong num31 = num26 >> 32;
				ulong num32 = num28 * num30;
				ulong num33 = num29 * num30;
				ulong num34 = num28 * num31;
				output[num8 + 1] = array[(nint)(((long)((ulong)(uint)(((int)num24 - (((int)((num29 * num31 + (num33 >> 32) + (num34 >> 32) + ((num32 >> 32) + (num33 & 0xFFFFFFFFL) + (num34 & 0xFFFFFFFFL) >> 32) >> 2) & 0x7FFFFFFFL) * 100) & 0x7FFFFFFF)) & 0x7FFFFFFF) << 2) >> 2) * 2L + 1L)];
				if ((uint)num8 >= (uint)num23)
				{
					throw new IndexOutOfRangeException();
				}
				uint num35 = (uint)(num9 & 0x7FFFFFFFL);
				ulong num36 = (ulong)num9 >> 2;
				ulong num37 = 2951479051793528259uL;
				ulong num38 = num36;
				ulong num39 = num38 & 0xFFFFFFFFL;
				ulong num40 = num38 >> 32;
				ulong num41 = num37 & 0xFFFFFFFFL;
				ulong num42 = num37 >> 32;
				ulong num43 = num39 * num41;
				ulong num44 = num40 * num41;
				ulong num45 = num39 * num42;
				output[(nint)num7] = array[(nint)(((long)((ulong)(uint)(((int)num35 - (((int)((num40 * num42 + (num44 >> 32) + (num45 >> 32) + ((num43 >> 32) + (num44 & 0xFFFFFFFFL) + (num45 & 0xFFFFFFFFL) >> 32) >> 2) & 0x7FFFFFFFL) * 100) & 0x7FFFFFFF)) & 0x7FFFFFFF) << 2) >> 2) * 2L)];
				if ((ulong)num9 >> 4 <= 624L)
				{
					break;
				}
				ulong num46 = (ulong)num9 >> 2;
				ulong num47 = 2951479051793528259uL;
				ulong num48 = num46;
				ulong num49 = num48 & 0xFFFFFFFFL;
				ulong num50 = num48 >> 32;
				ulong num51 = num47 & 0xFFFFFFFFL;
				ulong num52 = num47 >> 32;
				ulong num53 = num49 * num51;
				ulong num54 = num50 * num51;
				ulong num55 = num49 * num52;
				num9 = (long)(num50 * num52 + (num54 >> 32) + (num55 >> 32) + ((num53 >> 32) + (num54 & 0xFFFFFFFFL) + (num55 & 0xFFFFFFFFL) >> 32) >> 2);
				num7 = (uint)(num8 + -2);
				num8 += -2;
				num6 += -2;
			}
			if (num6 + -2 == 0)
			{
				ulong num56 = (ulong)num9 >> 2;
				ulong num57 = 2951479051793528259uL;
				ulong num58 = num56;
				ulong num59 = num58 & 0xFFFFFFFFL;
				ulong num60 = num58 >> 32;
				ulong num61 = num57 & 0xFFFFFFFFL;
				ulong num62 = num57 >> 32;
				ulong num63 = num59 * num61;
				ulong num64 = num60 * num61;
				ulong num65 = num59 * num62;
				num66 = (ushort)((num60 * num62 + (num64 >> 32) + (num65 >> 32) + ((num63 >> 32) + (num64 & 0xFFFFFFFFL) + (num65 & 0xFFFFFFFFL) >> 32) >> 2) & 0xFFFFL);
				goto IL_0a5c;
			}
			ulong num67 = (ulong)num9 >> 2;
			ulong num68 = 2951479051793528259uL;
			ulong num69 = num67;
			ulong num70 = num69 & 0xFFFFFFFFL;
			ulong num71 = num69 >> 32;
			ulong num72 = num68 & 0xFFFFFFFFL;
			ulong num73 = num68 >> 32;
			ulong num74 = num70 * num72;
			ulong num75 = num71 * num72;
			ulong num76 = num70 * num73;
			num77 = (long)(num71 * num73 + (num75 >> 32) + (num76 >> 32) + ((num74 >> 32) + (num75 & 0xFFFFFFFFL) + (num76 & 0xFFFFFFFFL) >> 32) >> 2);
			num78 = num6 + -2;
		}
		else
		{
			if (digitsSize + -1 == 0)
			{
				num66 = (ushort)(((self < 0) ? (-self) : self) & 0xFFFF);
				goto IL_0a5c;
			}
			ulong num79 = (uint)((self < 0) ? (-self) : self);
			num78 = digitsSize + -1;
			num77 = (long)num79;
		}
		long num80 = ((num77 & 0x7FFFFFFFL) << 2 >> 2) * 2L;
		char[] array2 = s_digitPairs;
		if ((uint)(1 | ((int)(num77 & 0x7FFFFFFFL) << 1)) >= (uint)array2.Length)
		{
			throw new IndexOutOfRangeException();
		}
		int num81 = output.Length;
		if ((uint)(num78 + num) >= (uint)num81)
		{
			throw new IndexOutOfRangeException();
		}
		output[num78 + num] = array2[(nint)(num80 + 1L)];
		if ((uint)(num78 + num + -1) >= (uint)num81)
		{
			throw new IndexOutOfRangeException();
		}
		char c = array2[(nint)num80];
		num2 = (uint)(num78 + num + -1);
		IL_0bf4:
		output[(nint)num2] = c;
		return digitsSize + (int)((uint)self >> 31);
		IL_0a5c:
		if ((uint)num >= (uint)output.Length)
		{
			throw new IndexOutOfRangeException();
		}
		c = (char)(num66 + (ushort)48);
		goto IL_0bf4;
	}
}
