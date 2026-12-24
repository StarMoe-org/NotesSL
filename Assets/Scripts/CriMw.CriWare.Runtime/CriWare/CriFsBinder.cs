using System;
using System.Runtime.InteropServices;

namespace CriWare
{
	public class CriFsBinder : CriDisposable
	{
		public enum Status
		{
			None,
			Analyze,
			Complete,
			Unbind,
			Removed,
			Invalid,
			Error
		}

		public struct ContentsFileInfo
		{
			[System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.LPStr)]
			public readonly string directory;

			[System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.LPStr)]
			public readonly string fileName;

			public uint readSize;

			public uint extractSize;

			public ulong offset;

			public int fileId;

			private string userStr;

			public ContentsFileInfo(byte[] data, int startIndex)
			{
				this = default;
				int startIndex2;
				if (IntPtr.Size == 4)
				{
					int value = BitConverter.ToInt32(data, startIndex);
					nint num = 0;
					directory = Marshal.PtrToStringAnsi(new IntPtr(value));
					int value2 = BitConverter.ToInt32(data, startIndex + 4);
					nint num2 = 0;
					fileName = Marshal.PtrToStringAnsi(new IntPtr(value2));
					readSize = BitConverter.ToUInt32(data, startIndex + 8);
					extractSize = BitConverter.ToUInt32(data, startIndex + 12);
					offset = BitConverter.ToUInt64(data, startIndex + 16);
					startIndex2 = startIndex + 24;
				}
				else
				{
					long value3 = BitConverter.ToInt64(data, startIndex);
					nint num3 = 0;
					directory = Marshal.PtrToStringAnsi(new IntPtr(value3));
					long value4 = BitConverter.ToInt64(data, startIndex + 8);
					nint num4 = 0;
					fileName = Marshal.PtrToStringAnsi(new IntPtr(value4));
					readSize = BitConverter.ToUInt32(data, startIndex + 16);
					extractSize = BitConverter.ToUInt32(data, startIndex + 20);
					offset = BitConverter.ToUInt64(data, startIndex + 24);
					startIndex2 = startIndex + 32;
				}
				int num5 = BitConverter.ToInt32(data, startIndex2);
				userStr = null;
				fileId = num5;
			}
		}

		private IntPtr handle;

		public IntPtr nativeHandle => handle;

		public CriFsBinder()
		{
			string message;
			if (CriFsPlugin.IsLibraryInitialized())
			{
				handle = (nint)0;
				uint num = criFsBinder_Create(out handle);
				if ((ulong)(nuint)(nint)handle != 0u)
				{
					CriDisposableObjectManager.Register(this, CriDisposableObjectManager.ModuleType.Fs);
					return;
				}
				message = "criFsBinder_Create() failed.";
			}
			else
			{
				message = "CriFsPlugin is not initialized.";
			}
			throw new Exception(message);
		}

		public override void Dispose()
		{
			Dispose(disposing: false);
			GC.SuppressFinalize(this);
		}

		private void Dispose(bool disposing)
		{
			bool flag = CriDisposableObjectManager.Unregister(this);
			IntPtr intPtr = handle;
			if ((ulong)(nuint)(nint)intPtr != 0u)
			{
				uint num = criFsBinder_Destroy(intPtr);
				handle = (nint)0;
			}
		}

		public uint BindCpk(CriFsBinder srcBinder, string path)
		{
			IntPtr intPtr = handle;
			if ((ulong)(nuint)(nint)intPtr == 0u)
			{
				return 0u;
			}
			uint num = criFsBinder_BindCpk(intPtr, srcBinder?.handle ?? ((IntPtr)(nint)0), path, (nint)0, 0, out var bindId);
			return bindId;
		}

		public static void Unbind(uint bindId)
		{
			if (CriFsPlugin.IsLibraryInitialized())
			{
				criFsBinder_Unbind(bindId);
			}
		}

		public static Status GetStatus(uint bindId)
		{
			if (CriFsPlugin.IsLibraryInitialized())
			{
				int num = criFsBinder_GetStatus(bindId, out var status);
				return status;
			}
			return Status.Removed;
		}

		public static bool GetContentsFileInfoByIndex(uint bindId, int index, int numFiles, out ContentsFileInfo[] info)
		{
			if ((uint)index >> 31 << 31 == 0 && numFiles > 0)
			{
				info = new ContentsFileInfo[numFiles];
				using CriStructMemory<ContentsFileInfo> criStructMemory = new CriStructMemory<ContentsFileInfo>(numFiles);
				int num = criFsBinder_GetContentsFileInfoByIndex(bindId, index, criStructMemory.ptr, numFiles);
				int num2 = 0;
				long num3 = 0L;
				while (true)
				{
					ContentsFileInfo[] array = info;
					byte[] bytes = criStructMemory.bytes;
					int num4 = Marshal.SizeOf(typeof(ContentsFileInfo));
					ContentsFileInfo contentsFileInfo = default;
					contentsFileInfo = new ContentsFileInfo(bytes, num4 * num2);
					if ((uint)num3 >= (uint)array.Length)
					{
						throw new IndexOutOfRangeException();
					}
					array[(nint)num3] = contentsFileInfo;
					if ((uint)numFiles == num3 + 1L)
					{
						break;
					}
					num2++;
					num3++;
				}
				return num == 0;
			}
			throw new Exception("Invalid parameters.");
		}

		public static int GetNumContentsFiles(uint bindId)
		{
			return CRIWARECFAEFE3E(bindId);
		}

		~CriFsBinder()
		{
			Dispose(disposing: false);
		}

		[DllImport("cri_ware_unity")]
		private static extern uint criFsBinder_Create(out IntPtr binder);

		[DllImport("cri_ware_unity")]
		private static extern uint criFsBinder_Destroy(IntPtr binder);

		[DllImport("cri_ware_unity")]
		private static extern uint criFsBinder_BindCpk(IntPtr binder, IntPtr srcBinder, string path, IntPtr work, int worksize, out uint bindId);

		[DllImport("cri_ware_unity")]
		private static extern int criFsBinder_Unbind(uint bindId);

		[DllImport("cri_ware_unity")]
		private static extern int criFsBinder_GetStatus(uint bindId, out Status status);

		[DllImport("cri_ware_unity")]
		private static extern int criFsBinder_GetContentsFileInfoByIndex(uint id, int index, IntPtr info, int num);

		[DllImport("cri_ware_unity", EntryPoint = global::CriWare.CriNativeEntry.CRIWARECFAEFE3E)]
		private static extern int CRIWARECFAEFE3E(uint id);
	}
}
