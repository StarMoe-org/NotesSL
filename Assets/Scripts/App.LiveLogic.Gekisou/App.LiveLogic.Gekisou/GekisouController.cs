using System;
using System.Collections.Generic;
using App.LiveBase;
using FTLiveSimulator;
using UnityEngine;
using ZLinq;
using ZLinq.Linq;

namespace App.LiveLogic.Gekisou
{
	[Serializable]
	public class GekisouController : IGekisouComboBonusHandle, IJustCountBonusHandle, ICumulativeJustCountBonusHandle, IAddJustCountHandle, IAddGekisouComboHandle, IAddLuckPointHandle, ILuckGaugePercentHandle, IGekisouNoteParameterGetter, IGekisouComboProtectHandle, IGekisouComboInfoGetter
	{
		private struct RecalcResumeState
		{
			public int ProcessedEntryCount;

			public int Combo;

			public int MaxCombo;

			public int JustJudgedNoteCount;

			public int RawJustJudgementCount;

			public int CumulativeLevelBaseJustCount;

			public float ComboBonus;

			public float JustCountBonus;

			public int ComboBonusIdx;

			public int JustCountBonusIdx;

			public int ComboProtectIdx;

			public int AddJustCountIdx;

			public int AddComboIdx;
		}

		private struct JudgementHistoryEntry
		{
			public int TimeMs;

			public NoteSimulateJudgement Judgement;

			public int Sequence;
		}

		private struct PendingLuckNoteEntry
		{
			public INote Note;

			public NoteSimulateJudgement Judgement;
		}

		private struct PendingJudgementEntry
		{
			public int TimeMs;

			public NoteSimulateJudgement Judgement;
		}

		private struct HandleCommandEntry
		{
			public int TimeMs;

			public float Delta;

			public int RangeIndex;

			public int JudgementSequence;
		}

		private struct CumulativeJustCountBonusRule
		{
			public int RangeIndex;

			public int UnitCount;

			public int EffectValue;

			public int MaxCumulativeCount;

			public int MaxEffectValue;

			public int EndTimeMs;

			public int EndJudgementSequence;
		}

		private struct ProtectCommandEntry
		{
			public int TimeMs;

			public int Delta;

			public int Id;

			public byte JudgementMask;
		}

		private struct UnlimitedProtectState
		{
			public int Id;

			public byte JudgementMask;
		}

		private struct LimitedProtectState
		{
			public int Id;

			public int Remaining;

			public byte JudgementMask;
		}

		private readonly IReadOnlyDictionary<int, INote> _allNoteDictionary;

		[SerializeField]
		private GekisouRangeState[] _gekisouRangeStateList;

		private readonly GekisouFrameResult _gekisouFrameResult;

		private readonly GekisouLogRecorder _gekisouLogRecorder;

		private readonly List<int> _currentPlayingRangeIndexList;

		private readonly List<int> _removeIndexListCache;

		private readonly IReadOnlyDictionary<int, GekisouNoteParameter> _gekisouNoteParameterDictionary;

		private readonly ManualStopWatch[] _stopWatchArray;

		private readonly int _completeDelayMilliSeconds;

		private readonly int _lastNoteSlowJudgeDelayMilliSeconds;

		private readonly ILuckScoreBonusHandle _luckScoreBonusHandle;

		private readonly Dictionary<int, float> _gekisouComboBonusDictionary = new Dictionary<int, float>();

		[SerializeField]
		private float _gekisouComboBonus = 1f;

		private readonly Dictionary<int, float> _justCountBonusDictionary = new Dictionary<int, float>();

		[SerializeField]
		private float _justCountBonus = 1f;

		private readonly Dictionary<int, CumulativeJustCountBonusRule> _cumulativeJustCountBonusRules = new Dictionary<int, CumulativeJustCountBonusRule>();

		private int _currentHandleId;

		private bool _countsNeedRecalculation;

		private bool _fullRecalcRequired;

		private RecalcResumeState[] _recalcResumeStates;

		private int _judgementSequence;

		private const byte DefaultMissBadJudgementMask = 6;

		private List<JudgementHistoryEntry>[] _judgementHistoryPerRange;

		private List<int>[] _comboSnapshotPerRange;

		private readonly List<HandleCommandEntry> _comboBonusCommandStack = new List<HandleCommandEntry>(16);

		private readonly List<HandleCommandEntry> _justCountBonusCommandStack = new List<HandleCommandEntry>(16);

		private readonly List<ProtectCommandEntry> _comboProtectCommandStack = new List<ProtectCommandEntry>(8);

		private readonly List<UnlimitedProtectState> _replayUnlimitedProtects = new List<UnlimitedProtectState>(3);

		private readonly List<LimitedProtectState> _replayLimitedProtects = new List<LimitedProtectState>(3);

		private readonly List<HandleCommandEntry> _addJustCountCommandStack = new List<HandleCommandEntry>(8);

		private readonly List<HandleCommandEntry> _addComboCommandStack = new List<HandleCommandEntry>(8);

		private HashSet<INote>[] _targetNoteHashSets;

		private List<PendingLuckNoteEntry>[] _pendingLuckNotesPerRange;

		private List<PendingJudgementEntry>[] _pendingJudgementPerRange;

		private int[] _historyCountAtUpdateStart;

		private readonly int _luckScoreBonusInRushPercent;

		private readonly int _luckGaugeMax;

		private int _rushScoreBonusFactorId;

		private readonly LuckGekisouLotteryMachine _luckGekisouLotteryMachine;

		[SerializeField]
		private LuckGekisouFactorStorage _luckGekisouFactorStorage = new LuckGekisouFactorStorage();

		private readonly HashSet<int> _limitedComboProtectIdSet = new HashSet<int>(3);

		public ILuckGekisouFactorHandle LuckGekisouFactorHandle => _luckGekisouFactorStorage;

		public ILuckMinimumResultHandle LuckMinimumResultHandle => _luckGekisouLotteryMachine;

		public IReadOnlyList<IReadOnlyGekisouRange> GekisouRangeList { get; }

		public ReadOnlySpan<GekisouRangeState> GekisouRangeStateList => _gekisouRangeStateList.AsSpan();

