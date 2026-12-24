using System.Collections.Generic;

namespace FTLiveSimulator
{
	public interface IReadOnlyNoteSettings
	{
		float NoteSpeed { get; }

		float MinNoteSpeed { get; }

		float MaxNoteSpeed { get; }

		float MinNoteDisplaySpeed { get; }

		float MaxNoteDisplaySpeed { get; }

		int SlideNoteComboRhythmicUnit { get; }

		float SlideNoteLineAlpha { get; }

		int StopInVainTimeMsDiff { get; }

		IReadOnlyDictionary<NoteJudgementType, IJudgementTimingParameter> JudgementParameterDictionary { get; }

		bool IsMirror { get; }

		float GuideOpacity { get; }
	}
}
