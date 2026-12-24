using System;
using System.Collections.Generic;
using App.LiveBase;
using App.LiveLogic;
using App.LiveLogic.Gekisou;
using App.LiveLogic.Skill;
using App.Master;
using FTLiveSimulator;
using Fwk.Generic;
using ZLinq;
using ZLinq.Linq;

namespace App.Live
{
	public static class LivePlayingSkillUtility
	{
		public static SkillExecutor CreateSkillExecutor(ILiveDataContainer liveDataContainer, IReadOnlyLiveMusicScore useMusicScore, Func<int> getCurrentLife, Func<int> getCurrentLifeLimit, Func<ISkillConditionLiveFrameResult> getNearFrameResult, bool isEnabledGekisou, Func<IReadOnlyGekisouFrameResult> gekisouFrameResultGetter = null)
		{
			IMemberDataContainer memberDataContainer = liveDataContainer.MemberDataContainer;
			int count = memberDataContainer.SelfMemberList.Count;
			Dictionary<long, ISkillMemberPower> dictionary = new Dictionary<long, ISkillMemberPower>(count);
			ISkillMember[] array = new ISkillMember[count];
			if (count >= 1)
			{
				int num = 0;
				long num2 = 0L;
				while (true)
				{
					IMemberData memberData = memberDataContainer.SelfMemberList[num];
					ILiveMemberPowerHandler liveMemberPowerHandler = memberDataContainer.SelfMemberPowerHandlers[num];
					dictionary[memberData.ID] = liveMemberPowerHandler as ISkillMemberPower;
					if (array == null)
					{
						throw new NullReferenceException();
					}
					if (memberData is ISkillMember)
					{
						array[(nint)num2] = memberData;
						if (num2 + 1L == (uint)count)
						{
							break;
						}
						num++;
						num2++;
						continue;
					}
					throw new ArrayTypeMismatchException();
				}
			}
			return new SkillExecutor(skillSortList: memberDataContainer.SelfMemberSkillOrderMemberList.AsValueEnumerable().Select((Func<IMemberData, ISkillMember>)((IMemberData m) => m)).ToArray(), phaseResolver: CreatePhaseResolver(), skillDataContainer: liveDataContainer.SkillDataContainer, targetMusicType: useMusicScore.MusicType, indexSortList: array, memberCardPowers: dictionary, lifeGetter: getCurrentLife, lifeLimitGetter: getCurrentLifeLimit, frameResultGetter: getNearFrameResult, gekisouEnabled: isEnabledGekisou, musicScore: useMusicScore, randomProvider: () => LiveRandom.Value(LiveRandomType.Skill), gekisouFrameResultGetter: gekisouFrameResultGetter);
		}

		public static SkillEffectPhaseResolver CreatePhaseResolver()
		{
			MasterLoader instance = SingletonBase<MasterLoader>.Instance;
			IEnumerable<long> allSkillEffectSettingIDs = instance.GetAllSkillEffectSettingIDs();
			if (allSkillEffectSettingIDs != null)
			{
				Dictionary<SkillEffectType, int> dictionary = new Dictionary<SkillEffectType, int>();
				using (ValueEnumerator<FromEnumerable<long>, long> valueEnumerator = allSkillEffectSettingIDs.AsValueEnumerable().GetEnumerator<FromEnumerable<long>, long>())
				{
					while (true)
					{
						bool flag = valueEnumerator.MoveNext();
						long current = valueEnumerator.Current;
						if (!flag)
						{
							break;
						}
						MasterSkillEffectSetting skillEffectSetting = instance.GetSkillEffectSetting(current);
						if (skillEffectSetting != null)
						{
							dictionary[skillEffectSetting.SkillEffectType] = skillEffectSetting.Phase;
						}
					}
				}
				return new SkillEffectPhaseResolver(dictionary);
			}
			throw new InvalidOperationException("MasterSkillEffectSetting IDs are not loaded.");
		}

