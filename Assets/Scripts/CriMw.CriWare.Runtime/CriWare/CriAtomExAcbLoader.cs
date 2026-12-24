using System;
using System.Runtime.InteropServices;

namespace CriWare
{
	public class CriAtomExAcbLoader : CriDisposable
	{
		public enum Status
		{
			Stop,
			Loading,
			Complete,
			Error
		}

		private struct LoaderConfig
		{
			public bool shouldLoadAwbOnMemory;
		}

		private IntPtr handle = (nint)0;

		private GCHandle? gch;

		public static CriAtomExAcbLoader LoadAcbFileAsync(CriFsBinder binder, string acbPath, string awbPath, bool loadAwbOnMemory = false)
		{
			if (!Common.CheckBinaryVersionCompatibility())
			{
				return null;
			}
			IntPtr intPtr = binder?.nativeHandle ?? ((IntPtr)(nint)0);
			LoaderConfig config = new LoaderConfig
			{
				shouldLoadAwbOnMemory = loadAwbOnMemory
			};
			IntPtr intPtr2 = criAtomExAcbLoader_Create(ref config);
			if ((ulong)(nuint)(nint)intPtr2 != 0u)
			{
				if (criAtomExAcbLoader_LoadAcbFileAsync(intPtr2, intPtr, acbPath, intPtr, (!string.IsNullOrEmpty(awbPath)) ? awbPath : null))
				{
					return new CriAtomExAcbLoader(intPtr2, null);
				}
				criAtomExAcbLoader_Destroy(intPtr2);
				return null;
			}
			return null;
		}

		public static CriAtomExAcbLoader LoadAcbDataAsync(byte[] acbData, CriFsBinder awbBinder, string awbPath, bool loadAwbOnMemory = false)
		{
			if (!Common.CheckBinaryVersionCompatibility())
			{
				return null;
			}
			byte[] array = CriAtomPlugin.PrepareAcbDataForLoad(acbData);
			if (array != null)
			{
				IntPtr awb_binder = awbBinder?.nativeHandle ?? ((IntPtr)(nint)0);
				LoaderConfig config = new LoaderConfig
				{
					shouldLoadAwbOnMemory = loadAwbOnMemory
				};
				IntPtr intPtr = criAtomExAcbLoader_Create(ref config);
				if ((ulong)(nuint)(nint)intPtr == 0u)
				{
					return null;
				}
				GCHandle value = GCHandle.Alloc(array, GCHandleType.Pinned);
				if (criAtomExAcbLoader_LoadAcbDataAsync(intPtr, value.AddrOfPinnedObject(), array.Length, awb_binder, (!string.IsNullOrEmpty(awbPath)) ? awbPath : null))
				{
					GCHandle? gCHandle = null;
					return new CriAtomExAcbLoader(intPtr, value);
				}
				value.Free();
				criAtomExAcbLoader_Destroy(intPtr);
				return null;
			}
			return null;
		}

		public Status GetStatus()
		{
			return criAtomExAcbLoader_GetStatus(handle);
		}

		public CriAtomExAcb MoveAcb()
		{
			IntPtr intPtr = criAtomExAcbLoader_MoveAcbHandle(handle);
			CriAtomExAcb result;
			if ((ulong)(nuint)(nint)intPtr != 0u)
			{
				result = new CriAtomExAcb(intPtr, gch);
				gch = null;
			}
			else
			{
				result = null;
			}
			return result;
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
				criAtomExAcbLoader_Destroy(intPtr);
				handle = (nint)0;
			}
			if (disposing && ((GCHandle?)gch).HasValue && (ulong)(nuint)(nint)(IntPtr)gch.Value != 0u)
			{
				gch.Value.Free();
			}
		}

		private CriAtomExAcbLoader(IntPtr handle, GCHandle? dataHandle)
		{
			this.handle = handle;
			if (dataHandle.HasValue)
			{
				GCHandle value = ((GCHandle?)dataHandle).Value;
				GCHandle? gCHandle = null;
				gch = value;
			}
			CriDisposableObjectManager.Register(this, CriDisposableObjectManager.ModuleType.Atom);
		}

		~CriAtomExAcbLoader()
		{
			Dispose(disposing: false);
		}

		[DllImport("cri_ware_unity")]
		private static extern IntPtr criAtomExAcbLoader_Create([In] ref LoaderConfig config);

		[DllImport("cri_ware_unity")]
		private static extern void criAtomExAcbLoader_Destroy(IntPtr acb_loader);

		[DllImport("cri_ware_unity")]
		private static extern bool criAtomExAcbLoader_LoadAcbFileAsync(IntPtr acb_loader, IntPtr acb_binder, string acb_path, IntPtr awb_binder, string awb_path);

		[DllImport("cri_ware_unity")]
		private static extern bool criAtomExAcbLoader_LoadAcbDataAsync(IntPtr acb_loader, IntPtr acb_data, int acb_size, IntPtr awb_binder, string awb_path);

		[DllImport("cri_ware_unity")]
		private static extern Status criAtomExAcbLoader_GetStatus(IntPtr acb_loader);

		[DllImport("cri_ware_unity")]
		private static extern IntPtr criAtomExAcbLoader_MoveAcbHandle(IntPtr acb_loader);
	}
}
