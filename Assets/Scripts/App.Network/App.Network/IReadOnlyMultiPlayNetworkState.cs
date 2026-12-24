using System.Collections.Generic;

namespace App.Network
{
	public interface IReadOnlyMultiPlayNetworkState
	{
		int PlayerCount { get; }

		int GetMyIndex();

		int GetPlayerColorIndex(int index);

		int GetMyPlayerRank(int timingMs);
	}
}
