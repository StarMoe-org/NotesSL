using System.Collections.Generic;

namespace FTLiveSimulator
{
	public static class NoteUpdaterFactory
	{
		public static UpdaterBase Create(INote note, NoteSimulateResult noteSimulateResult, IReadOnlyDictionary<NoteJudgementType, IJudgementTimingParameter> judgementParameterDictionary, INoteBeforePlayingTimeGetter noteBeforePlayingTimeGetter, IJudgementAreaOffsetProvider offsetProvider, IInputTimingProvider inputTimingProvider)
		{
			NoteOperateType noteOperateType = note.NoteOperateType;
			if (noteOperateType > NoteOperateType.SlideConnectionTrace)
			{
				if ((uint)noteOperateType > 82u)
				{
					if (noteOperateType > NoteOperateType.GuideEnd)
					{
						if (noteOperateType > (NoteOperateType)119)
						{
							if (noteOperateType == NoteOperateType.Combo)
							{
								return new ComboUpdater(note as IComboNote, noteSimulateResult, judgementParameterDictionary, noteBeforePlayingTimeGetter, offsetProvider, inputTimingProvider);
							}
							if (noteOperateType == NoteOperateType.ComboSkip)
							{
								return new ComboSkipUpdater(note as IComboNote, noteSimulateResult, judgementParameterDictionary, noteBeforePlayingTimeGetter, offsetProvider, inputTimingProvider);
							}
							if (noteOperateType == NoteOperateType.Hidden)
							{
								return new HiddenUpdater(note, noteSimulateResult, judgementParameterDictionary, noteBeforePlayingTimeGetter, offsetProvider, inputTimingProvider);
							}
						}
						else
						{
							if (noteOperateType == NoteOperateType.GuideBeginTrace)
							{
								return new SlideBeginTraceUpdater(note, noteSimulateResult, judgementParameterDictionary, noteBeforePlayingTimeGetter, offsetProvider, inputTimingProvider);
							}
							if (noteOperateType == NoteOperateType.GuideEndTrace)
							{
								return new GuideEndTraceUpdater(note, noteSimulateResult, judgementParameterDictionary, noteBeforePlayingTimeGetter, offsetProvider, inputTimingProvider);
							}
						}
					}
					else
					{
						switch (noteOperateType)
						{
						case NoteOperateType.GuideBeginNormal:
							return new GuideBeginNormalUpdater(note, noteSimulateResult, judgementParameterDictionary, noteBeforePlayingTimeGetter, offsetProvider, inputTimingProvider);
						case NoteOperateType.GuideBegin:
							return new GuideBeginUpdater(note, noteSimulateResult, judgementParameterDictionary, noteBeforePlayingTimeGetter, inputTimingProvider);
						case NoteOperateType.GuideEnd:
							return new GuideEndUpdater(note, noteSimulateResult, judgementParameterDictionary, noteBeforePlayingTimeGetter, offsetProvider, inputTimingProvider);
						case NoteOperateType.GuideBeginFlick:
							return new GuideBeginFlickUpdater(note, noteSimulateResult, judgementParameterDictionary, noteBeforePlayingTimeGetter, offsetProvider, inputTimingProvider);
						}
					}
				}
				else if (noteOperateType == NoteOperateType.HiddenSlideBegin || noteOperateType == NoteOperateType.HiddenSlideEnd)
				{
					return new HiddenUpdater(note, noteSimulateResult, judgementParameterDictionary, noteBeforePlayingTimeGetter, offsetProvider, inputTimingProvider);
				}
			}
			else if (noteOperateType > NoteOperateType.SlideEnd)
			{
				if (noteOperateType > (NoteOperateType)59)
				{
					if (noteOperateType <= NoteOperateType.SlideBeginTrace)
					{
						if (noteOperateType == NoteOperateType.Trace)
						{
							return new TraceUpdater(note, noteSimulateResult, judgementParameterDictionary, noteBeforePlayingTimeGetter, offsetProvider, inputTimingProvider);
						}
						if (noteOperateType == NoteOperateType.SlideBeginTrace)
						{
							return new SlideBeginTraceUpdater(note, noteSimulateResult, judgementParameterDictionary, noteBeforePlayingTimeGetter, offsetProvider, inputTimingProvider);
						}
					}
					else
					{
						switch (noteOperateType)
						{
						case NoteOperateType.SlideConnectionTrace:
							return new ConnectionTraceUpdater(note as ILineConnectionNote, noteSimulateResult, judgementParameterDictionary, noteBeforePlayingTimeGetter, offsetProvider, inputTimingProvider);
						case NoteOperateType.SlideEndTrace:
							return new SlideEndTraceUpdater(note as ISlideNoteEnd, noteSimulateResult, judgementParameterDictionary, noteBeforePlayingTimeGetter, offsetProvider, inputTimingProvider);
						}
					}
				}
				else
				{
					switch (noteOperateType)
					{
					case NoteOperateType.SlideEndFlick:
						return new SlideEndFlickUpdater(note as ISlideNoteEnd, noteSimulateResult, judgementParameterDictionary, noteBeforePlayingTimeGetter, offsetProvider, inputTimingProvider);
					case NoteOperateType.SlideBeginFlick:
						return new SlideBeginFlickUpdater(note, noteSimulateResult, judgementParameterDictionary, noteBeforePlayingTimeGetter, offsetProvider, inputTimingProvider);
					case NoteOperateType.Flick:
						return new FlickUpdater(note, noteSimulateResult, judgementParameterDictionary, noteBeforePlayingTimeGetter, offsetProvider, inputTimingProvider);
					}
				}
			}
			else
			{
				switch (noteOperateType)
				{
				case NoteOperateType.SlideBegin:
					return CreateLongBeginUpdater(note, noteSimulateResult, judgementParameterDictionary, noteBeforePlayingTimeGetter, offsetProvider, inputTimingProvider);
				case NoteOperateType.Normal:
					return new NormalUpdater(note, noteSimulateResult, judgementParameterDictionary, noteBeforePlayingTimeGetter, offsetProvider, inputTimingProvider);
				case NoteOperateType.SlideEnd:
					return CreateLongEndUpdater(note, noteSimulateResult, judgementParameterDictionary, noteBeforePlayingTimeGetter, offsetProvider, inputTimingProvider);
				case NoteOperateType.SlideConnection:
					return new ConnectionUpdater(note as ILineConnectionNote, noteSimulateResult, judgementParameterDictionary, noteBeforePlayingTimeGetter, offsetProvider, inputTimingProvider);
				}
			}
			_003CPrivateImplementationDetails_003E.ThrowSwitchExpressionException(noteOperateType);
			throw null;
		}

		private static SlideBeginUpdater CreateLongBeginUpdater(INote note, NoteSimulateResult noteSimulateResult, IReadOnlyDictionary<NoteJudgementType, IJudgementTimingParameter> judgementParameterDictionary, INoteBeforePlayingTimeGetter noteBeforePlayingTimeGetter, IJudgementAreaOffsetProvider offsetProvider, IInputTimingProvider inputTimingProvider)
		{
			return new SlideBeginUpdater(note as ILineBeginNote, noteSimulateResult, judgementParameterDictionary, noteBeforePlayingTimeGetter, offsetProvider, inputTimingProvider);
		}

		private static SlideEndUpdater CreateLongEndUpdater(INote note, NoteSimulateResult noteSimulateResult, IReadOnlyDictionary<NoteJudgementType, IJudgementTimingParameter> judgementParameterDictionary, INoteBeforePlayingTimeGetter noteBeforePlayingTimeGetter, IJudgementAreaOffsetProvider offsetProvider, IInputTimingProvider inputTimingProvider)
		{
			return new SlideEndUpdater(note as ILineEndNote, noteSimulateResult, judgementParameterDictionary, noteBeforePlayingTimeGetter, offsetProvider, inputTimingProvider);
		}
	}
}
