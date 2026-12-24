using System;
using System.Collections.Generic;
using System.Linq;

namespace App.CardParameter
{
	public class CardParameterCalculator
	{
		private readonly long _bpMusicTypeBonusBase;

		private readonly long _bpMusicTagBonusBase;

		private readonly long _bpTypeLinkBonusBase;

		private readonly IReadOnlyDictionary<int, int> _charaRankSortedBonusByRank;

		private readonly IReadOnlyDictionary<int, int> _charaTotalRankSortedBonusByRank;

		private readonly IReadOnlyDictionary<int, IReadOnlyDictionary<int, IMemberRankBonus>> _memberRankBonusDictionary;

		private readonly IReadOnlyDictionary<int, IReadOnlyDictionary<int, int>> _supportRankBonusDictionary;

		public CardParameterCalculator(long bpMusicTypeBonusBase, long bpMusicTagBonusBase, long bpTypeLinkBonusBase, IReadOnlyDictionary<int, int> charaRankSortedBonusByRank, IReadOnlyDictionary<int, int> charaTotalRankSortedBonusByRank, IReadOnlyDictionary<int, IReadOnlyDictionary<int, IMemberRankBonus>> memberRankBonusDictionary, IReadOnlyDictionary<int, IReadOnlyDictionary<int, int>> supportRankBonusDictionary)
		{
			_bpMusicTypeBonusBase = bpMusicTypeBonusBase;
			_bpMusicTagBonusBase = bpMusicTagBonusBase;
			_bpTypeLinkBonusBase = bpTypeLinkBonusBase;
			_charaRankSortedBonusByRank = charaRankSortedBonusByRank;
			_charaTotalRankSortedBonusByRank = charaTotalRankSortedBonusByRank;
			_memberRankBonusDictionary = memberRankBonusDictionary;
			_supportRankBonusDictionary = supportRankBonusDictionary;
		}

		public CardPower GetCharacterRankBonus(int characterRank)
		{
			IReadOnlyDictionary<int, int> charaRankSortedBonusByRank = _charaRankSortedBonusByRank;
			int characterRank2 = characterRank;
			return CardPower.CreateSingleValue(charaRankSortedBonusByRank.LastOrDefault((KeyValuePair<int, int> x) => characterRank2 >= x.Key).Value);
		}

		public CardPower GetCharacterTotalRankBonus(int characterTotalRank)
		{
			IReadOnlyDictionary<int, int> charaTotalRankSortedBonusByRank = _charaTotalRankSortedBonusByRank;
			int characterTotalRank2 = characterTotalRank;
			return CardPower.CreateSingleValue(charaTotalRankSortedBonusByRank.LastOrDefault((KeyValuePair<int, int> x) => characterTotalRank2 >= x.Key).Value);
		}

		public CardPower GetTypeLinkBonusPercent(IMemberCardData member, ISupportCardData support)
		{
			long bPPerformance;
			long bPTechnique;
			long bPVisual;
			if (member != null)
			{
				if (support == null)
				{
					bPPerformance = CardPower.Empty.BPPerformance;
					bPTechnique = CardPower.Empty.BPTechnique;
					bPVisual = CardPower.Empty.BPVisual;
					return CardPower.Empty;
				}
				if (member.ParamCardType != support.ParamCardType)
				{
					bPPerformance = CardPower.Empty.BPPerformance;
					bPTechnique = CardPower.Empty.BPTechnique;
					bPVisual = CardPower.Empty.BPVisual;
					return CardPower.Empty;
				}
				if (!_supportRankBonusDictionary.TryGetValue(support.RankGroup, out var value))
				{
					bPPerformance = CardPower.Empty.BPPerformance;
					bPTechnique = CardPower.Empty.BPTechnique;
					bPVisual = CardPower.Empty.BPVisual;
					return CardPower.Empty;
				}
				int rank = support.Rank;
				if (!value.TryGetValue(rank, out var value2))
				{
					bPPerformance = CardPower.Empty.BPPerformance;
					bPTechnique = CardPower.Empty.BPTechnique;
					bPVisual = CardPower.Empty.BPVisual;
					return CardPower.Empty;
				}
				long bpTypeLinkBonusBase = _bpTypeLinkBonusBase;
				return new CardPower(bpTypeLinkBonusBase + value2, bpTypeLinkBonusBase + value2, bpTypeLinkBonusBase + value2);
			}
			bPPerformance = CardPower.Empty.BPPerformance;
			bPTechnique = CardPower.Empty.BPTechnique;
			bPVisual = CardPower.Empty.BPVisual;
			return CardPower.Empty;
		}

