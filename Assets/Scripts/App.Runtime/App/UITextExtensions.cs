using System;
using System.Runtime.CompilerServices;
using App.Runtime.Color;
using Cysharp.Text;
using Fwk.UI;
using UnityEngine;

namespace App
{
	public static class UITextExtensions
	{
		public static void SetZeroFillNumber(this UIText uiText, int number, int digit, Color? fillZeroColor = null, float? fillZeroAlpha = null, string? prefix = null, string? suffix = null)
		{
			Utf8ValueStringBuilder utf8ValueStringBuilder = default;
			utf8ValueStringBuilder = ZString.CreateUtf8StringBuilder();
			try
			{
				if (prefix != null)
				{
					RuntimeHelpers.RunClassConstructor(typeof(Utf8ValueStringBuilder).TypeHandle);
					ref char rawStringData = ref global::System.Runtime.InteropServices.MemoryMarshal.GetReference(global::System.MemoryExtensions.AsSpan(prefix));
					int length = prefix.Length;
					RuntimeHelpers.RunClassConstructor(typeof(Utf8ValueStringBuilder).TypeHandle);
					utf8ValueStringBuilder.Append(global::System.Runtime.InteropServices.MemoryMarshal.CreateReadOnlySpan<char>(ref rawStringData, length));
				}
				Color? color;
				if (!fillZeroColor.HasValue)
				{
					color = fillZeroColor;
				}
				else
				{
					color = fillZeroColor;
					string arg = ColorUtility.ToHtmlStringRGB(ILSpyHelper_AsRefReadOnly(color.Value));
					RuntimeHelpers.RunClassConstructor(typeof(Utf8ValueStringBuilder).TypeHandle);
					utf8ValueStringBuilder.AppendFormat("<color=#{0}>", arg);
				}
				float? num;
				if (!fillZeroAlpha.HasValue)
				{
					num = fillZeroAlpha;
				}
				else
				{
					num = fillZeroAlpha;
					float num2 = num.Value * 255f;
					float num6;
					if (!(num2 >= 0f))
					{
						double num3 = Math.Truncate(num2);
						if ((((double)num2 != num3) ? ((double)num2 - num3) : (((double)num2 == 0.0) ? ((double)num2) : ((!((double)num2 < 0.0)) ? 0.0 : -0.0))) == -0.5)
						{
							float num4 = (float)num3 + -1f;
							double num5 = num3;
							num6 = (((((num5 != num5) ? 0L : ((!(num5 < 9.223372036854776E+18)) ? long.MaxValue : ((num5 > -9.223372036854776E+18) ? ((long)num5) : long.MinValue))) & 1L) != 0L) ? num4 : ((float)num3));
						}
						else
						{
							num6 = (float)Math.Ceiling(num2 + -0.5f);
						}
					}
					else
					{
						double num7 = Math.Truncate(num2);
						if ((((double)num2 != num7) ? ((double)num2 - num7) : (((double)num2 == 0.0) ? ((double)num2) : ((!((double)num2 < 0.0)) ? 0.0 : -0.0))) == 0.5)
						{
							float num8 = (float)num7 + 1f;
							double num9 = num7;
							num6 = (((((num9 != num9) ? 0L : ((!(num9 < 9.223372036854776E+18)) ? long.MaxValue : ((num9 > -9.223372036854776E+18) ? ((long)num9) : long.MinValue))) & 1L) != 0L) ? num8 : ((float)num7));
						}
						else
						{
							num6 = (float)Math.Floor(num2 + 0.5f);
						}
					}
					int num10;
					if (num6 == float.PositiveInfinity)
					{
						num10 = int.MinValue;
					}
					else
					{
						float num11 = num6;
						num10 = ((num11 == num11) ? ((!(num11 < 2.1474836E+09f)) ? int.MaxValue : ((num11 > -2.1474836E+09f) ? ((int)num11) : int.MinValue)) : 0);
					}
					string text = "<alpha=#" + Convert.ToString(num10, 16) + ">";
					RuntimeHelpers.RunClassConstructor(typeof(Utf8ValueStringBuilder).TypeHandle);
					ReadOnlySpan<char> value = ((text != null) ? global::System.Runtime.InteropServices.MemoryMarshal.CreateReadOnlySpan<char>(ref global::System.Runtime.InteropServices.MemoryMarshal.GetReference(global::System.MemoryExtensions.AsSpan(text)), text.Length) : default(ReadOnlySpan<char>));
					RuntimeHelpers.RunClassConstructor(typeof(Utf8ValueStringBuilder).TypeHandle);
					utf8ValueStringBuilder.Append(value);
				}
				int digitsSize = number.GetDigitsSize();
				if (digit - digitsSize >= 1)
				{
					int num12 = digit - digitsSize;
					while (true)
					{
						RuntimeHelpers.RunClassConstructor(typeof(Utf8ValueStringBuilder).TypeHandle);
						utf8ValueStringBuilder.Append(0);
						if (num12 == 1)
						{
							break;
						}
						num12 += -1;
					}
				}
				if (color.HasValue)
				{
					RuntimeHelpers.RunClassConstructor(typeof(Utf8ValueStringBuilder).TypeHandle);
					ref char rawStringData2 = ref global::System.Runtime.InteropServices.MemoryMarshal.GetReference(global::System.MemoryExtensions.AsSpan("</color>"));
					int length2 = "</color>".Length;
					RuntimeHelpers.RunClassConstructor(typeof(Utf8ValueStringBuilder).TypeHandle);
					utf8ValueStringBuilder.Append(global::System.Runtime.InteropServices.MemoryMarshal.CreateReadOnlySpan<char>(ref rawStringData2, length2));
				}
				if (num.HasValue)
				{
					Color color2 = uiText.TargetText.color;
					float num15;
					if (!(color2.a * 255f >= 0f))
					{
						if ((((double)(color2.a * 255f) != Math.Truncate(color2.a * 255f)) ? ((double)(color2.a * 255f) - Math.Truncate(color2.a * 255f)) : (((double)(color2.a * 255f) == 0.0) ? ((double)(color2.a * 255f)) : ((!((double)(color2.a * 255f) < 0.0)) ? 0.0 : -0.0))) == -0.5)
						{
							float num13 = -1f;
							double num14 = Math.Truncate(color2.a * 255f);
							num15 = (((((num14 != num14) ? 0L : ((!(num14 < 9.223372036854776E+18)) ? long.MaxValue : ((num14 > -9.223372036854776E+18) ? ((long)num14) : long.MinValue))) & 1L) != 0L) ? ((float)Math.Truncate(color2.a * 255f) + num13) : ((float)Math.Truncate(color2.a * 255f)));
						}
						else
						{
							num15 = (float)Math.Ceiling(color2.a * 255f + -0.5f);
						}
					}
					else if ((((double)(color2.a * 255f) != Math.Truncate(color2.a * 255f)) ? ((double)(color2.a * 255f) - Math.Truncate(color2.a * 255f)) : (((double)(color2.a * 255f) == 0.0) ? ((double)(color2.a * 255f)) : ((!((double)(color2.a * 255f) < 0.0)) ? 0.0 : -0.0))) == 0.5)
					{
						float num13 = 1f;
						double num16 = Math.Truncate(color2.a * 255f);
						num15 = (((((num16 != num16) ? 0L : ((!(num16 < 9.223372036854776E+18)) ? long.MaxValue : ((num16 > -9.223372036854776E+18) ? ((long)num16) : long.MinValue))) & 1L) != 0L) ? ((float)Math.Truncate(color2.a * 255f) + num13) : ((float)Math.Truncate(color2.a * 255f)));
					}
					else
					{
						num15 = (float)Math.Floor(color2.a * 255f + 0.5f);
					}
					int num17;
					if (num15 == float.PositiveInfinity)
					{
						num17 = int.MinValue;
					}
					else
					{
						float num18 = num15;
						num17 = ((num18 == num18) ? ((!(num18 < 2.1474836E+09f)) ? int.MaxValue : ((num18 > -2.1474836E+09f) ? ((int)num18) : int.MinValue)) : 0);
					}
					string text2 = "<alpha=#" + Convert.ToString(num17, 16) + ">";
					RuntimeHelpers.RunClassConstructor(typeof(Utf8ValueStringBuilder).TypeHandle);
					ReadOnlySpan<char> value2 = ((text2 != null) ? global::System.Runtime.InteropServices.MemoryMarshal.CreateReadOnlySpan<char>(ref global::System.Runtime.InteropServices.MemoryMarshal.GetReference(global::System.MemoryExtensions.AsSpan(text2)), text2.Length) : default(ReadOnlySpan<char>));
					RuntimeHelpers.RunClassConstructor(typeof(Utf8ValueStringBuilder).TypeHandle);
					utf8ValueStringBuilder.Append(value2);
				}
				RuntimeHelpers.RunClassConstructor(typeof(Utf8ValueStringBuilder).TypeHandle);
				utf8ValueStringBuilder.Append(number);
				if (suffix != null)
				{
					RuntimeHelpers.RunClassConstructor(typeof(Utf8ValueStringBuilder).TypeHandle);
					ref char rawStringData3 = ref global::System.Runtime.InteropServices.MemoryMarshal.GetReference(global::System.MemoryExtensions.AsSpan(suffix));
					int length3 = suffix.Length;
					RuntimeHelpers.RunClassConstructor(typeof(Utf8ValueStringBuilder).TypeHandle);
					utf8ValueStringBuilder.Append(global::System.Runtime.InteropServices.MemoryMarshal.CreateReadOnlySpan<char>(ref rawStringData3, length3));
				}
				RuntimeHelpers.RunClassConstructor(typeof(Utf8ValueStringBuilder).TypeHandle);
				uiText.SetText(utf8ValueStringBuilder.ToString());
			}
			finally
			{
				RuntimeHelpers.RunClassConstructor(typeof(Utf8ValueStringBuilder).TypeHandle);
				utf8ValueStringBuilder.Dispose();
			}
			static T ILSpyHelper_AsRefReadOnly<T>(T temp) => temp;
		}
	}
}
