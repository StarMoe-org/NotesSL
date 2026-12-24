using System;
using System.Collections.Generic;
using App.LiveBase;
using App.LiveLogic.Gekisou;
using ZLinq;
using ZLinq.Linq;

namespace App.LiveLogic.Skill
{
	public class SkillConditionCheckerFactory
	{
		private static readonly List<ISkillConditionChecker> _recycleCheckerListA = new List<ISkillConditionChecker>();

		private static readonly List<ISkillConditionChecker> _recycleCheckerListB = new List<ISkillConditionChecker>();

		private readonly Func<ISkillConditionLiveFrameResult> _frameResultGetter;

		private readonly Func<int> _lifeGetter;

		private readonly IReadOnlyList<ISkillMember> _memberIndexSortList;

		private IReadOnlyList<ISkillMember> _memberSkillOrderSortList;

		private SkillTargetMusicType _musicType;

		private readonly Func<LiveScoreRank> _scoreRankGetter;

		private readonly Func<IReadOnlyGekisouFrameResult> _gekisouFrameResultGetter;

		private readonly Func<IReadOnlySkillInput> _skillInputGetter;

		private readonly IReadOnlySkillStatus _skillStatus;

		public SkillConditionCheckerFactory(Func<ISkillConditionLiveFrameResult> frameResultGetter, Func<int> lifeGetter, IReadOnlyList<ISkillMember> memberIndexSortList, SkillTargetMusicType musicType, Func<LiveScoreRank> scoreRankGetter = null, Func<IReadOnlyGekisouFrameResult> gekisouFrameResultGetter = null, Func<IReadOnlySkillInput> skillInputGetter = null, IReadOnlyList<ISkillMember> memberSkillOrderSortList = null, IReadOnlySkillStatus skillStatus = null)
		{
			string paramName;
			if (frameResultGetter != null)
			{
				_frameResultGetter = frameResultGetter;
				if (lifeGetter != null)
				{
					_lifeGetter = lifeGetter;
					if (memberIndexSortList != null)
					{
						_memberIndexSortList = memberIndexSortList;
						_memberSkillOrderSortList = ((memberSkillOrderSortList != null) ? memberSkillOrderSortList : memberIndexSortList);
						_musicType = musicType;
						_scoreRankGetter = ((scoreRankGetter == null) ? ((Func<LiveScoreRank>)(() => LiveScoreRank.None)) : scoreRankGetter);
						_gekisouFrameResultGetter = gekisouFrameResultGetter;
						_skillInputGetter = skillInputGetter;
						_skillStatus = skillStatus;
						return;
					}
					paramName = "memberIndexSortList";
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

		public ISkillConditionChecker CreateChecker(IReadOnlyList<IReadOnlyList<ISkillConditionData>> conditionGroups, int memberSkillIndex, Func<float> randomProvider, bool isExecuteLimitReset)
		{
			_recycleCheckerListA.Clear();
			ValueEnumerable<FromEnumerable<IReadOnlyList<ISkillConditionData>>, IReadOnlyList<ISkillConditionData>> valueEnumerable = conditionGroups.AsValueEnumerable();
			ValueEnumerator<FromEnumerable<IReadOnlyList<ISkillConditionData>>, IReadOnlyList<ISkillConditionData>> enumerator = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable);
			using (FromEnumerable<IReadOnlyList<ISkillConditionData>> fromEnumerable = valueEnumerable.Enumerator)
			{
				IReadOnlyList<ISkillConditionData> current;
				while (fromEnumerable.TryGetNext(out current))
				{
					ISkillConditionChecker skillConditionChecker = CreateAndChecker(current, memberSkillIndex, randomProvider, isExecuteLimitReset);
					if (skillConditionChecker != null)
					{
						_recycleCheckerListA.Add(skillConditionChecker);
					}
				}
			}
			if (_recycleCheckerListA.Count != 0)
			{
				if (_recycleCheckerListA.Count == 1)
				{
					return _recycleCheckerListA[0];
				}
				return new SkillConditionCheckers(SkillConditionLogicType.Or, _recycleCheckerListA.ToArray());
			}
			return null;
		}

		private ISkillConditionChecker CreateAndChecker(IReadOnlyList<ISkillConditionData> andGroup, int memberSkillIndex, Func<float> randomProvider, bool isExecuteLimitReset)
		{
			_recycleCheckerListB.Clear();
			ValueEnumerable<FromEnumerable<ISkillConditionData>, ISkillConditionData> valueEnumerable = andGroup.AsValueEnumerable();
			ValueEnumerator<FromEnumerable<ISkillConditionData>, ISkillConditionData> enumerator = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable);
			using (FromEnumerable<ISkillConditionData> fromEnumerable = valueEnumerable.Enumerator)
			{
				ISkillConditionData current;
				while (fromEnumerable.TryGetNext(out current))
				{
					ISkillConditionChecker skillConditionChecker = CreateChecker(current, memberSkillIndex, randomProvider, isExecuteLimitReset);
					if (skillConditionChecker != null)
					{
						_recycleCheckerListB.Add(skillConditionChecker);
					}
				}
			}
			if (_recycleCheckerListB.Count != 0)
			{
				if (_recycleCheckerListB.Count == 1)
				{
					return _recycleCheckerListB[0];
				}
				return new SkillConditionCheckers(SkillConditionLogicType.And, _recycleCheckerListB.ToArray());
			}
			return null;
		}

		private ISkillConditionChecker CreateChecker(ISkillConditionData conditionData, int memberSkillIndex, Func<float> randomProvider, bool isExecuteLimitReset)
		{
			ISkillConditionChecker skillConditionChecker;
			if (conditionData.ConditionType != SkillConditionType.None)
			{
				skillConditionChecker = CreateChecker(conditionData.ConditionType, conditionData.ConditionValues, conditionData.ConditionTargets, memberSkillIndex, randomProvider, isExecuteLimitReset);
				if (!conditionData.IsPositive)
				{
					skillConditionChecker = new SkillConditionNotChecker(skillConditionChecker);
				}
			}
			else
			{
				skillConditionChecker = null;
			}
			return skillConditionChecker;
		}

		public ISkillConditionChecker CreateChecker(SkillConditionType conditionType, IReadOnlyList<int> conditionValues, IReadOnlyList<IReadOnlySkillTarget> targetList, int memberSkillIndex, Func<float> randomProvider, bool isExecuteLimitReset)
		{
			SkillConditionCheckerType skillConditionCheckerType = SkillConditionUtility.ConvertCheckerType(conditionType);
			if (skillConditionCheckerType > SkillConditionCheckerType.TimeMs)
			{
				if (skillConditionCheckerType <= SkillConditionCheckerType.MusicType)
				{
					return skillConditionCheckerType switch
					{
						SkillConditionCheckerType.SkillIndex => (ISkillConditionChecker)CreateSkillIndexChecker(memberSkillIndex, conditionType, conditionValues), 
						SkillConditionCheckerType.Combo => CreateComboChecker(conditionType, conditionValues), 
						_ => CreateMusicTypeChecker(conditionType, conditionValues, targetList, _musicType), 
					};
				}
				return skillConditionCheckerType switch
				{
					SkillConditionCheckerType.Gekisou => CreateGekisouChecker(conditionType, conditionValues, targetList, isExecuteLimitReset), 
					SkillConditionCheckerType.ScoreRank => CreateScoreRankChecker(conditionType, null), 
					_ => CreateSnapMemberChecker(conditionType, null, targetList, memberSkillIndex), 
				};
			}
			if (skillConditionCheckerType > SkillConditionCheckerType.NoteJudgement)
			{
				return skillConditionCheckerType switch
				{
					SkillConditionCheckerType.FormationMember => (ISkillConditionChecker)CreateFormationMemberChecker(conditionType, conditionValues, targetList), 
					SkillConditionCheckerType.Life => CreateLifeChecker(conditionType, conditionValues), 
					_ => CreateTimeMsChecker(conditionType, conditionValues), 
				};
			}
			if (skillConditionCheckerType == SkillConditionCheckerType.Normal)
			{
				return CreateNormalChecker(conditionType, conditionValues, randomProvider);
			}
			return CreateNoteJudgementChecker(conditionType, conditionValues, targetList);
		}

		private ISkillConditionChecker CreateNormalChecker(SkillConditionType conditionType, IReadOnlyList<int> conditionValues, Func<float> randomProvider)
		{
			if (conditionType == SkillConditionType.ProbabilityExecute)
			{
				return new SkillConditionProbabilityExecuteChecker(conditionValues, randomProvider);
			}
			throw new ArgumentOutOfRangeException("conditionType", conditionType, null);
		}

		private SkillConditionNoteJudgementCheckerBase CreateNoteJudgementChecker(SkillConditionType conditionType, IReadOnlyList<int> conditionValues, IReadOnlyList<IReadOnlySkillTarget> targets)
		{
			SkillConditionNoteJudgementCheckerBase skillConditionNoteJudgementCheckerBase = conditionType switch
			{
				SkillConditionType.NoteJudgementTargetContinueCount => (SkillConditionNoteJudgementCheckerBase)new SkillConditionNoteJudgementContinueCountChecker(), 
				SkillConditionType.NoteJudgementTargetCount => new SkillConditionNoteJudgementCountChecker(), 
				SkillConditionType.NoteJudgementLessEqualTarget => new SkillConditionNoteJudgementLessEqualChecker(), 
				SkillConditionType.NoteJudgementGreaterEqualTarget => new SkillConditionNoteJudgementGreaterEqualChecker(), 
				SkillConditionType.NoteJudgementTarget => new SkillConditionNoteJudgementEqualChecker(), 
				_ => throw new ArgumentOutOfRangeException("conditionType", conditionType, null), 
			};
			skillConditionNoteJudgementCheckerBase.Initialize(_frameResultGetter, conditionValues, targets);
			return skillConditionNoteJudgementCheckerBase;
		}

		private SkillConditionLifeCheckerBase CreateLifeChecker(SkillConditionType conditionType, IReadOnlyList<int> conditionValues)
		{
			SkillConditionLifeCheckerBase skillConditionLifeCheckerBase;
			if (conditionType <= SkillConditionType.LifeLessEqual)
			{
				if (conditionType <= SkillConditionType.LifeGreaterEqual)
				{
					if (conditionType != SkillConditionType.LifeGreater)
					{
						if (conditionType != SkillConditionType.LifeGreaterEqual)
						{
							throw new ArgumentOutOfRangeException("conditionType", conditionType, null);
						}
						skillConditionLifeCheckerBase = new SkillConditionLifeGreaterEqualChecker();
					}
					else
					{
						skillConditionLifeCheckerBase = new SkillConditionLifeGreaterChecker();
					}
				}
				else if (conditionType != SkillConditionType.LifeLess)
				{
					if (conditionType != SkillConditionType.LifeLessEqual)
					{
						throw new ArgumentOutOfRangeException("conditionType", conditionType, null);
					}
					skillConditionLifeCheckerBase = new SkillConditionLifeLessEqualChecker();
				}
				else
				{
					skillConditionLifeCheckerBase = new SkillConditionLifeLessChecker();
				}
			}
			else if (conditionType <= SkillConditionType.LifeReducedToPercent)
			{
				if (conditionType != SkillConditionType.LifeCount)
				{
					if (conditionType != SkillConditionType.LifeReducedToPercent)
					{
						throw new ArgumentOutOfRangeException("conditionType", conditionType, null);
					}
					skillConditionLifeCheckerBase = new SkillConditionLifeReducedToPercentChecker();
				}
				else
				{
					skillConditionLifeCheckerBase = new SkillConditionLifeCountChecker();
				}
			}
			else if (conditionType != SkillConditionType.LifeIncreasedBy)
			{
				if (conditionType != SkillConditionType.LifeDecreasedBy)
				{
					throw new ArgumentOutOfRangeException("conditionType", conditionType, null);
				}
				skillConditionLifeCheckerBase = new SkillConditionLifeDecreasedByChecker();
			}
			else
			{
				skillConditionLifeCheckerBase = new SkillConditionLifeIncreasedByChecker();
			}
			skillConditionLifeCheckerBase.Initialize(_lifeGetter, conditionValues);
			return skillConditionLifeCheckerBase;
		}

		private SkillConditionFormationMemberCheckerBase CreateFormationMemberChecker(SkillConditionType conditionType, IReadOnlyList<int> conditionValues, IReadOnlyList<IReadOnlySkillTarget> targetList)
		{
			switch (conditionType)
			{
			case SkillConditionType.FormationMemberTargetAll:
			{
				SkillConditionFormationMemberTargetAllChecker skillConditionFormationMemberTargetAllChecker = new SkillConditionFormationMemberTargetAllChecker();
				((SkillConditionFormationMemberCheckerBase)skillConditionFormationMemberTargetAllChecker).IsCheckerEnabled = skillConditionFormationMemberTargetAllChecker.OnInitialize(_memberIndexSortList, conditionValues, targetList);
				return skillConditionFormationMemberTargetAllChecker;
			}
			default:
				throw new ArgumentOutOfRangeException("conditionType", conditionType, null);
			case SkillConditionType.FormationMemberTargetAny:
			{
				SkillConditionFormationMemberTargetAnyChecker skillConditionFormationMemberTargetAnyChecker = new SkillConditionFormationMemberTargetAnyChecker();
				((SkillConditionFormationMemberCheckerBase)skillConditionFormationMemberTargetAnyChecker).IsCheckerEnabled = skillConditionFormationMemberTargetAnyChecker.OnInitialize(_memberIndexSortList, conditionValues, targetList);
				return skillConditionFormationMemberTargetAnyChecker;
			}
			}
		}

		private SkillConditionTimeCheckerBase CreateTimeMsChecker(SkillConditionType conditionType, IReadOnlyList<int> conditionValues)
		{
			if (conditionType == SkillConditionType.ElapsedTime)
			{
				SkillConditionElapsedTimeChecker skillConditionElapsedTimeChecker = new SkillConditionElapsedTimeChecker();
				skillConditionElapsedTimeChecker.Initialize(_frameResultGetter, conditionValues);
				return skillConditionElapsedTimeChecker;
			}
			throw new ArgumentOutOfRangeException("conditionType", conditionType, null);
		}

		private SkillConditionComboCheckerBase CreateComboChecker(SkillConditionType conditionType, IReadOnlyList<int> conditionValues)
		{
			SkillConditionComboCheckerBase skillConditionComboCheckerBase = conditionType switch
			{
				SkillConditionType.ComboCountGreaterEqual => (SkillConditionComboCheckerBase)new SkillConditionComboCountGreaterEqualChecker(), 
				SkillConditionType.ComboMultipleReached => new SkillConditionComboMultipleReachedChecker(), 
				_ => throw new ArgumentOutOfRangeException("conditionType", conditionType, null), 
			};
			skillConditionComboCheckerBase.Initialize(_frameResultGetter, conditionValues);
			return skillConditionComboCheckerBase;
		}

		private SkillConditionSkillIndexCheckerBase CreateSkillIndexChecker(int skillIndex, SkillConditionType conditionType, IReadOnlyList<int> conditionValues)
		{
			if (conditionType == SkillConditionType.SameMemberLiveSkillActivated)
			{
				SkillConditionSameMemberLiveSkillActivatedChecker skillConditionSameMemberLiveSkillActivatedChecker = new SkillConditionSameMemberLiveSkillActivatedChecker();
				skillConditionSameMemberLiveSkillActivatedChecker.Initialize(skillIndex, _frameResultGetter, conditionValues);
				return skillConditionSameMemberLiveSkillActivatedChecker;
			}
			throw new ArgumentOutOfRangeException("conditionType", conditionType, null);
		}

		private SkillConditionMusicTypeCheckerBase CreateMusicTypeChecker(SkillConditionType conditionType, IReadOnlyList<int> conditionValues, IReadOnlyList<IReadOnlySkillTarget> targetList, SkillTargetMusicType musicType)
		{
			if (conditionType == SkillConditionType.PlayTargetMusicType)
			{
				PlayTargetMusicTypeChecker playTargetMusicTypeChecker = new PlayTargetMusicTypeChecker();
				playTargetMusicTypeChecker.Initialize(musicType, targetList, conditionValues);
				return playTargetMusicTypeChecker;
			}
			throw new ArgumentOutOfRangeException("conditionType", conditionType, null);
		}

		private ISkillConditionChecker CreateScoreRankChecker(SkillConditionType conditionType, IReadOnlyList<int> conditionValues)
		{
			if (conditionType == SkillConditionType.ScoreRankUp)
			{
				return new ScoreRankUpChecker(_scoreRankGetter, null);
			}
			throw new ArgumentOutOfRangeException("conditionType", conditionType, null);
		}

		private ISkillConditionChecker CreateGekisouChecker(SkillConditionType conditionType, IReadOnlyList<int> conditionValues, IReadOnlyList<IReadOnlySkillTarget> targetList, bool isExecuteLimitReset)
		{
			if ((uint)(conditionType + -7000) <= 21u)
			{
				switch (conditionType + -7000)
				{
				case (SkillConditionType)21:
					return new GekisouLuckRushPlayingChecker(_gekisouFrameResultGetter);
				case (SkillConditionType)20:
					return new GekisouRangePlayingChecker(_gekisouFrameResultGetter, targetList);
				case (SkillConditionType)13:
					return new GekisouRangeCompleteChecker(_gekisouFrameResultGetter, null, (!isExecuteLimitReset) ? GekisouRangeSimulateState.RangeEndFrame : GekisouRangeSimulateState.Complete);
				case (SkillConditionType)12:
					return new GekisouReachRankChecker(_skillInputGetter, conditionValues);
				case (SkillConditionType)11:
					return new GekisouLiveStartChecker(_gekisouFrameResultGetter, null);
				case (SkillConditionType)10:
					return new GekisouRangeStartChecker(_gekisouFrameResultGetter, targetList);
				case (SkillConditionType)7:
					return new GekisouJustJudgementCountGreaterEqualTrigger(_gekisouFrameResultGetter, conditionValues);
				case (SkillConditionType)6:
					return new GekisouJustCountGreaterEqualTrigger(_gekisouFrameResultGetter, conditionValues);
				case (SkillConditionType)5:
					return new GekisouComboCountGreaterEqualChecker(_gekisouFrameResultGetter, conditionValues);
				case (SkillConditionType)4:
					return new GekisouJustJudgementIntervalChecker(_gekisouFrameResultGetter, conditionValues);
				case (SkillConditionType)3:
					return new GekisouJustCountGreaterEqualChecker(_gekisouFrameResultGetter, conditionValues);
				case (SkillConditionType)2:
					return new GekisouJustIntervalChecker(_gekisouFrameResultGetter, conditionValues);
				case (SkillConditionType)1:
					return new GekisouComboIntervalChecker(_gekisouFrameResultGetter, conditionValues);
				default:
					return new GekisouLuckLotResultChecker(_skillInputGetter, conditionValues);
				case (SkillConditionType)8:
				case (SkillConditionType)9:
				case (SkillConditionType)14:
				case (SkillConditionType)15:
				case (SkillConditionType)16:
				case (SkillConditionType)17:
				case (SkillConditionType)18:
				case (SkillConditionType)19:
					break;
				}
			}
			throw new ArgumentOutOfRangeException("conditionType", conditionType, null);
		}

		private ISkillConditionChecker CreateSnapMemberChecker(SkillConditionType conditionType, IReadOnlyList<int> conditionValues, IReadOnlyList<IReadOnlySkillTarget> targetList, int memberSkillIndex)
		{
			switch (conditionType)
			{
			case SkillConditionType.SnapMemberLiveSkillActive:
				return new SnapMemberLiveSkillActiveChecker(_frameResultGetter, memberSkillIndex);
			case SkillConditionType.SnapMemberTarget:
				return new SnapMemberTargetChecker(_memberSkillOrderSortList, memberSkillIndex, targetList);
			case SkillConditionType.SnapMemberLiveSkillEffecting:
			{
				IReadOnlySkillStatus skillStatus = _skillStatus;
				if (skillStatus != null)
				{
					Func<IReadOnlySkillInput> skillInputGetter = _skillInputGetter;
					if (skillInputGetter == null)
					{
						throw new InvalidOperationException("SkillStatus and SkillInputGetter are required for SnapMemberLiveSkillEffecting");
					}
					return new SnapMemberLiveSkillEffectingChecker(_frameResultGetter, skillInputGetter, skillStatus, memberSkillIndex);
				}
				throw new InvalidOperationException("SkillStatus and SkillInputGetter are required for SnapMemberLiveSkillEffecting");
			}
			default:
				throw new ArgumentOutOfRangeException("conditionType", conditionType, null);
			case SkillConditionType.SnapMemberGekisouSkillActive:
				return new SnapMemberGekisouSkillActiveChecker(_gekisouFrameResultGetter);
			}
		}
	}
}
