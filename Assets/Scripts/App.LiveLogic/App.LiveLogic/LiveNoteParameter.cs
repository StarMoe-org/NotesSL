using System.Collections.Generic;
using App.LiveBase;

namespace App.LiveLogic
{
	public class LiveNoteParameter : ILiveNoteParameter
	{
		public NoteExType NoteExType { get; private set; }

		public bool IsAssistJudgement { get; private set; }

		public int DynamicPairNoteId { get; private set; } = -1;

		public int MusicScoreLevel { get; }

		public LiveNoteParameter(int musicScoreLevel)
		{
			MusicScoreLevel = musicScoreLevel;
		}

		public void EnableAssistJudgementFlag()
		{
			IsAssistJudgement = true;
		}

		public void Clear()
		{
			NoteExType = NoteExType.None;
			DynamicPairNoteId = -1;
			IsAssistJudgement = false;
		}
	}
}
