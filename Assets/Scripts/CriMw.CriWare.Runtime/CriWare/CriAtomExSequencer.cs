using System;
using System.Runtime.InteropServices;

namespace CriWare
{
	public static class CriAtomExSequencer
	{
		public struct CriAtomExSequenceEventInfo
		{
			public ulong position;

			public IntPtr playerHn;

			private readonly IntPtr tagPtr;

			public uint playbackId;

			private int type;

			public uint id;

			private uint reserved;

			public string tag => Marshal.PtrToStringAnsi(tagPtr);
		}

		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		public delegate void EventCallback(ref CriAtomExSequenceEventInfo criAtomExSequenceInfo);

		public static event EventCallback OnCallback
		{
			add
			{
				CriAtom.OnEventSequencerCallback += value;
			}
			remove
			{
				CriAtom.OnEventSequencerCallback -= value;
			}
		}
	}
}
