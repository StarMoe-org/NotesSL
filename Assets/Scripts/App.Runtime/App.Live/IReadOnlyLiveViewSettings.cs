using App.Live.GameView;
using App.LiveBase;

namespace App.Live
{
	public interface IReadOnlyLiveViewSettings
	{
		LiveScreenMode ScreenMode { get; }

		long NoteSkinId { get; }

		long NoteEffectSkinId { get; }

		long LiveSkinId { get; }

		float MvModeBrightness { get; }

		MvQuality MvQuality { get; }

		bool IsShowBarLine { get; }

		bool IsShowSimultaneousLine { get; }

		bool IsRhythmSupport { get; }

		bool IsShowSkillLine { get; }

		float LaneBaseAlpha { get; }

		LiveLaneSplitCountType LaneSplitCountType { get; }

		float LaneLineAlpha { get; }

		float NoteStartPosition { get; }

		float LiveFinishDirectionDuration { get; }

		int ComboCallDisableLastNNotes { get; }

		float BackgroundBrightness { get; }

		bool IsShowSkillEffect { get; }

		bool IsShowJudgementDetail { get; }

		bool IsShowComboCount { get; }

		bool IsShowContinuationEffect { get; }

		bool IsShowEaseNote { get; }

		bool IsShowDamageEffect { get; }

		bool IsShowLiveSkillEffect { get; }

		bool IsShowComboEffect { get; }

		bool IsShowStageEffect { get; }
	}
}
