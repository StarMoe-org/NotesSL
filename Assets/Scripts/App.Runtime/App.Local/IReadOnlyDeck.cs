using System.Collections.Generic;

namespace App.Local
{
	public interface IReadOnlyDeck
	{
		IReadOnlyList<int> MemberCardIDs { get; }

		IReadOnlyList<int> SupportCardIDs { get; }
	}
}
