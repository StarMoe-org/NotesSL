using System;
using System.Runtime.InteropServices;
using UnityEngine;

namespace CriWare
{
	public class CriAtomEx3dSource : CriDisposable
	{
		public struct Config
		{
			public bool enableVoicePriorityDecay;

			public uint randomPositionListMaxLength;
		}

		private uint currentRandomPositionListMaxLength;

		private IntPtr handle = (nint)0;

		public IntPtr nativeHandle => handle;

		public CriAtomEx3dSource(bool enableVoicePriorityDecay = false, uint randomPositionListMaxLength = 0u)
		{
			Config config = new Config
			{
				enableVoicePriorityDecay = enableVoicePriorityDecay,
				randomPositionListMaxLength = randomPositionListMaxLength
			};
			handle = criAtomEx3dSource_Create(ref config, (nint)0, 0);
			CriDisposableObjectManager.Register(this, CriDisposableObjectManager.ModuleType.Atom);
			currentRandomPositionListMaxLength = randomPositionListMaxLength;
		}

		public override void Dispose()
		{
			Dispose(disposing: true);
		}

		private void Dispose(bool disposing)
		{
			bool flag = CriDisposableObjectManager.Unregister(this);
			IntPtr intPtr = handle;
			if ((ulong)(nuint)(nint)intPtr != 0u)
			{
				criAtomEx3dSource_Destroy(intPtr);
				handle = (nint)0;
			}
			if (disposing)
			{
				GC.SuppressFinalize(this);
			}
		}

		~CriAtomEx3dSource()
		{
			Dispose(disposing: false);
		}

		[DllImport("cri_ware_unity")]
		private static extern IntPtr criAtomEx3dSource_Create(ref Config config, IntPtr work, int work_size);

		[DllImport("cri_ware_unity")]
		private static extern void criAtomEx3dSource_Destroy(IntPtr ex_3d_source);
	}
}
