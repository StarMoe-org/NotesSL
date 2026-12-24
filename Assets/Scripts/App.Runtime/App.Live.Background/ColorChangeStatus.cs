using System;
using App.Live.Data;
using UnityEngine;
using ZLinq;

namespace App.Live.Background
{
	public class ColorChangeStatus
	{
		private readonly LiveStageLightSetting _setting;

		public Color? OverrideColor;

		private float Duration;

		private float ElapsedTime;

		public bool IsFading;

		public Color[] DefaultColors => _setting.NormalLightColors;

		public Color[] ChorusColors => _setting.ChorusLightColors;

		public Color[] CurrentColors { get; private set; }

		public Color[] NextColors
		{
			get
			{
				if (CurrentLightColorStatus == StageLightColorStatusType.Chorus)
				{
					return ChorusColors;
				}
				return DefaultColors;
			}
		}

		public StageLightColorStatusType CurrentLightColorStatus { get; private set; }

		public float Progress
		{
			get
			{
				float duration = Duration;
				if (!(duration > Mathf.Epsilon))
				{
					return 1f;
				}
				return ElapsedTime / duration;
			}
		}

		public ColorChangeStatus(LiveStageLightSetting setting, float duration)
		{
			_setting = setting;
			CurrentColors = setting.NormalLightColors.AsValueEnumerable().ToArray();
			Duration = duration;
			ElapsedTime = 0f;
			IsFading = false;
		}

		public void SetOverrideColor(Color? color)
		{
			OverrideColor = color;
		}

		public void SetChangeColorMode(StageLightColorStatusType lightColorStatusType)
		{
			CurrentLightColorStatus = lightColorStatusType;
		}

		public void FadeStart(float duration)
		{
			Duration = duration;
			ElapsedTime = 0f;
			IsFading = true;
		}

