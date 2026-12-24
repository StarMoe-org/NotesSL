using System;
using Cpp2CS;
using UnityEngine;

namespace Live2D.Cubism.Rendering.Masking
{
	internal sealed class CubismMaskTilePool
	{
		private struct LayoutContext
		{
			public int RenderTextureIndex;

			public int Channel;

			public int LayoutCount;

			public int LayoutContextIndex;
		}

		private readonly int ClippingMaskMaxCountOnDefault = 36;

		private readonly int ClippingMaskMaxCountOnMultiRenderTexture = 32;

		private LayoutContext[] _headOfChannels;

		private int Subdivisions { get; set; }

		private bool[] Slots { get; set; }

		private int RenderTextureCount { get; set; }

		private int UseClippingMaskMaxCount { get; set; }

		private int ColorChannelCount { get; set; }

		public int UsedMaskCount { get; set; }

		private LayoutContext[] LayoutContexts { get; set; }

		public CubismMaskTilePool(int subdivisions, int channels, int renderTextureCount = -1)
		{
			RenderTextureCount = renderTextureCount;
			ColorChannelCount = channels;
			if (renderTextureCount > 0)
			{
				Slots = new bool[(UseClippingMaskMaxCount = ((renderTextureCount != 1) ? (ClippingMaskMaxCountOnMultiRenderTexture * renderTextureCount) : ClippingMaskMaxCountOnDefault)) * channels];
				int num = UseClippingMaskMaxCount;
				int num2 = ColorChannelCount;
				UsedMaskCount = 0;
				LayoutContexts = new LayoutContext[num2 * num];
				LayoutContext[] array = LayoutContexts;
				long num3 = 0L;
				while (true)
				{
					int num4 = array.Length;
					if (num3 >= num4)
					{
						break;
					}
					if ((uint)num3 >= (uint)num4)
					{
						throw new IndexOutOfRangeException();
					}
					array[(nint)num3] = default;
					array = LayoutContexts;
					num3++;
				}
				_headOfChannels = new LayoutContext[0];
			}
			else
			{
				Subdivisions = subdivisions;
				int num5;
				int num6;
				if (subdivisions > 0)
				{
					num5 = subdivisions;
					num6 = channels;
				}
				else
				{
					Subdivisions = 1;
					Debug.LogError("`Subdivisions` must be at least 1. It will be automatically set to 1.");
					num5 = Subdivisions;
					num6 = ColorChannelCount;
				}
				float num7 = NativeImports.exp2f((float)num5 + (float)num5);
				int num8;
				if (num7 == float.PositiveInfinity)
				{
					num8 = int.MinValue;
				}
				else
				{
					float num9 = num7;
					num8 = ((num9 == num9) ? ((!(num9 < 2.1474836E+09f)) ? int.MaxValue : ((num9 > -2.1474836E+09f) ? ((int)num9) : int.MinValue)) : 0);
				}
				Slots = new bool[num8 * num6];
			}
		}

		public CubismMaskTile[] AcquireTiles(int count)
		{
			CubismMaskTile[] array = new CubismMaskTile[count];
			if (count >= 1)
			{
				bool[] array2 = Slots;
				long num = 0L;
				while (true)
				{
					int num2 = array2.Length;
					if (num2 >= 1)
					{
						int num3 = 0;
						long num4 = 0L;
						while (true)
						{
							if (num2 == num3)
							{
								throw new IndexOutOfRangeException();
							}
							if (!array2[(nint)num4])
							{
								break;
							}
							if ((num2 & ~((int)((uint)num2 >> 31 << 31) >> 31)) == num3 + 1)
							{
								goto IL_015a;
							}
							num4 = (uint)(num3 + 1);
							num3++;
						}
						CubismMaskTile cubismMaskTile = ToTile(num3);
						if ((uint)num >= (uint)array.Length)
						{
							throw new IndexOutOfRangeException();
						}
						array[(nint)num].Channel = cubismMaskTile.Channel;
						array[(nint)num].Column = cubismMaskTile.Column;
						array[(nint)num].Row = cubismMaskTile.Row;
						array[(nint)num].Size = cubismMaskTile.Size;
						array[(nint)num].Size = cubismMaskTile.Size;
						array[(nint)num].RenderTextureIndex = cubismMaskTile.RenderTextureIndex;
						array[(nint)num].HeadOfChannelsIndex = cubismMaskTile.HeadOfChannelsIndex;
						array[(nint)num].Index = cubismMaskTile.Index;
						array2 = Slots;
						array2[(nint)num4] = true;
						if (num + 1L == (uint)count)
						{
							break;
						}
						num++;
						continue;
					}
					Debug.LogError("The currently specified mask texture exceeds the number of masks that can be drawn.");
					array = null;
					break;
					IL_015a:
					Debug.LogError("The currently specified mask texture exceeds the number of masks that can be drawn.");
					array = null;
					break;
				}
			}
			return array;
		}

