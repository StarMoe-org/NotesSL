namespace App.CardParameter
{
	public class DeckPowerResult
	{
		public SlotPowerResult[] Slots { get; }

		public CardPower Total { get; }

		public CardPower TotalBasePower { get; }

		public CardPower TotalCharacterRankBonusPower { get; }

		public CardPower TotalCharacterTotalRankBonusPower { get; }

		public CardPower TotalSupportCardBonusPower { get; }

		public CardPower TotalTypeLinkBonusPower { get; }

		public CardPower TotalBandItemBonusPower { get; }

		public CardPower TotalMusicTypeBonusPower { get; }

		public CardPower TotalMusicTagBonusPower { get; }

		public CardPower TotalLeaderSkillBonusPower { get; }

		public CardPower TotalMemoryBonusPower { get; }

		public CardPower TotalVipBonusPower { get; }

		public DeckPowerResult(SlotPowerResult[] slots, CardPower total, CardPower totalBasePower, CardPower totalCharacterRankBonusPower, CardPower totalCharacterTotalRankBonusPower, CardPower totalSupportCardBonusPower, CardPower totalTypeLinkBonusPower, CardPower totalBandItemBonusPower, CardPower totalMusicTypeBonusPower, CardPower totalMusicTagBonusPower, CardPower totalLeaderSkillBonusPower, CardPower totalMemoryBonusPower, CardPower totalVipBonusPower)
		{
			Slots = slots;
			Total = total;
			TotalBasePower = totalBasePower;
			TotalCharacterRankBonusPower = totalCharacterRankBonusPower;
			TotalCharacterTotalRankBonusPower = totalCharacterTotalRankBonusPower;
			TotalSupportCardBonusPower = totalSupportCardBonusPower;
			TotalTypeLinkBonusPower = totalTypeLinkBonusPower;
			TotalBandItemBonusPower = totalBandItemBonusPower;
			TotalMusicTypeBonusPower = totalMusicTypeBonusPower;
			TotalMusicTagBonusPower = totalMusicTagBonusPower;
			TotalLeaderSkillBonusPower = totalLeaderSkillBonusPower;
			TotalMemoryBonusPower = totalMemoryBonusPower;
			TotalVipBonusPower = totalVipBonusPower;
		}
	}
}
