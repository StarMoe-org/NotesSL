using System;
using System.Runtime.InteropServices;

namespace CriWare
{
	public static class CriAtomExCategory
	{
		public static void SetVolume(string name, float volume)
		{
			criAtomExCategory_SetVolumeByName(name, volume);
		}

		[DllImport("cri_ware_unity")]
		private static extern void criAtomExCategory_SetVolumeByName(string name, float volume);
	}
}
