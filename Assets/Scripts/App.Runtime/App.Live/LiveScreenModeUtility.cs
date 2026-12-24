using System;
using App.LiveBase;
using App.Master;
using Common.Master;
using Fwk.Generic;
using ZLinq;

namespace App.Live
{
	public static class LiveScreenModeUtility
	{
		public static bool IsProvidedScreenMode(LiveScreenMode screenMode)
		{
			return screenMode != LiveScreenMode.RichLive2D;
		}

		public static bool CanUseScreenMode(LiveScreenMode screenMode, long liveMusicId)
		{
			if (IsProvidedScreenMode(screenMode))
			{
				switch (screenMode)
				{
				case LiveScreenMode.LightWeight:
					return true;
				default:
					return false;
				case LiveScreenMode.MV:
					if (SingletonBase<App.Master.MasterLoader>.Instance.GetLiveMusic(liveMusicId).MusicVideoIDs.AsValueEnumerable().Any())
					{
						return true;
					}
					return false;
				case LiveScreenMode.SimpleLive2D:
					return true;
				}
			}
			return false;
		}

		public static LiveScreenMode GetUsableScreenMode(long liveMusicId, LiveScreenMode defaultScreenMode)
		{
			return CanUseScreenMode(defaultScreenMode, liveMusicId) ? defaultScreenMode : ((defaultScreenMode == LiveScreenMode.RichLive2D) ? LiveScreenMode.SimpleLive2D : LiveScreenMode.LightWeight);
		}
	}
}
