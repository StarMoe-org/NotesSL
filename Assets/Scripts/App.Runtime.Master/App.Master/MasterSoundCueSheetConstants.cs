using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2CS.Layouts;

namespace App.Master
{
	public static class MasterSoundCueSheetConstants
	{
		public static readonly List<long> InitialSystemIds;

		public static readonly List<long> SystemSeIds;

		public static readonly List<long> LiveMusicIds;

		static MasterSoundCueSheetConstants()
		{
			InitialSystemIds = new List<long> { 11L, 12L };
			SystemSeIds = new List<long> { 2L };
			LiveMusicIds = new List<long> { 101L };
		}
	}
}
