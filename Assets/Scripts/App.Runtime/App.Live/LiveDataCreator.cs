using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using App.CardParameter;
using App.LiveBase;
using App.LiveLogic;
using App.LiveLogic.Score;
using App.LiveLogic.Skill;
using App.Local;
using App.Master;
using App.Options;
using App.Utility;
using FTLiveSimulator;
using Fwk.Config;
using Fwk.Generic;
using Fwk.Master;
using ZLinq;
using ZLinq.Linq;

namespace App.Live
{
	public static class LiveDataCreator
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class _003C_003Ec
		{
			public static readonly _003C_003Ec _003C_003E9 = new _003C_003Ec();

			internal IReadOnlyList<long> _003CApplyConditionDictionary_003Eb__12_0(IReadOnlyList<ISkillConditionData> orGroup)
			{
				ValueEnumerable<FromEnumerable<ISkillConditionData>, ISkillConditionData> source = orGroup.AsValueEnumerable();
				return source.Select(_003C_003E9._003CApplyConditionDictionary_003Eb__12_2).ToArray();
			}

			internal long _003CApplyConditionDictionary_003Eb__12_2(ISkillConditionData c)
			{
				return c.ID;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		internal struct _003C_003Ec__DisplayClass12_0
		{
			public IDictionary<long, IReadOnlySkillTarget> skillTargetDictionary;
		}

		public static IReadOnlyLiveBootData CreateBootData(IReadOnlyLiveMusicScore? overrideMusicScore = null, int? overrideNoteTimingOffsetMs = null, int? overrideChartPositionOffsetMs = null)
		{
			LocalCacheData cache = SingletonBase<LocalData>.Instance.Cache;
			LocalPersistData persistData = SingletonBase<LocalData>.Instance.PersistData;
			OptionPresetData currentPreset = cache.Player.GetOptionData().GetCurrentPreset();
			IReadOnlyLivePlaySettings readOnlyLivePlaySettings = CreateLivePlaySettings();
			float noteSpeed = currentPreset.GetFloat(OptionItemType.NoteSpeed);
			OptionBasicSettingsProvider optionBasicSettingsProvider = new OptionBasicSettingsProvider();
			int timingAdjustmentMs = ((!overrideNoteTimingOffsetMs.HasValue) ? optionBasicSettingsProvider.GetNoteTimingOffsetMs() : overrideNoteTimingOffsetMs.GetValueOrDefault());
			int chartPositionMs = ((!overrideChartPositionOffsetMs.HasValue) ? optionBasicSettingsProvider.GetChartPositionOffsetMs() : overrideChartPositionOffsetMs.GetValueOrDefault());
			LiveJudgementAreaOffsetSettings judgementAreaOffsetSettings = LiveSettingCreator.CreateJudgementAreaOffsetSettings();
			LiveNoteSettings noteSettings = LiveSettingCreator.CreateLiveNoteSettings(noteSpeed, timingAdjustmentMs);
			IReadOnlyLiveScoreSettings readOnlyLiveScoreSettings = LiveSettingCreator.CreateLiveScoreSettings();
			long num = persistData.SelectedLiveMusicID;
			bool isAutoLive = cache.IsAutoLive;
			MasterLiveMusic liveMusic = SingletonBase<MasterLoader>.Instance.GetLiveMusic(num);
			if (liveMusic != null)
			{
				return LiveBootDataCreator.Create(multiLiveSettings: LiveSettingCreator.CreateMultiLiveSettings(liveMusic), liveDifficulty: persistData.LiveDifficulty, scoreRankTable: new LiveScoreRankTable(liveMusic.GetMasterLiveScoreRanks().AsValueEnumerable().ToDictionary((MasterLiveScoreRank x) => x.LiveScoreRank, (MasterLiveScoreRank x) => x.RequiredScore)), liveSettings: LiveSettingCreator.CreateLiveSettings(24, noteSpeed, SingletonBase<MasterLoader>.Instance.GetLiveSettingsValueFloat(LiveSettingType.flick_distance), timingAdjustmentMs, noteSettings, judgementAreaOffsetSettings, chartPositionMs), liveScoreSettings: LiveSettingCreator.CreateLiveScoreSettings(), hapticFeedbackParameter: HapticFeedbackParameterCreator.Create(currentPreset), motionSpeedBaseBpm: SingletonBase<MasterLoader>.Instance.GetLiveSettingsValueFloat(LiveSettingType.motion_speed_base_bpm), motionSpeedDeltaPerBpm: SingletonBase<MasterLoader>.Instance.GetLiveSettingsValueFloat(LiveSettingType.motion_speed_delta_per_bpm), assistLiveSettings: AssistLiveSettingsCreator.CreateAssistLiveSettings(currentPreset.GetBool(OptionItemType.AssistMode), timingAdjustmentMs, currentPreset.GetAssistLevelMode()), livePlaySettings: readOnlyLivePlaySettings, musicData: liveMusic, overrideMusicScore: overrideMusicScore, offsetMilliseconds: 0f, laneCount: 24, liveBackgroundCameraType: liveMusic.BackgroundCameraType, overrideQualitySettings: null, overrideMusicData: null);
			}
			throw new InvalidOperationException($"ライブ楽曲マスタが見つかりません (MusicId={num}, LiveMode={readOnlyLivePlaySettings.LiveMode})");
		}

		/// <summary>ReNotes：大于 0 时，单人 Live 按这个综合力算分，而不是队伍自己的。</summary>
		public static int DeckPowerOverride;

		public static IMemberDataContainer CreateMemberDataContainer(long liveMusicId, int myPlayerIndex, IReadOnlyDeck useDeck, IReadOnlyList<int>[] playerMemberCardIdsArray, IReadOnlyLiveMusicData? overrideMusicData = null)
		{
			Player playerData = SingletonBase<LocalData>.Instance.Cache.Player;
			MasterLoader instance = SingletonBase<MasterLoader>.Instance;
			ValueEnumerable<Select<Distinct<SelectMany<FromArray<IReadOnlyList<int>>, Select<FromEnumerable<int>, int, long>, IReadOnlyList<int>, long>, long>, long, MasterMemberCard>, MasterMemberCard> source = playerMemberCardIdsArray.AsValueEnumerable().SelectMany((IReadOnlyList<int> _) => _.AsValueEnumerable().Select((Func<int, long>)((int id) => id))).Distinct()
				.Select(instance.GetMemberCard);
			ValueEnumerable<Select<Distinct<Select<Select<Distinct<SelectMany<FromArray<IReadOnlyList<int>>, Select<FromEnumerable<int>, int, long>, IReadOnlyList<int>, long>, long>, long, MasterMemberCard>, MasterMemberCard, long>, long>, long, MasterCharacter>, MasterCharacter> source2 = source.Select((MasterMemberCard member) => member.CharacterID).Distinct().Select(instance.GetCharacter);
			Func<MasterCharacter, long> keySelector = (MasterCharacter _) => _.GetMasterID();
			Dictionary<long, ICharacterData> characterDataDictionary;
			ValueEnumerable<FromArray<IReadOnlyList<int>>, IReadOnlyList<int>> source3;
			characterDataDictionary = source2.ToDictionary(keySelector, (MasterCharacter _) => (global::App.LiveLogic.ICharacterData)_);
			source3 = playerMemberCardIdsArray.AsValueEnumerable();
			IReadOnlyList<IMemberData>[] array = source3.Select((Func<IReadOnlyList<int>, IReadOnlyList<IMemberData>>)((IReadOnlyList<int> id) => ConvertMemberList(id).AsValueEnumerable().ToArray())).ToArray();
			IReadOnlyMemberCard[] array2 = useDeck.MemberCardIDs.AsValueEnumerable().Select(playerData.GetMemberCard).ToArray();
			IReadOnlySupportCard[] array3 = (from id in useDeck.SupportCardIDs.AsValueEnumerable()
				select (id >= 1) ? playerData.GetSupportCard(id) : null into support
				select (support)).ToArray();
			ILiveMemberUserData[] array4 = (from readOnlyMemberCard2 in array2.AsValueEnumerable()
				select readOnlyMemberCard2 as ILiveMemberUserData).ToArray();
			ILiveSupportUserData[] selfSupportUserDataList = array3.AsValueEnumerable().Select((Func<IReadOnlySupportCard, ILiveSupportUserData>)((IReadOnlySupportCard result) => result)).ToArray();
			ILiveMemberPowerHandler[] selfMemberCardPowerHandlers = (from readOnlyMemberCard2 in array2.AsValueEnumerable()
				select readOnlyMemberCard2 as ILiveMemberPowerHandler).ToArray();
			IReadOnlyLiveMusicData music = ((overrideMusicData == null) ? ((liveMusicId < 1L) ? null : SingletonBase<MasterLoader>.Instance.GetLiveMusic(liveMusicId)) : overrideMusicData);
			int num = array2.Length;
			IReadOnlyMemberCard readOnlyMemberCard = array2[2];
			CardPower[] array5 = LeaderSkillBonusCalculator.CalculateLeaderSkillBonus(instance.Get<MasterLeaderSkillEffectBox>().GetByLeaderSkillIdAndLevel(readOnlyMemberCard.LeaderSkill.Id, array4[2].LeaderSkillLevel), array2, 2, music);
			int bonusValueByType = 0;
			IPlayerBonusData[] array6 = new IPlayerBonusData[array2.Length];
			int num2 = array2.Length;
			if (num2 >= 1)
			{
				long num3 = 0L;
				uint num4 = (uint)num2;
				while (true)
				{
					if ((uint)num3 >= num4)
					{
						throw new IndexOutOfRangeException();
					}
					Player player = playerData;
					if (player == null)
					{
						throw new NullReferenceException();
					}
					IReadOnlyMemberCard card = array2[(nint)num3];
					CardPower bandItemEffectCardPower = player.GetBandItemEffectCardPower(card);
					CardPower snapEventBonus = CardPower.Empty;
					CardPower memberEventBonus = CardPower.Empty;
					if ((uint)num3 >= (uint)array5.Length)
					{
						throw new IndexOutOfRangeException();
					}
					CardPower leaderSkillBonus = array5[(nint)num3];
					BonusData bonusData = default;
					object obj = new BonusData(bandItemEffectCardPower, leaderSkillBonus, 0, 0, memberEventBonus, snapEventBonus, bonusValueByType);
					if (array6 == null)
					{
						throw new NullReferenceException();
					}
					if (obj != null && !(obj is IPlayerBonusData))
					{
						throw new ArrayTypeMismatchException();
					}
					array6[(nint)num3] = (IPlayerBonusData)obj;
					int num5 = array2.Length;
					if (num3 + 1L >= num5)
					{
						break;
					}
					num3++;
					num4 = (uint)num5;
				}
			}
			DeckPowerResult deckPowerResult = SingletonCardParameterCalculator.Instance.CalculateDeckPower(array2, array3, array6, music);
			UnitPowerBreakdown[] array7 = new UnitPowerBreakdown[deckPowerResult.Slots.Length];
			SlotPowerResult[] slots = deckPowerResult.Slots;
			int num6 = 0;
			long num7 = 0L;
			while (num6 < slots.Length)
			{
				SlotPowerResult slotPowerResult = slots[(nint)num7];
				int total = slotPowerResult.TotalPower.Total;
				int total2 = (slotPowerResult.TotalPower - slotPowerResult.SupportCardBonusPower).Total;
				int total3 = slotPowerResult.SupportCardBonusPower.Total;
				UnitPowerBreakdown unitPowerBreakdown = default;
				unitPowerBreakdown = new UnitPowerBreakdown(total, total2, total3);
				if ((uint)num6 >= (uint)array7.Length)
				{
					throw new IndexOutOfRangeException();
				}
				array7[(nint)num7] = unitPowerBreakdown;
				slots = deckPowerResult.Slots;
				num7 = (uint)(num6 + 1);
				num6++;
			}
			return new MemberDataContainer(characterDataDictionary, array[myPlayerIndex], array4, array3.AsValueEnumerable().Select((Func<IReadOnlySupportCard, ISupportData>)((IReadOnlySupportCard x) => x)).ToArray(), selfSupportUserDataList, selfMemberCardPowerHandlers, (DeckPowerOverride > 0) ? DeckPowerOverride : deckPowerResult.Total.Total, array, array7, null);
		}

		private static IReadOnlyList<IMemberData> ConvertMemberList(IReadOnlyList<int> idList)
		{
			MasterLoader masterLoader = SingletonBase<MasterLoader>.Instance;
			return (from id in idList.AsValueEnumerable()
				select masterLoader.GetMemberCard(id)).ToArray();
		}

		public static ISkillDataContainer CreateSkillDataContainer(int leaderMemberIndex, IMemberDataContainer memberDataContainer)
		{
			IReadOnlyList<int> selfMemberSkillOrderIndexList = memberDataContainer.SelfMemberSkillOrderIndexList;
			IReadOnlyList<IMemberData> selfMemberSkillOrderMemberList = memberDataContainer.SelfMemberSkillOrderMemberList;
			ILiveMemberUserData[] source = (from i in selfMemberSkillOrderIndexList.AsValueEnumerable()
				select memberDataContainer.SelfMemberUserDataList[i]).ToArray();
			ISupportData[] source2 = (from i in selfMemberSkillOrderIndexList.AsValueEnumerable()
				select memberDataContainer.SelfSupportList[i]).ToArray();
			ILiveSupportUserData[] source3 = (from i in selfMemberSkillOrderIndexList.AsValueEnumerable()
				select memberDataContainer.SelfSupportUserDataList[i]).ToArray();
			MasterLoader masterLoader = SingletonBase<MasterLoader>.Instance;
			MasterLiveSkill[] array = (from card in selfMemberSkillOrderMemberList.AsValueEnumerable()
				select masterLoader.GetLiveSkill(card.LiveSkillID)).ToArray();
			MasterSupportSkill[][] array2 = source2.AsValueEnumerable().Select((ISupportData support) =>
			{
				MasterSupportSkill[] array7 = new MasterSupportSkill[2];
				MasterSupportSkill masterSupportSkill;
				MasterSupportSkill[] array8;
				if (support != null)
				{
					long supportSkillId = support.SupportSkillId01;
					long? num7 = null;
					long? num7Local2 = supportSkillId;
					if ((num7Local2.GetValueOrDefault() > 0L) & num7Local2.HasValue)
					{
						masterSupportSkill = masterLoader.GetSupportSkill(support.SupportSkillId01);
						MasterSupportSkill[] obj = ((!((num7Local2.GetValueOrDefault() > 0L) & num7Local2.HasValue)) ? null : array7);
						array8 = ((!((num7Local2.GetValueOrDefault() > 0L) & num7Local2.HasValue)) ? null : array7);
						array7 = obj;
					}
					else
					{
						masterSupportSkill = null;
						array8 = array7;
					}
				}
				else
				{
					masterSupportSkill = null;
					array8 = null;
				}
				array7[0] = masterSupportSkill;
				MasterSupportSkill masterSupportSkill2;
				long num9;
				if (support != null)
				{
					long supportSkillId2 = support.SupportSkillId02;
					long? num8 = null;
					long? num8Local2 = supportSkillId2;
					masterSupportSkill2 = (num8Local2.HasValue ? ((num8Local2.GetValueOrDefault() >= 1L) ? masterLoader.GetSupportSkill(support.SupportSkillId02) : null) : null);
					if (array8 == null)
					{
						throw new NullReferenceException();
					}
					num9 = (uint)(((support != null) ? 1 : 0) & 1);
				}
				else
				{
					num9 = 1L;
					masterSupportSkill2 = null;
				}
				array7[(nint)num9] = masterSupportSkill2;
				return array7;
			}).ToArray();
			int[][] array3 = source3.AsValueEnumerable().Select((ILiveSupportUserData s) =>
			{
				int[] array7Local2 = new int[2];
				int num7Local3;
				int[] array8Local2;
				if (s != null)
				{
					num7Local3 = s.SupportSkill01Level;
					array8Local2 = array7Local2;
				}
				else
				{
					num7Local3 = 0;
					array8Local2 = null;
				}
				array7Local2[0] = num7Local3;
				int num8Local3;
				int num9Local2;
				long num11;
				int num12;
				if (s != null)
				{
					num8Local3 = s.SupportSkill02Level;
					num9Local2 = array8Local2.Length;
					uint num10 = ((s != null) ? 1u : 0u) & 1u;
					num11 = (uint)(((s != null) ? 1 : 0) & 1);
					num12 = (int)num10;
				}
				else
				{
					num9Local2 = array7Local2.Length;
					num12 = 1;
					array8Local2 = array7Local2;
					num11 = 1L;
					num8Local3 = 0;
				}
				if ((uint)num12 >= (uint)num9Local2)
				{
					throw new IndexOutOfRangeException();
				}
				array8Local2[(nint)num11] = num8Local3;
				return array8Local2;
			}).ToArray();
			MasterGekisouSkill[] array4 = (from card in selfMemberSkillOrderMemberList.AsValueEnumerable()
				select masterLoader.GetGekisouSkill(card.GekisouSkillID)).ToArray();
			MasterGekisouSupportSkill[][] array5 = source2.AsValueEnumerable().Select((ISupportData support) =>
			{
				MasterGekisouSupportSkill[] array7Local3 = new MasterGekisouSupportSkill[2];
				MasterGekisouSupportSkill masterGekisouSupportSkill;
				MasterGekisouSupportSkill[] array8Local3;
				if (support != null)
				{
					long gekisouSupportSkillId = support.GekisouSupportSkillId01;
					long? num7Local4 = null;
					long? num7Local5 = gekisouSupportSkillId;
					if ((num7Local5.GetValueOrDefault() > 0L) & num7Local5.HasValue)
					{
						masterGekisouSupportSkill = masterLoader.GetGekisouSupportSkill(support.GekisouSupportSkillId01);
						MasterGekisouSupportSkill[] objLocal2 = ((!((num7Local5.GetValueOrDefault() > 0L) & num7Local5.HasValue)) ? null : array7Local3);
						array8Local3 = ((!((num7Local5.GetValueOrDefault() > 0L) & num7Local5.HasValue)) ? null : array7Local3);
						array7Local3 = objLocal2;
					}
					else
					{
						masterGekisouSupportSkill = null;
						array8Local3 = array7Local3;
					}
				}
				else
				{
					masterGekisouSupportSkill = null;
					array8Local3 = null;
				}
				array7Local3[0] = masterGekisouSupportSkill;
				MasterGekisouSupportSkill masterGekisouSupportSkill2;
				long num9Local3;
				if (support != null)
				{
					long gekisouSupportSkillId2 = support.GekisouSupportSkillId02;
					long? num8Local4 = null;
					long? num8Local5 = gekisouSupportSkillId2;
					masterGekisouSupportSkill2 = (num8Local5.HasValue ? ((num8Local5.GetValueOrDefault() >= 1L) ? masterLoader.GetGekisouSupportSkill(support.GekisouSupportSkillId02) : null) : null);
					if (array8Local3 == null)
					{
						throw new NullReferenceException();
					}
					num9Local3 = (uint)(((support != null) ? 1 : 0) & 1);
				}
				else
				{
					num9Local3 = 1L;
					masterGekisouSupportSkill2 = null;
				}
				array7Local3[(nint)num9Local3] = masterGekisouSupportSkill2;
				return array7Local3;
			}).ToArray();
			int[][] array6 = source3.AsValueEnumerable().Select((ILiveSupportUserData s) =>
			{
				int[] array7Local4 = new int[2];
				int num7Local6;
				int[] array8Local4;
				if (s != null)
				{
					num7Local6 = s.GekisouSupportSkill01Level;
					array8Local4 = array7Local4;
				}
				else
				{
					num7Local6 = 0;
					array8Local4 = null;
				}
				array7Local4[0] = num7Local6;
				int num8Local6;
				int num9Local4;
				long num11;
				int num12;
				if (s != null)
				{
					num8Local6 = s.GekisouSupportSkill02Level;
					num9Local4 = array8Local4.Length;
					uint num10 = ((s != null) ? 1u : 0u) & 1u;
					num11 = (uint)(((s != null) ? 1 : 0) & 1);
					num12 = (int)num10;
				}
				else
				{
					num9Local4 = array7Local4.Length;
					num12 = 1;
					array8Local4 = array7Local4;
					num11 = 1L;
					num8Local6 = 0;
				}
				if ((uint)num12 >= (uint)num9Local4)
				{
					throw new IndexOutOfRangeException();
				}
				array8Local4[(nint)num11] = num8Local6;
				return array8Local4;
			}).ToArray();
			SkillEffectDictionary skillEffectDictionary = new SkillEffectDictionary();
			IMemberData memberData = memberDataContainer.SelfMemberList[leaderMemberIndex];
			MasterLeaderSkill leaderSkill = masterLoader.GetLeaderSkill(memberData.LeaderSkillID);
			ApplyEffectDictionary(skillId: leaderSkill.Id, skillLevel: memberDataContainer.SelfMemberUserDataList[leaderMemberIndex].LeaderSkillLevel, getSkillEffectFunc: masterLoader.Get<MasterLeaderSkillEffectBox>().GetByLeaderSkillIdAndLevel, skillIndex: leaderMemberIndex, skillEffectDictionary: skillEffectDictionary, skillType: SkillType.Leader);
			ApplyEffectDictionary(array, (from m in source.AsValueEnumerable()
				select m.LiveSkillLevel).ToArray(), skillEffectDictionary, masterLoader.Get<MasterLiveSkillEffectBox>().GetByLiveSkillIdAndLevel);
			int num = array2.Length;
			if (num >= 1)
			{
				long num2 = 0L;
				int num3 = 0;
				while (true)
				{
					if ((uint)num2 >= (uint)array2.Length)
					{
						throw new IndexOutOfRangeException();
					}
					if ((uint)num2 >= (uint)array3.Length)
					{
						throw new IndexOutOfRangeException();
					}
					MasterLoader masterLoader2 = masterLoader;
					if (masterLoader2 == null)
					{
						throw new NullReferenceException();
					}
					ApplySupportEffectDictionary(num3, array2[(nint)num2], array3[(nint)num2], skillEffectDictionary, masterLoader2.Get<MasterSupportSkillEffectBox>().GetBySupportSkillIdAndLevel);
					if ((uint)num == num2 + 1L)
					{
						break;
					}
					num2++;
					num3++;
				}
			}
			ApplyEffectDictionary(array4, (from m in source.AsValueEnumerable()
				select m.GekisouSkillLevel).ToArray(), skillEffectDictionary, masterLoader.Get<MasterGekisouSkillEffectBox>().GetByGekisouSkillIdAndLevel);
			int num4 = array5.Length;
			if (num4 >= 1)
			{
				long num5 = 0L;
				int num6 = 0;
				while (true)
				{
					if ((uint)num5 >= (uint)array5.Length)
					{
						throw new IndexOutOfRangeException();
					}
					if ((uint)num5 >= (uint)array6.Length)
					{
						throw new IndexOutOfRangeException();
					}
					MasterLoader masterLoader3 = masterLoader;
					if (masterLoader3 == null)
					{
						throw new NullReferenceException();
					}
					ApplySupportEffectDictionary(num6, array5[(nint)num5], array6[(nint)num5], skillEffectDictionary, masterLoader3.Get<MasterGekisouSupportSkillEffectBox>().GetByGekisouSupportSkillIdAndLevel);
					if ((uint)num4 == num5 + 1L)
					{
						break;
					}
					num5++;
					num6++;
				}
			}
			Dictionary<SkillType, Dictionary<long, Dictionary<int, IReadOnlyList<long>>>> dictionary = new Dictionary<SkillType, Dictionary<long, Dictionary<int, IReadOnlyList<long>>>>();
			Dictionary<long, IReadOnlySkillTarget> skillTargetDictionary = new Dictionary<long, IReadOnlySkillTarget>();
			Dictionary<int, IReadOnlyList<IReadOnlyList<long>>> skillConditionIdsDictionary = new Dictionary<int, IReadOnlyList<IReadOnlyList<long>>>();
			Dictionary<long, ISkillConditionData> skillConditionDictionary = new Dictionary<long, ISkillConditionData>();
			Dictionary<long, ISkillCumulativeConditionData> skillCumulativeConditionDictionary = new Dictionary<long, ISkillCumulativeConditionData>();
			foreach (KeyValuePair<SkillType, Dictionary<long, Dictionary<int, IReadOnlyList<ISkillEffectData>>>> item in skillEffectDictionary)
			{
				item.Deconstruct(out var key, out var value);
				if (!dictionary.ContainsKey(key))
				{
					Dictionary<long, Dictionary<int, IReadOnlyList<long>>> value2 = new Dictionary<long, Dictionary<int, IReadOnlyList<long>>>();
					dictionary[key] = value2;
				}
				using ValueEnumerator<FromDictionary<long, Dictionary<int, IReadOnlyList<ISkillEffectData>>>, KeyValuePair<long, Dictionary<int, IReadOnlyList<ISkillEffectData>>>> valueEnumerator = value.AsValueEnumerable().GetEnumerator<FromDictionary<long, Dictionary<int, IReadOnlyList<ISkillEffectData>>>, KeyValuePair<long, Dictionary<int, IReadOnlyList<ISkillEffectData>>>>();
				while (true)
				{
					bool flag = valueEnumerator.MoveNext();
					KeyValuePair<long, Dictionary<int, IReadOnlyList<ISkillEffectData>>> current = valueEnumerator.Current;
					if (!flag)
					{
						break;
					}
					current.Deconstruct(out var key2, out var value3);
					if (!dictionary[key].ContainsKey(key2))
					{
						Dictionary<long, Dictionary<int, IReadOnlyList<long>>> dictionary2 = dictionary[key];
						Dictionary<int, IReadOnlyList<long>> value4 = new Dictionary<int, IReadOnlyList<long>>();
						dictionary2[key2] = value4;
					}
					foreach (KeyValuePair<int, IReadOnlyList<ISkillEffectData>> item2 in value3)
					{
						item2.Deconstruct(out var key3, out var value5);
						Dictionary<int, IReadOnlyList<long>> dictionary3 = dictionary[key][key2];
						long[] value6 = (from s in value5.AsValueEnumerable()
							select s.ID).ToArray();
						dictionary3[key3] = value6;
						ValueEnumerable<FromEnumerable<ISkillEffectData>, ISkillEffectData> valueEnumerable = value5.AsValueEnumerable();
						ValueEnumerator<FromEnumerable<ISkillEffectData>, ISkillEffectData> enumerator3 = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable);
						using FromEnumerable<ISkillEffectData> fromEnumerable = valueEnumerable.Enumerator;
						ISkillEffectData current2;
						while (fromEnumerable.TryGetNext(out current2))
						{
							ApplySkillEffectReferences(current2, skillConditionIdsDictionary, skillConditionDictionary, skillCumulativeConditionDictionary, skillTargetDictionary, masterLoader);
						}
					}
				}
			}
			return new SkillDataContainer(leaderSkill, array, array2, array4, array5, dictionary, skillEffectDictionary.ConvertEffectIdDictionary(), skillTargetDictionary, skillConditionIdsDictionary, skillConditionDictionary, skillCumulativeConditionDictionary);
		}

		private static void ApplyEffectDictionary(IReadOnlyList<ISkillData> skillDataList, IReadOnlyList<int> skillLevelList, SkillEffectDictionary skillEffectDictionary, Func<long, int, IReadOnlyList<ISkillEffectData>> getSkillEffectFunc)
		{
			int count = skillDataList.Count;
			if (count < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				ISkillData skillData = skillDataList[num];
				if (skillData != null)
				{
					ApplyEffectDictionary(skillData.SkillType, skillData.Id, num, skillLevelList[num], skillEffectDictionary, getSkillEffectFunc);
				}
				if (num + 1 == count)
				{
					break;
				}
				num++;
			}
		}

		private static void ApplySupportEffectDictionary(int memberIndex, IReadOnlyList<ISkillData> slotSkillDataList, IReadOnlyList<int> slotSkillLevelList, SkillEffectDictionary skillEffectDictionary, Func<long, int, IReadOnlyList<ISkillEffectData>> getSkillEffectFunc)
		{
			int count = slotSkillDataList.Count;
			if (count < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				ISkillData skillData = slotSkillDataList[num];
				if (skillData != null)
				{
					ApplyEffectDictionary(skillData.SkillType, skillData.Id, SkillIdUtility.CreateSupportSkillEffectIndex(memberIndex, num), slotSkillLevelList[num], skillEffectDictionary, getSkillEffectFunc);
				}
				if (num + 1 == count)
				{
					break;
				}
				num++;
			}
		}

		private static void ApplyEffectDictionary(SkillType skillType, long skillId, int skillIndex, int skillLevel, SkillEffectDictionary skillEffectDictionary, Func<long, int, IReadOnlyList<ISkillEffectData>> getSkillEffectFunc)
		{
			if (skillId >= 1L && skillLevel >= 1)
			{
				if (!skillEffectDictionary.ContainsKey(skillType))
				{
					skillEffectDictionary.Add(skillType, new Dictionary<long, Dictionary<int, IReadOnlyList<ISkillEffectData>>>());
				}
				Dictionary<long, Dictionary<int, IReadOnlyList<ISkillEffectData>>> dictionary = skillEffectDictionary[skillType];
				if (!dictionary.ContainsKey(skillId))
				{
					dictionary[skillId] = new Dictionary<int, IReadOnlyList<ISkillEffectData>>();
				}
				skillEffectDictionary[skillType][skillId][skillIndex] = getSkillEffectFunc(skillId, skillLevel);
			}
		}

		internal static void ApplySkillEffectReferences(ISkillEffectData skillEffectData, IDictionary<int, IReadOnlyList<IReadOnlyList<long>>> skillConditionIdsDictionary, IDictionary<long, ISkillConditionData> skillConditionDictionary, IDictionary<long, ISkillCumulativeConditionData> skillCumulativeConditionDictionary, IDictionary<long, IReadOnlySkillTarget> skillTargetDictionary, MasterLoader masterLoader)
		{
			ApplyConditionDictionary(skillEffectData, skillConditionIdsDictionary, skillConditionDictionary, masterLoader.Get<MasterSkillConditionSetBox>().GetGroupedSkillConditionsByGroup, skillTargetDictionary);
			ApplyCumulativeConditionDictionary(skillEffectData, skillCumulativeConditionDictionary, masterLoader.GetSkillCumulativeCondition, skillTargetDictionary, masterLoader.GetSkillTarget);
			ApplyTargetDictionary(skillEffectData, skillTargetDictionary, masterLoader.GetSkillTarget);
		}

		private static void ApplyTargetDictionary(ISkillEffectData skillEffectData, IDictionary<long, IReadOnlySkillTarget> skillTargetDictionary, Func<long, IReadOnlySkillTarget> getSkillTargetFunc)
		{
			IReadOnlyList<long> skillTargetIds = skillEffectData.SkillTargetIds;
			if (skillTargetIds == null)
			{
				return;
			}
			ValueEnumerable<FromEnumerable<long>, long> valueEnumerable = skillTargetIds.AsValueEnumerable();
			ValueEnumerator<FromEnumerable<long>, long> enumerator = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable);
			using FromEnumerable<long> fromEnumerable = valueEnumerable.Enumerator;
			long current;
			while (fromEnumerable.TryGetNext(out current))
			{
				if (!skillTargetDictionary.ContainsKey(current))
				{
					IReadOnlySkillTarget value = getSkillTargetFunc(current);
					skillTargetDictionary[current] = value;
				}
			}
		}

