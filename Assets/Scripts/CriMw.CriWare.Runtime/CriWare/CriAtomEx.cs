using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;

namespace CriWare
{
	public static class CriAtomEx
	{
		public enum SoundRendererType
		{
			Default = 0,
			Native = 1,
			Asr = 2,
			Extended = 3,
			Spatial = 4,
			Hw1 = Native,
			Hw2 = 65537,
			Hw3 = 131073,
			Hw4 = 196609,
			Haptic = Extended,
			Pseudo = 65539,
			SpatialChannels = Spatial,
			Ambisonics = 65540,
			Passtrough = 131076,
			Object = 196612
		}

		public enum VoiceAllocationMethod
		{
			Once,
			Retry
		}

		public enum ResumeMode
		{
			AllPlayback,
			PausedPlayback,
			PreparedPlayback
		}

		public enum PanType
		{
			Unknown = -1,
			Pan3d,
			Pos3d,
			Auto
		}

		public enum Format : uint
		{
			ADX = 1u,
			HCA = 3u,
			HCA_MX = 4u,
			WAVE = 5u,
			RAW_PCM = 6u,
			AUDIO_BUFFER = 9u,
			HW1 = 65537u,
			HW2 = 65538u,
			HW3 = 65539u,
			MP3 = HW3
		}

		public enum Randomize3dCalcType
		{
			None = -1,
			Rectangle = 0,
			Cuboid = 1,
			Circle = 2,
			Cylinder = 3,
			Sphere = 4,
			List = 6
		}

		public enum Randomize3dParamType
		{
			None,
			Width,
			Depth,
			Height,
			Radius
		}

		[Serializable]
		public struct Randomize3dConfig
		{
			[SerializeField]
			private bool followsOriginalSource;

			[SerializeField]
			private Randomize3dCalcType calculationType;

			[SerializeField]
			[System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.ByValArray, SizeConst = 3)]
			private float[] calculationParameters;

			internal Randomize3dConfig(byte[] data, int startIndex)
			{
				followsOriginalSource = BitConverter.ToInt32(data, startIndex) != 0;
				calculationType = (Randomize3dCalcType)BitConverter.ToInt32(data, startIndex + 4);
				calculationParameters = new float[3];
				int num = startIndex + 8;
				long num2 = 0L;
				while (true)
				{
					calculationParameters[(nint)num2] = BitConverter.ToSingle(data, num);
					if (num2 + 1L == 3L)
					{
						break;
					}
					num += 4;
					num2++;
				}
			}
		}

		public struct CuePos3dInfo
		{
			public float coneInsideAngle;

			public float coneOutsideAngle;

			public float coneOutsideVolume;

			public float minAttenuationDistance;

			public float maxAttenuationDistance;

			public float sourceRadius;

			public float interiorDistance;

			public float dopplerFactor;

			public Randomize3dConfig randomPos;

			public uint distanceAisacControl;

			public uint listenerBaseAngleAisacControl;

			public uint sourceBaseAngleAisacControl;

			public uint listenerBaseElevationAisacControl;

			public uint sourceBaseElevationAisacControl;

			public CuePos3dInfo(byte[] data, int startIndex)
			{
				coneInsideAngle = BitConverter.ToSingle(data, startIndex);
				coneOutsideAngle = BitConverter.ToSingle(data, startIndex + 4);
				coneOutsideVolume = BitConverter.ToSingle(data, startIndex + 8);
				minAttenuationDistance = BitConverter.ToSingle(data, startIndex + 12);
				maxAttenuationDistance = BitConverter.ToSingle(data, startIndex + 16);
				sourceRadius = BitConverter.ToSingle(data, startIndex + 20);
				interiorDistance = BitConverter.ToSingle(data, startIndex + 24);
				dopplerFactor = BitConverter.ToSingle(data, startIndex + 28);
				Randomize3dConfig randomize3dConfig = default;
				randomPos = new Randomize3dConfig(data, startIndex + 32);
				distanceAisacControl = BitConverter.ToUInt32(data, startIndex + 52);
				listenerBaseAngleAisacControl = BitConverter.ToUInt32(data, startIndex + 56);
				sourceBaseAngleAisacControl = BitConverter.ToUInt32(data, startIndex + 60);
				listenerBaseElevationAisacControl = BitConverter.ToUInt32(data, startIndex + 64);
				sourceBaseElevationAisacControl = BitConverter.ToUInt32(data, startIndex + 68);
			}
		}

		public struct GameVariableInfo
		{
			[System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.LPStr)]
			public string name;

			public uint id;

			public float gameValue;

