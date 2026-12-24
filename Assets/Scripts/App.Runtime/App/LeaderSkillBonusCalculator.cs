using System;
using System.Collections.Generic;
using App.CardParameter;
using App.LiveBase;
using App.LiveLogic.Skill;
using App.Local;
using App.Master;
using Fwk.Generic;
using ZLinq;
using ZLinq.Linq;

namespace App
{
	public static class LeaderSkillBonusCalculator
	{
		public static CardPower[] CalculateLeaderSkillBonus(IReadOnlyList<MasterLeaderSkillEffect> effects, IReadOnlyList<IReadOnlyMemberCard> members, int leaderMemberIndex, IMusicData? music = null)
		{
			CardPower[] array = new CardPower[5];
			long num = 0L;
			while (true)
			{
				if ((uint)num >= (uint)array.Length)
				{
					throw new IndexOutOfRangeException();
				}
				array[(nint)num] = CardPower.Empty;
				if (num + 1L == 5L)
				{
					break;
				}
				num++;
			}
			if (effects != null)
			{
				if (effects.Count == 0)
				{
					return array;
				}
				long[] array2 = new long[15];
				MasterLoader instance = SingletonBase<MasterLoader>.Instance;
				ValueEnumerable<FromEnumerable<MasterLeaderSkillEffect>, MasterLeaderSkillEffect> valueEnumerable = effects.AsValueEnumerable();
				ValueEnumerator<FromEnumerable<MasterLeaderSkillEffect>, MasterLeaderSkillEffect> enumerator = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable);
				long num7;
				int num8;
				using (FromEnumerable<MasterLeaderSkillEffect> fromEnumerable = valueEnumerable.Enumerator)
				{
					MasterLeaderSkillEffect current;
					while (fromEnumerable.TryGetNext(out current))
					{
						if (!CheckCondition(current.SkillConditionGroup, members, instance, music))
						{
							continue;
						}
						int effectValue = GetEffectValue(current, members, leaderMemberIndex, instance);
						IReadOnlyList<MasterSkillTarget> effectTargets = GetEffectTargets(current.SkillTargetIDs, instance);
						long num2 = 0L;
						int num3 = 0;
						while (true)
						{
							if (num2 < members.Count && members[num3] != null && IsTargetSlot(members[num3], effectTargets))
							{
								long num4 = ((num2 & 0x1FFFFFFFFFFFFFFFL) + ((num2 & 0xFFFFFFFFFFFFFFFL) << 1)) & 0x1FFFFFFFFFFFFFFFL;
								long num5 = num2 + ((num2 & 0x7FFFFFFFFFFFFFFFL) << 1);
								int num6 = array2.Length;
								if ((uint)num5 >= (uint)num6)
								{
									throw new IndexOutOfRangeException();
								}
								if ((uint)(num5 + 1L) >= (uint)num6)
								{
									throw new IndexOutOfRangeException();
								}
								if ((uint)(num5 + 2L) >= (uint)num6)
								{
									throw new IndexOutOfRangeException();
								}
								AccumulateEffectBP(current.SkillEffectType, effectValue, ref array2[(nint)num4], ref array2[(nint)((num4 + 1L) & 0x1FFFFFFFFFFFFFFFL)], ref array2[(nint)((num4 + 2L) & 0x1FFFFFFFFFFFFFFFL)]);
							}
							if (num2 + 1L == 5L)
							{
								break;
							}
							num2++;
							num3++;
						}
					}
					num7 = 0L;
					num8 = 2;
				}
				while (true)
				{
					int num9 = array2.Length;
					if ((uint)(num7 * 3L) >= (uint)num9)
					{
						throw new IndexOutOfRangeException();
					}
					if ((uint)(num7 * 3L + 1L) >= (uint)num9)
					{
						throw new IndexOutOfRangeException();
					}
					if ((uint)(num7 * 3L + 2L) >= (uint)num9)
					{
						throw new IndexOutOfRangeException();
					}
					array[(nint)num7] = CardPower.CreateBP(array2[(nint)(num8 + -2L)], array2[(nint)(num8 + -1L)], array2[num8]);
					if (num7 * 3L + 3L == 15L)
					{
						break;
					}
					num7++;
					num8 += 3;
				}
				return array;
			}
			return array;
		}

