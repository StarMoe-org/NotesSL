using System.Collections.Generic;
using App.LiveBase;

namespace App.Live
{
	public class LiveCharacterVoiceSet : IReadOnlyLiveCharacterVoiceSet
	{
		private class VoiceVariation
		{
			public long liveSkillVoiceId;

			public long gekisouSkillVoiceId;

			public IReadOnlyDictionary<GekisouMissionType, long> gekisouVoiceIds;

			public VoiceVariation(long liveSkillVoiceId, long gekisouSkillVoiceId, Dictionary<GekisouMissionType, long> gekisouVoiceIds)
			{
				this.gekisouVoiceIds = gekisouVoiceIds;
				this.liveSkillVoiceId = liveSkillVoiceId;
				this.gekisouSkillVoiceId = gekisouSkillVoiceId;
			}
		}

		private readonly Dictionary<long, VoiceVariation> _dictionary = new Dictionary<long, VoiceVariation>(5);

		private readonly List<long> _characterIds = new List<long>(5);

		public IReadOnlyList<long> ChacheCharacterIds => _characterIds;

		public void AddVoice(long characterId, long liveSkillVoiceId, long gekisouTopVoiceId, Dictionary<GekisouMissionType, long> gekisouVoices)
		{
			if (!_characterIds.Contains(characterId))
			{
				_characterIds.Add(characterId);
				_dictionary.Add(characterId, new VoiceVariation(liveSkillVoiceId, gekisouTopVoiceId, gekisouVoices));
			}
		}

		public long GetLiveSkillVoiceId(long characterId)
		{
			if (_dictionary.TryGetValue(characterId, out var value))
			{
				return value.liveSkillVoiceId;
			}
			return -1L;
		}

		public long GetGekisouTopVoiceId(long characterId)
		{
			if (_dictionary.TryGetValue(characterId, out var value))
			{
				return value.gekisouSkillVoiceId;
			}
			return -1L;
		}

		public IReadOnlyDictionary<GekisouMissionType, long> GetGekisouVoiceDictionary(long characterId)
		{
			if (_dictionary.TryGetValue(characterId, out var value))
			{
				return value.gekisouVoiceIds;
			}
			return null;
		}
	}
}
