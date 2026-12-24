namespace App.CardParameter
{
	public interface IPlayerBonusData
	{
		CardPower BandItemBonus { get; }

		CardPower LeaderSkillBonus { get; }

		int MusicMemoryBonus { get; }

		int CharacterMemoryBonus { get; }

		CardPower MemberEventBonus { get; }

		CardPower SnapEventBonus { get; }

		int VipBonus { get; }
	}
}
