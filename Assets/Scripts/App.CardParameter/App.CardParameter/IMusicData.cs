using System.Collections.Generic;

namespace App.CardParameter
{
	public interface IMusicData
	{
		MusicType ParamMusicType { get; }

		IReadOnlyList<long> BestMusicTagIds { get; }
	}
}
