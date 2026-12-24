using System;
using CriWare;
using UnityEngine;

namespace Fwk.Sound
{
	public static class SplitAcbLoader
	{
		public static (CriAtomExAcb acb, AcbMemoryContainer memory) Load(SplitAcbData data)
		{
			TextAsset[] chunks = data.Chunks;
			string cueSheetName;
			string text;
			if (chunks != null)
			{
				int num = chunks.Length;
				if (num == 0)
				{
					cueSheetName = data.CueSheetName;
					text = "[SplitAcbLoader] No chunks in SplitAcbData: ";
				}
				else
				{
					int num7;
					if (num >= 1)
					{
						long num2 = 0L;
						int num3 = 0;
						int num4 = 0;
						int num6;
						while (true)
						{
							byte[] bytes = chunks[(nint)num2].bytes;
							int num5 = chunks.Length;
							num6 = bytes.Length;
							if (num3 + 1 >= num5)
							{
								break;
							}
							num2++;
							num3++;
							num4 += num6;
						}
						num7 = num4 + num6;
					}
					else
					{
						num7 = 0;
					}
					byte[] array = new byte[num7];
					if (chunks.Length >= 1)
					{
						long num8 = 0L;
						int num9 = 0;
						int num10 = 0;
						while (true)
						{
							byte[] bytes2 = chunks[(nint)num8].bytes;
							Array.Copy(bytes2, 0, array, num9, bytes2.Length);
							int num11 = chunks.Length;
							int num12 = bytes2.Length;
							if (num10 + 1 >= num11)
							{
								break;
							}
							num8++;
							num9 += num12;
							num10++;
						}
					}
					int num13 = array.Length;
					if (num13 >= 1L)
					{
						long num14 = 0L;
						int num15 = 0;
						while (true)
						{
							if ((uint)num14 >= (uint)num13)
							{
								throw new IndexOutOfRangeException();
							}
							array[num15] ^= (byte)0x5A;
							if (num14 + 1L >= num13)
							{
								break;
							}
							num14++;
							num15++;
						}
					}
					AcbMemoryContainer acbMemoryContainer = new AcbMemoryContainer(array);
					CriAtomExAcb criAtomExAcb = CriAtomExAcb.LoadAcbData(acbMemoryContainer.Data, null, "");
					if (criAtomExAcb != null)
					{
						(CriAtomExAcb, AcbMemoryContainer) tuple = default;
						return (acb: criAtomExAcb, memory: acbMemoryContainer);
					}
					acbMemoryContainer.Dispose();
					cueSheetName = data.CueSheetName;
					text = "[SplitAcbLoader] Failed to load ACB from split data: ";
				}
			}
			else
			{
				cueSheetName = data.CueSheetName;
				text = "[SplitAcbLoader] No chunks in SplitAcbData: ";
			}
			throw new InvalidOperationException(text + cueSheetName);
		}

		public static void Unload(CriAtomExAcb? acb, AcbMemoryContainer? memory)
		{
			acb?.Dispose();
			memory?.Dispose();
		}
	}
}
