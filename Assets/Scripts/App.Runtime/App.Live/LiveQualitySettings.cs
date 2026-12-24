using System.Collections.Generic;
using App.LiveBase;

namespace App.Live
{
	public class LiveQualitySettings
	{
		private readonly IReadOnlyDictionary<LiveQuality, ILiveQualitySetting> _settingsMap;

		public LiveQualitySettings(IReadOnlyDictionary<LiveQuality, ILiveQualitySetting> map)
		{
			_settingsMap = map;
		}

		public ILiveQualitySetting GetSetting(LiveQuality quality)
		{
			return _settingsMap.GetValueOrDefault(quality);
		}
	}
}
