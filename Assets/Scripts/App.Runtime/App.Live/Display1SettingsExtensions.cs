using App.LiveBase;
using App.Options;

namespace App.Live
{
	public static class Display1SettingsExtensions
	{
		public static LightWeightLiveScreenType ToLightWeightLiveScreenType(this OptionPresetData preset)
		{
			int num = preset.GetInt(OptionItemType.BackgroundSwitch);
			return (LightWeightLiveScreenType)((num != 2) ? (((num == 1) ? 1 : 0) & 1) : num);
		}
	}
}
