using System;
using System.Runtime.InteropServices;

namespace CriWare
{
	public class CriAtomExAsr
	{
		public static bool RegisterEffectInterface(IntPtr afx_interface)
		{
			return criAtomExAsr_RegisterEffectInterface(afx_interface);
		}

		[DllImport("cri_ware_unity")]
		private static extern bool criAtomExAsr_RegisterEffectInterface(IntPtr afx_interface);
	}
}