		public void ResetTiles()
		{
			_headOfChannels = new LayoutContext[0];
			int num = UseClippingMaskMaxCount;
			LayoutContexts = new LayoutContext[ColorChannelCount * num];
			bool[] array = Slots;
			int num2 = array.Length;
			if (num2 < 1)
			{
				return;
			}
			ulong num3 = (uint)num2;
			long num4 = (uint)(num2 & ~((int)((uint)num2 >> 31 << 31) >> 31));
			int num5 = 0;
			long num6 = (long)num3;
			while (true)
			{
				if (num6 == 0L)
				{
					throw new IndexOutOfRangeException();
				}
				array[num5] = false;
				if (num4 + -1L == 0L)
				{
					break;
				}
				num6 += -1L;
				num5++;
				num4 += -1L;
			}
		}

		private CubismMaskTile ToTile(int index)
		{
			int num172 = default;
			uint num171 = default;
			int num = RenderTextureCount;
			int num2;
			LayoutContext[] array;
			int num4;
			int num5;
			int num6;
			int num7;
			LayoutContext referenceHolder = default;
			ref LayoutContext reference = ref referenceHolder;
			int num32;
			int num60;
			float channel2;
			float column;
			float row;
			float size;
			int renderTextureIndex;
			int headOfChannelsIndex;
			int index2;
			if (num >= 1)
			{
				num2 = UsedMaskCount;
				int num3 = UseClippingMaskMaxCount;
				if (num2 <= num3)
				{
					array = LayoutContexts;
					if (array[index].LayoutCount > 0)
					{
						goto IL_148c;
					}
					LayoutContext[] headOfChannels = _headOfChannels;
					num4 = ColorChannelCount;
					num5 = headOfChannels.Length;
					if (num5 != 0 && num5 > 0)
					{
						int channel = headOfChannels[num5 + -1].Channel;
						if (channel < num4 + -1)
						{
							array[index].Channel = channel + 1;
							num6 = headOfChannels[num5 + -1].RenderTextureIndex;
							num7 = channel + 1;
						}
						else
						{
							array[index].Channel = 0;
							num6 = headOfChannels[num5 + -1].RenderTextureIndex + 1;
							num7 = 0;
						}
					}
					else
					{
						array[index].Channel = 0;
						num6 = 0;
						num7 = 0;
					}
					array[index].RenderTextureIndex = num6;
					array[index].LayoutContextIndex = 0;
					reference = ref array[index];
					int num8 = num7;
					int num9 = num + num2 + -1;
					int num10 = num;
					int num11 = num9;
					uint num12 = num10 switch
					{
						0 => 0u, 
						-1 => (uint)(-num11), 
						_ => (uint)(num11 / num10), 
					};
					int num13 = num + num2 + -1;
					int num14 = num;
					int num15 = num13;
					int num16 = num14 switch
					{
						0 => 0, 
						-1 => -num15, 
						_ => num15 / num14, 
					};
					int num17 = num4;
					int num18 = num16;
					int num25;
					if (num8 >= (int)num12 - num17 switch
					{
						0 => 0, 
						-1 => -num18, 
						_ => num18 / num17, 
					} * num4)
					{
						int num19 = num + num2 + -1;
						int num20 = num;
						int num21 = num19;
						int num22 = num20 switch
						{
							0 => 0, 
							-1 => -num21, 
							_ => num21 / num20, 
						};
						int num23 = num4;
						int num24 = num22;
						num25 = num23 switch
						{
							0 => 0, 
							-1 => -num24, 
							_ => num24 / num23, 
						};
					}
					else
					{
						int num26 = num + num2 + -1;
						int num27 = num;
						int num28 = num26;
						int num29 = num27 switch
						{
							0 => 0, 
							-1 => -num28, 
							_ => num28 / num27, 
						};
						int num30 = num4;
						int num31 = num29;
						num25 = num30 switch
						{
							0 => 0, 
							-1 => -num31, 
							_ => num31 / num30, 
						} + 1;
					}
					num32 = num25;
					int num33 = num2;
					int num34 = num2;
					int num35 = num;
					int num36 = num34;
					if (num33 - num35 switch
					{
						0 => 0, 
						-1 => -num36, 
						_ => num36 / num35, 
					} * num > 0)
					{
						int num37 = num7;
						int num38 = num + num2 + -1;
						int num39 = num;
						int num40 = num38;
						uint num41 = num39 switch
						{
							0 => 0u, 
							-1 => (uint)(-num40), 
							_ => (uint)(num40 / num39), 
						};
						int num42 = num + num2 + -1;
						int num43 = num;
						int num44 = num42;
						int num45 = num43 switch
						{
							0 => 0, 
							-1 => -num44, 
							_ => num44 / num43, 
						};
						int num46 = num4;
						int num47 = num45;
						uint num48 = num41 - (uint)(num46 switch
						{
							0 => 0, 
							-1 => -num47, 
							_ => num47 / num46, 
						} * num4);
						int num49 = num + num2 + -1;
						int num50 = num;
						int num51 = num49;
						int num52 = num50 switch
						{
							0 => 0, 
							-1 => -num51, 
							_ => num51 / num50, 
						};
						int num53 = num4;
						int num54 = num52;
						if (num37 == (int)num48 - (((num53 switch
						{
							0 => 0, 
							-1 => -num54, 
							_ => num54 / num53, 
						} < 1) ? 1 : 0) & 1))
						{
							int num55 = num6;
							int num56 = num2;
							int num57 = num2;
							int num58 = num;
							int num59 = num57;
							num60 = ((num55 < num56 - num58 switch
							{
								0 => 0, 
								-1 => -num59, 
								_ => num59 / num58, 
							} * num) ? 1 : 0);
							goto IL_0831;
						}
					}
					num60 = 1;
					goto IL_0831;
				}
				Debug.LogError($"Not supported mask count : {num2 - num3}\n[Details] render texture count : {RenderTextureCount}, mask count : {UsedMaskCount}");
				channel2 = 0f;
				column = 0f;
				row = 0f;
				size = 1f;
				renderTextureIndex = 0;
				headOfChannelsIndex = -1;
				index2 = 0;
			}
			else
			{
				int num61 = Subdivisions;
				float num62 = NativeImports.exp2f((float)(num61 + -1) + (float)(num61 + -1));
				float num63 = NativeImports.ldexpf(1f, num61 + -1);
				int num64 = index;
				int num65;
				if (num62 == float.PositiveInfinity)
				{
					num65 = int.MinValue;
				}
				else
				{
					float num66 = num62;
					num65 = ((num66 == num66) ? ((!(num66 < 2.1474836E+09f)) ? int.MaxValue : ((num66 > -2.1474836E+09f) ? ((int)num66) : int.MinValue)) : 0);
				}
				int num67 = num65;
				int num68 = num64;
				float num69 = num67 switch
				{
					0 => 0, 
					-1 => -num68, 
					_ => num68 / num67, 
				};
				int num70 = index;
				int num71;
				if (num62 == float.PositiveInfinity)
				{
					num71 = int.MinValue;
				}
				else
				{
					float num72 = num62;
					num71 = ((num72 == num72) ? ((!(num72 < 2.1474836E+09f)) ? int.MaxValue : ((num72 > -2.1474836E+09f) ? ((int)num72) : int.MinValue)) : 0);
				}
				int num73 = num71;
				int num74 = index;
				int num75;
				if (num62 == float.PositiveInfinity)
				{
					num75 = int.MinValue;
				}
				else
				{
					float num76 = num62;
					num75 = ((num76 == num76) ? ((!(num76 < 2.1474836E+09f)) ? int.MaxValue : ((num76 > -2.1474836E+09f) ? ((int)num76) : int.MinValue)) : 0);
				}
				int num77 = num75;
				int num78 = num74;
				int num79 = num70 - num73 * num77 switch
				{
					0 => 0, 
					-1 => -num78, 
					_ => num78 / num77, 
				};
				int num80;
				if (num63 == float.PositiveInfinity)
				{
					num80 = int.MinValue;
				}
				else
				{
					float num81 = num63;
					num80 = ((num81 == num81) ? ((!(num81 < 2.1474836E+09f)) ? int.MaxValue : ((num81 > -2.1474836E+09f) ? ((int)num81) : int.MinValue)) : 0);
				}
				int num82 = num80;
				int num83 = num79;
				float num84 = num82 switch
				{
					0 => 0, 
					-1 => -num83, 
					_ => num83 / num82, 
				};
				int num85 = index;
				int num86;
				if (num62 == float.PositiveInfinity)
				{
					num86 = int.MinValue;
				}
				else
				{
					float num87 = num62;
					num86 = ((num87 == num87) ? ((!(num87 < 2.1474836E+09f)) ? int.MaxValue : ((num87 > -2.1474836E+09f) ? ((int)num87) : int.MinValue)) : 0);
				}
				int num88 = num86;
				int num89 = index;
				int num90;
				if (num62 == float.PositiveInfinity)
				{
					num90 = int.MinValue;
				}
				else
				{
					float num91 = num62;
					num90 = ((num91 == num91) ? ((!(num91 < 2.1474836E+09f)) ? int.MaxValue : ((num91 > -2.1474836E+09f) ? ((int)num91) : int.MinValue)) : 0);
				}
				int num92 = num90;
				int num93 = num89;
				int num94 = num85 - num88 * num92 switch
				{
					0 => 0, 
					-1 => -num93, 
					_ => num93 / num92, 
				};
				int num95 = index;
				int num96;
				if (num62 == float.PositiveInfinity)
				{
					num96 = int.MinValue;
				}
				else
				{
					float num97 = num62;
					num96 = ((num97 == num97) ? ((!(num97 < 2.1474836E+09f)) ? int.MaxValue : ((num97 > -2.1474836E+09f) ? ((int)num97) : int.MinValue)) : 0);
				}
				int num98 = num96;
				int num99 = index;
				int num100;
				if (num62 == float.PositiveInfinity)
				{
					num100 = int.MinValue;
				}
				else
				{
					float num101 = num62;
					num100 = ((num101 == num101) ? ((!(num101 < 2.1474836E+09f)) ? int.MaxValue : ((num101 > -2.1474836E+09f) ? ((int)num101) : int.MinValue)) : 0);
				}
				int num102 = num100;
				int num103 = num99;
				int num104 = num95 - num98 * num102 switch
				{
					0 => 0, 
					-1 => -num103, 
					_ => num103 / num102, 
				};
				int num105;
				if (num63 == float.PositiveInfinity)
				{
					num105 = int.MinValue;
				}
				else
				{
					float num106 = num63;
					num105 = ((num106 == num106) ? ((!(num106 < 2.1474836E+09f)) ? int.MaxValue : ((num106 > -2.1474836E+09f) ? ((int)num106) : int.MinValue)) : 0);
				}
				int num107 = num105;
				int num108 = num104;
				uint num109 = num107 switch
				{
					0 => 0u, 
					-1 => (uint)(-num108), 
					_ => (uint)(num108 / num107), 
				};
				int num110;
				if (num63 == float.PositiveInfinity)
				{
					num110 = int.MinValue;
				}
				else
				{
					float num111 = num63;
					num110 = ((num111 == num111) ? ((!(num111 < 2.1474836E+09f)) ? int.MaxValue : ((num111 > -2.1474836E+09f) ? ((int)num111) : int.MinValue)) : 0);
				}
				float num112 = num94 - (int)num109 * num110;
				int num113;
				if (num63 == float.PositiveInfinity)
				{
					num113 = int.MinValue;
				}
				else
				{
					float num114 = num63;
					num113 = ((num114 == num114) ? ((!(num114 < 2.1474836E+09f)) ? int.MaxValue : ((num114 > -2.1474836E+09f) ? ((int)num114) : int.MinValue)) : 0);
				}
				float num115 = 1f / (float)num113;
				headOfChannelsIndex = -1;
				renderTextureIndex = -1;
				size = num115;
				row = num112;
				column = num84;
				channel2 = num69;
				index2 = index;
			}
			goto IL_207f;
			IL_0831:
			reference.LayoutCount = num32 - (((num60 == 0) ? 1 : 0) & 1);
			int num116 = num7;
			int num117 = num + num2 + -1;
			int num118 = num;
			int num119 = num117;
			uint num120 = num118 switch
			{
				0 => 0u, 
				-1 => (uint)(-num119), 
				_ => (uint)(num119 / num118), 
			};
			int num121 = num + num2 + -1;
			int num122 = num;
			int num123 = num121;
			int num124 = num122 switch
			{
				0 => 0, 
				-1 => -num123, 
				_ => num123 / num122, 
			};
			int num125 = num4;
			int num126 = num124;
			int num133;
			if (num116 >= (int)num120 - num125 switch
			{
				0 => 0, 
				-1 => -num126, 
				_ => num126 / num125, 
			} * num4)
			{
				int num127 = num + num2 + -1;
				int num128 = num;
				int num129 = num127;
				int num130 = num128 switch
				{
					0 => 0, 
					-1 => -num129, 
					_ => num129 / num128, 
				};
				int num131 = num4;
				int num132 = num130;
				num133 = num131 switch
				{
					0 => 0, 
					-1 => -num132, 
					_ => num132 / num131, 
				};
			}
			else
			{
				int num134 = num + num2 + -1;
				int num135 = num;
				int num136 = num134;
				int num137 = num135 switch
				{
					0 => 0, 
					-1 => -num136, 
					_ => num136 / num135, 
				};
				int num138 = num4;
				int num139 = num137;
				num133 = num138 switch
				{
					0 => 0, 
					-1 => -num139, 
					_ => num139 / num138, 
				} + 1;
			}
			int num140 = num133;
			int num141 = num2;
			int num142 = num2;
			int num143 = num;
			int num144 = num142;
			int num168;
			if (num141 - num143 switch
			{
				0 => 0, 
				-1 => -num144, 
				_ => num144 / num143, 
			} * num > 0)
			{
				int num145 = num7;
				int num146 = num + num2 + -1;
				int num147 = num;
				int num148 = num146;
				uint num149 = num147 switch
				{
					0 => 0u, 
					-1 => (uint)(-num148), 
					_ => (uint)(num148 / num147), 
				};
				int num150 = num + num2 + -1;
				int num151 = num;
				int num152 = num150;
				int num153 = num151 switch
				{
					0 => 0, 
					-1 => -num152, 
					_ => num152 / num151, 
				};
				int num154 = num4;
				int num155 = num153;
				uint num156 = num149 - (uint)(num154 switch
				{
					0 => 0, 
					-1 => -num155, 
					_ => num155 / num154, 
				} * num4);
				int num157 = num + num2 + -1;
				int num158 = num;
				int num159 = num157;
				int num160 = num158 switch
				{
					0 => 0, 
					-1 => -num159, 
					_ => num159 / num158, 
				};
				int num161 = num4;
				int num162 = num160;
				if (num145 == (int)num156 - (((num161 switch
				{
					0 => 0, 
					-1 => -num162, 
					_ => num162 / num161, 
				} < 1) ? 1 : 0) & 1))
				{
					int num163 = num6;
					int num164 = num2;
					int num165 = num2;
					int num166 = num;
					int num167 = num165;
					num168 = ((num163 < num164 - num166 switch
					{
						0 => 0, 
						-1 => -num167, 
						_ => num167 / num166, 
					} * num) ? 1 : 0);
					goto IL_0d6c;
				}
			}
			num168 = 1;
			goto IL_0d6c;
			IL_13c4:
			Array.Resize(ref _headOfChannels, num5 + 1);
			LayoutContext[] headOfChannels2 = _headOfChannels;
			if (headOfChannels2 == null)
			{
				throw new NullReferenceException();
			}
			LayoutContext[] array2 = LayoutContexts;
			if ((uint)index >= (uint)array2.Length)
			{
				throw new IndexOutOfRangeException();
			}
			int num169 = headOfChannels2.Length;
			if ((long)(uint)num169 == 0L)
			{
				throw new IndexOutOfRangeException();
			}
			headOfChannels2[num169 + -1] = array2[index];
			array = LayoutContexts;
			goto IL_148c;
			IL_207f:
			return new CubismMaskTile
			{
				Channel = channel2,
				Column = column,
				Row = row,
				Size = size,
				RenderTextureIndex = renderTextureIndex,
				HeadOfChannelsIndex = headOfChannelsIndex,
				Index = index2
			};
			IL_12bf:
			int num170 = (int)num171 - (((num172 == 0) ? 1 : 0) & 1);
			long num173 = 1L;
			int num174 = num170;
			int num175 = 1;
			while (true)
			{
				array[index + num175].LayoutCount = num174;
				array[index + num175].LayoutContextIndex = num175;
				num174 = array[index].LayoutCount;
				array[index + num175].RenderTextureIndex = num6;
				array[index + num175].Channel = num7;
				if (num173 + 1L >= num174)
				{
					break;
				}
				num175++;
				num173++;
			}
			goto IL_13c4;
			IL_0d6c:
			if (num140 - (((num168 == 0) ? 1 : 0) & 1) < 2)
			{
				goto IL_13c4;
			}
			int num176 = num7;
			int num177 = num + num2 + -1;
			int num178 = num;
			int num179 = num177;
			uint num180 = num178 switch
			{
				0 => 0u, 
				-1 => (uint)(-num179), 
				_ => (uint)(num179 / num178), 
			};
			int num181 = num + num2 + -1;
			int num182 = num;
			int num183 = num181;
			int num184 = num182 switch
			{
				0 => 0, 
				-1 => -num183, 
				_ => num183 / num182, 
			};
			int num185 = num4;
			int num186 = num184;
			int num193;
			if (num176 >= (int)num180 - num185 switch
			{
				0 => 0, 
				-1 => -num186, 
				_ => num186 / num185, 
			} * num4)
			{
				int num187 = num + num2 + -1;
				int num188 = num;
				int num189 = num187;
				int num190 = num188 switch
				{
					0 => 0, 
					-1 => -num189, 
					_ => num189 / num188, 
				};
				int num191 = num4;
				int num192 = num190;
				num193 = num191 switch
				{
					0 => 0, 
					-1 => -num192, 
					_ => num192 / num191, 
				};
			}
			else
			{
				int num194 = num + num2 + -1;
				int num195 = num;
				int num196 = num194;
				int num197 = num195 switch
				{
					0 => 0, 
					-1 => -num196, 
					_ => num196 / num195, 
				};
				int num198 = num4;
				int num199 = num197;
				num193 = num198 switch
				{
					0 => 0, 
					-1 => -num199, 
					_ => num199 / num198, 
				} + 1;
			}
			num171 = (uint)num193;
			int num200 = num2;
			int num201 = num2;
			int num202 = num;
			int num203 = num201;
			if (num200 - num202 switch
			{
				0 => 0, 
				-1 => -num203, 
				_ => num203 / num202, 
			} * num > 0)
			{
				int num204 = num7;
				int num205 = num + num2 + -1;
				int num206 = num;
				int num207 = num205;
				uint num208 = num206 switch
				{
					0 => 0u, 
					-1 => (uint)(-num207), 
					_ => (uint)(num207 / num206), 
				};
				int num209 = num + num2 + -1;
				int num210 = num;
				int num211 = num209;
				int num212 = num210 switch
				{
					0 => 0, 
					-1 => -num211, 
					_ => num211 / num210, 
				};
				int num213 = num4;
				int num214 = num212;
				uint num215 = num208 - (uint)(num213 switch
				{
					0 => 0, 
					-1 => -num214, 
					_ => num214 / num213, 
				} * num4);
				int num216 = num + num2 + -1;
				int num217 = num;
				int num218 = num216;
				int num219 = num217 switch
				{
					0 => 0, 
					-1 => -num218, 
					_ => num218 / num217, 
				};
				int num220 = num4;
				int num221 = num219;
				if (num204 == (int)num215 - (((num220 switch
				{
					0 => 0, 
					-1 => -num221, 
					_ => num221 / num220, 
				} < 1) ? 1 : 0) & 1))
				{
					int num222 = num6;
					int num223 = num2;
					int num224 = num2;
					int num225 = num;
					int num226 = num224;
					num172 = ((num222 < num223 - num225 switch
					{
						0 => 0, 
						-1 => -num226, 
						_ => num226 / num225, 
					} * num) ? 1 : 0);
					goto IL_12bf;
				}
			}
			num172 = 1;
			goto IL_12bf;
			IL_148c:
			int layoutCount = array[index].LayoutCount;
			if (layoutCount > 1)
			{
				int num227;
				if ((uint)layoutCount > 4u)
				{
					if (layoutCount > ((num == 1) ? 9 : 8))
					{
						Debug.LogError($"Not supported mask count : {UsedMaskCount - UseClippingMaskMaxCount}\n[Details] render texture count : {RenderTextureCount}, mask count : {UsedMaskCount}");
						channel2 = 0f;
						column = 0f;
						row = 0f;
						size = 1f;
						renderTextureIndex = 0;
						headOfChannelsIndex = 0;
						index2 = index;
						goto IL_207f;
					}
					int layoutContextIndex = array[index].LayoutContextIndex;
					int channel3 = array[index].Channel;
					renderTextureIndex = array[index].RenderTextureIndex;
					channel2 = channel3;
					column = (int)((ulong)(layoutContextIndex * 1431655766L) >> 32) + (int)((ulong)(layoutContextIndex * 1431655766L) >> 63);
					num227 = layoutContextIndex - ((int)((ulong)(layoutContextIndex * 1431655766L) >> 32) + (int)((ulong)(layoutContextIndex * 1431655766L) >> 63) + ((((int)(((ulong)(layoutContextIndex * 1431655766L) >> 32) & 0x7FFFFFFFL) + (int)((ulong)(layoutContextIndex * 1431655766L) >> 63)) & 0x7FFFFFFF) << 1));
					size = 1f / 3f;
				}
				else
				{
					int layoutContextIndex2 = array[index].LayoutContextIndex;
					int num228 = (int)((uint)((layoutContextIndex2 < 0) ? (layoutContextIndex2 + 1) : layoutContextIndex2) >> 1 << 1);
					int channel4 = array[index].Channel;
					renderTextureIndex = array[index].RenderTextureIndex;
					channel2 = channel4;
					column = num228 >> 1;
					num227 = layoutContextIndex2 - num228;
					size = 0.5f;
				}
				row = num227;
				headOfChannelsIndex = 0;
				index2 = index;
			}
			else
			{
				int channel5 = array[index].Channel;
				renderTextureIndex = array[index].RenderTextureIndex;
				channel2 = channel5;
				column = 0f;
				row = 0f;
				size = 1f;
				headOfChannelsIndex = 0;
				index2 = index;
			}
			goto IL_207f;
		}
	}
}
