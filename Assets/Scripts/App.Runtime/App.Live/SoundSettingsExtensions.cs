using App.Master;
using App.Options;

namespace App.Live
{
	public static class SoundSettingsExtensions
	{
		public static OptionItemType ToOptionItemType(this LiveNoteSeType noteSeType)
		{
			if ((uint)(noteSeType + -1) <= 13u)
			{
				return (noteSeType + -1 == LiveNoteSeType.None) ? OptionItemType.EmptyTapSeVolume : ((noteSeType + -1 == LiveNoteSeType.InVain) ? OptionItemType.TapSeVolume : ((noteSeType + -1 == LiveNoteSeType.Good) ? OptionItemType.TapSeVolume : ((noteSeType + -1 == LiveNoteSeType.Great) ? OptionItemType.TapSeVolume : ((noteSeType + -1 == LiveNoteSeType.Perfect) ? OptionItemType.FlickSeVolume : ((noteSeType + -1 == LiveNoteSeType.Flick) ? OptionItemType.SideFlickSeVolume : ((noteSeType + -1 == LiveNoteSeType.FlickDirection) ? OptionItemType.SlideSeVolume : ((noteSeType + -1 == LiveNoteSeType.Slide) ? OptionItemType.TapSeVolume : ((noteSeType + -1 == LiveNoteSeType.Just) ? OptionItemType.TraceSeVolume : ((noteSeType + -1 == LiveNoteSeType.Trace) ? OptionItemType.TraceSeVolume : ((noteSeType + -1 == LiveNoteSeType.SlideConnect) ? OptionItemType.GekisouTapSeVolume : ((noteSeType + -1 == LiveNoteSeType.GekisouTap) ? OptionItemType.GekisouFlickSeVolume : ((noteSeType + -1 != LiveNoteSeType.GekisouFlick) ? OptionItemType.GekisouSlideSeVolume : OptionItemType.GekisouSideFlickSeVolume))))))))))));
			}
			return OptionItemType.None;
		}

		public static float GetNoteSeVolume(this OptionPresetData preset, LiveNoteSeType noteSeType)
		{
			OptionItemType optionItemType = noteSeType.ToOptionItemType();
			if (optionItemType != OptionItemType.None)
			{
				return OptionSoundUtility.GetIndividualNoteSeVolume(preset, optionItemType);
			}
			return 1f;
		}

		public static bool GetNoteSeMute(this OptionPresetData preset, LiveNoteSeType noteSeType)
		{
			OptionItemType optionItemType = noteSeType.ToOptionItemType();
			if (optionItemType != OptionItemType.None)
			{
				return OptionSoundUtility.GetMute(preset, optionItemType);
			}
			return (optionItemType & (OptionItemType)0xFF) != 0;
		}
	}
}
