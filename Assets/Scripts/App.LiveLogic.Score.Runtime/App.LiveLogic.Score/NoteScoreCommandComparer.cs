using System.Collections.Generic;

namespace App.LiveLogic.Score
{
	internal class NoteScoreCommandComparer : IComparer<int>
	{
		public List<LiveNoteScoreCommand> Commands;

		public int Compare(int a, int b)
		{
			int num = Commands[a].TimeMs.CompareTo(Commands[b].TimeMs);
			if (num == 0)
			{
				num = Commands[a].NoteId.CompareTo(Commands[b].NoteId);
				if (num != 0)
				{
					return num;
				}
				num = ((int)a).CompareTo(b);
			}
			return num;
		}
	}
}