			public GameVariableInfo(byte[] data, int startIndex)
			{
				this = default;
				int startIndex2;
				if (IntPtr.Size == 4)
				{
					int value = BitConverter.ToInt32(data, startIndex);
					nint num = 0;
					name = Marshal.PtrToStringAnsi(new IntPtr(value));
					id = BitConverter.ToUInt32(data, startIndex + 4);
					startIndex2 = startIndex + 8;
				}
				else
				{
					long value2 = BitConverter.ToInt64(data, startIndex);
					nint num2 = 0;
					name = Marshal.PtrToStringAnsi(new IntPtr(value2));
					id = BitConverter.ToUInt32(data, startIndex + 8);
					startIndex2 = startIndex + 12;
				}
				gameValue = BitConverter.ToSingle(data, startIndex2);
			}
		}

		public enum CueType
		{
			Polyphonic,
			Sequential,
			Shuffle,
			Random,
			RandomNoRepeat,
			SwitchGameVariable,
			ComboSequential,
			SwitchSelector,
			TrackTransitionBySelector
		}

		public enum SilentMode
		{
			Normal,
			Stop,
			Virtual,
			VirtualRetrigger
		}

		public struct CueInfo
		{
			public int id;

			public CueType type;

			[System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.LPStr)]
			public readonly string name;

			[System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.LPStr)]
			public readonly string userData;

			public long length;

			[System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.ByValArray, SizeConst = 16)]
			public ushort[] categories;

			public short numLimits;

			public ushort numBlocks;

			public ushort numTracks;

			public ushort numRelatedWaveForms;

			public byte priority;

			public byte headerVisibility;

			public byte ignore_player_parameter;

			public byte probability;

			public PanType panType;

			public CuePos3dInfo pos3dInfo;

			public GameVariableInfo gameVariableInfo;

			public float volume;

			public SilentMode silentMode;

			public float pitch;

			public ushort selectorIndex;

			public CueInfo(byte[] data, int startIndex)
			{
				this = default;
				int size = IntPtr.Size;
				id = BitConverter.ToInt32(data, startIndex);
				type = (CueType)BitConverter.ToInt32(data, startIndex + 4);
				int startIndex2;
				if (size == 4)
				{
					int value = BitConverter.ToInt32(data, startIndex + 8);
					nint num = 0;
					name = Marshal.PtrToStringAnsi(new IntPtr(value));
					int value2 = BitConverter.ToInt32(data, startIndex + 12);
					nint num2 = 0;
					userData = Marshal.PtrToStringAnsi(new IntPtr(value2));
					length = BitConverter.ToInt64(data, startIndex + 16);
					categories = new ushort[16];
					int num3 = startIndex + 24;
					long num4 = 0L;
					while (true)
					{
						categories[(nint)num4] = BitConverter.ToUInt16(data, num3);
						if (num4 + 1L == 16L)
						{
							break;
						}
						num3 += 2;
						num4++;
					}
					numLimits = BitConverter.ToInt16(data, startIndex + 56);
					numBlocks = BitConverter.ToUInt16(data, startIndex + 58);
					numTracks = BitConverter.ToUInt16(data, startIndex + 60);
					numRelatedWaveForms = BitConverter.ToUInt16(data, startIndex + 62);
					priority = data[startIndex + 64];
					headerVisibility = data[startIndex + 65];
					ignore_player_parameter = data[startIndex + 66];
					probability = data[startIndex + 67];
					panType = (PanType)BitConverter.ToInt32(data, startIndex + 68);
					CuePos3dInfo cuePos3dInfo = default;
					pos3dInfo = new CuePos3dInfo(data, startIndex + 72);
					GameVariableInfo gameVariableInfo = default;
					this.gameVariableInfo = new GameVariableInfo(data, startIndex + 144);
					volume = BitConverter.ToSingle(data, startIndex + 156);
					silentMode = (SilentMode)BitConverter.ToInt32(data, startIndex + 160);
					pitch = BitConverter.ToSingle(data, startIndex + 164);
					startIndex2 = startIndex + 168;
				}
				else
				{
					long value3 = BitConverter.ToInt64(data, startIndex + 8);
					nint num5 = 0;
					name = Marshal.PtrToStringAnsi(new IntPtr(value3));
					long value4 = BitConverter.ToInt64(data, startIndex + 16);
					nint num6 = 0;
					userData = Marshal.PtrToStringAnsi(new IntPtr(value4));
					length = BitConverter.ToInt64(data, startIndex + 24);
					categories = new ushort[16];
					int num7 = startIndex + 32;
					long num8 = 0L;
					while (true)
					{
						categories[(nint)num8] = BitConverter.ToUInt16(data, num7);
						if (num8 + 1L == 16L)
						{
							break;
						}
						num7 += 2;
						num8++;
					}
					numLimits = BitConverter.ToInt16(data, startIndex + 64);
					numBlocks = BitConverter.ToUInt16(data, startIndex + 66);
					numTracks = BitConverter.ToUInt16(data, startIndex + 68);
					numRelatedWaveForms = BitConverter.ToUInt16(data, startIndex + 70);
					priority = data[startIndex + 72];
					headerVisibility = data[startIndex + 73];
					ignore_player_parameter = data[startIndex + 74];
					probability = data[startIndex + 75];
					panType = (PanType)BitConverter.ToInt32(data, startIndex + 76);
					CuePos3dInfo cuePos3dInfo2 = default;
					pos3dInfo = new CuePos3dInfo(data, startIndex + 80);
					GameVariableInfo gameVariableInfo2 = default;
					this.gameVariableInfo = new GameVariableInfo(data, startIndex + 152);
					volume = BitConverter.ToSingle(data, startIndex + 168);
					silentMode = (SilentMode)BitConverter.ToInt32(data, startIndex + 172);
					pitch = BitConverter.ToSingle(data, startIndex + 176);
					startIndex2 = startIndex + 178;
				}
				selectorIndex = BitConverter.ToUInt16(data, startIndex2);
			}
		}

		public struct NativeVector
		{
			public float x;

			public float y;

			public float z;
		}

		public struct CueLinkInfo
		{
			public IntPtr nativePlayerHn;

			public uint basePlaybackId;

			public uint targetPlaybackId;

			public int cueLinkType;
		}

		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		public delegate void CueLinkCbFunc(ref CueLinkInfo info);

		public static readonly Dictionary<Randomize3dCalcType, Randomize3dParamType[]> randomize3dParamTable;

		public static SoundRendererType androidDefaultSoundRendererType;

		public static bool RegisterAcf(CriFsBinder binder, string acfPath)
		{
			return criAtomEx_RegisterAcfFile(binder?.nativeHandle ?? ((IntPtr)(nint)0), acfPath, (nint)0, 0);
		}

		public static void UnregisterAcf()
		{
			criAtomEx_UnregisterAcf();
		}

		public static void AttachDspBusSetting(string settingName)
		{
			criAtomEx_AttachDspBusSetting(settingName, (nint)0, 0);
		}

		public static void DetachDspBusSetting()
		{
			criAtomEx_DetachDspBusSetting();
		}

		public static void SetRandomSeed(uint seed)
		{
			criAtomEx_SetRandomSeed(seed);
		}

		[DllImport("cri_ware_unity")]
		private static extern bool criAtomEx_RegisterAcfFile(IntPtr binder, string path, IntPtr work, int workSize);

		[DllImport("cri_ware_unity")]
		private static extern void criAtomEx_UnregisterAcf();

		[DllImport("cri_ware_unity")]
		private static extern void criAtomEx_AttachDspBusSetting(string settingName, IntPtr work, int workSize);

		[DllImport("cri_ware_unity")]
		private static extern void criAtomEx_DetachDspBusSetting();

		[DllImport("cri_ware_unity")]
		private static extern void criAtomEx_SetRandomSeed(uint seed);

		static CriAtomEx()
		{
			Dictionary<Randomize3dCalcType, Randomize3dParamType[]> dictionary = new Dictionary<Randomize3dCalcType, Randomize3dParamType[]> { 
			{
				Randomize3dCalcType.None,
				new Randomize3dParamType[3]
			} };
			Randomize3dParamType[] array = new Randomize3dParamType[3];
			int num = array.Length;
			array[0] = Randomize3dParamType.Width;
			array[1] = Randomize3dParamType.Depth;
			dictionary.Add(Randomize3dCalcType.Rectangle, array);
			dictionary.Add(Randomize3dCalcType.Cuboid, new Randomize3dParamType[3]
			{
				Randomize3dParamType.Width,
				Randomize3dParamType.Depth,
				Randomize3dParamType.Height
			});
			dictionary.Add(Randomize3dCalcType.Circle, new Randomize3dParamType[3]
			{
				Randomize3dParamType.Radius,
				Randomize3dParamType.None,
				Randomize3dParamType.None
			});
			Randomize3dParamType[] array2 = new Randomize3dParamType[3];
			int num2 = array2.Length;
			array2[0] = Randomize3dParamType.Radius;
			array2[1] = Randomize3dParamType.Height;
			dictionary.Add(Randomize3dCalcType.Cylinder, array2);
			dictionary.Add(Randomize3dCalcType.Sphere, new Randomize3dParamType[3]
			{
				Randomize3dParamType.Radius,
				Randomize3dParamType.None,
				Randomize3dParamType.None
			});
			dictionary.Add(Randomize3dCalcType.List, new Randomize3dParamType[3]);
			randomize3dParamTable = dictionary;
			androidDefaultSoundRendererType = SoundRendererType.Default;
		}
	}
}