		private static void ApplyConditionDictionary(ISkillEffectData skillEffectData, IDictionary<int, IReadOnlyList<IReadOnlyList<long>>> skillConditionIdsDictionary, IDictionary<long, ISkillConditionData> skillConditionDictionary, Func<int, IReadOnlyList<IReadOnlyList<ISkillConditionData>>> getGroupedSkillConditionGroupFunc, IDictionary<long, IReadOnlySkillTarget> skillTargetDictionary)
		{
			if (skillEffectData != null)
			{
				int skillTriggerConditionGroup = skillEffectData.SkillTriggerConditionGroup;
				if (skillTriggerConditionGroup >= 1)
				{
					ApplyConditionDictionary(skillTriggerConditionGroup, skillConditionIdsDictionary, skillConditionDictionary, getGroupedSkillConditionGroupFunc, skillTargetDictionary);
				}
				int skillConditionGroup = skillEffectData.SkillConditionGroup;
				if (skillConditionGroup >= 1)
				{
					ApplyConditionDictionary(skillConditionGroup, skillConditionIdsDictionary, skillConditionDictionary, getGroupedSkillConditionGroupFunc, skillTargetDictionary);
				}
				int skillReleaseConditionGroup = skillEffectData.SkillReleaseConditionGroup;
				if (skillReleaseConditionGroup >= 1)
				{
					ApplyConditionDictionary(skillReleaseConditionGroup, skillConditionIdsDictionary, skillConditionDictionary, getGroupedSkillConditionGroupFunc, skillTargetDictionary);
				}
				int effectExecuteLimitResetConditionGroup = skillEffectData.EffectExecuteLimitResetConditionGroup;
				if (effectExecuteLimitResetConditionGroup >= 1)
				{
					ApplyConditionDictionary(effectExecuteLimitResetConditionGroup, skillConditionIdsDictionary, skillConditionDictionary, getGroupedSkillConditionGroupFunc, skillTargetDictionary);
				}
			}
		}

