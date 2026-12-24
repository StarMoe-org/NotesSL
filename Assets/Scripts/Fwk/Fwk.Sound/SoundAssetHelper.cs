using System;

namespace Fwk.Sound
{
	public static class SoundAssetHelper
	{
		public static string GetAcbAddressablePath(string cueSheetName)
		{
			return "Cri/Sound/" + cueSheetName;
		}
	}
}
