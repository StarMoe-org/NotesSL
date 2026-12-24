using System;
using System.Collections.Generic;
using App.LiveLogic.Gekisou;

namespace App.LiveLogic.Skill
{
	public class SkillCumulativeConditionCheckerFactory
	{
		private readonly Func<ISkillConditionLiveFrameResult> _frameResultGetter;

		private readonly Func<int> _lifeGetter;

		private readonly Func<int> _lifeLimitGetter;

		private readonly IReadOnlyList<ISkillMember> _memberSkillOrderSortList;

		private readonly Func<IReadOnlyGekisouFrameResult> _gekisouFrameResultGetter;

		public SkillCumulativeConditionCheckerFactory(Func<ISkillConditionLiveFrameResult> frameResultGetter, Func<int> lifeGetter, Func<int> lifeLimitGetter, IReadOnlyList<ISkillMember> memberSkillOrderSortList, Func<IReadOnlyGekisouFrameResult> gekisouFrameResultGetter = null)
		{
			string paramName;
			if (frameResultGetter != null)
			{
				_frameResultGetter = frameResultGetter;
				if (lifeGetter != null)
				{
					_lifeGetter = lifeGetter;
					if (lifeLimitGetter != null)
					{
						_lifeLimitGetter = lifeLimitGetter;
						if (memberSkillOrderSortList != null)
						{
							_memberSkillOrderSortList = memberSkillOrderSortList;
							_gekisouFrameResultGetter = gekisouFrameResultGetter;
							return;
						}
						paramName = "memberSkillOrderSortList";
					}
					else
					{
						paramName = "lifeLimitGetter";
					}
				}
				else
				{
					paramName = "lifeGetter";
				}
			}
			else
			{
				paramName = "frameResultGetter";
			}
			throw new ArgumentNullException(paramName);
		}

		public ISkillCumulativeConditionChecker CreateChecker(ISkillCumulativeConditionData conditionData, int selfMemberIndex)
		{
			if (conditionData != null)
			{
				return CreateChecker(conditionData.SkillCumulativeConditionType, conditionData.ConditionValueList, conditionData.MaxCumulativeCount, selfMemberIndex, conditionData.ConditionTargets);
			}
			return null;
		}

		public ISkillCumulativeConditionChecker CreateChecker(SkillCumulativeConditionType conditionType, IReadOnlyList<int> conditionValues, int countMax, int selfMemberIndex, IReadOnlyList<IReadOnlySkillTarget> targetList)
		{
			SkillCumulativeConditionCheckerType skillCumulativeConditionCheckerType = SkillCumulativeConditionUtility.ConvertCheckerType(conditionType);
			if (skillCumulativeConditionCheckerType > SkillCumulativeConditionCheckerType.Life)
			{
				return skillCumulativeConditionCheckerType switch
				{
					SkillCumulativeConditionCheckerType.Time => (ISkillCumulativeConditionChecker)CreateTimeChecker(conditionType, conditionValues, (countMax <= 0) ? int.MaxValue : countMax), 
					SkillCumulativeConditionCheckerType.FormationMember => CreateFormationMemberChecker(conditionType, conditionValues, selfMemberIndex, targetList, (countMax <= 0) ? int.MaxValue : countMax), 
					_ => CreateGekisouChecker(conditionType, conditionValues, (countMax <= 0) ? int.MaxValue : countMax), 
				};
			}
			if (skillCumulativeConditionCheckerType == SkillCumulativeConditionCheckerType.NoteJudgement)
			{
				return CreateNoteJudgementChecker(conditionType, conditionValues, targetList, (countMax <= 0) ? int.MaxValue : countMax);
			}
			return CreateLifeChecker(conditionType, conditionValues, (countMax <= 0) ? int.MaxValue : countMax);
		}

		private SkillCumulativeConditionNoteJudgementCheckerBase CreateNoteJudgementChecker(SkillCumulativeConditionType conditionType, IReadOnlyList<int> conditionValues, IReadOnlyList<IReadOnlySkillTarget> targetList, int countMax)
		{
			SkillCumulativeConditionNoteJudgementCheckerBase skillCumulativeConditionNoteJudgementCheckerBase = conditionType switch
			{
				SkillCumulativeConditionType.NoteJudgementTargetEqualsPerN => (SkillCumulativeConditionNoteJudgementCheckerBase)new SkillCumulativeConditionNoteJudgementEqualsPerNChecker(), 
				SkillCumulativeConditionType.NoteJudgementTargetGreaterEqualsPerN => new SkillCumulativeConditionNoteJudgementGreaterEqualsPerNChecker(), 
				SkillCumulativeConditionType.NoteJudgementTargetLessEqualsPerN => new SkillCumulativeConditionNoteJudgementLessEqualsPerNChecker(), 
				_ => throw new ArgumentOutOfRangeException("conditionType", conditionType, null), 
			};
			skillCumulativeConditionNoteJudgementCheckerBase.Initialize(_frameResultGetter, conditionValues, targetList, countMax);
			return skillCumulativeConditionNoteJudgementCheckerBase;
		}