		private static void ApplyConditionDictionary(int conditionGroupId, IDictionary<int, IReadOnlyList<IReadOnlyList<long>>> skillConditionIdsDictionary, IDictionary<long, ISkillConditionData> skillConditionDictionary, Func<int, IReadOnlyList<IReadOnlyList<ISkillConditionData>>> getGroupedSkillConditionGroupFunc, IDictionary<long, IReadOnlySkillTarget> skillTargetDictionary)
		{
			_003C_003Ec__DisplayClass12_0 obj = new _003C_003Ec__DisplayClass12_0
			{
				skillTargetDictionary = skillTargetDictionary
			};
			if (conditionGroupId < 1 || skillConditionIdsDictionary.ContainsKey(conditionGroupId))
			{
				return;
			}
			IReadOnlyList<IReadOnlyList<ISkillConditionData>> source = getGroupedSkillConditionGroupFunc(conditionGroupId);
			ValueEnumerable<FromEnumerable<IReadOnlyList<ISkillConditionData>>, IReadOnlyList<ISkillConditionData>> source2 = source.AsValueEnumerable();
			skillConditionIdsDictionary[conditionGroupId] = source2.Select(_003C_003Ec._003C_003E9._003CApplyConditionDictionary_003Eb__12_0).ToArray();
			ValueEnumerable<FromEnumerable<IReadOnlyList<ISkillConditionData>>, IReadOnlyList<ISkillConditionData>> valueEnumerable = source.AsValueEnumerable();
			ValueEnumerator<FromEnumerable<IReadOnlyList<ISkillConditionData>>, IReadOnlyList<ISkillConditionData>> enumerator = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable);
			using FromEnumerable<IReadOnlyList<ISkillConditionData>> fromEnumerable = valueEnumerable.Enumerator;
			IReadOnlyList<ISkillConditionData> current;
			while (fromEnumerable.TryGetNext(out current))
			{
				ValueEnumerable<FromEnumerable<ISkillConditionData>, ISkillConditionData> valueEnumerable2 = current.AsValueEnumerable();
				ValueEnumerator<FromEnumerable<ISkillConditionData>, ISkillConditionData> enumerator2 = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable2);
				using FromEnumerable<ISkillConditionData> fromEnumerable2 = valueEnumerable2.Enumerator;
				ISkillConditionData current2;
				while (fromEnumerable2.TryGetNext(out current2))
				{
					skillConditionDictionary[current2.ID] = current2;
					_003CApplyConditionDictionary_003Eg__TryAddTargets_007C12_1(current2.ConditionTargets, ref obj);
				}
			}
		}

		private static void ApplyCumulativeConditionDictionary(ISkillEffectData skillEffectData, IDictionary<long, ISkillCumulativeConditionData> skillCumulativeConditionDictionary, Func<long, ISkillCumulativeConditionData> getSkillCumulativeConditionGroupFunc, IDictionary<long, IReadOnlySkillTarget> skillTargetDictionary, Func<long, IReadOnlySkillTarget> getSkillTargetFunc)
		{
			if (skillEffectData != null)
			{
				long skillCumulativeConditionID = skillEffectData.SkillCumulativeConditionID;
				if (skillCumulativeConditionID >= 1L)
				{
					ApplyCumulativeConditionDictionary(skillCumulativeConditionID, skillCumulativeConditionDictionary, getSkillCumulativeConditionGroupFunc, skillTargetDictionary, getSkillTargetFunc);
				}
			}
		}

		private static void ApplyCumulativeConditionDictionary(long triggerCumulativeConditionId, IDictionary<long, ISkillCumulativeConditionData> skillCumulativeConditionDictionary, Func<long, ISkillCumulativeConditionData> getSkillCumulativeConditionGroupFunc, IDictionary<long, IReadOnlySkillTarget> skillTargetDictionary, Func<long, IReadOnlySkillTarget> getSkillTargetFunc)
		{
			if (triggerCumulativeConditionId < 1L || skillCumulativeConditionDictionary.ContainsKey(triggerCumulativeConditionId))
			{
				return;
			}
			ISkillCumulativeConditionData skillCumulativeConditionData = (skillCumulativeConditionDictionary[triggerCumulativeConditionId] = getSkillCumulativeConditionGroupFunc(triggerCumulativeConditionId));
			skillCumulativeConditionDictionary[skillCumulativeConditionData.ID] = skillCumulativeConditionData;
			ValueEnumerable<FromEnumerable<long>, long> valueEnumerable = skillCumulativeConditionData.ConditionTargetIDList.AsValueEnumerable();
			ValueEnumerator<FromEnumerable<long>, long> enumerator = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable);
			using FromEnumerable<long> fromEnumerable = valueEnumerable.Enumerator;
			long current;
			while (fromEnumerable.TryGetNext(out current))
			{
				if (!skillTargetDictionary.ContainsKey(current))
				{
					IReadOnlySkillTarget value = getSkillTargetFunc(current);
					skillTargetDictionary[current] = value;
				}
			}
		}

		public static IReadOnlyDictionary<long, ILiveCharacter> CreateLiveCharacterDictionary()
		{
			MasterLoader masterLoader = SingletonBase<MasterLoader>.Instance;
			Player player = SingletonBase<LocalData>.Instance.Cache.Player;
			return (from id in masterLoader.GetAllLiveCharacterIDs().AsValueEnumerable()
				select masterLoader.GetLiveCharacter(id)).ToDictionary((MasterLiveCharacter c) => c.CharacterID, (MasterLiveCharacter c) => (global::App.LiveLogic.ILiveCharacter)ApplyCurrentCostume(c, player));
		}

		private static ILiveCharacter ApplyCurrentCostume(MasterLiveCharacter liveCharacter, Player player)
		{
			MasterCharacterCostume currentCostume = player.GetCurrentCostume(liveCharacter.CharacterID, CostumeType.InGame);
			if (currentCostume == null)
			{
				return liveCharacter;
			}
			return new CostumeLiveCharacter(liveCharacter, currentCostume.GetMasterID());
		}

		public static IReadOnlyLivePlaySettings CreateLivePlaySettings()
		{
			LocalCacheData cache = SingletonBase<LocalData>.Instance.Cache;
			LiveMode liveMode = LiveMode.Solo;
			bool isGekisouEnabled = LiveSettingCreator.GetIsGekisouEnabled();
			OptionData optionData = cache.Player.GetOptionData();
			int frameRate;
			int challengeAssistMode;
			PauseActionType pauseActionType;
			if (optionData != null)
			{
				OptionPresetData currentPreset = optionData.GetCurrentPreset();
				if (currentPreset == null)
				{
					frameRate = SingletonBehaviour<GameConfig>.Instance.GetFrameRateValue();
					challengeAssistMode = 0;
					pauseActionType = PauseActionType.Tap;
				}
				else
				{
					int num = currentPreset.GetInt(OptionItemType.FrameRate);
					challengeAssistMode = currentPreset.GetInt(OptionItemType.FcAcChallengeAssist);
					pauseActionType = PauseActionTypeConverter.FromInt(currentPreset.GetInt(OptionItemType.PauseAction));
					frameRate = ((num != 0) ? 120 : 60);
				}
			}
			else
			{
				frameRate = SingletonBehaviour<GameConfig>.Instance.GetFrameRateValue();
				challengeAssistMode = 0;
				pauseActionType = PauseActionType.Tap;
			}
			return new LivePlaySettings(liveMode, isGekisouEnabled, CreateLiveAutoSettings(), frameRate, cache.PlaySoloLiveMode, (ChallengeAssistMode)challengeAssistMode, pauseActionType);
		}

		public static IReadOnlyLiveAutoSettings CreateLiveAutoSettings()
		{
			LocalCacheData cache = SingletonBase<LocalData>.Instance.Cache;
			return new LiveAutoSettings(cache.IsAutoLive, ToFixableJudgement(cache.AutoJudgement), cache.IsAutoOverrideJudgementDiffTimeMs, cache.AutoOverrideJudgementDiffTimeMs);
		}

		private static NoteSimulateJudgement ToFixableJudgement(NoteSimulateJudgement judgement)
		{
			return ((uint)(judgement + -7) >= 4294967290u) ? judgement : NoteSimulateJudgement.Perfect;
		}

		[CompilerGenerated]
		private static void _003CApplyConditionDictionary_003Eg__TryAddTargets_007C12_1(IReadOnlyList<IReadOnlySkillTarget> targets, ref _003C_003Ec__DisplayClass12_0 P_1)
		{
			ValueEnumerable<FromEnumerable<IReadOnlySkillTarget>, IReadOnlySkillTarget> valueEnumerable = targets.AsValueEnumerable();
			ValueEnumerator<FromEnumerable<IReadOnlySkillTarget>, IReadOnlySkillTarget> enumerator = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable);
			using FromEnumerable<IReadOnlySkillTarget> fromEnumerable = valueEnumerable.Enumerator;
			IReadOnlySkillTarget current;
			while (fromEnumerable.TryGetNext(out current))
			{
				bool flag = P_1.skillTargetDictionary.TryAdd(current.ID, current);
			}
		}
	}
}