		public GekisouController(IReadOnlyDictionary<int, INote> allNoteDictionary, IReadOnlyList<IReadOnlyGekisouRange> gekisouRangeList, IReadOnlyGekisouLiveSettings config, GekisouLogRecorder gekisouLogRecorder, ILuckScoreBonusHandle luckScoreBonusHandle, Func<int> luckRandomProvider)
		{
			_allNoteDictionary = allNoteDictionary;
			_completeDelayMilliSeconds = config.CompleteDelayMilliSeconds;
			_lastNoteSlowJudgeDelayMilliSeconds = config.LastNoteSlowJudgeDelayMilliSeconds;
			GekisouRangeList = gekisouRangeList;
			_gekisouRangeStateList = CreateGekisouRangeStates(GekisouRangeList, config);
			_gekisouNoteParameterDictionary = CreateGekisouNoteParameterDictionary(allNoteDictionary);
			int num = _gekisouRangeStateList.Length;
			_currentPlayingRangeIndexList = new List<int>(num);
			_removeIndexListCache = new List<int>(num);
			_gekisouFrameResult = new GekisouFrameResult(GekisouRangeList, _gekisouRangeStateList, _gekisouNoteParameterDictionary, num);
			_stopWatchArray = new ManualStopWatch[num];
			_luckGekisouLotteryMachine = new LuckGekisouLotteryMachine(config.LuckNoteConfig, luckRandomProvider);
			_luckScoreBonusHandle = luckScoreBonusHandle;
			_luckScoreBonusInRushPercent = config.LuckScoreBonusInRushPercent;
			_luckGaugeMax = config.LuckGaugeMax;
			_gekisouLogRecorder = gekisouLogRecorder;
			_judgementHistoryPerRange = new List<JudgementHistoryEntry>[num];
			_comboSnapshotPerRange = new List<int>[num];
			_targetNoteHashSets = new HashSet<INote>[num];
			_recalcResumeStates = new RecalcResumeState[num];
			_pendingLuckNotesPerRange = new List<PendingLuckNoteEntry>[num];
			_pendingJudgementPerRange = new List<PendingJudgementEntry>[num];
			_historyCountAtUpdateStart = new int[num];
			if (num < 1)
			{
				return;
			}
			long num2 = 0L;
			int num3 = 0;
			while (true)
			{
				ManualStopWatch[] stopWatchArray = _stopWatchArray;
				ManualStopWatch manualStopWatch = new ManualStopWatch();
				if (stopWatchArray == null)
				{
					throw new NullReferenceException();
				}
				if (manualStopWatch != null)
				{
					object obj = manualStopWatch;
					if (((!stopWatchArray.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
					{
						throw new ArrayTypeMismatchException();
					}
				}
				stopWatchArray[(nint)num2] = manualStopWatch;
				IReadOnlyGekisouRange readOnlyGekisouRange = GekisouRangeList[num3];
				List<JudgementHistoryEntry>[] judgementHistoryPerRange = _judgementHistoryPerRange;
				List<JudgementHistoryEntry> list = new List<JudgementHistoryEntry>(readOnlyGekisouRange.TargetJudgementNoteList.Count);
				if (judgementHistoryPerRange == null)
				{
					throw new NullReferenceException();
				}
				if (list != null)
				{
					object obj2 = list;
					if (((!judgementHistoryPerRange.GetType().GetElementType().IsInstanceOfType(obj2)) ? null : obj2) == null)
					{
						throw new ArrayTypeMismatchException();
					}
				}
				judgementHistoryPerRange[(nint)num2] = list;
				List<int>[] comboSnapshotPerRange = _comboSnapshotPerRange;
				List<int> list2 = new List<int>(readOnlyGekisouRange.TargetJudgementNoteList.Count);
				if (comboSnapshotPerRange == null)
				{
					throw new NullReferenceException();
				}
				if (list2 != null)
				{
					object obj3 = list2;
					if (((!comboSnapshotPerRange.GetType().GetElementType().IsInstanceOfType(obj3)) ? null : obj3) == null)
					{
						throw new ArrayTypeMismatchException();
					}
				}
				comboSnapshotPerRange[(nint)num2] = list2;
				HashSet<INote>[] targetNoteHashSets = _targetNoteHashSets;
				HashSet<INote> hashSet = new HashSet<INote>(readOnlyGekisouRange.TargetJudgementNoteList);
				if (targetNoteHashSets == null)
				{
					throw new NullReferenceException();
				}
				if (hashSet != null)
				{
					object obj4 = hashSet;
					if (((!targetNoteHashSets.GetType().GetElementType().IsInstanceOfType(obj4)) ? null : obj4) == null)
					{
						throw new ArrayTypeMismatchException();
					}
				}
				targetNoteHashSets[(nint)num2] = hashSet;
				List<PendingLuckNoteEntry>[] pendingLuckNotesPerRange = _pendingLuckNotesPerRange;
				List<PendingLuckNoteEntry> list3 = new List<PendingLuckNoteEntry>(4);
				if (pendingLuckNotesPerRange == null)
				{
					throw new NullReferenceException();
				}
				if (list3 != null)
				{
					object obj5 = list3;
					if (((!pendingLuckNotesPerRange.GetType().GetElementType().IsInstanceOfType(obj5)) ? null : obj5) == null)
					{
						throw new ArrayTypeMismatchException();
					}
				}
				pendingLuckNotesPerRange[(nint)num2] = list3;
				List<PendingJudgementEntry>[] pendingJudgementPerRange = _pendingJudgementPerRange;
				List<PendingJudgementEntry> list4 = new List<PendingJudgementEntry>(4);
				if (pendingJudgementPerRange == null)
				{
					throw new NullReferenceException();
				}
				if (list4 != null)
				{
					object obj6 = list4;
					if (((!pendingJudgementPerRange.GetType().GetElementType().IsInstanceOfType(obj6)) ? null : obj6) == null)
					{
						throw new ArrayTypeMismatchException();
					}
				}
				pendingJudgementPerRange[(nint)num2] = list4;
				if (num2 + 1L == (uint)num)
				{
					break;
				}
				num2++;
				num3++;
			}
		}

		public IReadOnlyGekisouFrameResult BeforeUpdate(float deltaTime, IFeverSimulateFrameResult feverFrameResult, int currentScore)
		{
			_gekisouFrameResult.Clear();
			int currentTimeMs = feverFrameResult.CurrentTimeMs;
			_gekisouFrameResult.SimulateTimeMs = currentTimeMs;
			Span<GekisouRangeState> span = _gekisouRangeStateList.AsSpan();
			if (span.Length >= 1)
			{
				long num = (uint)span.Length;
				int num2 = 0;
				while (true)
				{
					UpdateStateTime(currentTimeMs, span[num2]);
					if (num == 1L)
					{
						break;
					}
					num2++;
					num += -1L;
				}
			}
			_removeIndexListCache.Clear();
			foreach (int currentPlayingRangeIndex in _currentPlayingRangeIndexList)
			{
				GekisouRangeState[] gekisouRangeStateList = _gekisouRangeStateList;
				if ((uint)currentPlayingRangeIndex >= (uint)gekisouRangeStateList.Length)
				{
					throw new IndexOutOfRangeException();
				}
				ManualStopWatch[] stopWatchArray = _stopWatchArray;
				if ((uint)currentPlayingRangeIndex >= (uint)stopWatchArray.Length)
				{
					throw new IndexOutOfRangeException();
				}
				GekisouRangeState gekisouRangeState = gekisouRangeStateList[currentPlayingRangeIndex];
				GekisouRangeSimulateState simulateState = gekisouRangeState.SimulateState;
				if (simulateState > GekisouRangeSimulateState.Playing)
				{
					ManualStopWatch manualStopWatch = stopWatchArray[currentPlayingRangeIndex];
					switch (simulateState)
					{
					case GekisouRangeSimulateState.Complete:
					{
						gekisouRangeState.SimulateState = GekisouRangeSimulateState.Finish;
						_gekisouFrameResult.AddCurrentFrameStateUpdateRangeIndex(currentPlayingRangeIndex);
						_removeIndexListCache.Add(currentPlayingRangeIndex);
						int rushScoreBonusFactorId = _rushScoreBonusFactorId;
						if (rushScoreBonusFactorId != 0)
						{
							_luckScoreBonusHandle.DisableLuckScoreBonus(currentTimeMs, rushScoreBonusFactorId);
							_rushScoreBonusFactorId = 0;
						}
						GekisouFrameResult gekisouFrameResult = _gekisouFrameResult;
						gekisouFrameResult.CompletedGekisouCount += 1;
						break;
					}
					case GekisouRangeSimulateState.CompleteDelay:
					{
						manualStopWatch.ManualUpdate(deltaTime);
						int completeDelayMilliSeconds = _completeDelayMilliSeconds;
						if (manualStopWatch.ElapsedMilliseconds >= completeDelayMilliSeconds)
						{
							gekisouRangeState.SimulateState = GekisouRangeSimulateState.Complete;
							_gekisouFrameResult.AddCurrentFrameStateUpdateRangeIndex(currentPlayingRangeIndex);
							manualStopWatch.Stop();
						}
						break;
					}
					case GekisouRangeSimulateState.RangeEndFrame:
					{
						_gekisouFrameResult.CurrentPlayingGekisouRangeIndex = currentPlayingRangeIndex;
						manualStopWatch.ManualUpdate(deltaTime);
						int lastNoteSlowJudgeDelayMilliSeconds = _lastNoteSlowJudgeDelayMilliSeconds;
						if (manualStopWatch.ElapsedMilliseconds >= lastNoteSlowJudgeDelayMilliSeconds)
						{
							manualStopWatch.Restart();
							gekisouRangeState.SimulateState = GekisouRangeSimulateState.CompleteDelay;
							_gekisouFrameResult.AddCurrentFrameStateUpdateRangeIndex(currentPlayingRangeIndex);
						}
						break;
					}
					}
				}
				else
				{
					GekisouFrameResult gekisouFrameResult2;
					switch (simulateState)
					{
					default:
						continue;
					case GekisouRangeSimulateState.Playing:
						gekisouFrameResult2 = _gekisouFrameResult;
						break;
					case GekisouRangeSimulateState.RangeStartFrame:
						gekisouRangeState.SimulateState = GekisouRangeSimulateState.Playing;
						_gekisouFrameResult.AddCurrentFrameStateUpdateRangeIndex(currentPlayingRangeIndex);
						gekisouFrameResult2 = _gekisouFrameResult;
						break;
					}
					gekisouFrameResult2.CurrentPlayingGekisouRangeIndex = currentPlayingRangeIndex;
				}
			}
			foreach (int item in _removeIndexListCache)
			{
				bool flag = _currentPlayingRangeIndexList.Remove(item);
			}
			ReadOnlySpan<int> currentFrameUpdateFeverIndexList = feverFrameResult.CurrentFrameUpdateFeverIndexList;
			if (currentFrameUpdateFeverIndexList.Length >= 1)
			{
				long num3 = 0L;
				while (true)
				{
					int num4 = currentFrameUpdateFeverIndexList[(int)num3];
					IFeverSimulateResult feverSimulateResult = feverFrameResult.GetFeverSimulateResult(num4);
					GekisouRangeState[] gekisouRangeStateList2 = _gekisouRangeStateList;
					int num5 = gekisouRangeStateList2.Length;
					GekisouRangeState gekisouRangeState2 = gekisouRangeStateList2[num4];
					switch (feverSimulateResult.FeverState)
					{
					case FeverState.Fever:
						gekisouRangeState2.SimulateState = GekisouRangeSimulateState.RangeStartFrame;
						gekisouRangeState2.StartTimingScore = currentScore;
						_currentPlayingRangeIndexList.Add(num4);
						_gekisouFrameResult.AddCurrentFrameStateUpdateRangeIndex(num4);
						_gekisouFrameResult.CurrentPlayingGekisouRangeIndex = num4;
						break;
					case FeverState.End:
						gekisouRangeState2.SimulateState = GekisouRangeSimulateState.RangeEndFrame;
						_stopWatchArray[num4].Restart();
						_gekisouFrameResult.AddCurrentFrameStateUpdateRangeIndex(num4);
						break;
					}
					if (num3 + 1L == (uint)currentFrameUpdateFeverIndexList.Length)
					{
						break;
					}
					num3++;
				}
			}
			Span<GekisouRangeState> span2 = _gekisouRangeStateList.AsSpan();
			if (span2.Length >= 1)
			{
				long num6 = 0L;
				while (true)
				{
					GekisouRangeState gekisouRangeState3 = span2[(int)num6];
					if (gekisouRangeState3.SimulateState == GekisouRangeSimulateState.Wait && gekisouRangeState3.TimeToGekisouRangeMs <= 4000)
					{
						IReadOnlyGekisouRange gekisouRange = gekisouRangeState3.GekisouRange;
						gekisouRangeState3.SimulateState = GekisouRangeSimulateState.Standby;
						_gekisouFrameResult.AddCurrentFrameStateUpdateRangeIndex(gekisouRange.Index);
					}
					if (num6 + 1L == (uint)span2.Length)
					{
						break;
					}
					num6++;
				}
				return _gekisouFrameResult;
			}
			return _gekisouFrameResult;
		}

		public IReadOnlyGekisouFrameResult Update(IFeverSimulateFrameResult feverFrameResult, IGekisouUpdateParameter gekisouUpdateParameter)
		{
			List<JudgementHistoryEntry>[] judgementHistoryPerRange = _judgementHistoryPerRange;
			int num = 0;
			long num2 = 0L;
			while (num < judgementHistoryPerRange.Length)
			{
				List<JudgementHistoryEntry> list = judgementHistoryPerRange[(nint)num2];
				int[] historyCountAtUpdateStart = _historyCountAtUpdateStart;
				int count = list.Count;
				GekisouRangeState[] gekisouRangeStateList = _gekisouRangeStateList;
				historyCountAtUpdateStart[(nint)num2] = count;
				gekisouRangeStateList[(nint)num2].ClearLastUpdateJudgements();
				judgementHistoryPerRange = _judgementHistoryPerRange;
				num++;
				num2++;
			}
			ConsumePendingJudgements();
			ConsumePendingLuckNotes();
			Span<GekisouRangeState> span = _gekisouRangeStateList.AsSpan();
			if (span.Length >= 1)
			{
				long num3 = (uint)span.Length;
				int num4 = 0;
				while (true)
				{
					UpdateStateJudgementCount(span[num4], gekisouUpdateParameter, this);
					if (num3 == 1L)
					{
						break;
					}
					num4++;
					num3 += -1L;
				}
			}
			if (_countsNeedRecalculation)
			{
				RecalculateBonusDependentCounts();
				_countsNeedRecalculation = false;
			}
			ReadOnlySpan<int> currentFrameUpdateFeverIndexList = feverFrameResult.CurrentFrameUpdateFeverIndexList;
			if (currentFrameUpdateFeverIndexList.Length >= 1)
			{
				long num5 = 0L;
				while (true)
				{
					int num6 = currentFrameUpdateFeverIndexList[(int)num5];
					IFeverSimulateResult feverSimulateResult = feverFrameResult.GetFeverSimulateResult(num6);
					GekisouRangeState[] gekisouRangeStateList2 = _gekisouRangeStateList;
					int num7 = gekisouRangeStateList2.Length;
					GekisouRangeState gekisouRangeState = gekisouRangeStateList2[num6];
					if (feverSimulateResult.FeverState == FeverState.End)
					{
						gekisouRangeState.EndTimingScore = gekisouUpdateParameter.CurrentScore;
					}
					if (num5 + 1L == (uint)currentFrameUpdateFeverIndexList.Length)
					{
						break;
					}
					num5++;
				}
			}
			UpdateLuckGekisouPendingLots(feverFrameResult.CurrentTimeMs);
			int rushScoreBonusFactorId = _rushScoreBonusFactorId;
			GekisouFrameResult gekisouFrameResult = _gekisouFrameResult;
			float currentLuckBonusPointFactor = ((rushScoreBonusFactorId == 0) ? 0f : ((float)_luckScoreBonusInRushPercent));
			float gekisouComboBonus = _gekisouComboBonus;
			float justCountBonus = _justCountBonus;
			gekisouFrameResult.CurrentLuckBonusPointFactor = currentLuckBonusPointFactor;
			gekisouFrameResult.CurrentComboBonus = gekisouComboBonus;
			int currentCumulativeJustCountBonusForDisplay = GetCurrentCumulativeJustCountBonusForDisplay();
			GekisouFrameResult gekisouFrameResult2 = _gekisouFrameResult;
			gekisouFrameResult.CurrentJustCountBonus = justCountBonus + (float)currentCumulativeJustCountBonusForDisplay;
			return gekisouFrameResult2;
		}

		private void UpdateStateJudgementCount(GekisouRangeState rangeState, IGekisouUpdateParameter gekisouUpdateParameter, IGekisouNoteParameterGetter gekisouNoteParameterGetter)
		{
			IReadOnlyGekisouRange gekisouRange = rangeState.GekisouRange;
			ReadOnlySpan<int> currentFrameJudgementNoteIdList = gekisouUpdateParameter.GetCurrentFrameJudgementNoteIdList();
			if (currentFrameJudgementNoteIdList.Length < 1)
			{
				return;
			}
			long num = 0L;
			bool flag = false;
			while (true)
			{
				INoteSimulateResult noteState = gekisouUpdateParameter.GetNoteState(currentFrameJudgementNoteIdList[(int)num]);
				INote note = noteState.Note;
				if (_targetNoteHashSets[gekisouRange.Index].Contains(note))
				{
					INoteSimulateJudgementResult judgementResult = noteState.JudgementResult;
					NoteSimulateJudgement judgement = judgementResult.Judgement;
					if (judgement == NoteSimulateJudgement.Pass || judgement == NoteSimulateJudgement.Wait)
					{
						rangeState.NotJudgedNoteCount += 1;
					}
					else
					{
						rangeState.JudgedNoteCount += 1;
						AddJudgementHistory(rangeState, note.MusicScorePosition.TimeMs, judgementResult.Judgement);
						if (!rangeState.HasTapInput)
						{
							NoteSimulateJudgementTiming timing = judgementResult.Timing;
							if ((uint)timing > 6u || (((((uint)(1 << (int)timing) >> 3) & 1) << 3) | ((((uint)(1 << (int)timing) >> 5) & 3) << 5)) == 0)
							{
								rangeState.HasTapInput = true;
							}
						}
						int timeMs = note.MusicScorePosition.TimeMs;
						if ((uint)(judgementResult.Judgement + -3) <= 3u)
						{
							rangeState.LastComboJudgedNoteTimeMs = timeMs;
						}
						if (judgementResult.Judgement == NoteSimulateJudgement.Just)
						{
							rangeState.LastJustJudgedNoteTimeMs = timeMs;
						}
						if ((uint)(judgementResult.Judgement + -5) <= 1u)
						{
							rangeState.PerfectJudgedNoteCount += 1;
						}
						if ((uint)(judgementResult.Judgement + -4) <= 2u)
						{
							rangeState.GreatGraterJudgedNoteCount += 1;
						}
						if ((uint)(judgementResult.Judgement + -7) <= 4294967293u)
						{
							rangeState.IsAllPerfect = false;
						}
						if (gekisouRange.GekisouMissionType == GekisouMissionType.Luck)
						{
							if (rangeState.SimulateState <= GekisouRangeSimulateState.Standby)
							{
								List<PendingLuckNoteEntry> list = _pendingLuckNotesPerRange[gekisouRange.Index];
								NoteSimulateJudgement judgement2 = judgementResult.Judgement;
								list.Add(new PendingLuckNoteEntry
								{
									Note = note,
									Judgement = judgement2
								});
								flag = true;
								goto IL_0567;
							}
							UpdateLuckGekisou(note, rangeState, judgementResult.Judgement, null);
						}
					}
					flag = true;
				}
				IL_0567:
				if (num + 1L == (uint)currentFrameJudgementNoteIdList.Length)
				{
					break;
				}
				num++;
			}
			if (flag)
			{
				IReadOnlyGekisouRange gekisouRange2 = rangeState.GekisouRange;
				_gekisouFrameResult.AddCurrentFrameParameterUpdateRangeIndex(gekisouRange2.Index);
			}
		}

		private void AddJudgementHistory(GekisouRangeState rangeState, int timeMs, NoteSimulateJudgement judgement)
		{
			int index = rangeState.GekisouRange.Index;
			if (rangeState.SimulateState > GekisouRangeSimulateState.Standby)
			{
				List<JudgementHistoryEntry>[] judgementHistoryPerRange = _judgementHistoryPerRange;
				int judgementSequence = _judgementSequence;
				List<JudgementHistoryEntry> list = judgementHistoryPerRange[index];
				_judgementSequence = judgementSequence + 1;
				list.Add(new JudgementHistoryEntry
				{
					TimeMs = timeMs,
					Judgement = judgement,
					Sequence = judgementSequence
				});
				_countsNeedRecalculation = true;
			}
			else
			{
				_pendingJudgementPerRange[index].Add(new PendingJudgementEntry
				{
					TimeMs = timeMs,
					Judgement = judgement
				});
			}
		}

		private void ConsumePendingJudgements()
		{
			Span<GekisouRangeState> span = _gekisouRangeStateList.AsSpan();
			if (span.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				GekisouRangeState gekisouRangeState = span[(int)num];
				if (gekisouRangeState.SimulateState >= GekisouRangeSimulateState.RangeStartFrame)
				{
					IReadOnlyGekisouRange gekisouRange = gekisouRangeState.GekisouRange;
					List<PendingJudgementEntry> list = _pendingJudgementPerRange[gekisouRange.Index];
					if (list.Count != 0)
					{
						IReadOnlyGekisouRange gekisouRange2 = gekisouRangeState.GekisouRange;
						List<JudgementHistoryEntry> list2 = _judgementHistoryPerRange[gekisouRange2.Index];
						foreach (PendingJudgementEntry item in list)
						{
							int judgementSequence = _judgementSequence;
							_judgementSequence = judgementSequence + 1;
							list2.Add(new JudgementHistoryEntry
							{
								TimeMs = item.TimeMs,
								Judgement = item.Judgement,
								Sequence = judgementSequence
							});
						}
						list.Clear();
						_countsNeedRecalculation = true;
					}
				}
				if (num + 1L == (uint)span.Length)
				{
					break;
				}
				num++;
			}
		}

		private void ConsumePendingLuckNotes()
		{
			Span<GekisouRangeState> span = _gekisouRangeStateList.AsSpan();
			if (span.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				GekisouRangeState gekisouRangeState = span[(int)num];
				if (gekisouRangeState.SimulateState >= GekisouRangeSimulateState.RangeStartFrame)
				{
					IReadOnlyGekisouRange gekisouRange = gekisouRangeState.GekisouRange;
					List<PendingLuckNoteEntry> list = _pendingLuckNotesPerRange[gekisouRange.Index];
					if (list.Count != 0)
					{
						foreach (PendingLuckNoteEntry item in list)
						{
							UpdateLuckGekisou(item.Note, gekisouRangeState, item.Judgement, null);
						}
						list.Clear();
					}
				}
				if (num + 1L == (uint)span.Length)
				{
					break;
				}
				num++;
			}
		}

		private void UpdateLuckGekisou(INote note, GekisouRangeState rangeState, NoteSimulateJudgement judgement, IGekisouNoteParameterGetter gekisouNoteParameterGetter)
		{
			int timeMs = note.MusicScorePosition.TimeMs;
			float lotProbabilityUpFactorAt = _luckGekisouFactorStorage.GetLotProbabilityUpFactorAt(timeMs);
			float num = (float)Math.Floor(lotProbabilityUpFactorAt * 100f);
			int weightBuff;
			if (num == float.PositiveInfinity)
			{
				weightBuff = int.MinValue;
			}
			else
			{
				float num2 = num;
				weightBuff = ((num2 == num2) ? ((!(num2 < 2.1474836E+09f)) ? int.MaxValue : ((num2 > -2.1474836E+09f) ? ((int)num2) : int.MinValue)) : 0);
			}
			_luckGekisouLotteryMachine.SetWeightBuff(weightBuff);
			LuckGekisouFactorStorage luckGekisouFactorStorage = _luckGekisouFactorStorage;
			LuckScore luckScore = rangeState.LuckScore;
			float gaugeUpFactorAt = luckGekisouFactorStorage.GetGaugeUpFactorAt(timeMs);
			int basePoint = _luckGekisouLotteryMachine.GetBasePoint(note.NoteOperateType, judgement);
			float num3 = (float)Math.Floor((gaugeUpFactorAt + 1f) * (float)basePoint);
			int num4;
			if (num3 == float.PositiveInfinity)
			{
				num4 = int.MinValue;
			}
			else
			{
				float num5 = num3;
				num4 = ((num5 == num5) ? ((!(num5 < 2.1474836E+09f)) ? int.MaxValue : ((num5 > -2.1474836E+09f) ? ((int)num5) : int.MinValue)) : 0);
			}
			int num6 = num4;
			GekisouFrameResult gekisouFrameResult = _gekisouFrameResult;
			num6 += luckScore.GaugeValue;
			int gaugeMaxValue = luckScore.GaugeMaxValue;
			LuckEventFrameResult luckEvent = gekisouFrameResult.LuckEvent;
			int gaugeValue;
			if (num6 < gaugeMaxValue)
			{
				gaugeValue = num6;
			}
			else
			{
				int num7 = luckScore.LotCount;
				int num8 = num6;
				while (num8 - gaugeMaxValue >= gaugeMaxValue)
				{
					num8 -= gaugeMaxValue;
					num7++;
				}
				luckScore._lotCount = num7 + 1;
				gaugeValue = num8 - gaugeMaxValue;
			}
			float num9 = (float)Math.Floor(lotProbabilityUpFactorAt * 100f);
			int num10;
			if (num9 == float.PositiveInfinity)
			{
				num10 = int.MinValue;
			}
			else
			{
				float num11 = num9;
				num10 = ((num11 == num11) ? ((!(num11 < 2.1474836E+09f)) ? int.MaxValue : ((num11 > -2.1474836E+09f) ? ((int)num11) : int.MinValue)) : 0);
			}
			int luckLotBuff = num10;
			float num12 = (float)Math.Floor((gaugeUpFactorAt + 1f) * (float)basePoint);
			int num13;
			if (num12 == float.PositiveInfinity)
			{
				num13 = int.MinValue;
			}
			else
			{
				float num14 = num12;
				num13 = ((num14 == num14) ? ((!(num14 < 2.1474836E+09f)) ? int.MaxValue : ((num14 > -2.1474836E+09f) ? ((int)num14) : int.MinValue)) : 0);
			}
			int gaugeValue2 = num13;
			luckScore._gaugeValue = gaugeValue;
			luckEvent._gaugeUpFactorSnapshot = gaugeUpFactorAt;
			int noteCount = luckEvent.NoteCount;
			luckEvent.AddLuckGauge(gaugeValue2);
			luckEvent.SetLuckLotBuff(luckLotBuff);
			luckEvent._noteCount = noteCount + 1;
			ConsumeLotAndProcessLottery(rangeState, timeMs, note.Id);
		}

		private void ConsumeLotAndProcessLottery(GekisouRangeState rangeState, int timeMs, int noteId)
		{
			if (rangeState.SimulateState > GekisouRangeSimulateState.RangeEndFrame)
			{
				return;
			}
			LuckScore luckScore = rangeState.LuckScore;
			int lotCount = luckScore.LotCount;
			if (lotCount < 1)
			{
				return;
			}
			ChanceNoteLotResult next = luckScore.Next;
			luckScore._lotCount = lotCount + -1;
			if (next == ChanceNoteLotResult.Invalid)
			{
				ChanceNoteLotResult luckBonus = _luckGekisouLotteryMachine.GetLuckBonus(ChanceLotType.None, timeMs);
				luckScore.SetNext(luckBonus);
				LiveTrackingLogger.AddLuckLotResult(ChanceLotType.None, luckBonus);
			}
			ChanceNoteLotResult next2 = luckScore.Next;
			if (luckScore.RushCombo != 0)
			{
				if (next2 != ChanceNoteLotResult.Critical)
				{
					goto IL_0197;
				}
			}
			else
			{
				if (next2 != ChanceNoteLotResult.Critical)
				{
					goto IL_0197;
				}
				_rushScoreBonusFactorId = _luckScoreBonusHandle.AddLuckScoreBonus(timeMs, _luckScoreBonusInRushPercent);
			}
			IL_01e9:
			luckScore.AddScore(luckScore.Next);
			_gekisouFrameResult.LuckEvent.AddCurrentFrameChanceNoteLotResult(0, luckScore.Next);
			int rushCombo = luckScore.RushCombo;
			int lotType = (((uint)rushCombo > 3u) ? 1 : (rushCombo switch
			{
				0 => 0, 
				1 => 4, 
				2 => 3, 
				_ => 2, 
			}));
			ChanceNoteLotResult luckBonus2 = _luckGekisouLotteryMachine.GetLuckBonus((ChanceLotType)lotType, timeMs);
			luckScore.SetNext(luckBonus2);
			LiveTrackingLogger.AddLuckLotResult((ChanceLotType)lotType, luckBonus2);
			return;
			IL_0197:
			int rushScoreBonusFactorId = _rushScoreBonusFactorId;
			if (rushScoreBonusFactorId != 0)
			{
				_luckScoreBonusHandle.DisableLuckScoreBonus(timeMs, rushScoreBonusFactorId);
				_rushScoreBonusFactorId = 0;
			}
			goto IL_01e9;
		}

		private void UpdateLuckGekisouPendingLots(int currentTimeMs)
		{
			foreach (int currentPlayingRangeIndex in _currentPlayingRangeIndexList)
			{
				GekisouRangeState gekisouRangeState = _gekisouRangeStateList[currentPlayingRangeIndex];
				if (gekisouRangeState.GekisouRange.GekisouMissionType == GekisouMissionType.Luck && gekisouRangeState.SimulateState == GekisouRangeSimulateState.Playing && gekisouRangeState.LuckScore.LotCount != 0 && _gekisouFrameResult.LuckEvent.LotResult == ChanceNoteLotResult.Invalid)
				{
					float num = (float)Math.Floor(_luckGekisouFactorStorage.GetLotProbabilityUpFactorAt(currentTimeMs) * 100f);
					int num2;
					if (num == float.PositiveInfinity)
					{
						num2 = int.MinValue;
					}
					else
					{
						float num3 = num;
						num2 = ((num3 == num3) ? ((!(num3 < 2.1474836E+09f)) ? int.MaxValue : ((num3 > -2.1474836E+09f) ? ((int)num3) : int.MinValue)) : 0);
					}
					int num4 = num2;
					_luckGekisouLotteryMachine.SetWeightBuff(num4);
					_gekisouFrameResult.LuckEvent.SetLuckLotBuff(num4);
					ConsumeLotAndProcessLottery(gekisouRangeState, currentTimeMs, 0);
				}
			}
		}

		private void UpdateStateTime(int currentTimeMs, GekisouRangeState rangeState)
		{
			rangeState.TimeToGekisouRangeMs = rangeState.GekisouRange.StartPosition.TimeMs - currentTimeMs;
		}

		private static GekisouRangeState[] CreateGekisouRangeStates(IReadOnlyList<IReadOnlyGekisouRange> gekisouRangeList, IReadOnlyGekisouLiveSettings gekisouSettings)
		{
			int count = gekisouRangeList.Count;
			GekisouRangeState[] array = new GekisouRangeState[count];
			if (count >= 1)
			{
				int num = 0;
				long num2 = 0L;
				while (true)
				{
					IReadOnlyGekisouRange readOnlyGekisouRange = gekisouRangeList[num];
					GekisouRangeState gekisouRangeState = new GekisouRangeState(readOnlyGekisouRange);
					if (readOnlyGekisouRange.GekisouMissionType == GekisouMissionType.Luck)
					{
						gekisouRangeState.LuckScore.Initialize(gekisouSettings.LuckGaugeMax, gekisouSettings.LuckGaugeMaxRush);
					}
					if (array == null)
					{
						throw new NullReferenceException();
					}
					if (gekisouRangeState != null && !(gekisouRangeState is GekisouRangeState))
					{
						throw new ArrayTypeMismatchException();
					}
					array[(nint)num2] = gekisouRangeState;
					if (num2 + 1L == (uint)count)
					{
						break;
					}
					num++;
					num2++;
				}
				return array;
			}
			return array;
		}

		private static Dictionary<int, GekisouNoteParameter> CreateGekisouNoteParameterDictionary(IReadOnlyDictionary<int, INote> allNoteDictionary)
		{
			Dictionary<int, GekisouNoteParameter> dictionary = new Dictionary<int, GekisouNoteParameter>(allNoteDictionary.Count);
			using ValueEnumerator<FromEnumerable<KeyValuePair<int, INote>>, KeyValuePair<int, INote>> valueEnumerator = allNoteDictionary.AsValueEnumerable().GetEnumerator<FromEnumerable<KeyValuePair<int, INote>>, KeyValuePair<int, INote>>();
			while (true)
			{
				bool flag = valueEnumerator.MoveNext();
				KeyValuePair<int, INote> current = valueEnumerator.Current;
				if (!flag)
				{
					break;
				}
				current.Deconstruct(out var key, out var _);
				dictionary.Add(key: key, value: new GekisouNoteParameter());
			}
			return dictionary;
		}

		private static bool IsBonusAppliedAt(in HandleCommandEntry command, in JudgementHistoryEntry entry)
		{
			int timeMs = command.TimeMs;
			int timeMs2 = entry.TimeMs;
			if (timeMs < timeMs2)
			{
				return true;
			}
			int sequence = entry.Sequence;
			int judgementSequence = command.JudgementSequence;
			return timeMs <= timeMs2 && judgementSequence <= sequence;
		}

		private void RecalculateBonusDependentCounts()
		{
			for (int rangeIndex = 0; rangeIndex < _gekisouRangeStateList.Length; rangeIndex++)
			{
				GekisouRangeState rangeState = _gekisouRangeStateList[rangeIndex];
				if (rangeState.SimulateState > GekisouRangeSimulateState.RangeEndFrame)
				{
					continue;
				}
				List<JudgementHistoryEntry> history = _judgementHistoryPerRange[rangeIndex];
				if (history.Count == 0)
				{
					continue;
				}
				List<int> comboSnapshot = _comboSnapshotPerRange[rangeIndex];
				RecalcResumeState resumeState = _recalcResumeStates[rangeIndex];
				int entryIndex;
				float comboBonus;
				float justCountBonus;
				int comboBonusIdx;
				int justCountBonusIdx;
				int comboProtectIdx;
				int addJustCountIdx;
				int addComboIdx;
				if (!_fullRecalcRequired && _comboProtectCommandStack.Count == 0 && resumeState.ProcessedEntryCount >= 1 && resumeState.ProcessedEntryCount <= history.Count)
				{
					entryIndex = resumeState.ProcessedEntryCount;
					comboBonus = resumeState.ComboBonus;
					justCountBonus = resumeState.JustCountBonus;
					comboBonusIdx = resumeState.ComboBonusIdx;
					justCountBonusIdx = resumeState.JustCountBonusIdx;
					comboProtectIdx = resumeState.ComboProtectIdx;
					addJustCountIdx = resumeState.AddJustCountIdx;
					addComboIdx = resumeState.AddComboIdx;
					rangeState.Combo = resumeState.Combo;
					rangeState.MaxCombo = resumeState.MaxCombo;
					rangeState.JustJudgedNoteCount = resumeState.JustJudgedNoteCount;
					rangeState.RawJustJudgementCount = resumeState.RawJustJudgementCount;
					rangeState.CumulativeLevelBaseJustCount = resumeState.CumulativeLevelBaseJustCount;
				}
				else
				{
					entryIndex = 0;
					comboBonus = 1f;
					justCountBonus = 1f;
					comboBonusIdx = 0;
					justCountBonusIdx = 0;
					comboProtectIdx = 0;
					addJustCountIdx = 0;
					addComboIdx = 0;
					rangeState.CumulativeLevelBaseJustCount = 0;
					comboSnapshot.Clear();
					rangeState.Combo = 0;
					rangeState.MaxCombo = 0;
					rangeState.JustJudgedNoteCount = 0;
					rangeState.RawJustJudgementCount = 0;
					_replayUnlimitedProtects.Clear();
					_replayLimitedProtects.Clear();
				}
				for (; entryIndex < history.Count; entryIndex++)
				{
					JudgementHistoryEntry entry = history[entryIndex];
					for (; comboBonusIdx < _comboBonusCommandStack.Count; comboBonusIdx++)
					{
						HandleCommandEntry command = _comboBonusCommandStack[comboBonusIdx];
						if (!IsBonusAppliedAt(in command, in entry))
						{
							break;
						}
						comboBonus += command.Delta;
					}
					for (; justCountBonusIdx < _justCountBonusCommandStack.Count; justCountBonusIdx++)
					{
						HandleCommandEntry command = _justCountBonusCommandStack[justCountBonusIdx];
						if (!IsBonusAppliedAt(in command, in entry))
						{
							break;
						}
						justCountBonus += command.Delta;
					}
					for (; comboProtectIdx < _comboProtectCommandStack.Count; comboProtectIdx++)
					{
						ProtectCommandEntry command = _comboProtectCommandStack[comboProtectIdx];
						if (entry.TimeMs < command.TimeMs)
						{
							break;
						}
						if (command.Delta >= 2)
						{
							_replayLimitedProtects.Add(new LimitedProtectState
							{
								Id = command.Id,
								Remaining = command.Delta - 1,
								JudgementMask = command.JudgementMask
							});
						}
						else if (command.Delta == 1)
						{
							_replayUnlimitedProtects.Add(new UnlimitedProtectState
							{
								Id = command.Id,
								JudgementMask = command.JudgementMask
							});
						}
						else if (command.Delta <= -2)
						{
							RemoveLimitedProtectById(command.Id);
						}
						else
						{
							RemoveUnlimitedProtectById(command.Id);
						}
					}
					for (; addJustCountIdx < _addJustCountCommandStack.Count; addJustCountIdx++)
					{
						HandleCommandEntry command = _addJustCountCommandStack[addJustCountIdx];
						if (entry.TimeMs < command.TimeMs)
						{
							break;
						}
						if (command.RangeIndex == -1 || command.RangeIndex == rangeIndex)
						{
							rangeState.JustJudgedNoteCount += (int)command.Delta;
							rangeState.CumulativeLevelBaseJustCount += (int)command.Delta;
						}
					}
					for (; addComboIdx < _addComboCommandStack.Count; addComboIdx++)
					{
						HandleCommandEntry command = _addComboCommandStack[addComboIdx];
						if (entry.TimeMs < command.TimeMs)
						{
							break;
						}
						if (command.RangeIndex == -1 || command.RangeIndex == rangeIndex)
						{
							rangeState.Combo += (int)command.Delta;
							rangeState.MaxCombo = Mathf.Max(rangeState.MaxCombo, rangeState.Combo);
						}
					}
					int comboBeforeJudgement = rangeState.Combo;
					switch (entry.Judgement)
					{
					case NoteSimulateJudgement.Miss:
					case NoteSimulateJudgement.Bad:
						if (!TryConsumeReplayProtect(entry.Judgement))
						{
							rangeState.MaxCombo = Mathf.Max(rangeState.MaxCombo, rangeState.Combo);
							rangeState.Combo = 0;
						}
						break;
					case NoteSimulateJudgement.Good:
					case NoteSimulateJudgement.Great:
					case NoteSimulateJudgement.Perfect:
					case NoteSimulateJudgement.Just:
						rangeState.Combo += Mathf.FloorToInt(comboBonus);
						rangeState.MaxCombo = Mathf.Max(rangeState.MaxCombo, rangeState.Combo);
						break;
					}
					if (entry.Judgement == NoteSimulateJudgement.Just)
					{
						int justCount = Mathf.FloorToInt(justCountBonus);
						rangeState.RawJustJudgementCount++;
						rangeState.CumulativeLevelBaseJustCount += justCount;
						int cumulativeBonus = ComputeCumulativeJustCountBonus(rangeIndex, rangeState.CumulativeLevelBaseJustCount, entry.TimeMs, entry.Sequence);
						rangeState.JustJudgedNoteCount += justCount + cumulativeBonus;
					}
					comboSnapshot.Add(rangeState.Combo);
					if (entryIndex >= _historyCountAtUpdateStart[rangeIndex])
					{
						rangeState.AddLastUpdateJudgement(entry.TimeMs, comboBeforeJudgement, rangeState.Combo);
					}
				}
				_recalcResumeStates[rangeIndex] = new RecalcResumeState
				{
					ProcessedEntryCount = history.Count,
					Combo = rangeState.Combo,
					MaxCombo = rangeState.MaxCombo,
					JustJudgedNoteCount = rangeState.JustJudgedNoteCount,
					RawJustJudgementCount = rangeState.RawJustJudgementCount,
					CumulativeLevelBaseJustCount = rangeState.CumulativeLevelBaseJustCount,
					ComboBonus = comboBonus,
					JustCountBonus = justCountBonus,
					ComboBonusIdx = comboBonusIdx,
					JustCountBonusIdx = justCountBonusIdx,
					ComboProtectIdx = comboProtectIdx,
					AddJustCountIdx = addJustCountIdx,
					AddComboIdx = addComboIdx
				};
				for (; addJustCountIdx < _addJustCountCommandStack.Count; addJustCountIdx++)
				{
					HandleCommandEntry command = _addJustCountCommandStack[addJustCountIdx];
					if (command.RangeIndex == -1 || command.RangeIndex == rangeIndex)
					{
						rangeState.JustJudgedNoteCount += (int)command.Delta;
						rangeState.CumulativeLevelBaseJustCount += (int)command.Delta;
					}
				}
				for (; addComboIdx < _addComboCommandStack.Count; addComboIdx++)
				{
					HandleCommandEntry command = _addComboCommandStack[addComboIdx];
					if (command.RangeIndex == -1 || command.RangeIndex == rangeIndex)
					{
						rangeState.Combo += (int)command.Delta;
						rangeState.MaxCombo = Mathf.Max(rangeState.MaxCombo, rangeState.Combo);
					}
				}
			}
			_fullRecalcRequired = false;
		}

		private bool TryConsumeReplayProtect(NoteSimulateJudgement judgement)
		{
			bool isProtected = false;
			for (int i = 0; i < _replayUnlimitedProtects.Count; i++)
			{
				byte mask = _replayUnlimitedProtects[i].JudgementMask;
				if (((mask != 0 ? mask : DefaultMissBadJudgementMask) & (1 << (int)judgement)) != 0)
				{
					isProtected = true;
					break;
				}
			}
			for (int j = _replayLimitedProtects.Count - 1; j >= 0; j--)
			{
				LimitedProtectState limitedProtect = _replayLimitedProtects[j];
				byte mask = limitedProtect.JudgementMask;
				if (((mask != 0 ? mask : DefaultMissBadJudgementMask) & (1 << (int)judgement)) == 0)
				{
					continue;
				}
				limitedProtect.Remaining--;
				if (limitedProtect.Remaining > 0)
				{
					_replayLimitedProtects[j] = limitedProtect;
				}
				else
				{
					_replayLimitedProtects.RemoveAt(j);
				}
				isProtected = true;
			}
			return isProtected;
		}

		public int AddGekisouComboBonus(int timeMs, float bonus)
		{
			int currentHandleId = _currentHandleId;
			Dictionary<int, float> gekisouComboBonusDictionary = _gekisouComboBonusDictionary;
			_currentHandleId = currentHandleId + 1;
			gekisouComboBonusDictionary.Add(currentHandleId + 1, bonus);
			float gekisouComboBonus = _gekisouComboBonus;
			List<HandleCommandEntry> comboBonusCommandStack = _comboBonusCommandStack;
			_gekisouComboBonus = gekisouComboBonus + bonus;
			comboBonusCommandStack.Add(new HandleCommandEntry
			{
				TimeMs = timeMs,
				Delta = bonus,
				JudgementSequence = _judgementSequence + -1
			});
			_countsNeedRecalculation = true;
			_fullRecalcRequired = true;
			MarkPlayingRangesAsParameterUpdated();
			return _currentHandleId;
		}

		public void SubtractGekisouComboBonus(int timeMs, int bonusId)
		{
			if (_gekisouComboBonusDictionary.TryGetValue(bonusId, out var value))
			{
				float gekisouComboBonus = _gekisouComboBonus;
				Dictionary<int, float> gekisouComboBonusDictionary = _gekisouComboBonusDictionary;
				_gekisouComboBonus = gekisouComboBonus - value;
				bool flag = gekisouComboBonusDictionary.Remove(bonusId);
				_comboBonusCommandStack.Add(new HandleCommandEntry
				{
					TimeMs = timeMs,
					Delta = BitConverter.Int32BitsToSingle(BitConverter.SingleToInt32Bits(value) ^ int.MinValue),
					JudgementSequence = _judgementSequence + -1
				});
				_countsNeedRecalculation = true;
				_fullRecalcRequired = true;
				MarkPlayingRangesAsParameterUpdated();
				return;
			}
			throw new KeyNotFoundException($"Bonus ID {bonusId} not found.");
		}

		public int AddJustCountBonus(int timeMs, float bonus)
		{
			int currentHandleId = _currentHandleId;
			Dictionary<int, float> justCountBonusDictionary = _justCountBonusDictionary;
			_currentHandleId = currentHandleId + 1;
			justCountBonusDictionary.Add(currentHandleId + 1, bonus);
			float justCountBonus = _justCountBonus;
			List<HandleCommandEntry> justCountBonusCommandStack = _justCountBonusCommandStack;
			_justCountBonus = justCountBonus + bonus;
			justCountBonusCommandStack.Add(new HandleCommandEntry
			{
				TimeMs = timeMs,
				Delta = bonus,
				JudgementSequence = _judgementSequence + -1
			});
			_countsNeedRecalculation = true;
			_fullRecalcRequired = true;
			MarkPlayingRangesAsParameterUpdated();
			return _currentHandleId;
		}

		public void SubtractJustCountBonus(int timeMs, int bonusId)
		{
			if (_justCountBonusDictionary.TryGetValue(bonusId, out var value))
			{
				float justCountBonus = _justCountBonus;
				Dictionary<int, float> justCountBonusDictionary = _justCountBonusDictionary;
				_justCountBonus = justCountBonus - value;
				bool flag = justCountBonusDictionary.Remove(bonusId);
				_justCountBonusCommandStack.Add(new HandleCommandEntry
				{
					TimeMs = timeMs,
					Delta = BitConverter.Int32BitsToSingle(BitConverter.SingleToInt32Bits(value) ^ int.MinValue),
					JudgementSequence = _judgementSequence + -1
				});
				_countsNeedRecalculation = true;
				_fullRecalcRequired = true;
				MarkPlayingRangesAsParameterUpdated();
				return;
			}
			throw new KeyNotFoundException($"Bonus ID {bonusId} not found.");
		}

		public void AddJustCount(int musicTimeMillSeconds, int addCount)
		{
			int currentPlayingRangeIndex = GetCurrentPlayingRangeIndex();
			_addJustCountCommandStack.Add(new HandleCommandEntry
			{
				TimeMs = musicTimeMillSeconds,
				Delta = addCount,
				RangeIndex = currentPlayingRangeIndex
			});
			_gekisouFrameResult.JustCountEvent.AddJustCountBySkill(addCount);
			_countsNeedRecalculation = true;
			_fullRecalcRequired = true;
			MarkPlayingRangesAsParameterUpdated();
		}

		public int AddCumulativeJustCountBonus(int unitCount, int effectValue, int maxCumulativeCount, int maxEffectValue)
		{
			int currentHandleId = _currentHandleId;
			Dictionary<int, CumulativeJustCountBonusRule> cumulativeJustCountBonusRules = _cumulativeJustCountBonusRules;
			_currentHandleId = currentHandleId + 1;
			int currentPlayingRangeIndex = GetCurrentPlayingRangeIndex();
			if (cumulativeJustCountBonusRules == null)
			{
				throw new NullReferenceException();
			}
			cumulativeJustCountBonusRules.Add(currentHandleId + 1, new CumulativeJustCountBonusRule
			{
				RangeIndex = currentPlayingRangeIndex,
				UnitCount = unitCount,
				EffectValue = effectValue,
				MaxCumulativeCount = maxCumulativeCount,
				MaxEffectValue = maxEffectValue,
				EndTimeMs = int.MaxValue
			});
			_countsNeedRecalculation = true;
			_fullRecalcRequired = true;
			MarkPlayingRangesAsParameterUpdated();
			return _currentHandleId;
		}

		public void DisableCumulativeJustCountBonus(int finishTimeMs, int ruleId)
		{
			if (_cumulativeJustCountBonusRules.TryGetValue(ruleId, out var value) && value.EndTimeMs == int.MaxValue)
			{
				int judgementSequence = _judgementSequence;
				Dictionary<int, CumulativeJustCountBonusRule> cumulativeJustCountBonusRules = _cumulativeJustCountBonusRules;
				if (cumulativeJustCountBonusRules == null)
				{
					throw new NullReferenceException();
				}
				cumulativeJustCountBonusRules[ruleId] = new CumulativeJustCountBonusRule
				{
					RangeIndex = value.RangeIndex,
					UnitCount = value.UnitCount,
					EffectValue = value.EffectValue,
					MaxCumulativeCount = value.MaxCumulativeCount,
					MaxEffectValue = value.MaxEffectValue,
					EndTimeMs = finishTimeMs,
					EndJudgementSequence = judgementSequence + -1
				};
				_countsNeedRecalculation = true;
				_fullRecalcRequired = true;
				MarkPlayingRangesAsParameterUpdated();
			}
		}

		private int ComputeCumulativeJustCountBonus(int rangeIndex, int inflatedJustCount, int timeMs, int sequence)
		{
			int num;
			if (_cumulativeJustCountBonusRules.Count != 0)
			{
				Dictionary<int, CumulativeJustCountBonusRule>.ValueCollection.Enumerator enumerator = _cumulativeJustCountBonusRules.Values.GetEnumerator();
				num = 0;
				try
				{
					while (enumerator.MoveNext())
					{
						CumulativeJustCountBonusRule current = enumerator.Current;
						if (current.RangeIndex != rangeIndex || current.EndTimeMs < timeMs || (current.EndJudgementSequence <= sequence && current.EndTimeMs <= timeMs) || current.UnitCount < 1)
						{
							continue;
						}
						int num9;
						if (current.MaxEffectValue < 1)
						{
							int num2 = inflatedJustCount;
							int num3 = current.UnitCount;
							int num4 = num2;
							int num5;
							if (num3 switch
							{
								0 => 0, 
								-1 => -num4, 
								_ => num4 / num3, 
							} > current.MaxCumulativeCount && current.MaxCumulativeCount > 0)
							{
								num5 = current.MaxCumulativeCount;
							}
							else
							{
								int num6 = inflatedJustCount;
								int num7 = current.UnitCount;
								int num8 = num6;
								num5 = num7 switch
								{
									0 => 0, 
									-1 => -num8, 
									_ => num8 / num7, 
								};
							}
							num9 = num5 * current.EffectValue;
						}
						else
						{
							int num10 = inflatedJustCount;
							int num11 = current.UnitCount;
							int num12 = num10;
							int num13;
							if (num11 switch
							{
								0 => 0, 
								-1 => -num12, 
								_ => num12 / num11, 
							} > current.MaxCumulativeCount && current.MaxCumulativeCount > 0)
							{
								num13 = current.MaxCumulativeCount;
							}
							else
							{
								int num14 = inflatedJustCount;
								int num15 = current.UnitCount;
								int num16 = num14;
								num13 = num15 switch
								{
									0 => 0, 
									-1 => -num16, 
									_ => num16 / num15, 
								};
							}
							if (num13 * current.EffectValue < current.MaxEffectValue)
							{
								int num17 = inflatedJustCount;
								int num18 = current.UnitCount;
								int num19 = num17;
								int num20;
								if (num18 switch
								{
									0 => 0, 
									-1 => -num19, 
									_ => num19 / num18, 
								} > current.MaxCumulativeCount && current.MaxCumulativeCount > 0)
								{
									num20 = current.MaxCumulativeCount;
								}
								else
								{
									int num21 = inflatedJustCount;
									int num22 = current.UnitCount;
									int num23 = num21;
									num20 = num22 switch
									{
										0 => 0, 
										-1 => -num23, 
										_ => num23 / num22, 
									};
								}
								num9 = num20 * current.EffectValue;
							}
							else
							{
								num9 = current.MaxEffectValue;
							}
						}
						num = num9 + num;
					}
				}
				finally
				{
					enumerator.Dispose();
				}
			}
			else
			{
				num = 0;
			}
			return num;
		}

		private int GetCurrentCumulativeJustCountBonusForDisplay()
		{
			int currentPlayingRangeIndex = GetCurrentPlayingRangeIndex();
			if ((uint)currentPlayingRangeIndex >> 31 << 31 == 0)
			{
				int cumulativeLevelBaseJustCount = _gekisouRangeStateList[currentPlayingRangeIndex].CumulativeLevelBaseJustCount;
				float justCountBonus = _justCountBonus;
				int simulateTimeMs = _gekisouFrameResult.SimulateTimeMs;
				int judgementSequence = _judgementSequence;
				int num;
				if ((float)Math.Floor(justCountBonus) == float.PositiveInfinity)
				{
					num = int.MinValue;
				}
				else
				{
					float num2 = (float)Math.Floor(justCountBonus);
					num = ((num2 == num2) ? ((!(num2 < 2.1474836E+09f)) ? int.MaxValue : ((num2 > -2.1474836E+09f) ? ((int)num2) : int.MinValue)) : 0);
				}
				return ComputeCumulativeJustCountBonus(currentPlayingRangeIndex, num + cumulativeLevelBaseJustCount, simulateTimeMs, judgementSequence);
			}
			return 0;
		}

		public void AddGekisouCombo(int musicTimeMillSeconds, int addCount)
		{
			int currentPlayingRangeIndex = GetCurrentPlayingRangeIndex();
			_addComboCommandStack.Add(new HandleCommandEntry
			{
				TimeMs = musicTimeMillSeconds,
				Delta = addCount,
				RangeIndex = currentPlayingRangeIndex
			});
			_gekisouFrameResult.ComboEvent.AddComboBySkill(addCount);
			_countsNeedRecalculation = true;
			_fullRecalcRequired = true;
			MarkPlayingRangesAsParameterUpdated();
		}

		private void MarkPlayingRangesAsParameterUpdated()
		{
			foreach (int currentPlayingRangeIndex in _currentPlayingRangeIndexList)
			{
				_gekisouFrameResult.AddCurrentFrameParameterUpdateRangeIndex(currentPlayingRangeIndex);
			}
		}

		public void AddLuckPoint(int musicTimeMillSeconds, int addPoint)
		{
			GekisouRangeState currentPlayingRangeState = GetCurrentPlayingRangeState();
			if (currentPlayingRangeState != null)
			{
				LuckScore luckScore = currentPlayingRangeState.LuckScore;
				GekisouFrameResult gekisouFrameResult = _gekisouFrameResult;
				luckScore.AddBonusPoint(addPoint);
				gekisouFrameResult.LuckEvent.AddLuckPointBySkill(addPoint);
			}
		}

		public void AddLuckGaugePercent(int musicTimeMillSeconds, int gaugePoint)
		{
			GekisouRangeState currentPlayingRangeState = GetCurrentPlayingRangeState();
			if (currentPlayingRangeState != null)
			{
				LuckScore luckScore = currentPlayingRangeState.LuckScore;
				int gaugeValue = luckScore.GaugeValue;
				int gaugeMaxValue = luckScore.GaugeMaxValue;
				int gaugeValue2;
				if (gaugeValue + gaugePoint < gaugeMaxValue)
				{
					gaugeValue2 = gaugeValue + gaugePoint;
				}
				else
				{
					int num = luckScore.LotCount;
					int num2 = gaugeValue + gaugePoint;
					while (num2 - gaugeMaxValue >= gaugeMaxValue)
					{
						num2 -= gaugeMaxValue;
						num++;
					}
					luckScore._lotCount = num + 1;
					gaugeValue2 = num2 - gaugeMaxValue;
				}
				luckScore._gaugeValue = gaugeValue2;
			}
			_gekisouFrameResult.LuckEvent.AddLuckGaugeByPercent(gaugePoint);
		}

		public int GetCurrentGaugeMax()
		{
			return GetCurrentPlayingRangeState()?.LuckScore.GaugeMaxValue ?? _luckGaugeMax;
		}

		private int GetCurrentPlayingRangeIndex()
		{
			List<int> currentPlayingRangeIndexList = _currentPlayingRangeIndexList;
			int count = currentPlayingRangeIndexList.Count;
			if (count != 0)
			{
				return currentPlayingRangeIndexList[count + -1];
			}
			return -1;
		}

		private GekisouRangeState GetCurrentPlayingRangeState()
		{
			int currentPlayingRangeIndex = GetCurrentPlayingRangeIndex();
			if ((uint)currentPlayingRangeIndex >> 31 << 31 == 0)
			{
				return _gekisouRangeStateList[currentPlayingRangeIndex];
			}
			return null;
		}

		public bool TryGetActiveComboInRange(int timeMs, out int comboInRange)
		{
			GekisouRangeState[] gekisouRangeStateList = _gekisouRangeStateList;
			int num = 0;
			long num2 = 0L;
			int num3;
			int num4;
			while (true)
			{
				num3 = gekisouRangeStateList.Length;
				if (num < num3)
				{
					IReadOnlyGekisouRange gekisouRange = gekisouRangeStateList[(nint)num2].GekisouRange;
					if (gekisouRange.GekisouMissionType == GekisouMissionType.Combo && gekisouRange.StartPosition.TimeMs <= timeMs && gekisouRange.EndPosition.TimeMs >= timeMs)
					{
						num4 = GetTimingComboInRange(num, timeMs);
						break;
					}
					gekisouRangeStateList = _gekisouRangeStateList;
					num2 = (uint)(num + 1);
					num++;
					continue;
				}
				num4 = 0;
				break;
			}
			comboInRange = num4;
			return num < num3;
		}

		private int GetTimingComboInRange(int rangeIndex, int timeMs)
		{
			List<JudgementHistoryEntry>[] judgementHistoryPerRange = _judgementHistoryPerRange;
			if ((uint)rangeIndex >= (uint)judgementHistoryPerRange.Length)
			{
				throw new IndexOutOfRangeException();
			}
			List<int>[] comboSnapshotPerRange = _comboSnapshotPerRange;
			if ((uint)rangeIndex >= (uint)comboSnapshotPerRange.Length)
			{
				throw new IndexOutOfRangeException();
			}
			List<JudgementHistoryEntry> list = judgementHistoryPerRange[rangeIndex];
			List<int> list2 = comboSnapshotPerRange[rangeIndex];
			int validParallelCount = GetValidParallelCount(list, list2);
			if (validParallelCount != 0)
			{
				int scoreFrame = GetScoreFrame(timeMs);
				if (scoreFrame * 40 + -40 < list[0].TimeMs)
				{
					return 0;
				}
				return list2[FindLastJudgementIndexAtOrBefore(list, validParallelCount, scoreFrame * 40 + -40)];
			}
			return 0;
		}

		private static int GetValidParallelCount(List<JudgementHistoryEntry> history, List<int> snapshot)
		{
			int count = history.Count;
			int count2 = snapshot.Count;
			return (count >= count2) ? count2 : count;
		}

		private static int FindLastJudgementIndexAtOrBefore(List<JudgementHistoryEntry> history, int count, int maxIncludedMs)
		{
			if (count + -1 >= 1)
			{
				int num = 0;
				int num2 = count + -1;
				int num3;
				JudgementHistoryEntry judgementHistoryEntry;
				while (true)
				{
					num3 = num + ((int)((uint)((num2 - num + 1 >= 0) ? (num2 - num + 1) : (num2 - num + 2)) >> 1 << 1) >> 1);
					int num4 = num3 + -1;
					judgementHistoryEntry = history[num3];
					if (((judgementHistoryEntry.TimeMs <= maxIncludedMs) ? num3 : num) >= ((judgementHistoryEntry.TimeMs <= maxIncludedMs) ? num2 : num4))
					{
						break;
					}
					int num5 = ((judgementHistoryEntry.TimeMs <= maxIncludedMs) ? num3 : num);
					num2 = ((judgementHistoryEntry.TimeMs <= maxIncludedMs) ? num2 : num4);
					num = num5;
				}
				return (judgementHistoryEntry.TimeMs <= maxIncludedMs) ? num3 : num;
			}
			return 0;
		}

		private static int GetScoreFrame(int ms)
		{
			if (ms >= 1)
			{
				int result;
				if ((float)Math.Ceiling((float)ms / 40f) == float.PositiveInfinity)
				{
					result = int.MinValue;
				}
				else
				{
					float num = (float)Math.Ceiling((float)ms / 40f);
					result = ((num == num) ? ((!(num < 2.1474836E+09f)) ? int.MaxValue : ((num > -2.1474836E+09f) ? ((int)num) : int.MinValue)) : 0);
				}
				return result;
			}
			return 0;
		}

		public void SetupGekisouNote(int fromTimeMs, int toTimeMs)
		{
			int num = Math.Min(fromTimeMs, toTimeMs);
			int num2 = Math.Max(fromTimeMs, toTimeMs);
			ValueEnumerable<FromEnumerable<KeyValuePair<int, INote>>, KeyValuePair<int, INote>> valueEnumerable = _allNoteDictionary.AsValueEnumerable();
			ValueEnumerator<FromEnumerable<KeyValuePair<int, INote>>, KeyValuePair<int, INote>> enumerator = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable);
			using FromEnumerable<KeyValuePair<int, INote>> fromEnumerable = valueEnumerable.Enumerator;
			KeyValuePair<int, INote> current;
			while (fromEnumerable.TryGetNext(out current))
			{
				int timeMs = current.Value.MusicScorePosition.TimeMs;
				if (timeMs >= num && num2 >= timeMs)
				{
					_gekisouNoteParameterDictionary[current.Key].SetGekisou(isGekisou: true);
				}
			}
		}

		public IGekisouNoteParameter GetGekisouNoteParameter(int noteId)
		{
			return _gekisouNoteParameterDictionary[noteId];
		}

		public void UpdateRangeScore(int index, int startScore, int endScore)
		{
			GekisouRangeState gekisouRangeState = _gekisouRangeStateList[index];
			GekisouFrameResult gekisouFrameResult = _gekisouFrameResult;
			gekisouRangeState.StartTimingScore = startScore;
			gekisouRangeState.EndTimingScore = endScore;
			gekisouFrameResult.AddCurrentFrameParameterUpdateRangeIndex(index);
		}

		public int EnableComboProtect(int timeMs)
		{
			return EnableComboProtectInternal(timeMs, 0, 0);
		}

		public int EnableComboProtect(int timeMs, int effectLimitCount)
		{
			return EnableComboProtectInternal(timeMs, effectLimitCount, 0);
		}

		public int EnableComboProtect(int timeMs, int effectLimitCount, byte targetJudgementMask)
		{
			return EnableComboProtectInternal(timeMs, effectLimitCount, targetJudgementMask);
		}

		private int EnableComboProtectInternal(int timeMs, int effectLimitCount, byte targetJudgementMask)
		{
			int currentHandleId = _currentHandleId;
			_currentHandleId = currentHandleId + 1;
			if (effectLimitCount >= 1)
			{
				bool flag = _limitedComboProtectIdSet.Add(currentHandleId + 1);
				_comboProtectCommandStack.Add(new ProtectCommandEntry
				{
					TimeMs = timeMs,
					Delta = effectLimitCount + 1,
					Id = _currentHandleId,
					JudgementMask = targetJudgementMask
				});
			}
			else
			{
				_comboProtectCommandStack.Add(new ProtectCommandEntry
				{
					TimeMs = timeMs,
					Delta = 1,
					Id = currentHandleId + 1,
					JudgementMask = targetJudgementMask
				});
			}
			_countsNeedRecalculation = true;
			_fullRecalcRequired = true;
			MarkPlayingRangesAsParameterUpdated();
			return _currentHandleId;
		}

		public void DisableComboProtect(int timeMs, int id)
		{
			bool flag = _limitedComboProtectIdSet.Remove(id);
			_comboProtectCommandStack.Add(new ProtectCommandEntry
			{
				TimeMs = ((int)(((!flag) ? (-4294967296L) : (-8589934592L)) & 0xFFFFFFFFL) | timeMs),
				Delta = (int)((ulong)((!flag) ? (-4294967296L) : (-8589934592L)) >> 32),
				Id = id
			});
			_countsNeedRecalculation = true;
			_fullRecalcRequired = true;
			MarkPlayingRangesAsParameterUpdated();
		}

		private void RemoveUnlimitedProtectById(int id)
		{
			List<UnlimitedProtectState> replayUnlimitedProtects = _replayUnlimitedProtects;
			int num = 0;
			while (true)
			{
				if (num >= replayUnlimitedProtects.Count)
				{
					return;
				}
				if (replayUnlimitedProtects[num].Id == id)
				{
					break;
				}
				replayUnlimitedProtects = _replayUnlimitedProtects;
				num++;
			}
			_replayUnlimitedProtects.RemoveAt(num);
		}

		private void RemoveLimitedProtectById(int id)
		{
			List<LimitedProtectState> replayLimitedProtects = _replayLimitedProtects;
			int num = 0;
			while (true)
			{
				if (num >= replayLimitedProtects.Count)
				{
					return;
				}
				if (replayLimitedProtects[num].Id == id)
				{
					break;
				}
				replayLimitedProtects = _replayLimitedProtects;
				num++;
			}
			_replayLimitedProtects.RemoveAt(num);
		}
	}
}
