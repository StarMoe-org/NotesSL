using System.Collections.Generic;

namespace FTLiveSimulator
{
	public interface IReadOnlyMusicScore
	{
		int LaneCount { get; }

		IReadOnlyMusicScorePosition LastTimingNotePosition { get; }

		IReadOnlyDictionary<int, INote> NoteDictionary { get; }

		IReadOnlyDictionary<int, INoteLine> NoteLineDictionary { get; }

		IReadOnlyList<BPMChangeEvent> BpmChangeEventList { get; }

		IReadOnlyList<BarChangeEvent> BarChangeEventList { get; }

		IReadOnlyList<int> BarLineTimeMsList { get; }

		IReadOnlyList<IFever> FeverList { get; }

		IReadOnlyList<SkillEvent> SkillEventList { get; }

		IReadOnlyList<CallChangeEvent> CallChangeEventList { get; }

		float GetBPM(int timeMs);

		IReadOnlyMusicScorePosition GetMusicScorePositionFromTimeMs(int timeMs);

		IReadOnlyList<INote> GetNoteFromRangeAlloc(int fromTimeMs, int toTimeMs);
	}
}
