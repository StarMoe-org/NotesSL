using App.LiveBase;
using App.Options;

namespace App.Live
{
	public static class DetailSettingsExtensions
	{
		public static MvQuality ToMvQualityEnum(this OptionPresetData preset)
		{
			int num = preset.GetInt(OptionItemType.MvQuality);
			return (num != 0) ? ((MvQuality)(((num == 1) ? 1 : 0) & 1)) : MvQuality.Low;
		}
	}
}
