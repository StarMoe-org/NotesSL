using System.Runtime.CompilerServices;
using App.CardParameter;
using Cpp2CS.Layouts;

namespace App
{
	public readonly struct BonusData : IPlayerBonusData
	{
		private readonly CardPower _LeaderSkillBonus;

		private readonly CardPower _MemberEventBonus;

		public CardPower BandItemBonus { get; }

		public CardPower LeaderSkillBonus => _LeaderSkillBonus;

		public int MusicMemoryBonus { get; }

		public int CharacterMemoryBonus { get; }

		public CardPower MemberEventBonus => _MemberEventBonus;

		public CardPower SnapEventBonus { get; }

		public int VipBonus { get; }

		public BonusData(CardPower bandItemBonus, CardPower leaderSkillBonus, int musicMemoryBonus, int characterMemoryBonus, CardPower memberEventBonus, CardPower snapEventBonus, int vipBonus)
		{
			BandItemBonus = bandItemBonus;
			MusicMemoryBonus = musicMemoryBonus;
			CharacterMemoryBonus = characterMemoryBonus;
			_LeaderSkillBonus = leaderSkillBonus;
			_MemberEventBonus = memberEventBonus;
			VipBonus = vipBonus;
			SnapEventBonus = snapEventBonus;
		}
	}
}