		public unsafe void Update(float deltaTime)
		{
			//The blocks IL_00e2, IL_0104, IL_0114, IL_0118, IL_0142, IL_0150, IL_0165, IL_0181, IL_0194, IL_01b2, IL_01c7, IL_01de, IL_01e4, IL_0217, IL_02ae, IL_02b8, IL_02c9, IL_02d3, IL_02d9, IL_0314, IL_031e, IL_032f, IL_0339, IL_033f, IL_037a, IL_0384, IL_0395, IL_039f, IL_03a5, IL_03e0, IL_03ea, IL_03fb, IL_0405, IL_040b, IL_0446 are reachable both inside and outside the pinned region starting at IL_0091. ILSpy has duplicated these blocks in order to place them both within and outside the `fixed` statement.
			//The blocks IL_0165, IL_0181, IL_0194, IL_01b2, IL_01c7, IL_01de, IL_01e4, IL_0217, IL_02ae, IL_02b8, IL_02c9, IL_02d3, IL_02d9, IL_0314, IL_031e, IL_032f, IL_0339, IL_033f, IL_037a, IL_0384, IL_0395, IL_039f, IL_03a5, IL_03e0, IL_03ea, IL_03fb, IL_0405, IL_040b, IL_0446 are reachable both inside and outside the pinned region starting at IL_0114. ILSpy has duplicated these blocks in order to place them both within and outside the `fixed` statement.
			//The blocks IL_0165, IL_0181, IL_0194, IL_01b2, IL_01c7, IL_01de, IL_01e4, IL_0217, IL_02ae, IL_02b8, IL_02c9, IL_02d3, IL_02d9, IL_0314, IL_031e, IL_032f, IL_0339, IL_033f, IL_037a, IL_0384, IL_0395, IL_039f, IL_03a5, IL_03e0, IL_03ea, IL_03fb, IL_0405, IL_040b, IL_0446, IL_0461, IL_046d are reachable both inside and outside the pinned region starting at IL_0114. ILSpy has duplicated these blocks in order to place them both within and outside the `fixed` statement.
			float duration = Duration;
			float elapsedTime = ElapsedTime;
			ElapsedTime = elapsedTime + deltaTime;
			if (!(elapsedTime + deltaTime >= duration))
			{
				bool hasValue = ((Color?)OverrideColor).HasValue;
				Color[] array = CurrentColors;
				Color[] array2;
				nint num4;
				Color color3;
				Color referenceHolder = default;
				ref Color reference = ref referenceHolder;
				float r;
				float num5;
				float num6;
				Color reference2Holder = default;
				ref Color reference2 = ref reference2Holder;
				float g;
				float num7;
				float num8;
				Color reference3Holder = default;
				ref Color reference3 = ref reference3Holder;
				float b;
				float num9;
				float num10;
				Color reference4Holder = default;
				ref Color reference4 = ref reference4Holder;
				float a;
				float num11;
				float num12;
				int num;
				Color* ptr2;
				Color[] nextColors;
				int num2;
				Color* ptr4;
				long num3;
				if (array != null)
				{
					num = array.Length;
					fixed (Color* ptr = array)
					{
						ptr2 = ptr;
						nextColors = NextColors;
						if (nextColors != null)
						{
							num2 = nextColors.Length;
							array2 = nextColors;
							fixed (Color* ptr3 = array2)
							{
								ptr4 = ptr3;
								if (num < 1)
								{
									return;
								}
								num3 = 0L;
								while (true)
								{
									Color color;
									if (hasValue)
									{
										color = OverrideColor.Value;
									}
									else
									{
										if ((uint)num3 >= (uint)num2)
										{
											throw new IndexOutOfRangeException();
										}
										color = *(Color*)((byte*)ptr4 + (num3 & 0xFFFFFFFFFFFFFFFL) * 16L);
									}
									Color color2 = *(Color*)((byte*)ptr2 + (num3 & 0xFFFFFFFFFFFFFFFL) * 16L);
									float progress = Progress;
									num4 = (nint)((byte*)ptr2 + (num3 & 0xFFFFFFFFFFFFFFFL) * 16L);
									color3 = default;
									reference = ref color3;
									r = color2.r;
									num5 = color.r - color2.r;
									num6 = ((progress < 0f) ? 0f : ((!(progress > 1f)) ? progress : 1f));
									reference.r = r + num5 * num6;
									reference2 = ref color3;
									g = color2.g;
									num7 = color.g - color2.g;
									num8 = ((progress < 0f) ? 0f : ((!(progress > 1f)) ? progress : 1f));
									reference2.g = g + num7 * num8;
									reference3 = ref color3;
									b = color2.b;
									num9 = color.b - color2.b;
									num10 = ((progress < 0f) ? 0f : ((!(progress > 1f)) ? progress : 1f));
									reference3.b = b + num9 * num10;
									reference4 = ref color3;
									a = color2.a;
									num11 = color.a - color2.a;
									num12 = ((progress < 0f) ? 0f : ((!(progress > 1f)) ? progress : 1f));
									reference4.a = a + num11 * num12;
									*(Color*)num4 = color3;
									if ((uint)num == num3 + 1L)
									{
										break;
									}
									num3++;
								}
								return;
							}
						}
						num2 = 0;
						ptr4 = null;
						if (num < 1)
						{
							return;
						}
						num3 = 0L;
						while (true)
						{
							Color color;
							if (hasValue)
							{
								color = OverrideColor.Value;
							}
							else
							{
								if ((uint)num3 >= (uint)num2)
								{
									throw new IndexOutOfRangeException();
								}
								color = *(Color*)((byte*)ptr4 + (num3 & 0xFFFFFFFFFFFFFFFL) * 16L);
							}
							Color color2 = *(Color*)((byte*)ptr2 + (num3 & 0xFFFFFFFFFFFFFFFL) * 16L);
							float progress = Progress;
							num4 = (nint)((byte*)ptr2 + (num3 & 0xFFFFFFFFFFFFFFFL) * 16L);
							color3 = default;
							reference = ref color3;
							r = color2.r;
							num5 = color.r - color2.r;
							num6 = ((progress < 0f) ? 0f : ((!(progress > 1f)) ? progress : 1f));
							reference.r = r + num5 * num6;
							reference2 = ref color3;
							g = color2.g;
							num7 = color.g - color2.g;
							num8 = ((progress < 0f) ? 0f : ((!(progress > 1f)) ? progress : 1f));
							reference2.g = g + num7 * num8;
							reference3 = ref color3;
							b = color2.b;
							num9 = color.b - color2.b;
							num10 = ((progress < 0f) ? 0f : ((!(progress > 1f)) ? progress : 1f));
							reference3.b = b + num9 * num10;
							reference4 = ref color3;
							a = color2.a;
							num11 = color.a - color2.a;
							num12 = ((progress < 0f) ? 0f : ((!(progress > 1f)) ? progress : 1f));
							reference4.a = a + num11 * num12;
							*(Color*)num4 = color3;
							if ((uint)num == num3 + 1L)
							{
								break;
							}
							num3++;
						}
						return;
					}
				}
				num = 0;
				ptr2 = null;
				nextColors = NextColors;
				if (nextColors != null)
				{
					num2 = nextColors.Length;
					array2 = nextColors;
					fixed (Color* ptr3 = array2)
					{
						ptr4 = ptr3;
						if (num < 1)
						{
							return;
						}
						num3 = 0L;
						while (true)
						{
							Color color;
							if (hasValue)
							{
								color = OverrideColor.Value;
							}
							else
							{
								if ((uint)num3 >= (uint)num2)
								{
									throw new IndexOutOfRangeException();
								}
								color = *(Color*)((byte*)ptr4 + (num3 & 0xFFFFFFFFFFFFFFFL) * 16L);
							}
							Color color2 = *(Color*)((byte*)ptr2 + (num3 & 0xFFFFFFFFFFFFFFFL) * 16L);
							float progress = Progress;
							num4 = (nint)((byte*)ptr2 + (num3 & 0xFFFFFFFFFFFFFFFL) * 16L);
							color3 = default;
							reference = ref color3;
							r = color2.r;
							num5 = color.r - color2.r;
							num6 = ((progress < 0f) ? 0f : ((!(progress > 1f)) ? progress : 1f));
							reference.r = r + num5 * num6;
							reference2 = ref color3;
							g = color2.g;
							num7 = color.g - color2.g;
							num8 = ((progress < 0f) ? 0f : ((!(progress > 1f)) ? progress : 1f));
							reference2.g = g + num7 * num8;
							reference3 = ref color3;
							b = color2.b;
							num9 = color.b - color2.b;
							num10 = ((progress < 0f) ? 0f : ((!(progress > 1f)) ? progress : 1f));
							reference3.b = b + num9 * num10;
							reference4 = ref color3;
							a = color2.a;
							num11 = color.a - color2.a;
							num12 = ((progress < 0f) ? 0f : ((!(progress > 1f)) ? progress : 1f));
							reference4.a = a + num11 * num12;
							*(Color*)num4 = color3;
							if ((uint)num == num3 + 1L)
							{
								break;
							}
							num3++;
						}
						return;
					}
				}
				num2 = 0;
				ptr4 = null;
				if (num < 1)
				{
					return;
				}
				num3 = 0L;
				while (true)
				{
					Color color;
					if (hasValue)
					{
						color = OverrideColor.Value;
					}
					else
					{
						if ((uint)num3 >= (uint)num2)
						{
							throw new IndexOutOfRangeException();
						}
						color = *(Color*)((byte*)ptr4 + (num3 & 0xFFFFFFFFFFFFFFFL) * 16L);
					}
					Color color2 = *(Color*)((byte*)ptr2 + (num3 & 0xFFFFFFFFFFFFFFFL) * 16L);
					float progress = Progress;
					num4 = (nint)((byte*)ptr2 + (num3 & 0xFFFFFFFFFFFFFFFL) * 16L);
					color3 = default;
					reference = ref color3;
					r = color2.r;
					num5 = color.r - color2.r;
					num6 = ((progress < 0f) ? 0f : ((!(progress > 1f)) ? progress : 1f));
					reference.r = r + num5 * num6;
					reference2 = ref color3;
					g = color2.g;
					num7 = color.g - color2.g;
					num8 = ((progress < 0f) ? 0f : ((!(progress > 1f)) ? progress : 1f));
					reference2.g = g + num7 * num8;
					reference3 = ref color3;
					b = color2.b;
					num9 = color.b - color2.b;
					num10 = ((progress < 0f) ? 0f : ((!(progress > 1f)) ? progress : 1f));
					reference3.b = b + num9 * num10;
					reference4 = ref color3;
					a = color2.a;
					num11 = color.a - color2.a;
					num12 = ((progress < 0f) ? 0f : ((!(progress > 1f)) ? progress : 1f));
					reference4.a = a + num11 * num12;
					*(Color*)num4 = color3;
					if ((uint)num == num3 + 1L)
					{
						break;
					}
					num3++;
				}
			}
			else
			{
				IsFading = false;
				Clear();
			}
		}

