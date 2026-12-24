using System;
using System.Runtime.InteropServices;

namespace CriWare
{
	public static class CriFsUtility
	{
		public static void SetUserAgentString(string userAgentString)
		{
			CRIWARE6EC95992(userAgentString);
		}

		[DllImport("cri_ware_unity", EntryPoint = global::CriWare.CriNativeEntry.CRIWARE6EC95992)]
		private static extern bool CRIWARE6EC95992(string userAgentString);
	}
}
