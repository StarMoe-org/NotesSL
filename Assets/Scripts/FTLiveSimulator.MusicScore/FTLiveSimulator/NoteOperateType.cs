namespace FTLiveSimulator
{
	public enum NoteOperateType
	{
		None = 0,
		Normal = 1,
		SlideBegin = 20,
		SlideConnection = 21,
		SlideEnd = 22,
		Flick = 40,
		SlideBeginFlick = 41,
		SlideEndFlick = 42,
		Trace = 60,
		SlideBeginTrace = 61,
		SlideEndTrace = 62,
		SlideConnectionTrace = 63,
		HiddenSlideBegin = 80,
		HiddenSlideEnd = 82,
		GuideBegin = 100,
		GuideBeginNormal = 101,
		GuideBeginFlick = 102,
		GuideEnd = 103,
		GuideBeginTrace = 104,
		GuideEndTrace = 105,
		Combo = 120,
		ComboSkip = 121,
		Hidden = 122,
		InvalidHidden = 123
	}
}
