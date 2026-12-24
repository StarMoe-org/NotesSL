using System.Collections.Generic;
using App.LiveBase;
using FTLiveSimulator;

namespace App.LiveLogic.Gekisou
{
	public class GekisouRange : IReadOnlyGekisouRange
	{
		public int Index { get; }

		public IReadOnlyMusicScorePosition StartPosition { get; }

		public IReadOnlyMusicScorePosition EndPosition { get; }

		public IReadOnlyList<INote> TargetJudgementNoteList { get; }

		public GekisouMissionType GekisouMissionType { get; }

		public GekisouRange(int index, IReadOnlyMusicScorePosition startPosition, IReadOnlyMusicScorePosition endPosition, IReadOnlyList<INote> targetJudgementNoteList, GekisouMissionType missionType)
		{
			Index = index;
			StartPosition = startPosition;
			EndPosition = endPosition;
			TargetJudgementNoteList = targetJudgementNoteList;
			GekisouMissionType = missionType;
		}
	}
}
