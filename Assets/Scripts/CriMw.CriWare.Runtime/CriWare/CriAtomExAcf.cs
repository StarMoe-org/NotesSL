using System;
using System.Runtime.InteropServices;

namespace CriWare
{
	public class CriAtomExAcf
	{
		public static int GetExtraWorkSizeForLoadAcbData()
		{
			return criAtomExAcf_GetExtraWorkSizeForLoadAcbData();
		}

		[DllImport("cri_ware_unity")]
		private static extern int criAtomExAcf_GetExtraWorkSizeForLoadAcbData();
	}
}
