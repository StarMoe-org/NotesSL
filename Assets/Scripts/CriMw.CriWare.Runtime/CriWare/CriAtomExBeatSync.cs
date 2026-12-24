using System;
using System.Runtime.InteropServices;

namespace CriWare
{
	public static class CriAtomExBeatSync
	{
		public struct Info
		{
			public IntPtr playerHn;

			public uint playbackId;

			public uint barCount;

			public uint beatCount;

			public float beatProgress;

			public float bpm;

			public int offset;

			public uint numBeats;

			public IntPtr labelPtr;
		}

		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		public delegate void CbFunc(ref Info info);
	}
}