		public static IReadOnlyCollection<NoteJudgementType> BuildNoJustJudgementTypeSet()
		{
			MasterLoader instance = SingletonBase<MasterLoader>.Instance;
			IEnumerable<long> allLiveJudgementTimingIDs = instance.GetAllLiveJudgementTimingIDs();
			if (allLiveJudgementTimingIDs != null)
			{
				HashSet<NoteJudgementType> hashSet = new HashSet<NoteJudgementType>();
				HashSet<NoteJudgementType> hashSet2 = new HashSet<NoteJudgementType>();
				ValueEnumerable<FromEnumerable<long>, long> valueEnumerable = allLiveJudgementTimingIDs.AsValueEnumerable();
				ValueEnumerator<FromEnumerable<long>, long> enumerator = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable);
				using (FromEnumerable<long> fromEnumerable = valueEnumerable.Enumerator)
				{
					long current;
					while (fromEnumerable.TryGetNext(out current))
					{
						MasterLiveJudgementTiming liveJudgementTiming = instance.GetLiveJudgementTiming(current);
						if (liveJudgementTiming != null)
						{
							bool flag = hashSet.Add(liveJudgementTiming.NoteJudgementType);
							if (liveJudgementTiming.NoteSimulateJudgement == NoteSimulateJudgement.Just)
							{
								bool flag2 = hashSet2.Add(liveJudgementTiming.NoteJudgementType);
							}
						}
					}
				}
				hashSet.ExceptWith(hashSet2);
				return hashSet;
			}
			throw new InvalidOperationException("MasterLiveJudgementTiming IDs are not loaded.");
		}

		public static void AppendCommonSkillApplier(SkillApplierContainerBuilder builder, LiveExecutor liveExecutor, IReadOnlyCollection<NoteJudgementType> noJustJudgementTypes, ISkillDurationExtensionHandle durationExtensionHandle = null)
		{
			SkillApplierContainerBuilder skillApplierContainerBuilder = builder.Append(SkillEffectType.BPNoteScoreFactorUp, new NoteScoreUpApplier(liveExecutor));
			SkillApplierContainerBuilder skillApplierContainerBuilder2 = builder.Append(SkillEffectType.BPTargetJudgementNoteScoreFactorUp, new TargetJudgementNoteScoreFactorUpApplier(liveExecutor));
			SkillApplierContainerBuilder skillApplierContainerBuilder3 = builder.Append(SkillEffectType.BPCumulativeNoteScoreFactorUp, new NoteCumulativeScoreUpApplier(liveExecutor));
			SkillApplierContainerBuilder skillApplierContainerBuilder4 = builder.Append(SkillEffectType.BPComboBonusFactorUp, new ComboBonusUpApplier(liveExecutor));
			SkillApplierContainerBuilder skillApplierContainerBuilder5 = builder.Append(SkillEffectType.BPCumulativeComboBonusFactorUp, new CumulativeComboBonusUpApplier(liveExecutor));
			SkillApplierContainerBuilder skillApplierContainerBuilder6 = builder.Append(SkillEffectType.IntLifeRecoveryFixed, new LifeRecoveryApplier(liveExecutor));
			SkillApplierContainerBuilder skillApplierContainerBuilder7 = builder.Append(SkillEffectType.IntLifeDamageFixed, new LifeDamageApplier(liveExecutor));
			SkillApplierContainerBuilder skillApplierContainerBuilder8 = builder.Append(SkillEffectType.LifeGuard, new LifeGuardApplier(liveExecutor));
			SkillApplierContainerBuilder skillApplierContainerBuilder9 = builder.Append(SkillEffectType.LifeDamageReductionPercent, new LifeDamageReductionPercentApplier(liveExecutor));
			SkillApplierContainerBuilder skillApplierContainerBuilder10 = builder.Append(SkillEffectType.IntLifeLimitUp, new LifeLimitUpApplier(liveExecutor));
			SkillApplierContainerBuilder skillApplierContainerBuilder11 = builder.Append(SkillEffectType.BPNoteScorePercentDown, new NoteScoreDownApplier(liveExecutor));
			SkillApplierContainerBuilder skillApplierContainerBuilder12 = builder.Append(SkillEffectType.MSAllJudgementTimingEnhance, new NoteJudgementEnhanceApplier(liveExecutor, isAll: true));
			SkillApplierContainerBuilder skillApplierContainerBuilder13 = builder.Append(SkillEffectType.MSJudgementTimingEnhanceTarget, new NoteJudgementEnhanceApplier(liveExecutor, isAll: false));
			SkillApplierContainerBuilder skillApplierContainerBuilder14 = builder.Append(SkillEffectType.MSJudgementTimingEnhanceTargetGreaterEquals, new NoteJudgementEnhanceApplier(liveExecutor, isAll: false, NoteJudgementEnhanceApplier.Condition.GreaterEquals));
			SkillApplierContainerBuilder skillApplierContainerBuilder15 = builder.Append(SkillEffectType.MSJudgementTimingEnhanceTargetLessEquals, new NoteJudgementEnhanceApplier(liveExecutor, isAll: false, NoteJudgementEnhanceApplier.Condition.LessEquals));
			SkillApplierContainerBuilder skillApplierContainerBuilder16 = builder.Append(SkillEffectType.BPJudgementRelaxPercentGreaterEquals, new JudgementRelaxPercentGreaterEqualsApplier(liveExecutor));
			SkillApplierContainerBuilder skillApplierContainerBuilder17 = builder.Append(SkillEffectType.TargetJudgementConvert, new TargetJudgementConvertApplier(liveExecutor, noJustJudgementTypes));
			if (durationExtensionHandle != null)
			{
				builder.Append(SkillEffectType.MSLiveSkillDurationExtension, new LiveSkillDurationExtensionApplier(durationExtensionHandle));
			}
		}

