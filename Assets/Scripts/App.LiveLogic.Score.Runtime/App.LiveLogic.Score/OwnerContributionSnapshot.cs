using System;
using System.Collections.Generic;
using MessagePack;

namespace App.LiveLogic.Score
{
	[Serializable]
	[MessagePackObject(false)]
	public class OwnerContributionSnapshot
	{
		[Key(0)]
		public int TimeMs;

		[Key(1)]
		public Dictionary<int, int> Contributions;

		[Key(2)]
		public int TotalScore;

		[Key(3)]
		public int Combo;

		[Key(4)]
		public int GekisouBonus;

		public OwnerContributionSnapshot()
		{
			Contributions = new Dictionary<int, int>();
		}
	}
}
