using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using ZLinq;
using ZLinq.Linq;

namespace FTLiveSimulator
{
	[Serializable]
	public class FTLiveSimulator : IDisposable
	{
		private struct PendingPressEnterClaim
		{
			public ILiveNoteJudgement JudgementNote;

			public float Left;

			public float Right;

			public int BeforeJudgeTimeMs;

			public int AfterJudgeTimeMs;

			public int OnlyUnitIndex;
		}

		private sealed class LiveSettingsInputTimingProvider : IInputTimingProvider
		{
			private readonly IReadOnlyLiveSettings _liveSettings;

			public int TimingAdjustmentMs => _liveSettings.TimingAdjustmentMs;

			public LiveSettingsInputTimingProvider(IReadOnlyLiveSettings liveSettings)
			{
				_liveSettings = liveSettings;
			}
		}

		[SerializeField]
		private MusicScorePosition _currentPosition;

		[SerializeField]
		private ComboParameter _comboParameter;

		private ComboCounter _comboCounter;

		[SerializeField]
		private NoteSimulateResult[] _noteSimulateResultArray;

		private Dictionary<int, NoteSimulateResult> _noteSimulateResultDictionary;

		private IReadOnlyDictionary<int, INoteSimulateResult> _noteSimulateResultReadOnlyDictionary;

		[SerializeField]
		private NoteLineState[] _noteLineStateArray;

		private Dictionary<int, NoteLineState> _noteLineStateDictionary;

		private IReadOnlyDictionary<int, INoteLineState> _noteLineStateReadOnlyDictionary;

		private IReadOnlyList<FeverSimulateResult> _feverSimulateResultList;

		private SimulatorStatus _simulatorStatus;

		private LiveSimulateFrameResult _simulateFrameResult;

		private FeverSimulateFrameResult _feverSimulateFrameResult;

		private NoteBeforePlayingTimeGetter _noteBeforePlayingTimeGetter;

		private IUpdaterElement[] _liveElements;

		private FeverEventUpdater[] _feverElements;

		private Dictionary<int, ILiveNoteJudgement> _judgementNoteDictionary;

		private INoteLineJudgement[] _liveNoteLineList;

		private IReadOnlyDictionary<NoteJudgementType, IJudgementTimingParameter> _judgementTimingDictionary;

		private IJudgementAreaOffsetProvider _offsetProvider;

		private List<ILiveNoteJudgement>[] _judgementListCache;

		private bool[] _isClaimOnlySlotCache;

		private List<ILiveNoteJudgement>[] _syncJudgementCandidateCache;

		private ILiveNoteJudgement[] _claimOnlyCandidateCache;

		private readonly List<PendingPressEnterClaim> _pendingPressEnterClaimCache = new List<PendingPressEnterClaim>(8);

		private float?[] _syncInputLaneCache;

		private IReadOnlyLiveSettings _liveSettings;

		private IInputTimingProvider _inputTimingProvider;

		private INoteJudgementConverter _noteJudgementConverter = new NoteJudgementConverterDefault();

		private int _doneNoteCount;

		private int _totalNoteCount;

		private bool[] _noteIsDoneArray;

		private Dictionary<int, int> _noteIdToArrayIndex;

		private INoteJudgementDiffMsConverter _noteJudgementDiffMsConverter = new NoteJudgementDiffMsConverterDefault();

		private readonly Dictionary<int, int> _latchedAutoTimingDiffMs = new Dictionary<int, int>();

		private int _laneCount;

		private float _prevFrameBPM;

		private IReadOnlyMusicScore _musicScore { get; set; }

		public IReadOnlySimulatorStatus Status => _simulatorStatus;

		public ILiveSimulateFrameResult SimulateFrameResult => _simulateFrameResult;

		public IReadOnlyDictionary<int, INote> AllNoteDictionary { get; private set; }

		public IComboGetter ComboGetter => _comboCounter;

		public int NoteBeforePlayingTimeMsOffset => _noteBeforePlayingTimeGetter.NoteBeforePlayingTimeMsOffset;

