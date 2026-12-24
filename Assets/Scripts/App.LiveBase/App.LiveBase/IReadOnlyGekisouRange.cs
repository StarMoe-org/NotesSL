using System.Collections.Generic;
using FTLiveSimulator;

namespace App.LiveBase
{
	public interface IReadOnlyGekisouRange
	{
		int Index { get; }

		IReadOnlyMusicScorePosition StartPosition { get; }

		IReadOnlyMusicScorePosition EndPosition { get; }

		IReadOnlyList<INote> TargetJudgementNoteList { get; }

		GekisouMissionType GekisouMissionType { get; }
	}
}
