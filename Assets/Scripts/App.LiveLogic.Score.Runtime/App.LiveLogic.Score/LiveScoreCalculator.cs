using System;
using System.Collections.Generic;
using App.LiveBase;
using FTLiveSimulator;
using UnityEngine;

namespace App.LiveLogic.Score
{
	[Serializable]
	public class LiveScoreCalculator
	{
		private readonly int _maxFrame;

		private readonly LiveScoreCalculateResult _result;

		private readonly List<LiveNoteScoreCommand>[] _noteScoreCommands;

		private readonly Dictionary<int, LiveFixedScoreCommand> _fixedScoreCommands;

		private readonly List<LiveFactorCommand>[] _factorCommands;

		private readonly float _scoreAdjustmentFactor;

		private readonly FactorCommandComparer _factorCommandComparer = new FactorCommandComparer();

		private readonly NoteScoreCommandComparer _noteScoreCommandComparer = new NoteScoreCommandComparer();

		private readonly float _musicDifficultyFactor;

		private readonly int _currentConvertedNoteCount;

		private readonly float _lifeOnusFactor;

		private readonly float _eventBonusFactor = 1f;

		private readonly int _initialBandTotalPower;

		private readonly IReadOnlyDictionary<NoteOperateType, int> _noteFactorPercentDictionary;

		private readonly IReadOnlyDictionary<LiveJudgementScoreType, int> _judgementScoreFactorPercentDictionary;

		private readonly FrameFactorDiffArray _frameDiffs;

		private readonly List<LiveNoteScoreCommand> _currentFrameAddedCommandList;

		private readonly LiveScoreOwnerContribution _ownerContribution;

		private readonly Dictionary<int, OwnerFactors> _factorsByOwner;

		private readonly Dictionary<int, int> _independentContributions;

		private readonly List<int> _factorSortIndices = new List<int>(16);

		private readonly List<int> _noteSortIndices = new List<int>(16);

		private int _prevCalculateFrame = -1;

		private int _addedCommandFrame = -1;

		private LiveFixedScoreCommand _prevFixedScoreCommand;

		[SerializeField]
		private ScoreFactorState _state;

		[SerializeField]
		private int _calcScore;

		[SerializeField]
		private int _adjustedScore;

		[SerializeField]
		private float _assistModeNoteScoreFactor;

		private IComboGetter _comboGetter;

		private readonly IComboScoreBonusMasterTable _comboScoreBonusMasterTable;

		private IGekisouComboInfoGetter _gekisouComboInfoGetter;

		private IReadOnlyList<int> _skillOrderIndexList;

		private IReadOnlyList<UnitPowerBreakdown> _unitPowerBreakdowns;