		public void Initialize(IReadOnlyMusicScore musicScore, IReadOnlyLiveSettings liveSettings, IReadOnlyDictionary<NoteJudgementType, IJudgementTimingParameter> judgementTimingDictionary, IJudgementAreaOffsetProvider offsetProvider)
		{
			_liveSettings = liveSettings;
			_inputTimingProvider = new LiveSettingsInputTimingProvider(liveSettings);
			_musicScore = musicScore;
			int num = (_laneCount = musicScore.LaneCount);
			_judgementListCache = new List<ILiveNoteJudgement>[num];
			if (num >= 1)
			{
				long num2 = 0L;
				while (true)
				{
					List<ILiveNoteJudgement>[] judgementListCache = _judgementListCache;
					List<ILiveNoteJudgement> list = new List<ILiveNoteJudgement>(8);
					if (judgementListCache == null)
					{
						throw new NullReferenceException();
					}
					if (list != null)
					{
						object obj = list;
						if (((!judgementListCache.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
						{
							throw new ArrayTypeMismatchException();
						}
					}
					judgementListCache[(nint)num2] = list;
					if ((uint)num == num2 + 1L)
					{
						break;
					}
					num2++;
				}
			}
			_isClaimOnlySlotCache = new bool[num];
			_syncJudgementCandidateCache = new List<ILiveNoteJudgement>[num];
			if (num >= 1)
			{
				long num3 = 0L;
				while (true)
				{
					List<ILiveNoteJudgement>[] syncJudgementCandidateCache = _syncJudgementCandidateCache;
					List<ILiveNoteJudgement> list2 = new List<ILiveNoteJudgement>(4);
					if (syncJudgementCandidateCache == null)
					{
						throw new NullReferenceException();
					}
					if (list2 != null)
					{
						object obj2 = list2;
						if (((!syncJudgementCandidateCache.GetType().GetElementType().IsInstanceOfType(obj2)) ? null : obj2) == null)
						{
							throw new ArrayTypeMismatchException();
						}
					}
					syncJudgementCandidateCache[(nint)num3] = list2;
					if ((uint)num == num3 + 1L)
					{
						break;
					}
					num3++;
				}
			}
			_claimOnlyCandidateCache = new ILiveNoteJudgement[num];
			_syncInputLaneCache = new float?[num];
			Dictionary<int, INote> dictionary = _musicScore.NoteDictionary.ToDictionary((KeyValuePair<int, INote> _) => _.Key, (KeyValuePair<int, INote> _) => _.Value);
			IReadOnlyDictionary<int, INoteLine> noteLineDictionary = _musicScore.NoteLineDictionary;
			AllNoteDictionary = dictionary;
			_noteBeforePlayingTimeGetter = new NoteBeforePlayingTimeGetter(liveSettings.NoteSettings);
			_simulateFrameResult = new LiveSimulateFrameResult(dictionary, noteLineDictionary);
			InitializeStatus();
			_feverSimulateFrameResult = new FeverSimulateFrameResult(_simulatorStatus);
			_judgementTimingDictionary = judgementTimingDictionary;
			_offsetProvider = offsetProvider;
			_latchedAutoTimingDiffMs.Clear();
			SetupLiveElements(musicScore, judgementTimingDictionary, offsetProvider, _inputTimingProvider);
		}

		public void ResetFrameResult()
		{
			_simulateFrameResult.ClearFrameParameter();
		}

		public IFeverSimulateFrameResult FeverUpdate(int timeMs)
		{
			_feverSimulateFrameResult.Clear();
			FeverSimulateFrameResult feverSimulateFrameResult = _feverSimulateFrameResult;
			FeverEventUpdater[] feverElements = _feverElements;
			feverSimulateFrameResult.CurrentTimeMs = timeMs;
			Span<FeverEventUpdater> span = feverElements.AsSpan();
			if (span.Length >= 1)
			{
				int num = span.Length;
				int num2 = 0;
				while (true)
				{
					span[num2].Update(timeMs);
					if (num == 1)
					{
						break;
					}
					num2++;
					num += -1;
				}
				return _feverSimulateFrameResult;
			}
			return _feverSimulateFrameResult;
		}

		public ILiveSimulateFrameResult Update(ILiveSimulateInput input, int timeMs)
		{
			int timeMs2 = _musicScore.LastTimingNotePosition.TimeMs;
			IReadOnlyMusicScore readOnlyMusicScore = _musicScore;
			LiveSimulateFrameResult simulateFrameResult;
			if (timeMs2 + 2000 < timeMs)
			{
				IReadOnlyMusicScorePosition musicScorePositionFromTimeMs = readOnlyMusicScore.GetMusicScorePositionFromTimeMs(timeMs);
				((MusicScorePosition)_simulateFrameResult.SimulatePosition).Copy(musicScorePositionFromTimeMs);
				simulateFrameResult = _simulateFrameResult;
			}
			else
			{
				IReadOnlyMusicScorePosition musicScorePositionFromTimeMs2 = readOnlyMusicScore.GetMusicScorePositionFromTimeMs(timeMs);
				_currentPosition.Copy(musicScorePositionFromTimeMs2);
				((MusicScorePosition)_simulateFrameResult.SimulatePosition).Copy(musicScorePositionFromTimeMs2);
				_simulateFrameResult.SetLaneInput(input);
				float bPM = _musicScore.GetBPM(musicScorePositionFromTimeMs2.TimeMs);
				LiveSimulateFrameResult simulateFrameResult2 = _simulateFrameResult;
				float prevFrameBPM = _prevFrameBPM;
				float num = ((!(Math.Abs(bPM) > Math.Abs(prevFrameBPM))) ? Math.Abs(prevFrameBPM) : Math.Abs(bPM)) * 1E-06f;
				simulateFrameResult2.CurrentBPM = bPM;
				LiveSimulateFrameResult simulateFrameResult3 = _simulateFrameResult;
				float epsilon = Mathf.Epsilon;
				simulateFrameResult2.IsChangeBPM = !(Math.Abs(prevFrameBPM - bPM) < ((!(num > epsilon * 8f)) ? (epsilon * 8f) : num));
				float currentBPM = simulateFrameResult3.CurrentBPM;
				IUpdaterElement[] liveElements = _liveElements;
				_prevFrameBPM = currentBPM;
				Span<IUpdaterElement> span = liveElements.AsSpan();
				if (span.Length >= 1)
				{
					long num2 = 0L;
					while (true)
					{
						span[(int)num2].Update(musicScorePositionFromTimeMs2, input);
						if (num2 + 1L == (uint)span.Length)
						{
							break;
						}
						num2++;
					}
				}
				JudgementNearPositionNote(input, musicScorePositionFromTimeMs2);
				Span<INoteLineJudgement> span2 = _liveNoteLineList.AsSpan();
				if (span2.Length >= 1)
				{
					long num3 = 0L;
					while (true)
					{
						span2[(int)num3].UpdateJudgement(_simulateFrameResult, input, musicScorePositionFromTimeMs2);
						if (num3 + 1L == (uint)span2.Length)
						{
							break;
						}
						num3++;
					}
				}
				int timeMs3 = musicScorePositionFromTimeMs2.TimeMs;
				ComboParameter comboParameter = _comboParameter;
				bool finishedAllNoteUpdate = _simulatorStatus.FinishedAllNoteUpdate;
				ComboCounter comboCounter = _comboCounter;
				int currentCombo = comboParameter.CurrentCombo;
				comboParameter.UpdateFromCounter(comboCounter, finishedAllNoteUpdate ? int.MaxValue : timeMs3);
				ComboParameter comboParameter2 = _comboParameter;
				simulateFrameResult = _simulateFrameResult;
				if (simulateFrameResult == null)
				{
					throw new NullReferenceException();
				}
				bool isAllPerfect = comboParameter2.IsAllPerfect;
				bool isFullCombo = comboParameter2.IsFullCombo;
				simulateFrameResult.IsAllPerfect = isAllPerfect;
				simulateFrameResult.IsFullCombo = isFullCombo;
				int currentCombo2 = comboParameter2.CurrentCombo;
				if (currentCombo2 - currentCombo >= 1)
				{
					if (!simulateFrameResult.IsUpdatedCombo)
					{
						simulateFrameResult.IsUpdatedCombo = true;
					}
					simulateFrameResult.CurrentFrameAddCombo += currentCombo2 - currentCombo;
				}
			}
			return simulateFrameResult;
		}

		public void Dispose()
		{
		}

		public void ForceJudgement(int noteId, NoteSimulateJudgement judgement)
		{
			NoteSimulateResult noteSimulateResult = _noteSimulateResultDictionary[noteId];
			MusicScorePosition currentPosition = _currentPosition;
			NoteSimulateJudgementResult noteSimulateJudgementResult = (NoteSimulateJudgementResult)noteSimulateResult.JudgementResult;
			noteSimulateResult.SetState(NoteSimulateState.Done);
			noteSimulateJudgementResult.SetInfo(NoteJudgementType.None, judgement, currentPosition.TimeMs, NoteSimulateJudgementTiming.Force);
			INote note = noteSimulateResult.Note;
			OnUpdateNote(note);
			OnUpdateNoteState(note);
			OnNoteJudgement(note);
		}

		public void SetNoteJudgementConverter(INoteJudgementConverter converter)
		{
			_noteJudgementConverter = converter;
		}

		public void UpdateEffectiveTimingForAllNotes(IReadOnlyDictionary<NoteJudgementType, IJudgementTimingParameter> dict)
		{
			_judgementTimingDictionary = dict;
			foreach (ILiveNoteJudgement value in _judgementNoteDictionary.Values)
			{
				value.SetEffectiveTimingDictionary(dict);
			}
		}

		public void ResetNoteResultFromTime(int fromMs, int toMs)
		{
			_latchedAutoTimingDiffMs.Clear();
			int num = Math.Min(fromMs, toMs);
			int num2 = Math.Max(fromMs, toMs);
			Span<NoteSimulateResult> span = _noteSimulateResultArray.AsSpan();
			if (span.Length >= 1)
			{
				long num3 = 0L;
				while (true)
				{
					NoteSimulateResult noteSimulateResult = span[(int)num3];
					int timeMs = noteSimulateResult.Note.MusicScorePosition.TimeMs;
					if (timeMs >= num && num2 >= timeMs)
					{
						noteSimulateResult.Reset();
						OnUpdateNote(noteSimulateResult.Note);
						OnUpdateNoteState(noteSimulateResult.Note);
					}
					if (num3 + 1L == (uint)span.Length)
					{
						break;
					}
					num3++;
				}
			}
			Span<NoteLineState> span2 = _noteLineStateArray.AsSpan();
			if (span2.Length < 1)
			{
				return;
			}
			long num4 = 0L;
			while (true)
			{
				IReadOnlyMusicScore readOnlyMusicScore = _musicScore;
				if (readOnlyMusicScore == null)
				{
					throw new NullReferenceException();
				}
				NoteLineState noteLineState = span2[(int)num4];
				INoteLine noteLine = readOnlyMusicScore.NoteLineDictionary[noteLineState.LineId];
				if (noteLine.StartNote.MusicScorePosition.TimeMs >= num || num2 >= noteLine.EndPosition.TimeMs)
				{
					noteLineState.State = NoteLineSimulateState.Wait;
					noteLineState.Enabled = false;
					noteLineState.Missed = false;
					OnUpdateNoteLine(noteLine);
					OnUpdateNoteLineState(noteLine);
					ValueEnumerable<FromEnumerable<INote>, INote> valueEnumerable = noteLine.ViewNoteSortedList.AsValueEnumerable();
					ValueEnumerator<FromEnumerable<INote>, INote> enumerator = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable);
					using FromEnumerable<INote> fromEnumerable = valueEnumerable.Enumerator;
					INote current;
					while (fromEnumerable.TryGetNext(out current))
					{
						_noteSimulateResultDictionary[current.Id].Reset();
						OnUpdateNote(current);
						OnUpdateNoteState(current);
					}
				}
				if (num4 + 1L == (uint)span2.Length)
				{
					break;
				}
				num4++;
			}
		}

		private void InitializeStatus()
		{
			_currentPosition = new MusicScorePosition();
			_comboParameter = new ComboParameter();
			_comboCounter = new ComboCounter(_musicScore.NoteDictionary.Count);
			SetupNoteSimulateResultDictionary(_musicScore.NoteDictionary, _musicScore.NoteLineDictionary);
			_noteSimulateResultReadOnlyDictionary = ((IEnumerable<KeyValuePair<int, NoteSimulateResult>>)_noteSimulateResultDictionary).ToDictionary((Func<KeyValuePair<int, NoteSimulateResult>, int>)((KeyValuePair<int, NoteSimulateResult> p) => p.Key), (Func<KeyValuePair<int, NoteSimulateResult>, INoteSimulateResult>)((KeyValuePair<int, NoteSimulateResult> p) => p.Value));
			_noteSimulateResultArray = _noteSimulateResultDictionary.Values.ToArray();
			int num = _noteSimulateResultArray.Length;
			_doneNoteCount = 0;
			_totalNoteCount = num;
			_noteIsDoneArray = new bool[num];
			_noteIdToArrayIndex = new Dictionary<int, int>(_totalNoteCount);
			if (_totalNoteCount >= 1)
			{
				long num2 = 0L;
				int num3 = 0;
				while (true)
				{
					NoteSimulateResult noteSimulateResult = _noteSimulateResultArray[(nint)num2];
					_noteIdToArrayIndex[noteSimulateResult.NoteId] = num3;
					if (num3 + 1 >= _totalNoteCount)
					{
						break;
					}
					num2++;
					num3++;
				}
			}
			_noteLineStateReadOnlyDictionary = ((IEnumerable<KeyValuePair<int, NoteLineState>>)_noteLineStateDictionary).ToDictionary((Func<KeyValuePair<int, NoteLineState>, int>)((KeyValuePair<int, NoteLineState> p) => p.Key), (Func<KeyValuePair<int, NoteLineState>, INoteLineState>)((KeyValuePair<int, NoteLineState> p) => p.Value));
			_noteLineStateArray = _noteLineStateDictionary.Values.ToArray();
			FeverSimulateResult[] array = new FeverSimulateResult[_musicScore.FeverList.Count];
			ValueEnumerable<FromEnumerable<IFever>, IFever> valueEnumerable = _musicScore.FeverList.AsValueEnumerable();
			ValueEnumerator<FromEnumerable<IFever>, IFever> enumerator = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable);
			using (FromEnumerable<IFever> fromEnumerable = valueEnumerable.Enumerator)
			{
				IFever current;
				while (fromEnumerable.TryGetNext(out current))
				{
					FeverSimulateResult feverSimulateResult = new FeverSimulateResult(current.Index, FeverState.Wait, current);
					int index = current.Index;
					if (array == null)
					{
						throw new NullReferenceException();
					}
					if (feverSimulateResult != null && !(feverSimulateResult is FeverSimulateResult))
					{
						throw new ArrayTypeMismatchException();
					}
					array[index] = feverSimulateResult;
				}
			}
			_feverSimulateResultList = array;
			_simulatorStatus = new SimulatorStatus(_musicScore, noteSimulateResultDictionary: _noteSimulateResultReadOnlyDictionary, currentPosition: _currentPosition, comboParameter: _comboParameter, noteLineStateDictionary: _noteLineStateReadOnlyDictionary, feverSimulateResultList: array);
		}

		private void SetupNoteSimulateResultDictionary(IReadOnlyDictionary<int, INote> noteDictionary, IReadOnlyDictionary<int, INoteLine> noteLineDictionary)
		{
			int count = noteDictionary.Count;
			Dictionary<int, NoteSimulateResult> noteSimulateResultDictionary = _noteSimulateResultDictionary;
			if (noteSimulateResultDictionary == null)
			{
				_noteSimulateResultDictionary = new Dictionary<int, NoteSimulateResult>(count);
				noteSimulateResultDictionary = _noteSimulateResultDictionary;
			}
			noteSimulateResultDictionary.Clear();
			int num = _noteSimulateResultDictionary.EnsureCapacity(count);
			Dictionary<int, Dictionary<int, INoteSimulateResult>> dictionary = new Dictionary<int, Dictionary<int, INoteSimulateResult>>();
			ValueEnumerable<FromEnumerable<KeyValuePair<int, INote>>, KeyValuePair<int, INote>> valueEnumerable = noteDictionary.AsValueEnumerable();
			ValueEnumerator<FromEnumerable<KeyValuePair<int, INote>>, KeyValuePair<int, INote>> enumerator = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable);
			using (FromEnumerable<KeyValuePair<int, INote>> fromEnumerable = valueEnumerable.Enumerator)
			{
				KeyValuePair<int, INote> current;
				while (fromEnumerable.TryGetNext(out current))
				{
					NoteSimulateResult value = new NoteSimulateResult(current.Value);
					_noteSimulateResultDictionary.Add(current.Key, value);
					ValueEnumerable<FromEnumerable<int>, int> valueEnumerable2 = current.Value.LineIdList.AsValueEnumerable();
					ValueEnumerator<FromEnumerable<int>, int> enumerator2 = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable2);
					using FromEnumerable<int> fromEnumerable2 = valueEnumerable2.Enumerator;
					int current2;
					while (fromEnumerable2.TryGetNext(out current2))
					{
						if (!dictionary.ContainsKey(current2))
						{
							dictionary.Add(key: current2, value: new Dictionary<int, INoteSimulateResult>());
						}
						bool flag = dictionary[current2].TryAdd(current.Key, value);
					}
				}
			}
			int count2 = noteLineDictionary.Count;
			Dictionary<int, NoteLineState> noteLineStateDictionary = _noteLineStateDictionary;
			if (noteLineStateDictionary == null)
			{
				_noteLineStateDictionary = new Dictionary<int, NoteLineState>(count2);
				noteLineStateDictionary = _noteLineStateDictionary;
			}
			noteLineStateDictionary.Clear();
			int num2 = _noteLineStateDictionary.EnsureCapacity(count2);
			ValueEnumerable<FromEnumerable<KeyValuePair<int, INoteLine>>, KeyValuePair<int, INoteLine>> valueEnumerable3 = noteLineDictionary.AsValueEnumerable();
			ValueEnumerator<FromEnumerable<KeyValuePair<int, INoteLine>>, KeyValuePair<int, INoteLine>> enumerator3 = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable3);
			using FromEnumerable<KeyValuePair<int, INoteLine>> fromEnumerable3 = valueEnumerable3.Enumerator;
			KeyValuePair<int, INoteLine> current3;
			while (fromEnumerable3.TryGetNext(out current3))
			{
				NoteLineState value2 = new NoteLineState(dictionary: dictionary[current3.Key], line: current3.Value);
				_noteLineStateDictionary.Add(current3.Key, value2);
			}
		}

		private void SetupLiveElements(IReadOnlyMusicScore readOnlyMusicScore, IReadOnlyDictionary<NoteJudgementType, IJudgementTimingParameter> judgementTimingDictionary, IJudgementAreaOffsetProvider offsetProvider, IInputTimingProvider inputTimingProvider)
		{
			IReadOnlyDictionary<int, INote> noteDictionary = readOnlyMusicScore.NoteDictionary;
			IReadOnlyDictionary<int, INoteLine> noteLineDictionary = readOnlyMusicScore.NoteLineDictionary;
			int count = noteDictionary.Count;
			int count2 = noteLineDictionary.Count;
			_judgementNoteDictionary = new Dictionary<int, ILiveNoteJudgement>(count);
			_liveNoteLineList = new INoteLineJudgement[count2];
			List<IUpdaterElement> list = new List<IUpdaterElement>(count2 + count);
			ValueEnumerable<FromEnumerable<KeyValuePair<int, INote>>, KeyValuePair<int, INote>> valueEnumerable = noteDictionary.AsValueEnumerable();
			ValueEnumerator<FromEnumerable<KeyValuePair<int, INote>>, KeyValuePair<int, INote>> enumerator = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable);
			using (FromEnumerable<KeyValuePair<int, INote>> fromEnumerable = valueEnumerable.Enumerator)
			{
				KeyValuePair<int, INote> current;
				while (fromEnumerable.TryGetNext(out current))
				{
					UpdaterBase updaterBase = NoteUpdaterFactory.Create(noteSimulateResult: _noteSimulateResultDictionary[current.Value.Id], noteBeforePlayingTimeGetter: _noteBeforePlayingTimeGetter, note: current.Value, judgementParameterDictionary: judgementTimingDictionary, offsetProvider: offsetProvider, inputTimingProvider: inputTimingProvider);
					BindNoteEvent(updaterBase);
					_judgementNoteDictionary[current.Value.Id] = updaterBase;
					list.Add(updaterBase);
				}
			}
			using (IEnumerator<KeyValuePair<int, INoteLine>> enumerator2 = noteLineDictionary.GetEnumerator())
			{
				long num = 0L;
				int num2 = 0;
				while (enumerator2.MoveNext())
				{
					enumerator2.Current.Deconstruct(out var _, out var value);
					NoteLineUpdater noteLineUpdater = new NoteLineUpdater(noteLineState: _noteLineStateDictionary[value.LineId], noteBeforePlayingTimeGetter: _noteBeforePlayingTimeGetter, startNoteSimulateResult: _noteSimulateResultDictionary[value.StartNote.Id], noteLineStateDictionary: _noteLineStateReadOnlyDictionary, noteLine: value);
					BindNoteLineEvent(noteLineUpdater);
					list.Add(noteLineUpdater);
					INoteLineJudgement[] liveNoteLineList = _liveNoteLineList;
					if (liveNoteLineList == null)
					{
						throw new NullReferenceException();
					}
					if (noteLineUpdater != null)
					{
						object obj = noteLineUpdater;
						if (((!liveNoteLineList.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
						{
							throw new ArrayTypeMismatchException();
						}
					}
					liveNoteLineList[(nint)num] = noteLineUpdater;
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			list.AddRange(readOnlyMusicScore.SkillEventList.Select((SkillEvent skillEvent) => new SkillEventUpdater(skillEvent, OnExecuteSkill)));
			_liveElements = list.OrderByDescending((IUpdaterElement e) => e.UpdatePriority).ToArray();
			IReadOnlyList<IFever> feverList = readOnlyMusicScore.FeverList;
			_feverElements = new FeverEventUpdater[feverList.Count];
			int count3 = feverList.Count;
			if (count3 < 1)
			{
				return;
			}
			int num3 = 0;
			long num4 = 0L;
			while (true)
			{
				IFever fever = feverList[num3];
				FeverEventUpdater[] feverElements = _feverElements;
				FeverEventUpdater feverEventUpdater = new FeverEventUpdater(fever, _feverSimulateResultList[fever.Index], OnExecuteFeverState);
				if (feverElements == null)
				{
					throw new NullReferenceException();
				}
				if (feverEventUpdater != null)
				{
					object obj2 = feverEventUpdater;
					if (((!feverElements.GetType().GetElementType().IsInstanceOfType(obj2)) ? null : obj2) == null)
					{
						throw new ArrayTypeMismatchException();
					}
				}
				feverElements[(nint)num4] = feverEventUpdater;
				if (num4 + 1L == (uint)count3)
				{
					break;
				}
				num3++;
				num4++;
			}
		}

		private void JudgementNearPositionNote(ILiveSimulateInput input, IReadOnlyMusicScorePosition currentFrameMusicScorePosition)
		{
			float? num9 = default;
			float?[] syncInputLaneCache = default;
			List<ILiveNoteJudgement> list = default;
			int timeMs = currentFrameMusicScorePosition.TimeMs;
			ILiveSimulateAutoInput autoInput = input.AutoInput;
			bool isAutoJudgement = autoInput.IsAutoJudgement;
			bool isAutoOverrideJudgementDiffTimeMs = autoInput.IsAutoOverrideJudgementDiffTimeMs;
			ClearAsyncJudgementCache();
			ReadOnlySpan<int> currentFrameUpdateNoteIdList = _simulateFrameResult.CurrentFrameUpdateNoteIdList;
			List<PendingPressEnterClaim>.Enumerator enumerator;
			if (currentFrameUpdateNoteIdList.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				long num3 = 0L;
				while (true)
				{
					int num4 = currentFrameUpdateNoteIdList[(int)num];
					if ((uint)num4 >> 31 << 31 != 0)
					{
						enumerator = _pendingPressEnterClaimCache.GetEnumerator();
						break;
					}
					ILiveNoteJudgement liveNoteJudgement = _judgementNoteDictionary[num4];
					INote note = liveNoteJudgement.Note;
					int timeMs2 = note.MusicScorePosition.TimeMs;
					NoteJudgementType noteJudgementType = liveNoteJudgement.NoteJudgementType;
					int judgementTimingBeforeTimeMs = GetJudgementTimingBeforeTimeMs(noteJudgementType);
					int judgementTimingAfterTimeMs = GetJudgementTimingAfterTimeMs(noteJudgementType);
					NoteOperateType noteOperateType;
					LiveSimulateInputUnit liveSimulateInputUnit;
					if (judgementTimingBeforeTimeMs >= timeMs2 - timeMs)
					{
						NoteSimulateResult noteSimulateResult = _noteSimulateResultDictionary[num4];
						if (noteSimulateResult == null)
						{
							throw new NullReferenceException();
						}
						if (timeMs2 - timeMs >= 0 - judgementTimingAfterTimeMs || noteSimulateResult.State != NoteSimulateState.Done)
						{
							Vector2 judgementAreaOffset = _offsetProvider.GetJudgementAreaOffset(note.JudgementAreaOffsetType, note.Width);
							int laneCount = _laneCount;
							float laneStartFloat = note.LaneStartFloat;
							float laneEndFloat = note.LaneEndFloat;
							noteOperateType = note.NoteOperateType;
							int num5;
							bool flag;
							if (!isAutoJudgement && liveNoteJudgement.NeedsPressEnterClaim)
							{
								List<PendingPressEnterClaim> pendingPressEnterClaimCache = _pendingPressEnterClaimCache;
								num5 = pendingPressEnterClaimCache.Count;
								pendingPressEnterClaimCache.Add(new PendingPressEnterClaim
								{
									JudgementNote = liveNoteJudgement,
									Left = laneStartFloat - judgementAreaOffset.x * ((float)laneCount / 24f) + -0.5f,
									Right = judgementAreaOffset.x * ((float)laneCount / 24f) + laneEndFloat + 0.5f,
									BeforeJudgeTimeMs = judgementTimingBeforeTimeMs,
									AfterJudgeTimeMs = 0 - judgementTimingAfterTimeMs,
									OnlyUnitIndex = -1
								});
								flag = (uint)num5 >> 31 != 0;
							}
							else
							{
								flag = true;
								num5 = -1;
							}
							(float, float) noteBodyLaneRange = GetNoteBodyLaneRange(note);
							LiveUseSimulateInputUnitPair useSimulateInputUnitPair = input.GetUseSimulateInputUnitPair(noteOperateType, note.Direction, laneStartFloat - judgementAreaOffset.x * ((float)_laneCount / 24f) + -0.5f, judgementAreaOffset.x * ((float)_laneCount / 24f) + laneEndFloat + 0.5f, noteBodyLaneRange.Item1, noteBodyLaneRange.Item2);
							liveSimulateInputUnit = useSimulateInputUnitPair?.InputUnit;
							if (liveSimulateInputUnit != null || isAutoJudgement)
							{
								int autoTimingDiffMs = GetAutoTimingDiffMs(num4, noteJudgementType, autoInput, isAutoOverrideJudgementDiffTimeMs);
								int num6 = _inputTimingProvider?.TimingAdjustmentMs ?? 0;
								int num7;
								if (isAutoJudgement)
								{
									if (timeMs < num6 + (autoTimingDiffMs + timeMs2))
									{
										goto IL_09ad;
									}
									num7 = autoTimingDiffMs + timeMs2;
								}
								else
								{
									num7 = input.GetMusicScoreTimeMs(liveSimulateInputUnit.InputTimeMs);
								}
								if (judgementTimingBeforeTimeMs >= timeMs2 - num7 && timeMs2 - num7 >= 0 - judgementTimingAfterTimeMs)
								{
									bool flag2 = liveNoteJudgement.IsJudgement(flickInputUnit: useSimulateInputUnitPair?.FlickInputUnit, frameResult: _simulateFrameResult, targetInputUnit: liveSimulateInputUnit, inputMusicTimeMs: num7, autoInput: autoInput);
									if (!flag)
									{
										if (flag2)
										{
											_pendingPressEnterClaimCache.RemoveAt(num5);
											goto IL_07a4;
										}
										if (!liveNoteJudgement.NeedsPressEnterClaim)
										{
											List<PendingPressEnterClaim> pendingPressEnterClaimCache2 = _pendingPressEnterClaimCache;
											PendingPressEnterClaim pendingPressEnterClaim = pendingPressEnterClaimCache2[num5];
											int unitIndex = liveSimulateInputUnit.UnitIndex;
											pendingPressEnterClaimCache2[num5] = new PendingPressEnterClaim
											{
												JudgementNote = pendingPressEnterClaim.JudgementNote,
												Left = pendingPressEnterClaim.Left,
												Right = pendingPressEnterClaim.Right,
												BeforeJudgeTimeMs = pendingPressEnterClaim.BeforeJudgeTimeMs,
												AfterJudgeTimeMs = pendingPressEnterClaim.AfterJudgeTimeMs,
												OnlyUnitIndex = unitIndex
											};
										}
									}
									if (flag2)
									{
										goto IL_07a4;
									}
								}
							}
						}
					}
					goto IL_09ad;
					IL_097d:
					list.Add(liveNoteJudgement);
					num2++;
					goto IL_09ad;
					IL_0949:
					syncInputLaneCache[(nint)num3] = num9;
					list = _syncJudgementCandidateCache[(nint)num3];
					goto IL_097d;
					IL_09ad:
					if (num + 1L != (uint)currentFrameUpdateNoteIdList.Length)
					{
						num++;
						num3 = (uint)num2;
						continue;
					}
					enumerator = _pendingPressEnterClaimCache.GetEnumerator();
					break;
					IL_07a4:
					long num8;
					int num10;
					if (isAutoJudgement)
					{
						if (NoteOperateTypeUtility.CanAsyncJudgement(noteOperateType))
						{
							num8 = (uint)num2;
							list = _judgementListCache[(nint)num8];
							goto IL_097d;
						}
						syncInputLaneCache = _syncInputLaneCache;
						if (liveSimulateInputUnit == null)
						{
							num9 = null;
							goto IL_0949;
						}
						num10 = num2;
					}
					else
					{
						num10 = liveSimulateInputUnit.UnitIndex;
						if (NoteOperateTypeUtility.CanAsyncJudgement(noteOperateType))
						{
							num8 = (uint)num10;
							list = _judgementListCache[(nint)num8];
							goto IL_097d;
						}
						syncInputLaneCache = _syncInputLaneCache;
					}
					if (liveSimulateInputUnit.InputState == InputState.PressEnter)
					{
						float lane = liveSimulateInputUnit.Lane;
						num9 = null;
						num9 = lane;
					}
					else
					{
						num9 = null;
					}
					num3 = (uint)num10;
					goto IL_0949;
				}
			}
			else
			{
				enumerator = _pendingPressEnterClaimCache.GetEnumerator();
			}
			try
			{
				while (enumerator.MoveNext())
				{
					ClaimPressEnterInputs(input, enumerator.Current);
				}
			}
			finally
			{
				enumerator.Dispose();
			}
			List<ILiveNoteJudgement>[] judgementListCache = _judgementListCache;
			for (int num11 = 0; num11 < judgementListCache.Length; num11++)
			{
				ResolveSyncJudgementSlot(num11);
				judgementListCache = _judgementListCache;
			}
			LiveSimulateInputUnit[] inputStateArray = input.InputStateArray;
			if (inputStateArray == null)
			{
				throw new NullReferenceException();
			}
			if (_laneCount < 1)
			{
				return;
			}
			int num12 = inputStateArray.Length;
			if (num12 < 1)
			{
				return;
			}
			long num13 = 0L;
			int num14 = 0;
			while (true)
			{
				List<ILiveNoteJudgement> list2 = _judgementListCache[(nint)num13];
				LiveSimulateInputUnit[] inputStateArray2 = input.InputStateArray;
				if ((uint)num13 >= (uint)inputStateArray2.Length)
				{
					throw new IndexOutOfRangeException();
				}
				if (isAutoJudgement || inputStateArray2[(nint)num13].InputState != InputState.None)
				{
					int count = list2.Count;
					if (count >= 1)
					{
						int num15 = 0;
						while (true)
						{
							ILiveNoteJudgement liveNoteJudgement2 = list2[num15];
							if (liveNoteJudgement2 != null)
							{
								if (num15 == 0)
								{
									bool[] isClaimOnlySlotCache = _isClaimOnlySlotCache;
									if ((uint)num13 >= (uint)isClaimOnlySlotCache.Length)
									{
										throw new IndexOutOfRangeException();
									}
									if (isClaimOnlySlotCache[num14])
									{
										goto IL_0d4b;
									}
								}
								TryJudgement(liveNoteJudgement2, autoInput);
							}
							IL_0d4b:
							if (count == num15 + 1)
							{
								break;
							}
							num15++;
						}
					}
				}
				if (num13 + 1L >= _laneCount || num13 + 1L >= num12)
				{
					break;
				}
				num13++;
				num14++;
			}
		}

		private void TryJudgement(ILiveNoteJudgement noteJudgement, ILiveSimulateAutoInput autoInput)
		{
			noteJudgement?.UpdateJudgement(autoInput);
		}

		private void ResolveSyncJudgementSlot(int unitIndex)
		{
			ILiveNoteJudgement[] claimOnlyCandidateCache = _claimOnlyCandidateCache;
			if ((uint)unitIndex >= (uint)claimOnlyCandidateCache.Length)
			{
				throw new IndexOutOfRangeException();
			}
			float?[] syncInputLaneCache = _syncInputLaneCache;
			if ((uint)unitIndex >= (uint)syncInputLaneCache.Length)
			{
				throw new IndexOutOfRangeException();
			}
			List<ILiveNoteJudgement> list = _syncJudgementCandidateCache[unitIndex];
			if (list == null)
			{
				throw new NullReferenceException();
			}
			ILiveNoteJudgement liveNoteJudgement = claimOnlyCandidateCache[unitIndex];
			float? inputLane = syncInputLaneCache[unitIndex];
			List<ILiveNoteJudgement>.Enumerator enumerator = list.GetEnumerator();
			ILiveNoteJudgement liveNoteJudgement2 = null;
			try
			{
				while (enumerator.MoveNext())
				{
					ILiveNoteJudgement current = enumerator.Current;
					if (liveNoteJudgement == null || GetPriorityNote(liveNoteJudgement, current, inputLane) != liveNoteJudgement)
					{
						liveNoteJudgement2 = GetPriorityNote(liveNoteJudgement2, current, inputLane);
					}
				}
			}
			finally
			{
				enumerator.Dispose();
			}
			_judgementListCache[unitIndex][0] = ((liveNoteJudgement2 != null || liveNoteJudgement == null) ? liveNoteJudgement2 : liveNoteJudgement);
			_isClaimOnlySlotCache[unitIndex] = liveNoteJudgement2 == null && liveNoteJudgement != null;
		}

		private ILiveNoteJudgement GetPriorityNote(ILiveNoteJudgement note1, ILiveNoteJudgement note2, float? inputLane)
		{
			if (note1 == null)
			{
				return note2;
			}
			if (note2 != null)
			{
				NoteSimulateResult noteSimulateResult = _noteSimulateResultDictionary[note1.Note.Id];
				return (!ShouldPreferCandidateNote(note1.Note, noteSimulateResult.OffsetJudgementTimeMs, note2.Note, _noteSimulateResultDictionary[note2.Note.Id].OffsetJudgementTimeMs, inputLane)) ? note1 : note2;
			}
			return note1;
		}

		internal static bool ShouldPreferCandidateNote(INote currentNote, int currentOffsetJudgementTimeMs, INote candidateNote, int candidateOffsetJudgementTimeMs, float? inputLane)
		{
			if (inputLane.HasValue)
			{
				int timeMs = currentNote.MusicScorePosition.TimeMs;
				int timeMs2 = candidateNote.MusicScorePosition.TimeMs;
				if (timeMs == timeMs2)
				{
					float value = ((float?)inputLane).Value;
					(float, float) noteBodyLaneRange = GetNoteBodyLaneRange(candidateNote);
					(float, float) noteBodyLaneRange2 = GetNoteBodyLaneRange(currentNote);
					return ((((!(noteBodyLaneRange.Item1 - value > value - noteBodyLaneRange.Item2)) ? (value - noteBodyLaneRange.Item2) : (noteBodyLaneRange.Item1 - value)) < 0f) ? 0f : ((!(noteBodyLaneRange.Item1 - value > value - noteBodyLaneRange.Item2)) ? (value - noteBodyLaneRange.Item2) : (noteBodyLaneRange.Item1 - value))) < ((((!(noteBodyLaneRange2.Item1 - value > value - noteBodyLaneRange2.Item2)) ? (value - noteBodyLaneRange2.Item2) : (noteBodyLaneRange2.Item1 - value)) < 0f) ? 0f : ((!(noteBodyLaneRange2.Item1 - value > value - noteBodyLaneRange2.Item2)) ? (value - noteBodyLaneRange2.Item2) : (noteBodyLaneRange2.Item1 - value)));
				}
				return timeMs2 < timeMs;
			}
			return ((candidateOffsetJudgementTimeMs < 0) ? (-candidateOffsetJudgementTimeMs) : candidateOffsetJudgementTimeMs) < ((currentOffsetJudgementTimeMs < 0) ? (-currentOffsetJudgementTimeMs) : currentOffsetJudgementTimeMs);
		}

		private void ClaimPressEnterInputs(ILiveSimulateInput input, in PendingPressEnterClaim claim)
		{
			ILiveNoteJudgement judgementNote = claim.JudgementNote;
			NoteOperateType noteOperateType = judgementNote.Note.NoteOperateType;
			int timeMs = judgementNote.Note.MusicScorePosition.TimeMs;
			LiveSimulateInputUnit[] inputStateArray = input.InputStateArray;
			int num = inputStateArray.Length;
			if (num < 1)
			{
				return;
			}
			long num2 = 0L;
			uint num3 = (uint)num;
			while (true)
			{
				if ((uint)num2 >= num3)
				{
					throw new IndexOutOfRangeException();
				}
				int onlyUnitIndex = claim.OnlyUnitIndex;
				LiveSimulateInputUnit liveSimulateInputUnit = inputStateArray[(nint)num2];
				if ((uint)onlyUnitIndex >> 31 << 31 == 0)
				{
					if (liveSimulateInputUnit.UnitIndex == onlyUnitIndex)
					{
						goto IL_015d;
					}
				}
				else if (liveSimulateInputUnit != null)
				{
					goto IL_015d;
				}
				goto IL_047c;
				IL_015d:
				if (liveSimulateInputUnit.InputState == InputState.PressEnter && (uint)(noteOperateType + -40) <= 62u && (((1L << (int)(noteOperateType + -40)) & 3L) | (long)((((ulong)(1L << (int)(noteOperateType + -40)) >> 62) & 1L) << 62)) != 0L)
				{
					float lane = liveSimulateInputUnit.Lane;
					if (!(lane < claim.Left) && !(claim.Right < lane))
					{
						int musicScoreTimeMs = input.GetMusicScoreTimeMs(liveSimulateInputUnit.InputTimeMs);
						if (claim.BeforeJudgeTimeMs >= timeMs - musicScoreTimeMs && timeMs - musicScoreTimeMs >= claim.AfterJudgeTimeMs)
						{
							int unitIndex = liveSimulateInputUnit.UnitIndex;
							float lane2 = liveSimulateInputUnit.Lane;
							float?[] syncInputLaneCache = _syncInputLaneCache;
							float? num4 = null;
							syncInputLaneCache[unitIndex] = lane2;
							ILiveNoteJudgement[] claimOnlyCandidateCache = _claimOnlyCandidateCache;
							float lane3 = liveSimulateInputUnit.Lane;
							ILiveNoteJudgement note = claimOnlyCandidateCache[unitIndex];
							float? num5 = null;
							ILiveNoteJudgement priorityNote = GetPriorityNote(note, judgementNote, lane3);
							if (priorityNote != null)
							{
								object obj = priorityNote;
								if (((!claimOnlyCandidateCache.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
								{
									throw new ArrayTypeMismatchException();
								}
							}
							claimOnlyCandidateCache[unitIndex] = priorityNote;
						}
					}
				}
				IL_047c:
				int num6 = inputStateArray.Length;
				if (num2 + 1L >= num6)
				{
					break;
				}
				num2++;
				num3 = (uint)num6;
			}
		}

		private static (float min, float max) GetNoteBodyLaneRange(INote note)
		{
			float laneStartFloat = note.LaneStartFloat;
			float laneEndFloat = note.LaneEndFloat;
			(float, float) tuple = default;
			return (min: laneStartFloat + -0.5f, max: laneEndFloat + 0.5f);
		}

		private void ClearAsyncJudgementCache()
		{
			int num = _judgementListCache.Length;
			if (num >= 1)
			{
				long num2 = 0L;
				long num3 = 0L;
				int num4 = 0;
				while (true)
				{
					List<ILiveNoteJudgement>[] judgementListCache = _judgementListCache;
					if ((uint)num2 >= (uint)judgementListCache.Length)
					{
						throw new IndexOutOfRangeException();
					}
					judgementListCache[(nint)num3].Clear();
					List<ILiveNoteJudgement>[] judgementListCache2 = _judgementListCache;
					if ((uint)num2 >= (uint)judgementListCache2.Length)
					{
						throw new IndexOutOfRangeException();
					}
					judgementListCache2[(nint)num3].Add(null);
					bool[] isClaimOnlySlotCache = _isClaimOnlySlotCache;
					if ((uint)num2 >= (uint)isClaimOnlySlotCache.Length)
					{
						throw new IndexOutOfRangeException();
					}
					List<ILiveNoteJudgement>[] syncJudgementCandidateCache = _syncJudgementCandidateCache;
					isClaimOnlySlotCache[num4] = false;
					if ((uint)num2 >= (uint)syncJudgementCandidateCache.Length)
					{
						throw new IndexOutOfRangeException();
					}
					syncJudgementCandidateCache[(nint)num3].Clear();
					ILiveNoteJudgement[] claimOnlyCandidateCache = _claimOnlyCandidateCache;
					if ((uint)num2 >= (uint)claimOnlyCandidateCache.Length)
					{
						throw new IndexOutOfRangeException();
					}
					claimOnlyCandidateCache[(nint)num3] = null;
					float?[] syncInputLaneCache = _syncInputLaneCache;
					if ((uint)num2 >= (uint)syncInputLaneCache.Length)
					{
						throw new IndexOutOfRangeException();
					}
					syncInputLaneCache[(nint)num3] = null;
					if (0 - num + ((int)num2 + 33) == 32)
					{
						break;
					}
					num2++;
					num3++;
					num4++;
				}
				_pendingPressEnterClaimCache.Clear();
			}
			else
			{
				_pendingPressEnterClaimCache.Clear();
			}
		}

		private void BindNoteEvent(UpdaterBase updater)
		{
			updater.RegisterOnUpdate(OnUpdateNote);
			updater.RegisterOnUpdateState(OnUpdateNoteState);
			updater.RegisterOnJudgement(OnNoteJudgement);
		}

		private void BindNoteLineEvent(NoteLineUpdater updater)
		{
			updater.RegisterOnUpdate(OnUpdateNoteLine);
			updater.RegisterOnUpdateState(OnUpdateNoteLineState);
			updater.RegisterOnUpdateEnable(OnChangeEnableNoteLine);
			updater.RegisterOnUpdateNote(OnUpdateNote);
			updater.RegisterOnUpdateNoteState(OnUpdateNoteState);
			updater.RegisterOnStartNoteForceJudgement(OnStartNoteForceJudgement);
		}

		private void OnStartNoteForceJudgement(INote note, NoteSimulateJudgement judgement)
		{
			ForceJudgement(note.Id, judgement);
		}

		private int GetAutoTimingDiffMs(int noteId, NoteJudgementType judgementType, ILiveSimulateAutoInput autoInput, bool isOverride)
		{
			int num;
			int value;
			if (!isOverride)
			{
				num = 0;
			}
			else if (_latchedAutoTimingDiffMs.TryGetValue(noteId, out value))
			{
				num = value;
			}
			else
			{
				num = ClampToNonMissWindow(judgementType, autoInput.AutoOverrideJudgementDiffTimeMs);
				_latchedAutoTimingDiffMs[noteId] = num;
			}
			return num;
		}

		private int ClampToNonMissWindow(NoteJudgementType judgementType, int diffMs)
		{
			if (!_judgementTimingDictionary.TryGetValue(judgementType, out var value))
			{
				return diffMs;
			}
			IJudgementTimingUnit[] judgementTimingSortedUnits = value.JudgementTimingSortedUnits;
			int num2;
			int num3;
			if (judgementTimingSortedUnits.Length >= 1)
			{
				long num = 0L;
				num2 = 0;
				num3 = 0;
				int num4 = 0;
				while (true)
				{
					IJudgementTimingUnit judgementTimingUnit = judgementTimingSortedUnits[(nint)num];
					if (judgementTimingUnit.Judgement != NoteSimulateJudgement.Miss)
					{
						if (num2 < judgementTimingUnit.BeforeJudgeTimeMs)
						{
							num2 = judgementTimingUnit.BeforeJudgeTimeMs;
						}
						if (num3 < judgementTimingUnit.AfterJudgeTimeMs)
						{
							num3 = judgementTimingUnit.AfterJudgeTimeMs;
						}
					}
					if (num4 + 1 >= judgementTimingSortedUnits.Length)
					{
						break;
					}
					num = (uint)(num4 + 1);
					num4++;
				}
			}
			else
			{
				num2 = 0;
				num3 = 0;
			}
			return (0 - num2 > diffMs) ? (-num2) : ((num3 >= diffMs) ? diffMs : num3);
		}

		private int GetJudgementTimingBeforeTimeMs(NoteJudgementType judgementType)
		{
			IJudgementTimingUnit[] judgementTimingSortedUnits = _judgementTimingDictionary[judgementType].JudgementTimingSortedUnits;
			int num = judgementTimingSortedUnits.Length;
			int num3;
			if (num >= 1)
			{
				long num2 = 0L;
				num3 = 0;
				while (true)
				{
					IJudgementTimingUnit judgementTimingUnit = judgementTimingSortedUnits[(nint)num2];
					if (num3 < judgementTimingUnit.BeforeJudgeTimeMs)
					{
						num3 = judgementTimingUnit.BeforeJudgeTimeMs;
					}
					if (num2 + 1L == (uint)num)
					{
						break;
					}
					num2++;
				}
			}
			else
			{
				num3 = 0;
			}
			return num3;
		}

		private int GetJudgementTimingAfterTimeMs(NoteJudgementType judgementType)
		{
			IJudgementTimingUnit[] judgementTimingSortedUnits = _judgementTimingDictionary[judgementType].JudgementTimingSortedUnits;
			int num = judgementTimingSortedUnits.Length;
			int num3;
			if (num >= 1)
			{
				long num2 = 0L;
				num3 = 0;
				while (true)
				{
					IJudgementTimingUnit judgementTimingUnit = judgementTimingSortedUnits[(nint)num2];
					if (num3 < judgementTimingUnit.AfterJudgeTimeMs)
					{
						num3 = judgementTimingUnit.AfterJudgeTimeMs;
					}
					if (num2 + 1L == (uint)num)
					{
						break;
					}
					num2++;
				}
			}
			else
			{
				num3 = 0;
			}
			return num3;
		}

		private void OnExecuteFeverState(IFever fever)
		{
			_feverSimulateFrameResult.AddCurrentFrameUpdateFever(fever.Index);
		}

		private void OnExecuteSkill(int skillEventIndex, int eventTimeMs)
		{
			_simulateFrameResult.AddCurrentFrameExecuteSkill(skillEventIndex, eventTimeMs);
		}

		private void OnUpdateNote(INote note)
		{
			_simulateFrameResult.AddCurrentFrameUpdateNote(note.Id);
		}

		private void OnUpdateNoteState(INote note)
		{
			_simulateFrameResult.AddCurrentFrameUpdateStateNote(note.Id);
			int num = _noteIdToArrayIndex[note.Id];
			NoteSimulateResult noteSimulateResult = _noteSimulateResultArray[num];
			bool[] noteIsDoneArray = _noteIsDoneArray;
			NoteSimulateState state = noteSimulateResult.State;
			if (state == NoteSimulateState.Done != noteIsDoneArray[num])
			{
				int doneNoteCount = _doneNoteCount;
				SimulatorStatus simulatorStatus = _simulatorStatus;
				noteIsDoneArray[num] = state == NoteSimulateState.Done;
				_doneNoteCount = ((state == NoteSimulateState.Done) ? (doneNoteCount + 1) : (doneNoteCount + -1));
				int totalNoteCount = _totalNoteCount;
				simulatorStatus.SetFinishedAllNoteUpdate(totalNoteCount > 0 && ((state == NoteSimulateState.Done) ? (doneNoteCount + 1) : (doneNoteCount + -1)) >= totalNoteCount);
			}
		}

		private void OnNoteJudgement(INote note)
		{
			_simulateFrameResult.AddCurrentFrameJudgementNoteId(note.Id);
			NoteSimulateResult noteSimulateResult = _noteSimulateResultDictionary[note.Id];
			NoteSimulateJudgement noteSimulateJudgement = _noteJudgementConverter.ConvertJudgement((NoteSimulateJudgementResult)noteSimulateResult.JudgementResult);
			NoteSimulateJudgementResult noteSimulateJudgementResult = (NoteSimulateJudgementResult)noteSimulateResult.JudgementResult;
			INoteJudgementDiffMsConverter noteJudgementDiffMsConverter = _noteJudgementDiffMsConverter;
			noteSimulateJudgementResult.ConvertJudgement(noteSimulateJudgement);
			int convertedJudgementDiffMs = noteJudgementDiffMsConverter.ConvertJudgementDiff(noteSimulateJudgement, ((INoteSimulateJudgementResult)noteSimulateJudgementResult).JudgementDiffTimeMs);
			NoteSimulateJudgementResult noteSimulateJudgementResult2 = (NoteSimulateJudgementResult)noteSimulateResult.JudgementResult;
			INote note2 = noteSimulateResult.Note;
			noteSimulateJudgementResult2.SetConvertedJudgementDiffMs(convertedJudgementDiffMs);
			int timeMs = note2.MusicScorePosition.TimeMs;
			_comboCounter.AddJudgement(timeMs, noteSimulateJudgement);
			if ((uint)(noteSimulateJudgement + -1) <= 1u)
			{
				_simulateFrameResult.SetResetCombo(resetCombo: true);
			}
		}

		private void OnUpdateNoteLine(INoteLine noteLine)
		{
			_simulateFrameResult.AddCurrentFrameUpdateLine(noteLine.LineId);
		}

		private void OnUpdateNoteLineState(INoteLine noteLine)
		{
			_simulateFrameResult.AddCurrentFrameUpdateStateLine(noteLine.LineId);
		}

		private void OnChangeEnableNoteLine(INoteLine noteLine)
		{
			_simulateFrameResult.AddCurrentFrameChangeEnableLine(noteLine.LineId);
		}
	}
}
