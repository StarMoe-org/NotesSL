using System;
using System.Collections.Generic;
using Fwk.Master;
using ZLinq;

namespace App.Master
{
	[Serializable]
	public sealed class MasterLiveGekisouVoiceBox : MasterDataModelBox<MasterLiveGekisouVoice, long>
	{
		private static readonly IReadOnlyList<MasterLiveGekisouVoice> Empty = Array.Empty<MasterLiveGekisouVoice>();

		private readonly Dictionary<long, IReadOnlyList<MasterLiveGekisouVoice>> _voicesByCharacterId = new Dictionary<long, IReadOnlyList<MasterLiveGekisouVoice>>();

		public static MasterLiveGekisouVoiceBox Load()
		{
			return MasterDataModelBox<MasterLiveGekisouVoice, long>.Load<MasterLiveGekisouVoiceBox>("MasterLiveGekisouVoice");
		}

		protected override void OnChange()
		{
			_voicesByCharacterId.Clear();
		}

		public IReadOnlyList<MasterLiveGekisouVoice> GetByCharacterId(long characterId)
		{
			Dictionary<long, IReadOnlyList<MasterLiveGekisouVoice>> voicesByCharacterId = _voicesByCharacterId;
			long characterId2 = characterId;
			IReadOnlyList<MasterLiveGekisouVoice> readOnlyList;
			if (voicesByCharacterId.TryGetValue(characterId, out var value))
			{
				readOnlyList = value;
			}
			else
			{
				List<MasterLiveGekisouVoice> list = (from x in this.AsValueEnumerable()
					where x.CharacterID == characterId2
					select x).ToList();
				readOnlyList = ((list.Count <= 0) ? Empty : list);
				_voicesByCharacterId.Add(characterId2, readOnlyList);
			}
			return readOnlyList;
		}
	}
}