		private SkillCumulativeConditionLifeCheckerBase CreateLifeChecker(SkillCumulativeConditionType conditionType, IReadOnlyList<int> conditionValues, int countMax)
		{
			SkillCumulativeConditionLifeCheckerBase skillCumulativeConditionLifeCheckerBase = conditionType switch
			{
				SkillCumulativeConditionType.IntLifeLimitPerN => (SkillCumulativeConditionLifeCheckerBase)new SkillCumulativeConditionIntLifeLimitPerNChecker(), 
				SkillCumulativeConditionType.IntCurrentLifePerN => new SkillCumulativeConditionIntCurrentLifePerNChecker(), 
				_ => throw new ArgumentOutOfRangeException("conditionType", conditionType, null), 
			};
			skillCumulativeConditionLifeCheckerBase.Initialize(_lifeGetter, _lifeLimitGetter, conditionValues, countMax);
			return skillCumulativeConditionLifeCheckerBase;
		}

		private SkillCumulativeConditionFormationMemberCheckerBase CreateFormationMemberChecker(SkillCumulativeConditionType conditionType, IReadOnlyList<int> conditionValues, int memberSkillIndex, IReadOnlyList<IReadOnlySkillTarget> targetList, int countMax)
		{
			SkillCumulativeConditionFormationMemberCheckerBase skillCumulativeConditionFormationMemberCheckerBase = conditionType switch
			{
				SkillCumulativeConditionType.FormationMemberSameBandPerN => (SkillCumulativeConditionFormationMemberCheckerBase)new SkillCumulativeConditionFormationMemberSameBandPerNChecker(), 
				SkillCumulativeConditionType.FormationMemberTargetMemberPerNIgnoreSelfMember => new SkillCumulativeConditionFormationMemberTargetMemberPerNIgnoreSelfMemberChecker(), 
				SkillCumulativeConditionType.FormationMemberTargetMemberPerN => new SkillCumulativeConditionFormationMemberTargetMemberPerNChecker(), 
				SkillCumulativeConditionType.FormationMemberMemberTypePerN => new SkillCumulativeConditionFormationMemberMemberTypePerNChecker(), 
				SkillCumulativeConditionType.FormationMemberBandPerN => new SkillCumulativeConditionFormationMemberBandPerNChecker(), 
				SkillCumulativeConditionType.FormationMemberIgnoreBandPerN => new SkillCumulativeConditionFormationMemberIgnoreBandPerNChecker(), 
				_ => throw new ArgumentOutOfRangeException("conditionType", conditionType, null), 
			};
			skillCumulativeConditionFormationMemberCheckerBase.Initialize(_memberSkillOrderSortList, conditionValues, memberSkillIndex, targetList, countMax);
			return skillCumulativeConditionFormationMemberCheckerBase;
		}

		private SkillCumulativeConditionTimeCheckerBase CreateTimeChecker(SkillCumulativeConditionType conditionType, IReadOnlyList<int> conditionValues, int countMax)
		{
			if (conditionType == SkillCumulativeConditionType.ElapsedTimePerN)
			{
				SkillCumulativeConditionElapsedTimeChecker skillCumulativeConditionElapsedTimeChecker = new SkillCumulativeConditionElapsedTimeChecker();
				skillCumulativeConditionElapsedTimeChecker.Initialize(_frameResultGetter, conditionValues, countMax);
				return skillCumulativeConditionElapsedTimeChecker;
			}
			throw new ArgumentOutOfRangeException("conditionType", conditionType, null);
		}

		private SkillCumulativeConditionGekisouCheckerBase CreateGekisouChecker(SkillCumulativeConditionType conditionType, IReadOnlyList<int> conditionValues, int countMax)
		{
			SkillCumulativeConditionGekisouCheckerBase skillCumulativeConditionGekisouCheckerBase = conditionType switch
			{
				SkillCumulativeConditionType.GekisouComboPerN => (SkillCumulativeConditionGekisouCheckerBase)new SkillCumulativeConditionGekisouComboPerNChecker(), 
				SkillCumulativeConditionType.GekisouJustCountPerN => new SkillCumulativeConditionGekisouJustCountPerNChecker(), 
				_ => throw new ArgumentOutOfRangeException("conditionType", conditionType, null), 
			};
			Func<IReadOnlyGekisouFrameResult> gekisouFrameResultGetter = _gekisouFrameResultGetter;
			if (gekisouFrameResultGetter != null)
			{
				skillCumulativeConditionGekisouCheckerBase.Initialize(gekisouFrameResultGetter, conditionValues, countMax);
				return skillCumulativeConditionGekisouCheckerBase;
			}
			throw new InvalidOperationException("GekisouFrameResultGetter is required for Gekisou cumulative conditions");
		}
	}
}
