using System.Collections.Generic;
using FTLiveSimulator;

namespace App
{
	public sealed class LiveNoteSettings : IReadOnlyNoteSettings
	{
		public float NoteSpeed { get; }

		public float MinNoteSpeed { get; }

		public float MaxNoteSpeed { get; }

		public float MinNoteDisplaySpeed { get; }

		public float MaxNoteDisplaySpeed { get; }

		public int SlideNoteComboRhythmicUnit { get; }

		public float SlideNoteLineAlpha { get; }

		public int StopInVainTimeMsDiff { get; }

		public IReadOnlyDictionary<NoteJudgementType, IJudgementTimingParameter> JudgementParameterDictionary { get; }

		public bool IsMirror { get; }

		public float GuideOpacity { get; }

		public LiveNoteSettings(float noteSpeed, float minNoteSpeed, float maxNoteSpeed, float minNoteDisplaySpeed, float maxNoteDisplaySpeed, int longNoteComboRhythmicUnit, int stopInVainTimeMsDiff, IReadOnlyDictionary<NoteJudgementType, IJudgementTimingParameter> judgementParameterDictionary, bool isMirror, float slideOpacity, float guideOpacity)
		{
			JudgementParameterDictionary = judgementParameterDictionary;
			NoteSpeed = noteSpeed;
			MinNoteSpeed = minNoteSpeed;
			MaxNoteSpeed = maxNoteSpeed;
			MinNoteDisplaySpeed = minNoteDisplaySpeed;
			MaxNoteDisplaySpeed = maxNoteDisplaySpeed;
			SlideNoteComboRhythmicUnit = longNoteComboRhythmicUnit;
			StopInVainTimeMsDiff = stopInVainTimeMsDiff;
			IsMirror = isMirror;
			SlideNoteLineAlpha = slideOpacity;
			GuideOpacity = guideOpacity;
		}
	}
}