		public static void AppendGekisouSkillApplier(SkillApplierContainerBuilder builder, IReadOnlyLiveBootData bootData, LiveExecutor liveExecutor, GekisouController gekisouController)
		{
			LuckGekisouFactorStorage factorHandle = (LuckGekisouFactorStorage)gekisouController.LuckGekisouFactorHandle;
			SkillApplierContainerBuilder skillApplierContainerBuilder = builder.Append(SkillEffectType.BPGekisouLuckLotProbabilityUp, new LuckLotProbabilityUpApplier(factorHandle));
			SkillApplierContainerBuilder skillApplierContainerBuilder2 = builder.Append(SkillEffectType.IntGekisouComboBonusUp, new GekisouComboBonusUpApplier(gekisouController));
			SkillApplierContainerBuilder skillApplierContainerBuilder3 = builder.Append(SkillEffectType.IntJustCountBonusUp, new JustCountBonusUpApplier(gekisouController));
			SkillApplierContainerBuilder skillApplierContainerBuilder4 = builder.Append(SkillEffectType.IntCumulativeJustCountBonusUp, new CumulativeJustCountBonusUpApplier(gekisouController));
			SkillApplierContainerBuilder skillApplierContainerBuilder5 = builder.Append(SkillEffectType.BPJustJudgementTimingExpansionPercent, new BPJustJudgementTimingExpansionPercent(liveExecutor, bootData.Gameplay.MultiLiveSettings.GekisouLiveSettings.JustTimingSkillBaseFactor, liveExecutor.GetBaseJustBeforeMs()));
			SkillApplierContainerBuilder skillApplierContainerBuilder6 = builder.Append(SkillEffectType.BPGekisouLuckGaugeFactorUp, new LuckGaugeUpApplier(factorHandle));
			SkillApplierContainerBuilder skillApplierContainerBuilder7 = builder.Append(SkillEffectType.IntAddJustCount, new AddJustCountApplier(gekisouController));
			SkillApplierContainerBuilder skillApplierContainerBuilder8 = builder.Append(SkillEffectType.IntAddGekisouCombo, new AddGekisouComboApplier(gekisouController));
			SkillApplierContainerBuilder skillApplierContainerBuilder9 = builder.Append(SkillEffectType.IntAddGekisouLuckPoint, new AddGekisouLuckPointApplier(gekisouController));
			SkillApplierContainerBuilder skillApplierContainerBuilder10 = builder.Append(SkillEffectType.BPGekisouLuckGaugePercentUp, new GekisouLuckGaugePercentUpApplier(gekisouController));
			SkillApplierContainerBuilder skillApplierContainerBuilder11 = builder.Append(SkillEffectType.IntCumulativeAddJustCount, new IntCumulativeAddJustCountApplier(gekisouController));
			SkillApplierContainerBuilder skillApplierContainerBuilder12 = builder.Append(SkillEffectType.IntCumulativeAddGekisouCombo, new IntCumulativeAddGekisouComboApplier(gekisouController));
			SkillApplierContainerBuilder skillApplierContainerBuilder13 = builder.Append(SkillEffectType.IntCumulativeAddGekisouLuckPoint, new IntCumulativeAddGekisouLuckPointApplier(gekisouController));
			IReadOnlyCollection<NoteJudgementType> noJustJudgementTypes = BuildNoJustJudgementTypeSet();
			SkillApplierContainerBuilder skillApplierContainerBuilder14 = builder.Append(SkillEffectType.TargetJudgementConvert, new TargetJudgementConvertApplier(liveExecutor, noJustJudgementTypes));
			SkillApplierContainerBuilder skillApplierContainerBuilder15 = builder.Append(SkillEffectType.NoteJudgementConvertToJust, new TargetJudgementConvertApplier(liveExecutor, noJustJudgementTypes));
			SkillApplierContainerBuilder skillApplierContainerBuilder16 = builder.Append(SkillEffectType.GekisouComboProtect, new GekisouComboProtectApplier(gekisouController));
			builder.Append(SkillEffectType.GekisouLuckMinimumResult, new GekisouLuckMinimumResultApplier((LuckGekisouLotteryMachine)gekisouController.LuckMinimumResultHandle));
		}
	}
}