		public LiveScoreCalculator(int totalPower, int musicLengthMs, int musicScoreLevel, int noteCount, int convertedNoteCount, float scoreAdjustmentFactor, float lifeOnusFactor, IReadOnlyDictionary<NoteOperateType, int> noteFactorPercentDictionary, IReadOnlyDictionary<LiveJudgementScoreType, int> judgementScoreFactorPercentDictionary, float eventBonusFactor, float assistModeNoteScoreFactor, IComboGetter comboGetter, IComboScoreBonusMasterTable comboScoreBonusMasterTable)
		{
			_result = new LiveScoreCalculateResult(noteCount);
			int frame = ScoreCalculationUtility.GetFrame(musicLengthMs);
			_maxFrame = frame + 50;
			_noteScoreCommands = new List<LiveNoteScoreCommand>[frame + 50];
			_fixedScoreCommands = new Dictionary<int, LiveFixedScoreCommand>();
			_factorCommands = new List<LiveFactorCommand>[frame + 50];
			FrameFactorDiff[] array = new FrameFactorDiff[frame + 50];
			_frameDiffs._array = array;
			_currentFrameAddedCommandList = new List<LiveNoteScoreCommand>(2);
			if (frame + 50 >= 1)
			{
				long num = 0L;
				while (true)
				{
					List<LiveNoteScoreCommand>[] noteScoreCommands = _noteScoreCommands;
					List<LiveNoteScoreCommand> list = new List<LiveNoteScoreCommand>(2);
					if (noteScoreCommands == null)
					{
						throw new NullReferenceException();
					}
					if (list != null)
					{
						object obj = list;
						if (((!noteScoreCommands.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
						{
							throw new ArrayTypeMismatchException();
						}
					}
					noteScoreCommands[(nint)num] = list;
					List<LiveFactorCommand>[] factorCommands = _factorCommands;
					List<LiveFactorCommand> list2 = new List<LiveFactorCommand>(2);
					if (factorCommands == null)
					{
						throw new NullReferenceException();
					}
					if (list2 != null)
					{
						object obj2 = list2;
						if (((!factorCommands.GetType().GetElementType().IsInstanceOfType(obj2)) ? null : obj2) == null)
						{
							throw new ArrayTypeMismatchException();
						}
					}
					factorCommands[(nint)num] = list2;
					if ((uint)(frame + 50) == num + 1L)
					{
						break;
					}
					num++;
				}
			}
			_scoreAdjustmentFactor = scoreAdjustmentFactor;
			_currentConvertedNoteCount = convertedNoteCount;
			_lifeOnusFactor = lifeOnusFactor;
			_noteFactorPercentDictionary = noteFactorPercentDictionary;
			_musicDifficultyFactor = (float)(musicScoreLevel + -5) * 0.005f + 1f;
			_judgementScoreFactorPercentDictionary = judgementScoreFactorPercentDictionary;
			_eventBonusFactor = eventBonusFactor;
			_calcScore = 0;
			_adjustedScore = 0;
			_initialBandTotalPower = totalPower;
			_state = new ScoreFactorState
			{
				BandTotalPower = totalPower,
				NoteScoreUpFactor = 1f
			};
			_assistModeNoteScoreFactor = assistModeNoteScoreFactor;
			_ownerContribution = new LiveScoreOwnerContribution();
			_factorsByOwner = new Dictionary<int, OwnerFactors>();
			_independentContributions = new Dictionary<int, int>();
			_comboGetter = comboGetter;
			_comboScoreBonusMasterTable = comboScoreBonusMasterTable;
		}

		public void SetGekisouComboInfoGetter(IGekisouComboInfoGetter gekisouComboInfoGetter)
		{
			_gekisouComboInfoGetter = gekisouComboInfoGetter;
		}

		public void SetSkillOrderIndexList(IReadOnlyList<int> skillOrderIndexList)
		{
			_skillOrderIndexList = skillOrderIndexList;
		}

		public void SetUnitPowerBreakdowns(IReadOnlyList<UnitPowerBreakdown> unitPowerBreakdowns)
		{
			_unitPowerBreakdowns = unitPowerBreakdowns;
		}

		public void ResetFrameParam()
		{
			_result.Clear();
			List<LiveNoteScoreCommand> currentFrameAddedCommandList = _currentFrameAddedCommandList;
			_adjustedScore = 0;
			currentFrameAddedCommandList.Clear();
		}

		public IReadOnlyList<BattleLiveLogSnapshot> GenerateBattleLiveLogSnapshots(IReadOnlyList<SkillEffectActivationInfo> skillActivationHistory)
		{
			return _ownerContribution.GenerateBattleLiveLogSnapshots(skillActivationHistory);
		}

		public void CalculateAllOwnerContributions(int snapshotIntervalMs = 10000)
		{
			_ownerContribution.Clear();
			ScoreFactorState state = _state;
			_factorsByOwner.Clear();
			int initialBandTotalPower = _initialBandTotalPower;
			IReadOnlyList<UnitPowerBreakdown> unitPowerBreakdowns = _unitPowerBreakdowns;
			_state = new ScoreFactorState
			{
				BandTotalPower = initialBandTotalPower,
				NoteScoreUpFactor = 1f
			};
			Dictionary<int, int> dictionary = ((unitPowerBreakdowns != null) ? ((initialBandTotalPower >= 1) ? new Dictionary<int, int>() : null) : null);
			int prevCalculateFrame = _prevCalculateFrame;
			int num3;
			int num4;
			int num5;
			long num47;
			if ((uint)prevCalculateFrame >> 31 << 31 == 0)
			{
				int num = 0;
				long num2 = 0L;
				num3 = 0;
				num4 = 0;
				num5 = 0;
				int prevCalculateFrame2;
				while (true)
				{
					List<LiveFactorCommand>[] factorCommands = _factorCommands;
					if ((uint)num >= (uint)factorCommands.Length)
					{
						throw new IndexOutOfRangeException();
					}
					List<LiveNoteScoreCommand>[] noteScoreCommands = _noteScoreCommands;
					if ((uint)num >= (uint)noteScoreCommands.Length)
					{
						throw new IndexOutOfRangeException();
					}
					List<int> factorSortIndices = _factorSortIndices;
					if (factorSortIndices == null)
					{
						throw new NullReferenceException();
					}
					List<LiveFactorCommand> list = factorCommands[(nint)num2];
					List<LiveNoteScoreCommand> list2 = noteScoreCommands[(nint)num2];
					factorSortIndices.Clear();
					if (list.Count >= 1)
					{
						int num6 = 0;
						while (true)
						{
							_factorSortIndices.Add(num6);
							if (num6 + 1 >= list.Count)
							{
								break;
							}
							num6++;
						}
					}
					_factorCommandComparer.Commands = list;
					_factorSortIndices.Sort(_factorCommandComparer);
					_noteSortIndices.Clear();
					if (list2.Count >= 1)
					{
						int num7 = 0;
						while (true)
						{
							_noteSortIndices.Add(num7);
							if (num7 + 1 >= list2.Count)
							{
								break;
							}
							num7++;
						}
					}
					_noteScoreCommandComparer.Commands = list2;
					_noteSortIndices.Sort(_noteScoreCommandComparer);
					List<int> factorSortIndices2 = _factorSortIndices;
					int num8 = 0;
					int num9 = 0;
					while (true)
					{
						int count = factorSortIndices2.Count;
						List<int> noteSortIndices = _noteSortIndices;
						if (num8 < count)
						{
							if (num9 < noteSortIndices.Count)
							{
								LiveFactorCommand liveFactorCommand = list[factorSortIndices2[num8]];
								List<int> noteSortIndices2 = _noteSortIndices;
								if (liveFactorCommand.TimeMs > list2[noteSortIndices2[num9]].TimeMs)
								{
									noteSortIndices = _noteSortIndices;
									goto IL_06c2;
								}
								factorSortIndices2 = _factorSortIndices;
							}
							LiveFactorCommand factorCommand = list[factorSortIndices2[num8]];
							ApplyFactorCommand(factorCommand);
							UpdateOwnerTracking(factorCommand);
							factorSortIndices2 = _factorSortIndices;
							num8++;
							continue;
						}
						if (num9 >= noteSortIndices.Count)
						{
							break;
						}
						IL_06c2:
						LiveNoteScoreCommand liveNoteScoreCommand = list2[noteSortIndices[num9]];
						int timingCombo = _comboGetter.GetTimingCombo(liveNoteScoreCommand.TimeMs);
						int num10 = CalcNoteScore(noteOperateType: liveNoteScoreCommand.NoteOperateType, scoreType: liveNoteScoreCommand.ScoreType, currentCombo: timingCombo, currentLife: liveNoteScoreCommand.CurrentLife, timeMs: liveNoteScoreCommand.TimeMs);
						int num11 = CalcNoteScoreWithoutFactor(noteOperateType: liveNoteScoreCommand.NoteOperateType, scoreType: liveNoteScoreCommand.ScoreType, currentCombo: timingCombo, currentLife: liveNoteScoreCommand.CurrentLife, timeMs: liveNoteScoreCommand.TimeMs);
						if (dictionary != null)
						{
							IReadOnlyList<UnitPowerBreakdown> unitPowerBreakdowns2 = _unitPowerBreakdowns;
							for (int num12 = 0; num12 < unitPowerBreakdowns2.Count; num12++)
							{
								UnitPowerBreakdown unitPowerBreakdown = _unitPowerBreakdowns[num12];
								if (unitPowerBreakdown.UnitTotalPower >= 1)
								{
									int num13 = (int)(1 | ((uint)(num12 * 100) >> 1 << 1));
									int initialBandTotalPower2 = _initialBandTotalPower;
									LiveScoreOwnerContribution ownerContribution = _ownerContribution;
									float num14 = (float)unitPowerBreakdown.MemberParameterTotal / (float)unitPowerBreakdown.UnitTotalPower;
									float num15;
									if ((float)Math.Floor((float)unitPowerBreakdown.UnitTotalPower / (float)initialBandTotalPower2 * (float)num11) == float.PositiveInfinity)
									{
										num15 = -2.1474836E+09f;
									}
									else
									{
										float num16 = (float)Math.Floor((float)unitPowerBreakdown.UnitTotalPower / (float)initialBandTotalPower2 * (float)num11);
										num15 = ((num16 == num16) ? ((!(num16 < 2.1474836E+09f)) ? int.MaxValue : ((num16 > -2.1474836E+09f) ? ((int)num16) : int.MinValue)) : 0);
									}
									int score;
									if ((float)Math.Floor(num14 * num15) == float.PositiveInfinity)
									{
										score = int.MinValue;
									}
									else
									{
										float num17 = (float)unitPowerBreakdown.MemberParameterTotal / (float)unitPowerBreakdown.UnitTotalPower;
										float num18;
										if ((float)Math.Floor((float)unitPowerBreakdown.UnitTotalPower / (float)initialBandTotalPower2 * (float)num11) == float.PositiveInfinity)
										{
											num18 = -2.1474836E+09f;
										}
										else
										{
											float num19 = (float)Math.Floor((float)unitPowerBreakdown.UnitTotalPower / (float)initialBandTotalPower2 * (float)num11);
											num18 = ((num19 == num19) ? ((!(num19 < 2.1474836E+09f)) ? int.MaxValue : ((num19 > -2.1474836E+09f) ? ((int)num19) : int.MinValue)) : 0);
										}
										float num20 = (float)Math.Floor(num17 * num18);
										score = ((num20 == num20) ? ((!(num20 < 2.1474836E+09f)) ? int.MaxValue : ((num20 > -2.1474836E+09f) ? ((int)num20) : int.MinValue)) : 0);
									}
									ownerContribution.AddContribution(num13, score);
									int valueOrDefault = dictionary.GetValueOrDefault(num13);
									int num21 = valueOrDefault;
									float num22 = (float)unitPowerBreakdown.MemberParameterTotal / (float)unitPowerBreakdown.UnitTotalPower;
									float num23;
									if ((float)Math.Floor((float)unitPowerBreakdown.UnitTotalPower / (float)initialBandTotalPower2 * (float)num11) == float.PositiveInfinity)
									{
										num23 = -2.1474836E+09f;
									}
									else
									{
										float num24 = (float)Math.Floor((float)unitPowerBreakdown.UnitTotalPower / (float)initialBandTotalPower2 * (float)num11);
										num23 = ((num24 == num24) ? ((!(num24 < 2.1474836E+09f)) ? int.MaxValue : ((num24 > -2.1474836E+09f) ? ((int)num24) : int.MinValue)) : 0);
									}
									int num25;
									if ((float)Math.Floor(num22 * num23) == float.PositiveInfinity)
									{
										num25 = int.MinValue;
									}
									else
									{
										float num26 = (float)unitPowerBreakdown.MemberParameterTotal / (float)unitPowerBreakdown.UnitTotalPower;
										float num27;
										if ((float)Math.Floor((float)unitPowerBreakdown.UnitTotalPower / (float)initialBandTotalPower2 * (float)num11) == float.PositiveInfinity)
										{
											num27 = -2.1474836E+09f;
										}
										else
										{
											float num28 = (float)Math.Floor((float)unitPowerBreakdown.UnitTotalPower / (float)initialBandTotalPower2 * (float)num11);
											num27 = ((num28 == num28) ? ((!(num28 < 2.1474836E+09f)) ? int.MaxValue : ((num28 > -2.1474836E+09f) ? ((int)num28) : int.MinValue)) : 0);
										}
										float num29 = (float)Math.Floor(num26 * num27);
										num25 = ((num29 == num29) ? ((!(num29 < 2.1474836E+09f)) ? int.MaxValue : ((num29 > -2.1474836E+09f) ? ((int)num29) : int.MinValue)) : 0);
									}
									dictionary[num13] = num21 + num25;
									LiveScoreOwnerContribution ownerContribution2 = _ownerContribution;
									int ownerId = (num12 * 100) | 2;
									float num30 = (float)unitPowerBreakdown.SnapParameterBonus / (float)unitPowerBreakdown.UnitTotalPower;
									float num31;
									if ((float)Math.Floor((float)unitPowerBreakdown.UnitTotalPower / (float)initialBandTotalPower2 * (float)num11) == float.PositiveInfinity)
									{
										num31 = -2.1474836E+09f;
									}
									else
									{
										float num32 = (float)Math.Floor((float)unitPowerBreakdown.UnitTotalPower / (float)initialBandTotalPower2 * (float)num11);
										num31 = ((num32 == num32) ? ((!(num32 < 2.1474836E+09f)) ? int.MaxValue : ((num32 > -2.1474836E+09f) ? ((int)num32) : int.MinValue)) : 0);
									}
									int score2;
									if ((float)Math.Floor(num30 * num31) == float.PositiveInfinity)
									{
										score2 = int.MinValue;
									}
									else
									{
										float num33 = (float)unitPowerBreakdown.SnapParameterBonus / (float)unitPowerBreakdown.UnitTotalPower;
										float num34;
										if ((float)Math.Floor((float)unitPowerBreakdown.UnitTotalPower / (float)initialBandTotalPower2 * (float)num11) == float.PositiveInfinity)
										{
											num34 = -2.1474836E+09f;
										}
										else
										{
											float num35 = (float)Math.Floor((float)unitPowerBreakdown.UnitTotalPower / (float)initialBandTotalPower2 * (float)num11);
											num34 = ((num35 == num35) ? ((!(num35 < 2.1474836E+09f)) ? int.MaxValue : ((num35 > -2.1474836E+09f) ? ((int)num35) : int.MinValue)) : 0);
										}
										float num36 = (float)Math.Floor(num33 * num34);
										score2 = ((num36 == num36) ? ((!(num36 < 2.1474836E+09f)) ? int.MaxValue : ((num36 > -2.1474836E+09f) ? ((int)num36) : int.MinValue)) : 0);
									}
									ownerContribution2.AddContribution(ownerId, score2);
									int valueOrDefault2 = dictionary.GetValueOrDefault((num12 * 100) | 2);
									int key = (num12 * 100) | 2;
									int num37 = valueOrDefault2;
									float num38 = (float)unitPowerBreakdown.SnapParameterBonus / (float)unitPowerBreakdown.UnitTotalPower;
									float num39;
									if ((float)Math.Floor((float)unitPowerBreakdown.UnitTotalPower / (float)initialBandTotalPower2 * (float)num11) == float.PositiveInfinity)
									{
										num39 = -2.1474836E+09f;
									}
									else
									{
										float num40 = (float)Math.Floor((float)unitPowerBreakdown.UnitTotalPower / (float)initialBandTotalPower2 * (float)num11);
										num39 = ((num40 == num40) ? ((!(num40 < 2.1474836E+09f)) ? int.MaxValue : ((num40 > -2.1474836E+09f) ? ((int)num40) : int.MinValue)) : 0);
									}
									int num41;
									if ((float)Math.Floor(num38 * num39) == float.PositiveInfinity)
									{
										num41 = int.MinValue;
									}
									else
									{
										float num42 = (float)unitPowerBreakdown.SnapParameterBonus / (float)unitPowerBreakdown.UnitTotalPower;
										float num43;
										if ((float)Math.Floor((float)unitPowerBreakdown.UnitTotalPower / (float)initialBandTotalPower2 * (float)num11) == float.PositiveInfinity)
										{
											num43 = -2.1474836E+09f;
										}
										else
										{
											float num44 = (float)Math.Floor((float)unitPowerBreakdown.UnitTotalPower / (float)initialBandTotalPower2 * (float)num11);
											num43 = ((num44 == num44) ? ((!(num44 < 2.1474836E+09f)) ? int.MaxValue : ((num44 > -2.1474836E+09f) ? ((int)num44) : int.MinValue)) : 0);
										}
										float num45 = (float)Math.Floor(num42 * num43);
										num41 = ((num45 == num45) ? ((!(num45 < 2.1474836E+09f)) ? int.MaxValue : ((num45 > -2.1474836E+09f) ? ((int)num45) : int.MinValue)) : 0);
									}
									dictionary[key] = num37 + num41;
								}
								unitPowerBreakdowns2 = _unitPowerBreakdowns;
							}
						}
						CalculateOwnerContribution(noteOperateType: liveNoteScoreCommand.NoteOperateType, scoreType: liveNoteScoreCommand.ScoreType, currentCombo: timingCombo, currentLife: liveNoteScoreCommand.CurrentLife, timeMs: liveNoteScoreCommand.TimeMs, actualScore: num10, baseScore: num11);
						factorSortIndices2 = _factorSortIndices;
						num9++;
						num4 = num10 + num4;
						num5 = num11 + num5;
					}
					if (_fixedScoreCommands.TryGetValue(num, out var value))
					{
						int addedScore = value.AddedScore;
						num4 = addedScore + num4;
						num3 = addedScore + num3;
					}
					int num46 = (((int)(num2 & 0x1FFFFFFFL) + ((int)(num2 & 0x7FFFFFFL) << 2)) & 0x1FFFFFFF) << 3;
					int timingCombo2 = _comboGetter.GetTimingCombo(num46 + 40);
					_ownerContribution.TryCreateSnapshot(num46, snapshotIntervalMs, num4, timingCombo2, num3);
					prevCalculateFrame2 = _prevCalculateFrame;
					if (num + 1 > prevCalculateFrame2)
					{
						break;
					}
					num2 = (uint)(num + 1);
					num++;
				}
				num47 = (uint)prevCalculateFrame2;
			}
			else
			{
				num47 = (uint)prevCalculateFrame;
				num4 = 0;
				num3 = 0;
				num5 = 0;
			}
			int num48 = (((int)(num47 & 0x1FFFFFFFL) + ((int)(num47 & 0x7FFFFFFL) << 2)) & 0x1FFFFFFF) << 3;
			int timingCombo3 = _comboGetter.GetTimingCombo(num48 + 40);
			_ownerContribution.CreateFinalSnapshot(num48, num4, timingCombo3, num3);
			CalculateContributionBreakdown(num4, num3, num5, dictionary);
			Dictionary<int, OwnerFactors> factorsByOwner = _factorsByOwner;
			_state = state;
			factorsByOwner.Clear();
			if ((uint)_prevCalculateFrame >> 31 << 31 != 0)
			{
				return;
			}
			long num49 = 0L;
			int num50 = 0;
			while (true)
			{
				foreach (LiveFactorCommand item in _factorCommands[(nint)num49])
				{
					UpdateOwnerTracking(item);
				}
				if (num50 + 1 > _prevCalculateFrame)
				{
					break;
				}
				num49 = (uint)(num50 + 1);
				num50++;
			}
		}

		public void AddScoreCommand(LiveNoteScoreCommand command)
		{
			int frame = ScoreCalculationUtility.GetFrame(command.TimeMs);
			int maxFrame = _maxFrame;
			_noteScoreCommands[(frame >= maxFrame) ? (maxFrame + -1) : frame].Add(command);
			int addedCommandFrame = _addedCommandFrame;
			_addedCommandFrame = ((addedCommandFrame < 0) ? ((frame >= maxFrame) ? (maxFrame + -1) : frame) : ((addedCommandFrame < ((frame >= maxFrame) ? (maxFrame + -1) : frame)) ? addedCommandFrame : ((frame >= maxFrame) ? (maxFrame + -1) : frame)));
		}

		public void AddFactorCommand(LiveFactorCommand command)
		{
			int frame = ScoreCalculationUtility.GetFrame(command.TimeMs);
			int maxFrame = _maxFrame;
			_factorCommands[(frame >= maxFrame) ? (maxFrame + -1) : frame].Add(command);
			int addedCommandFrame = _addedCommandFrame;
			_addedCommandFrame = ((addedCommandFrame < 0) ? ((frame >= maxFrame) ? (maxFrame + -1) : frame) : ((addedCommandFrame < ((frame >= maxFrame) ? (maxFrame + -1) : frame)) ? addedCommandFrame : ((frame >= maxFrame) ? (maxFrame + -1) : frame)));
		}

		public void AddFixedScoreCommand(LiveFixedScoreCommand command)
		{
			_prevFixedScoreCommand = command;
		}

		public IReadOnlyLiveScoreCalculateResult Calculate(int timeMs)
		{
			ResetFrameParam();
			int frame = ScoreCalculationUtility.GetFrame(timeMs);
			int maxFrame = _maxFrame;
			int num = ((maxFrame <= frame) ? (maxFrame + -1) : (frame & ~((int)((uint)frame >> 31 << 31) >> 31)));
			int prevCalculateFrame = _prevCalculateFrame;
			int addedCommandFrame = _addedCommandFrame;
			int num2 = ((addedCommandFrame < 0) ? num : ((num >= addedCommandFrame + -1) ? (addedCommandFrame + -1) : num));
			if (num2 < prevCalculateFrame)
			{
				num2++;
				UndoCommand(prevCalculateFrame, num2);
			}
			else
			{
				num2 = prevCalculateFrame + 1;
			}
			ExecuteCommand(num2, (maxFrame <= frame) ? (maxFrame + -1) : (frame & ~((int)((uint)frame >> 31 << 31) >> 31)));
			foreach (LiveNoteScoreCommand currentFrameAddedCommand in _currentFrameAddedCommandList)
			{
				_result.AddCommand(currentFrameAddedCommand);
			}
			LiveFixedScoreCommand prevFixedScoreCommand = _prevFixedScoreCommand;
			if (prevFixedScoreCommand != null)
			{
				int num3 = ((maxFrame <= frame) ? (maxFrame + -1) : (frame & ~((int)((uint)frame >> 31 << 31) >> 31)));
				int addedCommandFrame2 = _addedCommandFrame;
				int timeMs2 = prevFixedScoreCommand.TimeMs;
				Dictionary<int, LiveFixedScoreCommand> fixedScoreCommands = _fixedScoreCommands;
				_addedCommandFrame = ((addedCommandFrame2 < 0) ? num3 : ((addedCommandFrame2 >= num3) ? num3 : addedCommandFrame2));
				fixedScoreCommands.Add(ScoreCalculationUtility.GetFrame(timeMs2), _prevFixedScoreCommand);
				LiveFixedScoreCommand prevFixedScoreCommand2 = _prevFixedScoreCommand;
				int calcScore = _calcScore;
				int addedScore = prevFixedScoreCommand2.AddedScore;
				LiveScoreCalculateResult result = _result;
				_calcScore = addedScore + calcScore;
				result.CurrentFrameGekisouRankBonusScore = addedScore;
				_prevFixedScoreCommand = null;
			}
			LiveScoreCalculateResult result2 = _result;
			if (result2 == null)
			{
				throw new NullReferenceException();
			}
			float musicDifficultyFactor = _musicDifficultyFactor;
			float justJudgementFactor = _state.JustJudgementFactor;
			float perfectJudgementFactor = _state.PerfectJudgementFactor;
			float noteScoreUpFactor = _state.NoteScoreUpFactor;
			int calcScore2 = _calcScore;
			int adjustedScore = _adjustedScore;
			result2.SimulateTimeMs = timeMs;
			result2.CurrentScore = calcScore2;
			result2.CurrentFrameAdjustScore = adjustedScore;
			int addedLuckBonus = _state.AddedLuckBonus;
			int gekisouRankBonusScore = _state.GekisouRankBonusScore;
			int bandTotalPower = _state.BandTotalPower;
			result2.MusicDifficultyFactor = musicDifficultyFactor;
			result2.CurrentNoteScoreUpFactor = noteScoreUpFactor;
			result2.CurrentNoteJustJudgementScoreUpAdditionalFactor = justJudgementFactor;
			result2.CurrentNotePerfectJudgementScoreUpAdditionalFactor = perfectJudgementFactor;
			float greatJudgementFactor = _state.GreatJudgementFactor;
			float goodJudgementFactor = _state.GoodJudgementFactor;
			result2.CurrentBandTotalPower = bandTotalPower;
			result2.GekisouRankBonusScore = gekisouRankBonusScore;
			int currentConvertedNoteCount = _currentConvertedNoteCount;
			result2.CurrentNoteGreatJudgementScoreUpAdditionalFactor = greatJudgementFactor;
			result2.CurrentNoteGoodJudgementScoreUpAdditionalFactor = goodJudgementFactor;
			result2.LuckBonusScoreFactorPercent = ((addedLuckBonus + 100 >= 200) ? 200 : (addedLuckBonus + 100));
			result2.ConvertedNoteCount = currentConvertedNoteCount;
			float comboScoreUpFactor = _state.ComboScoreUpFactor;
			float assistModeNoteScoreFactor = _assistModeNoteScoreFactor;
			_prevCalculateFrame = ((maxFrame <= frame) ? (maxFrame + -1) : (frame & ~((int)((uint)frame >> 31 << 31) >> 31)));
			_addedCommandFrame = -1;
			result2.CurrentComboScoreUpFactor = comboScoreUpFactor;
			result2.AssistModeScoreFactor = assistModeNoteScoreFactor;
			return result2;
		}

		private void ExecuteCommand(int fromFrame, int toFrame)
		{
			if (fromFrame > toFrame)
			{
				return;
			}
			int num = fromFrame;
			long num2 = (uint)fromFrame;
			while (true)
			{
				List<LiveFactorCommand>[] factorCommands = _factorCommands;
				if ((uint)num >= (uint)factorCommands.Length)
				{
					throw new IndexOutOfRangeException();
				}
				List<LiveNoteScoreCommand>[] noteScoreCommands = _noteScoreCommands;
				if ((uint)num >= (uint)noteScoreCommands.Length)
				{
					throw new IndexOutOfRangeException();
				}
				List<int> factorSortIndices = _factorSortIndices;
				if (factorSortIndices == null)
				{
					throw new NullReferenceException();
				}
				List<LiveFactorCommand> list = factorCommands[(nint)num2];
				List<LiveNoteScoreCommand> list2 = noteScoreCommands[(nint)num2];
				factorSortIndices.Clear();
				if (list.Count >= 1)
				{
					int num3 = 0;
					while (true)
					{
						_factorSortIndices.Add(num3);
						if (num3 + 1 >= list.Count)
						{
							break;
						}
						num3++;
					}
				}
				_factorCommandComparer.Commands = list;
				_factorSortIndices.Sort(_factorCommandComparer);
				_noteSortIndices.Clear();
				if (list2.Count >= 1)
				{
					int num4 = 0;
					while (true)
					{
						_noteSortIndices.Add(num4);
						if (num4 + 1 >= list2.Count)
						{
							break;
						}
						num4++;
					}
				}
				_noteScoreCommandComparer.Commands = list2;
				_noteSortIndices.Sort(_noteScoreCommandComparer);
				List<int> factorSortIndices2 = _factorSortIndices;
				int num5 = 0;
				int num6 = 0;
				while (true)
				{
					int count = factorSortIndices2.Count;
					List<int> noteSortIndices = _noteSortIndices;
					if (num5 < count)
					{
						if (num6 < noteSortIndices.Count)
						{
							LiveFactorCommand liveFactorCommand = list[factorSortIndices2[num5]];
							List<int> noteSortIndices2 = _noteSortIndices;
							if (liveFactorCommand.TimeMs > list2[noteSortIndices2[num6]].TimeMs)
							{
								noteSortIndices = _noteSortIndices;
								goto IL_052f;
							}
							factorSortIndices2 = _factorSortIndices;
						}
						LiveFactorCommand factorCommand = list[factorSortIndices2[num5]];
						ApplyFactorCommand(factorCommand, num);
						UpdateOwnerTracking(factorCommand);
						factorSortIndices2 = _factorSortIndices;
						num5++;
						continue;
					}
					if (num6 >= noteSortIndices.Count)
					{
						break;
					}
					IL_052f:
					LiveNoteScoreCommand liveNoteScoreCommand = list2[noteSortIndices[num6]];
					int timingCombo = _comboGetter.GetTimingCombo(liveNoteScoreCommand.TimeMs);
					int num7 = CalcNoteScore(noteOperateType: liveNoteScoreCommand.NoteOperateType, scoreType: liveNoteScoreCommand.ScoreType, currentCombo: timingCombo, currentLife: liveNoteScoreCommand.CurrentLife, timeMs: liveNoteScoreCommand.TimeMs);
					int addedScore = liveNoteScoreCommand.AddedScore;
					if (addedScore >= 1)
					{
						_adjustedScore = num7 - addedScore + _adjustedScore;
					}
					int calcScore = _calcScore;
					List<LiveNoteScoreCommand> currentFrameAddedCommandList = _currentFrameAddedCommandList;
					liveNoteScoreCommand.SetAddedScore(num7);
					liveNoteScoreCommand.SetCombo(timingCombo);
					_calcScore = calcScore + num7;
					currentFrameAddedCommandList.Add(liveNoteScoreCommand);
					factorSortIndices2 = _factorSortIndices;
					num6++;
				}
				if (_fixedScoreCommands.TryGetValue(num, out var value))
				{
					if (value == null)
					{
						throw new NullReferenceException();
					}
					int gekisouRankBonusScore = _state.GekisouRankBonusScore;
					int calcScore2 = _calcScore;
					int addedScore2 = value.AddedScore;
					_state.GekisouRankBonusScore = addedScore2 + gekisouRankBonusScore;
					_calcScore = addedScore2 + calcScore2;
				}
				if (num + 1 > toFrame)
				{
					break;
				}
				num2 = (uint)(num + 1);
				num++;
			}
		}

		private int CalcNoteScore(int currentCombo, int currentLife, int timeMs, NoteOperateType noteOperateType, LiveJudgementScoreType scoreType)
		{
			float num = _comboScoreBonusMasterTable?.GetCumulativeFactor(ComboBonusType.Combo, currentCombo) ?? 0f;
			float comboScoreUpFactor = _state.ComboScoreUpFactor;
			float gekisouComboBonusFactor = GetGekisouComboBonusFactor(timeMs);
			float noteScoreUpFactor = _state.NoteScoreUpFactor;
			float num2 = ((scoreType <= LiveJudgementScoreType.Perfect) ? (scoreType switch
			{
				LiveJudgementScoreType.Perfect => _state.PerfectJudgementFactor, 
				LiveJudgementScoreType.Just => _state.JustJudgementFactor, 
				_ => 0f, 
			}) : (scoreType switch
			{
				LiveJudgementScoreType.Good => _state.GoodJudgementFactor, 
				LiveJudgementScoreType.Great => _state.GreatJudgementFactor, 
				_ => 0f, 
			}));
			int addedLuckBonus = _state.AddedLuckBonus;
			float num3 = 1f;
			float num4 = num;
			uint num5 = (uint)BitConverter.SingleToInt32Bits(num4);
			uint num6 = (uint)BitConverter.SingleToInt32Bits(num3);
			return CalcNoteScoreCore(currentLife, noteOperateType, scoreType, gekisouComboBonusFactor * (comboScoreUpFactor + (((num4 == num3) ? BitConverter.Int32BitsToSingle((int)(num5 | num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? (((num6 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num6)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? (((num5 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num5)) : ((!(num4 < num3)) ? num3 : num4)))))) + 1f)), noteScoreUpFactor + num2, (addedLuckBonus + 100 >= 200) ? 200 : (addedLuckBonus + 100));
		}

		private float GetGekisouComboBonusFactor(int timeMs)
		{
			IGekisouComboInfoGetter gekisouComboInfoGetter = _gekisouComboInfoGetter;
			if (gekisouComboInfoGetter == null)
			{
				return 1f;
			}
			if (!gekisouComboInfoGetter.TryGetActiveComboInRange(timeMs, out var comboInRange))
			{
				return 1f;
			}
			float num = _comboScoreBonusMasterTable?.GetCumulativeFactor(ComboBonusType.GekisouCombo, comboInRange) ?? 0f;
			float num2 = 1f;
			float num3 = num;
			uint num4 = (uint)BitConverter.SingleToInt32Bits(num3);
			uint num5 = (uint)BitConverter.SingleToInt32Bits(num2);
			return ((num3 == num2) ? BitConverter.Int32BitsToSingle((int)(num4 | num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? (((num5 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num5)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? (((num4 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num4)) : ((!(num3 < num2)) ? num2 : num3)))))) + 1f;
		}

		private int CalcNoteScoreCore(int currentLife, NoteOperateType noteOperateType, LiveJudgementScoreType scoreType, float comboBonusFactor, float scoreUpFactor, int luckScoreFactorPercent)
		{
			IReadOnlyDictionary<NoteOperateType, int> noteFactorPercentDictionary = _noteFactorPercentDictionary;
			int bandTotalPower = _state.BandTotalPower;
			int num = noteFactorPercentDictionary[noteOperateType];
			int num2 = _judgementScoreFactorPercentDictionary[scoreType];
			float scoreAdjustmentFactor = _scoreAdjustmentFactor;
			float musicDifficultyFactor = _musicDifficultyFactor;
			int currentConvertedNoteCount = _currentConvertedNoteCount;
			float num3 = ((currentLife <= 0) ? _lifeOnusFactor : 1f);
			float num4 = (float)Math.Floor((float)luckScoreFactorPercent / 100f * ((float)num2 / 100f * ((float)num / 100f * (scoreAdjustmentFactor * (float)bandTotalPower * musicDifficultyFactor)) * comboBonusFactor * scoreUpFactor) / (float)currentConvertedNoteCount);
			float eventBonusFactor = _eventBonusFactor;
			float assistModeNoteScoreFactor = _assistModeNoteScoreFactor;
			float num5;
			if (num4 == float.PositiveInfinity)
			{
				num5 = -2.1474836E+09f;
			}
			else
			{
				float num6 = num4;
				num5 = ((num6 == num6) ? ((!(num6 < 2.1474836E+09f)) ? int.MaxValue : ((num6 > -2.1474836E+09f) ? ((int)num6) : int.MinValue)) : 0);
			}
			float num7 = (float)Math.Floor(assistModeNoteScoreFactor * (num3 * (num5 * eventBonusFactor)));
			int result;
			if (num7 == float.PositiveInfinity)
			{
				result = int.MinValue;
			}
			else
			{
				float num8 = num7;
				result = ((num8 == num8) ? ((!(num8 < 2.1474836E+09f)) ? int.MaxValue : ((num8 > -2.1474836E+09f) ? ((int)num8) : int.MinValue)) : 0);
			}
			return result;
		}

		private void UndoCommand(int fromFrame, int toFrame)
		{
			if (fromFrame < toFrame)
			{
				return;
			}
			long num = (uint)fromFrame;
			int num2 = fromFrame;
			while (true)
			{
				foreach (LiveNoteScoreCommand item in _noteScoreCommands[(nint)num])
				{
					_calcScore -= item.AddedScore;
				}
				foreach (LiveFactorCommand item2 in _factorCommands[(nint)num])
				{
					UndoOwnerTracking(item2);
				}
				if (_fixedScoreCommands.TryGetValue(num2, out var value))
				{
					_calcScore -= value.AddedScore;
				}
				UndoFactorFromFrameDiff(num2);
				if (num2 + -1 < toFrame)
				{
					break;
				}
				num = (uint)(num2 + -1);
				num2 += -1;
			}
		}

		private void ApplyFactorCommand(LiveFactorCommand factorCommand, int frameIndex = -1)
		{
			int bandTotalPower = _state.BandTotalPower;
			int bandTotalPowerDiff = factorCommand.BandTotalPowerDiff;
			_state.BandTotalPower = bandTotalPowerDiff + bandTotalPower;
			int comboScoreUpFactorDiffMillPercent = factorCommand.ComboScoreUpFactorDiffMillPercent;
			float num = ((comboScoreUpFactorDiffMillPercent != 0) ? ((float)comboScoreUpFactorDiffMillPercent / 100000f) : 0f);
			int noteScoreUpFactorDiffMillPercent = factorCommand.NoteScoreUpFactorDiffMillPercent;
			float num2 = ((noteScoreUpFactorDiffMillPercent != 0) ? ((float)noteScoreUpFactorDiffMillPercent / 100000f) : 0f);
			int judgementNoteScoreUpFactorDiffMillPercent = factorCommand.JudgementNoteScoreUpFactorDiffMillPercent;
			float num3 = ((judgementNoteScoreUpFactorDiffMillPercent == 0) ? 0f : ((float)judgementNoteScoreUpFactorDiffMillPercent / 100000f));
			if (num != 0f)
			{
				float comboScoreUpFactor = _state.ComboScoreUpFactor;
				_state.ComboScoreUpFactor = num + comboScoreUpFactor;
			}
			if (num2 != 0f)
			{
				float noteScoreUpFactor = _state.NoteScoreUpFactor;
				_state.NoteScoreUpFactor = num2 + noteScoreUpFactor;
			}
			switch (factorCommand.NoteJudgement)
			{
			case NoteSimulateJudgement.Great:
			{
				float greatJudgementFactor = _state.GreatJudgementFactor;
				_state.GreatJudgementFactor = num3 + greatJudgementFactor;
				break;
			}
			case NoteSimulateJudgement.Good:
			{
				float goodJudgementFactor = _state.GoodJudgementFactor;
				_state.GoodJudgementFactor = num3 + goodJudgementFactor;
				break;
			}
			case NoteSimulateJudgement.Just:
			{
				float justJudgementFactor = _state.JustJudgementFactor;
				_state.JustJudgementFactor = num3 + justJudgementFactor;
				break;
			}
			case NoteSimulateJudgement.Perfect:
			{
				float perfectJudgementFactor = _state.PerfectJudgementFactor;
				_state.PerfectJudgementFactor = num3 + perfectJudgementFactor;
				break;
			}
			}
			int addedLuckBonus = _state.AddedLuckBonus;
			int luckBonus = factorCommand.LuckBonus;
			_state.AddedLuckBonus = luckBonus + addedLuckBonus;
			if ((uint)frameIndex >> 31 << 31 == 0)
			{
				FrameFactorDiffArray frameDiffs = _frameDiffs;
				int bandTotalPowerDiff2 = factorCommand.BandTotalPowerDiff;
				int bandTotalPower2 = frameDiffs._array[frameIndex].BandTotalPower;
				frameDiffs._array[frameIndex].BandTotalPower = bandTotalPowerDiff2 + bandTotalPower2;
				int luckBonus2 = frameDiffs._array[frameIndex].LuckBonus;
				int luckBonus3 = factorCommand.LuckBonus;
				frameDiffs._array[frameIndex].LuckBonus = luckBonus3 + luckBonus2;
				if (num != 0f)
				{
					float comboScoreUp = frameDiffs._array[frameIndex].ComboScoreUp;
					frameDiffs._array[frameIndex].ComboScoreUp = num + comboScoreUp;
				}
				if (num2 != 0f)
				{
					float noteScoreUp = frameDiffs._array[frameIndex].NoteScoreUp;
					frameDiffs._array[frameIndex].NoteScoreUp = num2 + noteScoreUp;
				}
				switch (factorCommand.NoteJudgement)
				{
				case NoteSimulateJudgement.Good:
					frameDiffs._array[frameIndex].GoodJudgement += num3;
					break;
				case NoteSimulateJudgement.Great:
					frameDiffs._array[frameIndex].GreatJudgement += num3;
					break;
				case NoteSimulateJudgement.Perfect:
					frameDiffs._array[frameIndex].PerfectJudgement += num3;
					break;
				case NoteSimulateJudgement.Just:
					frameDiffs._array[frameIndex].JustJudgement += num3;
					break;
				}
			}
		}

		private void UpdateOwnerTracking(LiveFactorCommand factorCommand)
		{
			int comboScoreUpFactorDiffMillPercent = factorCommand.ComboScoreUpFactorDiffMillPercent;
			float num = ((comboScoreUpFactorDiffMillPercent != 0) ? ((float)comboScoreUpFactorDiffMillPercent / 100000f) : 0f);
			int noteScoreUpFactorDiffMillPercent = factorCommand.NoteScoreUpFactorDiffMillPercent;
			float num2 = ((noteScoreUpFactorDiffMillPercent != 0) ? ((float)noteScoreUpFactorDiffMillPercent / 100000f) : 0f);
			int judgementNoteScoreUpFactorDiffMillPercent = factorCommand.JudgementNoteScoreUpFactorDiffMillPercent;
			float num3 = ((judgementNoteScoreUpFactorDiffMillPercent == 0) ? 0f : ((float)judgementNoteScoreUpFactorDiffMillPercent / 100000f));
			int factorOwnerId = factorCommand.FactorOwnerId;
			if (num != 0f || num2 != 0f || num3 != 0f)
			{
				float num4;
				float num5;
				float num6;
				if (_factorsByOwner.TryGetValue(factorOwnerId, out var value))
				{
					float comboBonus = value.ComboBonus;
					float noteScoreUp = value.NoteScoreUp;
					num4 = value.JudgementScoreUp;
					num5 = noteScoreUp;
					num6 = comboBonus;
				}
				else
				{
					num6 = 0f;
					num5 = 0f;
					num4 = 0f;
				}
				_factorsByOwner[factorOwnerId] = new OwnerFactors
				{
					ComboBonus = num + num6,
					NoteScoreUp = num2 + num5,
					JudgementScoreUp = num3 + num4
				};
			}
		}

		private void UndoFactorFromFrameDiff(int frameIndex)
		{
			FrameFactorDiffArray frameDiffs = _frameDiffs;
			if ((uint)frameIndex >= (uint)frameDiffs.Length)
			{
				throw new IndexOutOfRangeException();
			}
			_state.UndoDiff(in frameDiffs._array[frameIndex]);
			frameDiffs._array[frameIndex] = default;
		}

		private void UndoOwnerTracking(LiveFactorCommand factorCommand)
		{
			Dictionary<int, OwnerFactors> factorsByOwner = _factorsByOwner;
			int factorOwnerId = factorCommand.FactorOwnerId;
			if (factorsByOwner.TryGetValue(factorOwnerId, out var value))
			{
				int comboScoreUpFactorDiffMillPercent = factorCommand.ComboScoreUpFactorDiffMillPercent;
				float num = ((comboScoreUpFactorDiffMillPercent != 0) ? ((float)comboScoreUpFactorDiffMillPercent / 100000f) : 0f);
				int noteScoreUpFactorDiffMillPercent = factorCommand.NoteScoreUpFactorDiffMillPercent;
				float num2 = ((noteScoreUpFactorDiffMillPercent != 0) ? ((float)noteScoreUpFactorDiffMillPercent / 100000f) : 0f);
				int judgementNoteScoreUpFactorDiffMillPercent = factorCommand.JudgementNoteScoreUpFactorDiffMillPercent;
				float num3 = ((judgementNoteScoreUpFactorDiffMillPercent == 0) ? 0f : ((float)judgementNoteScoreUpFactorDiffMillPercent / 100000f));
				Dictionary<int, OwnerFactors> factorsByOwner2 = _factorsByOwner;
				if (value.ComboBonus - num == 0f && value.NoteScoreUp - num2 == 0f && value.JudgementScoreUp - num3 == 0f)
				{
					bool flag = factorsByOwner2.Remove(factorOwnerId);
					return;
				}
				factorsByOwner2[factorOwnerId] = new OwnerFactors
				{
					ComboBonus = value.ComboBonus - num,
					NoteScoreUp = value.NoteScoreUp - num2,
					JudgementScoreUp = value.JudgementScoreUp - num3
				};
			}
		}

		private void CalculateOwnerContribution(int currentCombo, int currentLife, int timeMs, NoteOperateType noteOperateType, LiveJudgementScoreType scoreType, int actualScore, int baseScore = -1)
		{
			int num = (((uint)baseScore >> 31 << 31 != 0) ? CalcNoteScoreWithoutFactor(currentCombo, currentLife, timeMs, noteOperateType, scoreType) : baseScore);
			if (actualScore - num < 1)
			{
				return;
			}
			_independentContributions.Clear();
			Dictionary<int, OwnerFactors>.Enumerator enumerator = _factorsByOwner.GetEnumerator();
			int num2 = 0;
			try
			{
				while (enumerator.MoveNext())
				{
					KeyValuePair<int, OwnerFactors> current = enumerator.Current;
					int num3 = ((current.Value.ComboBonus != 0f) ? CalcIndependentContribution(currentCombo, currentLife, timeMs, noteOperateType, scoreType, current.Value.ComboBonus, 0f, num) : 0);
					if (current.Value.NoteScoreUp != 0f)
					{
						num3 = CalcIndependentContribution(currentCombo, currentLife, timeMs, noteOperateType, scoreType, 0f, current.Value.NoteScoreUp, num) + num3;
					}
					if (current.Value.JudgementScoreUp != 0f)
					{
						num3 = CalcIndependentContribution(currentCombo, currentLife, timeMs, noteOperateType, scoreType, 0f, current.Value.JudgementScoreUp, num) + num3;
					}
					if (num3 >= 1)
					{
						_independentContributions[current.Key] = num3;
						num2 = num3 + num2;
					}
				}
			}
			finally
			{
				enumerator.Dispose();
			}
			foreach (KeyValuePair<int, int> independentContribution in _independentContributions)
			{
				int score;
				if ((uint)(actualScore - num - num2) >> 31 << 31 == 0)
				{
					int num6;
					if (num2 >= 1)
					{
						int num4;
						if ((float)Math.Floor((float)independentContribution.Value / (float)num2 * (float)(actualScore - num - num2)) == float.PositiveInfinity)
						{
							num4 = int.MinValue;
						}
						else
						{
							float num5 = (float)Math.Floor((float)independentContribution.Value / (float)num2 * (float)(actualScore - num - num2));
							num4 = ((num5 == num5) ? ((!(num5 < 2.1474836E+09f)) ? int.MaxValue : ((num5 > -2.1474836E+09f) ? ((int)num5) : int.MinValue)) : 0);
						}
						num6 = num4;
					}
					else
					{
						num6 = 0;
					}
					score = num6 + independentContribution.Value;
				}
				else if (num2 >= 1)
				{
					int num7;
					if ((float)Math.Floor((float)independentContribution.Value / (float)num2 * (float)(actualScore - num)) == float.PositiveInfinity)
					{
						num7 = int.MinValue;
					}
					else
					{
						float num8 = (float)Math.Floor((float)independentContribution.Value / (float)num2 * (float)(actualScore - num));
						num7 = ((num8 == num8) ? ((!(num8 < 2.1474836E+09f)) ? int.MaxValue : ((num8 > -2.1474836E+09f) ? ((int)num8) : int.MinValue)) : 0);
					}
					score = num7;
				}
				else
				{
					score = 0;
				}
				_ownerContribution.AddContribution(ConvertOwnerIdToFormationOrder(independentContribution.Key), score);
			}
		}

		private int ConvertOwnerIdToFormationOrder(int ownerId)
		{
			IReadOnlyList<int> skillOrderIndexList = _skillOrderIndexList;
			if (skillOrderIndexList == null)
			{
				return ownerId;
			}
			if (ownerId < -99)
			{
				return ownerId;
			}
			long num = ownerId * 1374389535L;
			long num2 = ((long)((ulong)num >> 37 << 37) >> 37) & 0xFFFFFFFFL;
			num = (long)((ulong)num >> 63);
			if ((int)num2 + (int)num >= skillOrderIndexList.Count)
			{
				return ownerId;
			}
			int num3 = (int)num2 + (int)num;
			return ownerId - num3 * 100 + _skillOrderIndexList[num3] * 100;
		}

		private int CalcIndependentContribution(int currentCombo, int currentLife, int timeMs, NoteOperateType noteOperateType, LiveJudgementScoreType scoreType, float comboBonusSkillFactor, float noteScoreSkillFactor, int baseScore)
		{
			float num = _comboScoreBonusMasterTable?.GetCumulativeFactor(ComboBonusType.Combo, currentCombo) ?? 0f;
			float gekisouComboBonusFactor = GetGekisouComboBonusFactor(timeMs);
			float num2 = 1f;
			float num3 = num;
			uint num4 = (uint)BitConverter.SingleToInt32Bits(num3);
			uint num5 = (uint)BitConverter.SingleToInt32Bits(num2);
			return CalcNoteScoreCore(currentLife, noteOperateType, scoreType, gekisouComboBonusFactor * (((num3 == num2) ? BitConverter.Int32BitsToSingle((int)(num4 | num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? (((num5 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num5)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? (((num4 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num4)) : ((!(num3 < num2)) ? num2 : num3)))))) + 1f + comboBonusSkillFactor), noteScoreSkillFactor + 1f, 100) - baseScore;
		}

		private int CalcNoteScoreWithoutFactor(int currentCombo, int currentLife, int timeMs, NoteOperateType noteOperateType, LiveJudgementScoreType scoreType)
		{
			float num = _comboScoreBonusMasterTable?.GetCumulativeFactor(ComboBonusType.Combo, currentCombo) ?? 0f;
			float gekisouComboBonusFactor = GetGekisouComboBonusFactor(timeMs);
			float num2 = 1f;
			float num3 = num;
			uint num4 = (uint)BitConverter.SingleToInt32Bits(num3);
			uint num5 = (uint)BitConverter.SingleToInt32Bits(num2);
			return CalcNoteScoreCore(currentLife, noteOperateType, scoreType, gekisouComboBonusFactor * (((num3 == num2) ? BitConverter.Int32BitsToSingle((int)(num4 | num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? (((num5 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num5)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? (((num4 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num4)) : ((!(num3 < num2)) ? num2 : num3)))))) + 1f), 1f, 100);
		}

		private void CalculateContributionBreakdown(int totalScore, int fixedBonusScore, int totalBaseScore, Dictionary<int, int> paramAccum)
		{
			if (paramAccum == null)
			{
				return;
			}
			ContributionBreakdown contributionBreakdown = new ContributionBreakdown();
			contributionBreakdown.TotalParameterScore = totalBaseScore;
			IReadOnlyList<UnitPowerBreakdown> unitPowerBreakdowns = _unitPowerBreakdowns;
			contributionBreakdown.GekisouBonusScore = fixedBonusScore;
			contributionBreakdown.TotalSkillScore = totalScore - (fixedBonusScore + totalBaseScore);
			int count = unitPowerBreakdowns.Count;
			contributionBreakdown.MemberContributions = new CardContributionResult[count];
			contributionBreakdown.SnapContributions = new CardContributionResult[count];
			LiveScoreOwnerContribution ownerContribution = _ownerContribution;
			if (count >= 1)
			{
				Dictionary<int, int> dictionary = (Dictionary<int, int>)ownerContribution.GetCurrentContributions();
				int num = 0;
				long num2 = 0L;
				while (true)
				{
					if (_unitPowerBreakdowns[num].UnitTotalPower >= 1)
					{
						int key = (int)(1 | ((uint)(num * 100) >> 1 << 1));
						bool flag = ((IReadOnlyDictionary<int, int>)dictionary).TryGetValue(key, out int value);
						bool flag2 = paramAccum.TryGetValue(key, out var value2);
						CardContributionResult[] memberContributions = contributionBreakdown.MemberContributions;
						if ((uint)num2 >= (uint)memberContributions.Length)
						{
							throw new IndexOutOfRangeException();
						}
						memberContributions[(nint)num2] = new CardContributionResult
						{
							ParameterScore = value2,
							SkillScore = value - value2,
							TotalScore = value
						};
						bool flag3 = ((IReadOnlyDictionary<int, int>)dictionary).TryGetValue((num * 100) | 2, out int value3);
						bool flag4 = paramAccum.TryGetValue((num * 100) | 2, out var value4);
						CardContributionResult[] snapContributions = contributionBreakdown.SnapContributions;
						if ((uint)num2 >= (uint)snapContributions.Length)
						{
							throw new IndexOutOfRangeException();
						}
						snapContributions[(nint)num2] = new CardContributionResult
						{
							ParameterScore = value4,
							SkillScore = value3 - value4,
							TotalScore = value3
						};
					}
					if (num2 + 1L == (uint)count)
					{
						break;
					}
					num++;
					num2++;
				}
				ownerContribution = _ownerContribution;
			}
			ownerContribution.SetContributionBreakdown(contributionBreakdown);
		}
	}
}
