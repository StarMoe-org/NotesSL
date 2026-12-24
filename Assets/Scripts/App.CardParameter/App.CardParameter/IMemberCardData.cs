using System.Collections.Generic;

namespace App.CardParameter
{
	public interface IMemberCardData
	{
		CardPower Power { get; }

		ParamCardType ParamCardType { get; }

		MusicType MusicType { get; }

		int Rank { get; }

		int RankGroup { get; }

		IReadOnlyList<long> BestMusicTagIds { get; }

		int CharacterRank { get; }

		int CharacterTotalRank { get; }
	}
}
