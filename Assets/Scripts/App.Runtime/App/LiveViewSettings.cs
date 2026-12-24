using App.Live;
using App.Live.GameView;
using App.LiveBase;

namespace App
{
	public sealed class LiveViewSettings : IReadOnlyLiveViewSettings
	{
		public LiveScreenMode ScreenMode { get; }

		public bool IsPlayMusicVideo { get; }

		public long NoteSkinId { get; }

		public long NoteEffectSkinId { get; }

		public long LiveSkinId { get; }

		public float MvModeBrightness { get; }

		public bool IsShowBarLine { get; }

		public bool IsShowSimultaneousLine { get; }

		public bool IsRhythmSupport { get; }

		public bool IsShowSkillLine { get; }

		public float LaneBaseAlpha { get; }

		public LiveLaneSplitCountType LaneSplitCountType { get; }

		public float LaneLineAlpha { get; }

		public float NoteStartPosition { get; }

		public float LiveFinishDirectionDuration { get; }

		public int ComboCallDisableLastNNotes { get; }

		public float BackgroundBrightness { get; }

		public bool IsShowJudgementDetail { get; }

		public bool IsShowComboCount { get; }

		public bool IsShowContinuationEffect { get; }

		public bool IsShowSkillEffect { get; }

		public bool IsShowEaseNote { get; }

		public bool IsShowDamageEffect { get; }

		public bool IsShowLiveSkillEffect { get; }

		public bool IsShowComboEffect { get; }

		public bool IsShowStageEffect { get; }

		public MvQuality MvQuality { get; }

		public LiveViewSettings(LiveScreenMode screenMode, bool isPlayMusicVideo, long noteSkinId, long noteEffectSkinId, long liveSkinId, float mvModeBrightness, bool isShowBarLine, bool isShowSimultaneousLine, bool isRhythmSupport, bool isShowSkillLine, LiveLaneSplitCountType laneSplitCountType, float laneBaseAlpha, float laneLineAlpha, float noteStartPosition, float liveFinishDirectionDuration, int comboCallDisableLastNNotes, float backgroundBrightness, bool isShowJudgementDetail, bool isShowComboCount, bool isShowContinuationEffect, bool isShowSkillEffect, bool isShowEaseNote, bool isShowDamageEffect, bool isShowLiveSkillEffect, bool isShowComboEffect, bool isShowStageEffect, MvQuality mvQuality)
		{
			ScreenMode = screenMode;
			IsPlayMusicVideo = isPlayMusicVideo;
			IsShowBarLine = isShowBarLine;
			NoteSkinId = noteSkinId;
			NoteEffectSkinId = noteEffectSkinId;
			IsShowSimultaneousLine = isShowSimultaneousLine;
			LiveSkinId = liveSkinId;
			MvModeBrightness = mvModeBrightness;
			IsShowContinuationEffect = isShowContinuationEffect;
			IsShowComboCount = isShowComboCount;
			IsShowSkillEffect = isShowSkillEffect;
			IsRhythmSupport = isRhythmSupport;
			IsShowEaseNote = isShowEaseNote;
			IsShowSkillLine = isShowSkillLine;
			LaneSplitCountType = laneSplitCountType;
			IsShowDamageEffect = isShowDamageEffect;
			IsShowLiveSkillEffect = isShowLiveSkillEffect;
			LaneBaseAlpha = laneBaseAlpha;
			LaneLineAlpha = laneLineAlpha;
			NoteStartPosition = noteStartPosition;
			IsShowStageEffect = isShowStageEffect;
			LiveFinishDirectionDuration = liveFinishDirectionDuration;
			ComboCallDisableLastNNotes = comboCallDisableLastNNotes;
			BackgroundBrightness = backgroundBrightness;
			IsShowJudgementDetail = isShowJudgementDetail;
			IsShowComboEffect = isShowComboEffect;
			MvQuality = mvQuality;
		}
	}
}
