using System;
using System.Runtime.InteropServices;

namespace CriWare
{
	public class CriAtomExAcb : CriDisposable
	{
		private IntPtr handle = (nint)0;

		private GCHandle dataHandle;

		public IntPtr nativeHandle => handle;

		public bool isAvailable => (ulong)(nuint)(nint)handle != 0u;

		public static CriAtomExAcb LoadAcbFile(CriFsBinder binder, string acbPath, string awbPath)
		{
			if (!Common.CheckBinaryVersionCompatibility())
			{
				return null;
			}
			IntPtr intPtr = binder?.nativeHandle ?? ((IntPtr)(nint)0);
			IntPtr intPtr2 = criAtomExAcb_LoadAcbFile(intPtr, acbPath, intPtr, (!string.IsNullOrEmpty(awbPath)) ? awbPath : null, (nint)0, 0);
			if ((ulong)(nuint)(nint)intPtr2 != 0u)
			{
				return new CriAtomExAcb(intPtr2, null);
			}
			return null;
		}

		public static CriAtomExAcb LoadAcbData(byte[] acbData, CriFsBinder awbBinder, string awbPath)
		{
			if (!Common.CheckBinaryVersionCompatibility())
			{
				return null;
			}
			byte[] array = CriAtomPlugin.PrepareAcbDataForLoad(acbData);
			if (array != null)
			{
				IntPtr awb_binder = awbBinder?.nativeHandle ?? ((IntPtr)(nint)0);
				GCHandle value = GCHandle.Alloc(array, GCHandleType.Pinned);
				IntPtr intPtr = criAtomExAcb_LoadAcbData(value.AddrOfPinnedObject(), array.Length, awb_binder, (!string.IsNullOrEmpty(awbPath)) ? awbPath : null, (nint)0, 0);
				if ((ulong)(nuint)(nint)intPtr != 0u)
				{
					GCHandle? gCHandle = null;
					return new CriAtomExAcb(intPtr, value);
				}
				value.Free();
				return null;
			}
			return null;
		}

		public override void Dispose()
		{
			Dispose(disposing: true);
			GC.SuppressFinalize(this);
		}

		private void Dispose(bool disposing)
		{
			bool flag = CriDisposableObjectManager.Unregister(this);
			IntPtr intPtr = handle;
			if ((ulong)(nuint)(nint)intPtr != 0u)
			{
				criAtomExAcb_Release(intPtr);
				handle = (nint)0;
			}
			if (disposing && (ulong)(nuint)(nint)(IntPtr)dataHandle != 0u)
			{
				dataHandle.Free();
			}
		}

		public bool GetCueInfo(string cueName, out CriAtomEx.CueInfo info)
		{
			using CriStructMemory<CriAtomEx.CueInfo> criStructMemory = new CriStructMemory<CriAtomEx.CueInfo>();
			bool result = criAtomExAcb_GetCueInfoByName(handle, cueName, criStructMemory.ptr);
			byte[] bytes = criStructMemory.bytes;
			CriAtomEx.CueInfo cueInfo = default;
			info = new CriAtomEx.CueInfo(bytes, 0);
			return result;
		}

		public void AttachAwbFile(CriFsBinder awb_binder, string awb_path, string awb_name)
		{
			IntPtr intPtr = handle;
			if ((ulong)(nuint)(nint)intPtr != 0u)
			{
				criAtomExAcb_AttachAwbFile(intPtr, awb_binder?.nativeHandle ?? ((IntPtr)(nint)0), awb_path, awb_name, (nint)0, 0);
			}
		}

		internal CriAtomExAcb(IntPtr handle, GCHandle? dataHandle)
		{
			this.handle = handle;
			if (dataHandle.HasValue)
			{
				this.dataHandle = ((GCHandle?)dataHandle).Value;
			}
			CriDisposableObjectManager.Register(this, CriDisposableObjectManager.ModuleType.Atom);
		}

		~CriAtomExAcb()
		{
			Dispose(disposing: false);
		}

		[DllImport("cri_ware_unity")]
		private static extern IntPtr criAtomExAcb_LoadAcbFile(IntPtr acb_binder, string acb_path, IntPtr awb_binder, string awb_path, IntPtr work, int work_size);

		[DllImport("cri_ware_unity")]
		private static extern IntPtr criAtomExAcb_LoadAcbData(IntPtr acb_data, int acb_data_size, IntPtr awb_binder, string awb_path, IntPtr work, int work_size);

		[DllImport("cri_ware_unity")]
		private static extern void criAtomExAcb_Release(IntPtr acb_hn);

		[DllImport("cri_ware_unity")]
		private static extern bool criAtomExAcb_GetCueInfoByName(IntPtr acb_hn, string name, IntPtr info);

		[DllImport("cri_ware_unity")]
		private static extern void criAtomExAcb_AttachAwbFile(IntPtr acb_hn, IntPtr awb_binder, string awb_path, string awb_name, IntPtr work, int work_size);
	}
}
