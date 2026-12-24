using System.Collections.Generic;
using App.LiveBase;

namespace App.Live
{
	public interface IReadOnlyLiveCharacterVoiceSet
	{
		IReadOnlyList<long> ChacheCharacterIds { get; }

		long GetLiveSkillVoiceId(long characterId);

		long GetGekisouTopVoiceId(long characterId);

		IReadOnlyDictionary<GekisouMissionType, long> GetGekisouVoiceDictionary(long characterId);
	}
}