		private static void AccumulateEffectBP(SkillEffectType effectType, long effectValue, ref long bpPerformance, ref long bpTechnique, ref long bpVisual)
		{
			if (effectType <= (SkillEffectType)1499)
			{
				if (effectType <= SkillEffectType.BPMemberTechniqueUp)
				{
					if (effectType == SkillEffectType.BPMemberAllParameterUp)
					{
						goto IL_015b;
					}
					if (effectType != SkillEffectType.BPMemberTechniqueUp)
					{
						return;
					}
					goto IL_0133;
				}
				switch (effectType)
				{
				case SkillEffectType.BPMemberVisualUp:
					bpVisual += effectValue;
					return;
				default:
					return;
				case SkillEffectType.BPMemberPerformanceUp:
					break;
				}
			}
			else
			{
				if (effectType <= SkillEffectType.BPCumulativeMemberTechniqueUp)
				{
					if (effectType == SkillEffectType.BPCumulativeMemberAllParameterUp)
					{
						goto IL_015b;
					}
					if (effectType == SkillEffectType.BPCumulativeMemberTechniqueUp)
					{
						goto IL_0133;
					}
					return;
				}
				switch (effectType)
				{
				case SkillEffectType.BPCumulativeMemberVisualUp:
					bpVisual += effectValue;
					return;
				default:
					return;
				case SkillEffectType.BPCumulativeMemberPerformanceUp:
					break;
				}
			}
			bpPerformance += effectValue;
			return;
			IL_015b:
			bpPerformance += effectValue;
			bpTechnique += effectValue;
			bpVisual += effectValue;
			return;
			IL_0133:
			bpTechnique += effectValue;
		}

		private static int GetEffectValue(MasterLeaderSkillEffect effect, IReadOnlyList<IReadOnlyMemberCard> members, int leaderMemberIndex, MasterLoader masterLoader)
		{
			if (IsCumulativeLeaderSkillEffect(effect.SkillEffectType))
			{
				int num = EvaluateCumulativeCount(effect.SkillCumulativeConditionID, members, leaderMemberIndex, masterLoader);
				return effect.EffectValue * num;
			}
			return effect.EffectValue;
		}

		private static bool IsCumulativeLeaderSkillEffect(SkillEffectType effectType)
		{
			return (uint)effectType >> 2 << 2 == 1500;
		}

		private static bool CheckCondition(int skillConditionGroup, IReadOnlyList<IReadOnlyMemberCard> members, MasterLoader masterLoader, IMusicData? music)
		{
			if (skillConditionGroup >= 1)
			{
				IReadOnlyList<MasterSkillCondition> skillConditionsByGroup = masterLoader.Get<MasterSkillConditionSetBox>().GetSkillConditionsByGroup(skillConditionGroup);
				if (skillConditionsByGroup == null)
				{
					return true;
				}
				if (skillConditionsByGroup.Count == 0)
				{
					return true;
				}
				using ValueEnumerator<FromEnumerable<MasterSkillCondition>, MasterSkillCondition> valueEnumerator = skillConditionsByGroup.AsValueEnumerable().GetEnumerator<FromEnumerable<MasterSkillCondition>, MasterSkillCondition>();
				MasterSkillCondition current;
				do
				{
					bool flag = valueEnumerator.MoveNext();
					current = valueEnumerator.Current;
					if (!flag)
					{
						return true;
					}
				}
				while (CheckSingleCondition(current, members, masterLoader, music));
				return false;
			}
			return true;
		}

		private static bool CheckSingleCondition(MasterSkillCondition condition, IReadOnlyList<IReadOnlyMemberCard> members, MasterLoader masterLoader, IMusicData? music)
		{
			if (condition.ConditionType != SkillConditionType.None)
			{
				return CheckFormationCondition(targets: GetConditionTargets(condition.ConditionTargetIDs, masterLoader), conditionType: condition.ConditionType, members: members, music: music);
			}
			return true;
		}

		private static bool CheckFormationCondition(SkillConditionType conditionType, IReadOnlyList<IReadOnlyMemberCard> members, IReadOnlyList<MasterSkillTarget> targets, IMusicData? music)
		{
			if (targets != null)
			{
				if (targets.Count == 0)
				{
					return true;
				}
				switch (conditionType)
				{
				default:
					return true;
				case SkillConditionType.FormationMemberTargetAll:
				{
					int num2 = 0;
					int count2;
					while (true)
					{
						count2 = members.Count;
						if (num2 >= count2)
						{
							return true;
						}
						if (members[num2] != null && !MatchesAnyTarget(members[num2], targets))
						{
							break;
						}
						num2++;
					}
					return num2 >= count2;
				}
				case SkillConditionType.PlayTargetMusicType:
					if (music != null)
					{
						int num3 = 0;
						int count3;
						while (true)
						{
							count3 = targets.Count;
							if (num3 >= count3)
							{
								return false;
							}
							if (IsTargetMusic(music, targets[num3]))
							{
								break;
							}
							num3++;
						}
						return num3 < count3;
					}
					return false;
				case SkillConditionType.FormationMemberTargetAny:
				{
					int num = 0;
					int count;
					while (true)
					{
						count = members.Count;
						if (num >= count)
						{
							return false;
						}
						if (members[num] != null && MatchesAnyTarget(members[num], targets))
						{
							break;
						}
						num++;
					}
					return num < count;
				}
				}
			}
			return true;
		}

