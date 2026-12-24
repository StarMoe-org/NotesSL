using System;
using System.Runtime.InteropServices;
using AOT;

namespace CriWare
{
	public static class CriWareDecrypter
	{
		[Serializable]
		public class Config
		{
			public string key = "";

			public bool enableAtomDecryption = true;

			public bool enableManaDecryption = true;
		}

		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		public delegate ulong CallbackFromNativeDelegate(IntPtr ptr1);

		private static ulong temporalStorage;

		public static bool Initialize(Config config)
		{
			return Initialize(config.key, config.enableAtomDecryption, config.enableManaDecryption);
		}

		public static bool Initialize(string key, bool enableAtomDecryption, bool enableManaDecryption)
		{
			if (CriFsPlugin.IsLibraryInitialized())
			{
				if (!Common.CheckBinaryVersionCompatibility())
				{
					return false;
				}
				temporalStorage = ((key.Length != 0) ? (Convert.ToUInt64(key) ^ 0xD47EB533AEF7E5L) : 59812011783944165uL);
				int num = CRIWARE6BB527CE(enableAtomDecryption, enableManaDecryption, CallbackFromNative, (nint)0);
				temporalStorage = 0uL;
				return true;
			}
			return false;
		}

		[MonoPInvokeCallback(typeof(CallbackFromNativeDelegate))]
		private static ulong CallbackFromNative(IntPtr ptr1)
		{
			return temporalStorage;
		}

		[DllImport("cri_ware_unity", EntryPoint = global::CriWare.CriNativeEntry.CRIWARE6BB527CE)]
		public static extern int CRIWARE6BB527CE(bool enable_atom_decryption, bool enable_mana_decryption, CallbackFromNativeDelegate func, IntPtr obj);
	}
}