		public SlotPowerResult CalculateSlotPower(IMemberCardData member, ISupportCardData support, IMusicData music, IPlayerBonusData playerBonus)
		{
			if (member != null)
			{
				CardPower power = member.Power;
				int rank = member.Rank;
				int rankGroup = member.RankGroup;
				CardPower cardPower = power + (power * (playerBonus?.MemberEventBonus ?? CardPower.Empty)).ToFloor();
				string message;
				if (_memberRankBonusDictionary.TryGetValue(rankGroup, out var value))
				{
					if (value.TryGetValue(rank, out var value2))
					{
						CardPower characterRankBonus = GetCharacterRankBonus(member.CharacterRank);
						CardPower characterTotalRankBonus = GetCharacterTotalRankBonus(member.CharacterTotalRank);
						int num;
						int num2;
						if (playerBonus != null)
						{
							num = playerBonus.MusicMemoryBonus;
							num2 = playerBonus.CharacterMemoryBonus;
						}
						else
						{
							num2 = 0;
							num = 0;
						}
						CardPower cardPower2 = CardPower.CreateSingleValue(num2 + num);
						CardPower cardPower3 = cardPower + characterRankBonus + characterTotalRankBonus + cardPower2;
						CardPower cardPower4 = (support?.PowerBonusPercent ?? CardPower.Empty) + (playerBonus?.SnapEventBonus ?? CardPower.Empty);
						CardPower cardPower5 = (cardPower3 * cardPower4).ToFloor();
						CardPower cardPower6 = (cardPower3 * (playerBonus?.BandItemBonus ?? CardPower.Empty)).ToFloor();
						CardPower cardPower7 = playerBonus?.LeaderSkillBonus ?? CardPower.Empty;
						CardPower cardPower8 = (cardPower3 * cardPower7).ToFloor();
						CardPower typeLinkBonusPercent = GetTypeLinkBonusPercent(member, support);
						CardPower cardPower9 = (cardPower3 * typeLinkBonusPercent).ToFloor();
						CardPower cardPower10;
						long bPPerformance;
						long bPVisual;
						long bPTechnique;
						if (music != null)
						{
							if (member.MusicType != MusicType.All)
							{
								if (music.ParamMusicType == MusicType.All)
								{
									long bPMusicTypeBonus = value2.BPMusicTypeBonus;
									long bpMusicTypeBonusBase = _bpMusicTypeBonusBase;
									long num3 = bpMusicTypeBonusBase + bPMusicTypeBonus;
									long num4 = bpMusicTypeBonusBase + bPMusicTypeBonus;
									long num5 = bpMusicTypeBonusBase + bPMusicTypeBonus;
									cardPower10 = new CardPower(bpMusicTypeBonusBase + bPMusicTypeBonus, bpMusicTypeBonusBase + bPMusicTypeBonus, bpMusicTypeBonusBase + bPMusicTypeBonus);
									bPPerformance = num5;
									bPVisual = num4;
									bPTechnique = num3;
								}
								else if (member.MusicType == music.ParamMusicType)
								{
									long bPMusicTypeBonus = value2.BPMusicTypeBonus;
									long bpMusicTypeBonusBase = _bpMusicTypeBonusBase;
									long num6 = bpMusicTypeBonusBase + bPMusicTypeBonus;
									long num7 = bpMusicTypeBonusBase + bPMusicTypeBonus;
									long num8 = bpMusicTypeBonusBase + bPMusicTypeBonus;
									cardPower10 = new CardPower(bpMusicTypeBonusBase + bPMusicTypeBonus, bpMusicTypeBonusBase + bPMusicTypeBonus, bpMusicTypeBonusBase + bPMusicTypeBonus);
									bPPerformance = num8;
									bPVisual = num7;
									bPTechnique = num6;
								}
								else
								{
									bPPerformance = CardPower.Empty.BPPerformance;
									bPTechnique = CardPower.Empty.BPTechnique;
									bPVisual = CardPower.Empty.BPVisual;
									cardPower10 = CardPower.Empty;
								}
							}
							else
							{
								long bPMusicTypeBonus = value2.BPMusicTypeBonus;
								long bpMusicTypeBonusBase = _bpMusicTypeBonusBase;
								long num9 = bpMusicTypeBonusBase + bPMusicTypeBonus;
								long num10 = bpMusicTypeBonusBase + bPMusicTypeBonus;
								long num11 = bpMusicTypeBonusBase + bPMusicTypeBonus;
								cardPower10 = new CardPower(bpMusicTypeBonusBase + bPMusicTypeBonus, bpMusicTypeBonusBase + bPMusicTypeBonus, bpMusicTypeBonusBase + bPMusicTypeBonus);
								bPPerformance = num11;
								bPVisual = num10;
								bPTechnique = num9;
							}
						}
						else
						{
							bPPerformance = CardPower.Empty.BPPerformance;
							bPTechnique = CardPower.Empty.BPTechnique;
							bPVisual = CardPower.Empty.BPVisual;
							cardPower10 = CardPower.Empty;
						}
						CardPower cardPower11 = (cardPower3 * cardPower10).ToFloor();
						IReadOnlyList<long> bestMusicTagIds = member.BestMusicTagIds;
						long bPPerformance2;
						long bPTechnique2;
						long bPVisual2;
						CardPower cardPower12;
						if (music != null)
						{
							IReadOnlyList<long> bestMusicTagIds2 = music.BestMusicTagIds;
							if (bestMusicTagIds == null)
							{
								bPPerformance2 = CardPower.Empty.BPPerformance;
								bPTechnique2 = CardPower.Empty.BPTechnique;
								bPVisual2 = CardPower.Empty.BPVisual;
								cardPower12 = CardPower.Empty;
							}
							else if (bestMusicTagIds2 == null)
							{
								bPPerformance2 = CardPower.Empty.BPPerformance;
								bPTechnique2 = CardPower.Empty.BPTechnique;
								bPVisual2 = CardPower.Empty.BPVisual;
								cardPower12 = CardPower.Empty;
							}
							else
							{
								int count = bestMusicTagIds.Count;
								int count2 = bestMusicTagIds2.Count;
								if (count < 1)
								{
									bPPerformance2 = CardPower.Empty.BPPerformance;
									bPTechnique2 = CardPower.Empty.BPTechnique;
									bPVisual2 = CardPower.Empty.BPVisual;
									cardPower12 = CardPower.Empty;
								}
								else
								{
									int num12 = 0;
									while (true)
									{
										long num13 = bestMusicTagIds[num12];
										if (!(count2 < 1))
										{
											int num14 = 0;
											while (num13 != bestMusicTagIds2[num14])
											{
												if (num14 + 1 == count2)
												{
													goto IL_08e3;
												}
												num14++;
											}
											long bPTagBonus = value2.BPTagBonus;
											long bpMusicTagBonusBase = _bpMusicTagBonusBase;
											long num15 = bpMusicTagBonusBase + bPTagBonus;
											long num16 = bpMusicTagBonusBase + bPTagBonus;
											long num17 = bpMusicTagBonusBase + bPTagBonus;
											cardPower12 = new CardPower(bpMusicTagBonusBase + bPTagBonus, bpMusicTagBonusBase + bPTagBonus, bpMusicTagBonusBase + bPTagBonus);
											bPVisual2 = num17;
											bPTechnique2 = num16;
											bPPerformance2 = num15;
											break;
										}
										IL_08e3:
										if (num12 + 1 != count)
										{
											num12++;
											continue;
										}
										bPPerformance2 = CardPower.Empty.BPPerformance;
										bPTechnique2 = CardPower.Empty.BPTechnique;
										bPVisual2 = CardPower.Empty.BPVisual;
										cardPower12 = CardPower.Empty;
										break;
									}
								}
							}
						}
						else
						{
							bPPerformance2 = CardPower.Empty.BPPerformance;
							bPTechnique2 = CardPower.Empty.BPTechnique;
							bPVisual2 = CardPower.Empty.BPVisual;
							cardPower12 = CardPower.Empty;
						}
						CardPower cardPower13 = (cardPower3 * cardPower12).ToFloor();
						CardPower cardPower14;
						if (playerBonus != null)
						{
							int vipBonus = playerBonus.VipBonus;
							cardPower14 = new CardPower(vipBonus, vipBonus, vipBonus);
						}
						else
						{
							cardPower14 = default;
						}
						CardPower cardPower15 = (cardPower3 * cardPower14).ToFloor();
						return new SlotPowerResult(cardPower + characterRankBonus + characterTotalRankBonus + cardPower5 + cardPower6 + cardPower9 + cardPower11 + cardPower13 + cardPower8 + cardPower2 + cardPower15, cardPower, characterRankBonus, characterTotalRankBonus, cardPower5, cardPower9, cardPower6, cardPower11, cardPower13, cardPower8, cardPower2, cardPower15, cardPower4, new CardPower
						{
							_BPPerformance = bPPerformance,
							_BPTechnique = bPTechnique,
							_BPVisual = bPVisual
						}, new CardPower
						{
							_BPPerformance = bPPerformance2,
							_BPTechnique = bPTechnique2,
							_BPVisual = bPVisual2
						}, typeLinkBonusPercent, cardPower7, cardPower14);
					}
					message = $"Rank {rank} not found for RankGroup {rankGroup}";
				}
				else
				{
					message = $"RankGroup {rankGroup} not found in memberRankBonusDictionary";
				}
				throw new ArgumentException(message);
			}
			return new SlotPowerResult(CardPower.Empty, CardPower.Empty, CardPower.Empty, CardPower.Empty, CardPower.Empty, CardPower.Empty, CardPower.Empty, CardPower.Empty, CardPower.Empty, CardPower.Empty, CardPower.Empty, CardPower.Empty, CardPower.Empty, CardPower.Empty, CardPower.Empty, CardPower.Empty, CardPower.Empty, CardPower.Empty);
		}