		private static int EvaluateCumulativeCount(long cumulativeConditionId, IReadOnlyList<IReadOnlyMemberCard> members, int leaderMemberIndex, MasterLoader masterLoader)
		{
			MasterSkillCumulativeCondition skillCumulativeCondition;
			int num2;
			if (cumulativeConditionId >= 1L)
			{
				skillCumulativeCondition = masterLoader.GetSkillCumulativeCondition(cumulativeConditionId);
				if (skillCumulativeCondition == null)
				{
					return 1;
				}
				IReadOnlyList<MasterSkillTarget> cumulativeConditionTargets = GetCumulativeConditionTargets(skillCumulativeCondition.ConditionTargetIDs, masterLoader);
				IReadOnlyMemberCard readOnlyMemberCard = ((members.Count <= leaderMemberIndex) ? null : members[leaderMemberIndex]);
				SkillCumulativeConditionType skillCumulativeConditionType = skillCumulativeCondition.SkillCumulativeConditionType;
				if (skillCumulativeConditionType <= SkillCumulativeConditionType.FormationMemberSameBandPerN)
				{
					if (skillCumulativeConditionType != SkillCumulativeConditionType.FormationMemberTargetMemberPerN)
					{
						if (skillCumulativeConditionType != SkillCumulativeConditionType.FormationMemberTargetMemberPerNIgnoreSelfMember)
						{
							if (skillCumulativeConditionType != SkillCumulativeConditionType.FormationMemberSameBandPerN)
							{
								return 1;
							}
							if (readOnlyMemberCard == null)
							{
								num2 = 0;
								goto IL_071e;
							}
							long bandID = readOnlyMemberCard.Character.BandID;
							int num = 0;
							num2 = 0;
							while (num < members.Count)
							{
								if (members[num] != null)
								{
									num2 = ((members[num].Character.BandID == bandID) ? (num2 + 1) : num2);
								}
								num++;
							}
						}
						else
						{
							int num3 = 0;
							num2 = 0;
							while (num3 < members.Count)
							{
								if (num3 != leaderMemberIndex && members[num3] != null)
								{
									num2 += (MatchesAnyTarget(members[num3], cumulativeConditionTargets) ? 1 : 0);
								}
								num3++;
							}
						}
					}
					else
					{
						int num4 = 0;
						num2 = 0;
						while (num4 < members.Count)
						{
							if (members[num4] != null)
							{
								num2 += (MatchesAnyTarget(members[num4], cumulativeConditionTargets) ? 1 : 0);
							}
							num4++;
						}
					}
				}
				else if (skillCumulativeConditionType != SkillCumulativeConditionType.FormationMemberIgnoreBandPerN)
				{
					switch (skillCumulativeConditionType)
					{
					default:
						return 1;
					case SkillCumulativeConditionType.FormationMemberMemberTypePerN:
					{
						HashSet<CardType> hashSet2 = new HashSet<CardType>();
						for (int num6 = 0; num6 < members.Count; num6++)
						{
							if (members[num6] != null)
							{
								bool flag2 = hashSet2.Add(members[num6].CardType);
							}
						}
						num2 = hashSet2.Count;
						break;
					}
					case SkillCumulativeConditionType.FormationMemberBandPerN:
					{
						HashSet<long> hashSet = new HashSet<long>();
						for (int num5 = 0; num5 < members.Count; num5++)
						{
							if (members[num5] != null)
							{
								bool flag = hashSet.Add(members[num5].Character.BandID);
							}
						}
						num2 = hashSet.Count;
						break;
					}
					}
				}
				else
				{
					if (readOnlyMemberCard == null)
					{
						num2 = 0;
						goto IL_071e;
					}
					long bandID2 = readOnlyMemberCard.Character.BandID;
					int num7 = 0;
					num2 = 0;
					while (num7 < members.Count)
					{
						if (members[num7] != null)
						{
							num2 = ((members[num7].Character.BandID != bandID2) ? (num2 + 1) : num2);
						}
						num7++;
					}
				}
			}
			else
			{
				return 1;
			}
			IL_071e:
			int maxCumulativeCount = skillCumulativeCondition.MaxCumulativeCount;
			return (maxCumulativeCount <= 0) ? num2 : ((num2 >= maxCumulativeCount) ? maxCumulativeCount : num2);
		}

