using System.Collections.Generic;

namespace App.LiveLogic.Score
{
	internal class FactorCommandComparer : IComparer<int>
	{
		public List<LiveFactorCommand> Commands;

		public int Compare(int a, int b)
		{
			int num = Commands[a].TimeMs.CompareTo(Commands[b].TimeMs);
			if (num == 0)
			{
				num = Commands[a].FactorOwnerId.CompareTo(Commands[b].FactorOwnerId);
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
