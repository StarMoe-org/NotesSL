using System;
using App.Master;
using App.Utility;

namespace App.LiveMusic
{
	public static class LiveMusicHelper
	{
		public static bool IsDeliveredLiveMusic(MasterLiveMusic master, DateTime nowUtc)
		{
			return AppTime.IsStartedUtc(master.StartAtUtc, nowUtc);
		}
	}
}