		public ReadOnlySpan<Color> GetCurrentColors(StageLightSpotType spotType)
		{
			(int, int) range = spotType.GetRange();
			Color[] array = CurrentColors;
			Span<Color> span;
			if (array != null)
			{
				int num = array.Length;
				if ((uint)num < (uint)range.Item1 || (uint)(num - range.Item1) < (uint)range.Item2)
				{
					throw new global::System.ArgumentOutOfRangeException();
					throw null;
				}
				span = new Span<Color>(array, range.Item1, range.Item2);
			}
			else
			{
				if ((range.Item2 | range.Item1) != 0)
				{
					throw new global::System.ArgumentOutOfRangeException();
					throw null;
				}
				span = default;
			}
			return span;
		}

		public void SetAlpha(float alpha)
		{
			Color[] array = CurrentColors;
			if (array == null)
			{
				return;
			}
			int num = array.Length;
			if (num < 1)
			{
				return;
			}
			long num2 = 0L;
			int num3 = 3;
			long num4 = 1L;
			long num5 = 2L;
			long num6 = 3L;
			long num7 = (long)((((ulong)((long)(uint)num + 3L) >> 2) & 0x7FFFFFFFL) << 2);
			while (true)
			{
				if (((((ulong)((uint)num + -1L) < (ulong)num2) ? 0L : (-1L)) & 1L) != 0L)
				{
					array[(nint)(num3 + -3L)].a = alpha;
				}
				if (((((ulong)((uint)num + -1L) < (ulong)num4) ? 0L : (-1L)) & 1L) != 0L)
				{
					array[(nint)(num3 + -2L)].a = alpha;
				}
				if (((((ulong)((uint)num + -1L) < (ulong)num5) ? 0L : (-1L)) & 1L) != 0L)
				{
					array[(nint)(num3 + -1L)].a = alpha;
				}
				if (((((ulong)((uint)num + -1L) < (ulong)num6) ? 0L : (-1L)) & 1L) != 0L)
				{
					array[num3].a = alpha;
				}
				if (num7 == 4L)
				{
					break;
				}
				num2 += 4L;
				num3 += 4;
				num4 += 4L;
				num5 += 4L;
				num6 += 4L;
				num7 += -4L;
			}
		}

		public void Clear()
		{
			Duration = 0f;
			ElapsedTime = 0f;
		}
	}
}
