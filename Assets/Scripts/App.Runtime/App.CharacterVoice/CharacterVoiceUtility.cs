using App.Local;
using App.Master;
using Fwk.Generic;
using ZLinq;

namespace App.CharacterVoice
{
	public static class CharacterVoiceUtility
	{
		public static bool IsLocked(MasterLiveStartCharacterVoice data)
		{
			return IsLockedByCharacterRank(data.CharacterId, data.UnlockCharacterRank);
		}

		private static bool IsLockedByCharacterRank(long characterId, int unlockCharacterRank)
		{
			if (unlockCharacterRank >= 1)
			{
				return SingletonBase<LocalData>.Instance.Cache.Player.GetCharacter(characterId).Rank.Value < unlockCharacterRank;
			}
			return false;
		}
	}
}