		private static bool MatchesAnyTarget(IReadOnlyMemberCard member, IReadOnlyList<MasterSkillTarget> targets)
		{
			if (targets != null)
			{
				if (targets.Count == 0)
				{
					return true;
				}
				int num = 0;
				while (true)
				{
					int count = targets.Count;
					if (num >= count)
					{
						break;
					}
					if (!IsTargetMember(member, targets[num]))
					{
						num++;
						continue;
					}
					return num < count;
				}
				return false;
			}
			return true;
		}

		private static bool IsTargetMember(IReadOnlyMemberCard member, MasterSkillTarget target)
		{
			long bandID = target.BandID;
			if (bandID < 1L || bandID != member.Character.BandID)
			{
				CardType cardType = target.CardType;
				if (cardType == CardType.None || cardType != member.CardType)
				{
					long characterID = target.CharacterID;
					if (characterID < 1L || characterID != member.Character.GetMasterID())
					{
						long tagID = target.TagID;
						if ((tagID < 1L || !member.HasTag(tagID)) && !target.LiveSkillCategories.HasAnyMatch(member.LiveSkill?.SkillCategories) && !target.GekisouSkillCategories.HasAnyMatch(member.GekisouSkill?.SkillCategories))
						{
							if (target.GekisouMissionType == GekisouMissionType.None)
							{
								return false;
							}
							if (member.GekisouSkill == null)
							{
								return false;
							}
							if (member.GekisouSkill.GekisouMissionType != target.GekisouMissionType)
							{
								return false;
							}
						}
					}
				}
			}
			return true;
		}

		private static bool IsTargetSlot(IReadOnlyMemberCard member, IReadOnlyList<MasterSkillTarget> targets)
		{
			if (targets != null)
			{
				if (targets.Count == 0)
				{
					return true;
				}
				return MatchesAnyTarget(member, targets);
			}
			return true;
		}

		private static IReadOnlyList<MasterSkillTarget> GetEffectTargets(List<long> targetIds, MasterLoader masterLoader)
		{
			MasterSkillTarget[] array;
			if (targetIds != null)
			{
				int count = targetIds.Count;
				if (count == 0)
				{
					array = null;
				}
				else
				{
					array = new MasterSkillTarget[count];
					if (targetIds.Count >= 1)
					{
						int num = 0;
						long num2 = 0L;
						while (true)
						{
							array[(nint)num2] = masterLoader.GetSkillTarget(targetIds[num]);
							if (num2 + 1L >= targetIds.Count)
							{
								break;
							}
							num++;
							num2++;
						}
					}
				}
			}
			else
			{
				array = null;
			}
			return array;
		}

		private static IReadOnlyList<MasterSkillTarget> GetConditionTargets(List<long> targetIds, MasterLoader masterLoader)
		{
			MasterSkillTarget[] array;
			if (targetIds != null)
			{
				int count = targetIds.Count;
				if (count == 0)
				{
					array = null;
				}
				else
				{
					array = new MasterSkillTarget[count];
					if (targetIds.Count >= 1)
					{
						int num = 0;
						long num2 = 0L;
						while (true)
						{
							array[(nint)num2] = masterLoader.GetSkillTarget(targetIds[num]);
							if (num2 + 1L >= targetIds.Count)
							{
								break;
							}
							num++;
							num2++;
						}
					}
				}
			}
			else
			{
				array = null;
			}
			return array;
		}

		private static IReadOnlyList<MasterSkillTarget> GetCumulativeConditionTargets(List<long> targetIds, MasterLoader masterLoader)
		{
			MasterSkillTarget[] array;
			if (targetIds != null)
			{
				int count = targetIds.Count;
				if (count == 0)
				{
					array = null;
				}
				else
				{
					array = new MasterSkillTarget[count];
					if (targetIds.Count >= 1)
					{
						int num = 0;
						long num2 = 0L;
						while (true)
						{
							array[(nint)num2] = masterLoader.GetSkillTarget(targetIds[num]);
							if (num2 + 1L >= targetIds.Count)
							{
								break;
							}
							num++;
							num2++;
						}
					}
				}
			}
			else
			{
				array = null;
			}
			return array;
		}

		private static bool IsTargetMusic(IMusicData music, MasterSkillTarget target)
		{
			if (target.LiveMusicType != LiveMusicType.None)
			{
				if (music.ParamMusicType == MusicType.All)
				{
					return true;
				}
				return target.LiveMusicType == (LiveMusicType)music.ParamMusicType;
			}
			return false;
		}
	}
}
