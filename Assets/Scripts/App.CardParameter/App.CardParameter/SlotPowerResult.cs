using System;

namespace App.CardParameter
{
	public class SlotPowerResult
	{
		public CardPower TotalPower { get; }

		public CardPower BasePower { get; }

		public CardPower CharacterRankBonusPower { get; }

		public CardPower CharacterTotalRankBonusPower { get; }

		public CardPower SupportCardBonusPower { get; }

		public CardPower TypeLinkBonusPower { get; }

		public CardPower BandItemBonusPower { get; }

		public CardPower MusicTypeBonusPower { get; }

		public CardPower MusicTagBonusPower { get; }

		public CardPower LeaderSkillBonusPower { get; }

		public CardPower MemoryBonusPower { get; }

		public CardPower VipBonusPower { get; }

		public CardPower SupportCardBonusPercent { get; }

		public CardPower MusicTypeBonusPercent { get; }

		public CardPower MusicTagBonusPercent { get; }

		public CardPower TypeLinkBonusPercent { get; }

		public CardPower LeaderSkillBonusPercent { get; }

		public CardPower VipBonusPercent { get; }

		public SlotPowerResult(CardPower totalPower, CardPower basePower, CardPower characterRankBonusPower, CardPower characterTotalRankBonusPower, CardPower supportCardBonusPower, CardPower typeLinkBonusPower, CardPower bandItemBonusPower, CardPower musicTypeBonusPower, CardPower musicTagBonusPower, CardPower leaderSkillBonusPower, CardPower memoryBonusPower, CardPower vipBonusPower, CardPower supportCardBonusPercent, CardPower musicTypeBonusPercent, CardPower musicTagBonusPercent, CardPower typeLinkBonusPercent, CardPower leaderSkillBonusPercent, CardPower vipBonusPercent)
		{
			TotalPower = totalPower;
			BasePower = basePower;
			CharacterRankBonusPower = characterRankBonusPower;
			CharacterTotalRankBonusPower = characterTotalRankBonusPower;
			SupportCardBonusPower = supportCardBonusPower;
			TypeLinkBonusPower = typeLinkBonusPower;
			BandItemBonusPower = bandItemBonusPower;
			MusicTypeBonusPower = musicTypeBonusPower;
			MusicTagBonusPower = musicTagBonusPower;
			LeaderSkillBonusPower = leaderSkillBonusPower;
			MemoryBonusPower = memoryBonusPower;
			VipBonusPower = vipBonusPower;
			SupportCardBonusPercent = supportCardBonusPercent;
			MusicTypeBonusPercent = musicTypeBonusPercent;
			MusicTagBonusPercent = musicTagBonusPercent;
			TypeLinkBonusPercent = typeLinkBonusPercent;
			LeaderSkillBonusPercent = leaderSkillBonusPercent;
			VipBonusPercent = vipBonusPercent;
		}

		public override string ToString()
		{
			string[] array = new string[13]
			{
				"SlotPowerResult[", null, null, null, null, null, null, null, null, null,
				null, null, null
			};
			string text = $"Total={TotalPower.Total}, ";
			if ((uint)array.Length >> 1 << 1 == 0)
			{
				throw new IndexOutOfRangeException();
			}
			array[1] = text;
			array[2] = $"Base={BasePower.Total}, ";
			string text2 = $"CharRank={CharacterRankBonusPower.Total}, ";
			if ((uint)array.Length >> 2 << 2 == 0)
			{
				throw new IndexOutOfRangeException();
			}
			array[3] = text2;
			array[4] = $"CharTotalRank={CharacterTotalRankBonusPower.Total}, ";
			array[5] = $"Support={SupportCardBonusPower.Total}, ";
			array[6] = $"TypeLink={TypeLinkBonusPower.Total}, ";
			string text3 = $"BandItem={BandItemBonusPower.Total}, ";
			if ((uint)array.Length >> 3 << 3 == 0)
			{
				throw new IndexOutOfRangeException();
			}
			array[7] = text3;
			array[8] = $"MusicType={MusicTypeBonusPower.Total}, ";
			array[9] = $"MusicTag={MusicTagBonusPower.Total}, ";
			array[10] = $"LeaderSkill={LeaderSkillBonusPower.Total}, ";
			array[11] = $"Memory={MemoryBonusPower.Total}], ";
			array[12] = $"Vip={VipBonusPower.Total}]";
			return string.Concat(array);
		}
	}
}