		public DeckPowerResult CalculateDeckPower(IReadOnlyList<IMemberCardData> members, IReadOnlyList<ISupportCardData> supports, IReadOnlyList<IPlayerBonusData> playerBonuses, IMusicData music)
		{
			string paramName;
			string message;
			if (members != null)
			{
				if (members.Count != 5)
				{
					paramName = "members";
					message = "members array must have exactly 5 elements";
				}
				else if (supports != null && supports.Count >= 6)
				{
					paramName = "supports";
					message = "supports array must be null or have 5 or fewer elements";
				}
				else if (playerBonuses != null)
				{
					if (playerBonuses.Count == 5)
					{
						SlotPowerResult[] array = new SlotPowerResult[5];
						CardPower empty = CardPower.Empty;
						CardPower empty2 = CardPower.Empty;
						long num = 0L;
						int num2 = 0;
						CardPower totalBasePower = empty;
						CardPower totalCharacterRankBonusPower = empty;
						CardPower totalCharacterTotalRankBonusPower = empty;
						CardPower totalSupportCardBonusPower = empty;
						CardPower totalTypeLinkBonusPower = empty;
						CardPower totalBandItemBonusPower = empty;
						CardPower totalMusicTagBonusPower = empty2;
						CardPower totalLeaderSkillBonusPower = empty2;
						CardPower totalMemoryBonusPower = empty2;
						CardPower totalVipBonusPower = empty2;
						while (true)
						{
							SlotPowerResult slotPowerResult = CalculateSlotPower(support: (supports == null || num >= supports.Count) ? null : supports[num2], member: members[num2], music: music, playerBonus: playerBonuses[num2]);
							if (array == null)
							{
								throw new NullReferenceException();
							}
							if (slotPowerResult != null && !(slotPowerResult is SlotPowerResult))
							{
								throw new ArrayTypeMismatchException();
							}
							array[(nint)num] = slotPowerResult;
							empty += slotPowerResult.TotalPower;
							totalBasePower += slotPowerResult.BasePower;
							totalCharacterRankBonusPower += slotPowerResult.CharacterRankBonusPower;
							totalCharacterTotalRankBonusPower += slotPowerResult.CharacterTotalRankBonusPower;
							totalSupportCardBonusPower += slotPowerResult.SupportCardBonusPower;
							totalTypeLinkBonusPower += slotPowerResult.TypeLinkBonusPower;
							totalBandItemBonusPower += slotPowerResult.BandItemBonusPower;
							empty2 += slotPowerResult.MusicTypeBonusPower;
							totalMusicTagBonusPower += slotPowerResult.MusicTagBonusPower;
							totalLeaderSkillBonusPower += slotPowerResult.LeaderSkillBonusPower;
							totalMemoryBonusPower += slotPowerResult.MemoryBonusPower;
							totalVipBonusPower += slotPowerResult.VipBonusPower;
							if (num + 1L == 5L)
							{
								break;
							}
							num++;
							num2++;
						}
						return new DeckPowerResult(array, empty, totalBasePower, totalCharacterRankBonusPower, totalCharacterTotalRankBonusPower, totalSupportCardBonusPower, totalTypeLinkBonusPower, totalBandItemBonusPower, empty2, totalMusicTagBonusPower, totalLeaderSkillBonusPower, totalMemoryBonusPower, totalVipBonusPower);
					}
					paramName = "playerBonuses";
					message = "playerBonuses array must have exactly 5 elements";
				}
				else
				{
					paramName = "playerBonuses";
					message = "playerBonuses array must have exactly 5 elements";
				}
			}
			else
			{
				paramName = "members";
				message = "members array must have exactly 5 elements";
			}
			throw new ArgumentException(message, paramName);
		}
	}
}
