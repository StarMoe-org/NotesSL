using System;
using System.Collections.Generic;
using App.Live;
using App.LiveBase;
using App.LiveLogic.Score;
using FTLiveSimulator;
using UnityEngine;
using ZLinq;
using ZLinq.Linq;

namespace App.LiveLogic
{
	[Serializable]
	public class LiveExecutor : INoteScoreUpFactorHandle, IJudgementNoteScoreUpFactorHandle, ILifeRecoveryHandle, ILifeDamageHandle, ILifeGuardHandle, ILifeLimitHandle, ILifeDamageReductionHandle, INoteJudgementHandle, IComboBonusHandle, ILuckScoreBonusHandle, INoteJudgementConvertHandle, ILivePausable
	{
		private class EmptyInput : ILiveSimulateInput
		{
			private readonly LiveUseSimulateInputUnitPair _tempPair = new LiveUseSimulateInputUnitPair();

			public int CurrentMusicTimeMs { get; set; }

			public LiveSimulateInputUnit[] InputStateArray { get; } = Array.Empty<LiveSimulateInputUnit>();

			public LiveSimulateFlickInputUnit[] CurrentFrameFlickStateArray { get; } = Array.Empty<LiveSimulateFlickInputUnit>();

			public ILiveSimulateAutoInput AutoInput { get; } = new DefaultLiveSimulateAutoInput();

			public int GetMusicScoreTimeMs(int inputTime)
			{
				return 0;
			}

			public LiveUseSimulateInputUnitPair GetUseSimulateInputUnitPair(NoteOperateType operateType, NoteDirection direction, float minLane, float maxLane, float bodyMinLane, float bodyMaxLane)
			{
				_tempPair.Clear();
				Span<LiveSimulateInputUnit> span = InputStateArray.AsSpan();
				if (span.Length >= 1)
				{
					int num = span.Length;
					int num2 = 0;
					while (true)
					{
						LiveSimulateInputUnit liveSimulateInputUnit = span[num2];
						float lane = liveSimulateInputUnit.Lane;
						if (!(lane >= minLane) || !(lane <= maxLane))
						{
							if (num == 1)
							{
								break;
							}
							num2++;
							num += -1;
							continue;
						}
						LiveSimulateFlickInputUnit[] array = CurrentFrameFlickStateArray;
						int unitIndex = liveSimulateInputUnit.UnitIndex;
						int num3 = array.Length;
						_tempPair.Set(liveSimulateInputUnit, array[unitIndex]);
						break;
					}
				}
				return _tempPair;
			}
		}

		private static readonly EmptyInput _emptyInput = new EmptyInput();

		[SerializeField]
		private global::FTLiveSimulator.FTLiveSimulator _liveSimulator;

		private ExecutorStatus _status;

		private LiveComboController _liveComboController;

		[SerializeField]
		private LiveLifeController _liveLifeController;

		[SerializeField]
		private LiveScoreController _liveScoreController;

		private LiveScoreController _soloScoreController;

		private LiveScoreReportRecorder _scoreReportRecorder;

		private ComboCounter _soloComboCounter;

		private JudgementTimingController _soloJudgementTimingController;

		private readonly Dictionary<int, int> _soloTimingEnhanceIdMap = new Dictionary<int, int>();

		private readonly Dictionary<int, int> _soloPercentEnhanceIdMap = new Dictionary<int, int>();

		private readonly Dictionary<int, int> _noteScoreFactorIdMap = new Dictionary<int, int>();

		private readonly Dictionary<int, int> _judgementNoteScoreFactorIdMap = new Dictionary<int, int>();

		private readonly Dictionary<int, int> _comboBonusFactorIdMap = new Dictionary<int, int>();

		protected LiveExecutorFrameResult _frameResult;

		private IReadOnlyLiveMusicScore _currentMusicScore;

		[SerializeField]
		private JudgementTimingController _judgementTimingController;

		protected NoteJudgementConverter _noteJudgementConverter;

		[SerializeField]
		private bool _isPlaying;

		[SerializeField]
		private bool _isPause;

		private int _judgedJudgementNoteCount;

		protected Dictionary<int, LiveNoteParameter> _dynamicParameterDictionary = new Dictionary<int, LiveNoteParameter>();

		private LiveExecutorProfiler _profiler = new LiveExecutorProfiler();

		private Action _onFinishLive;

		protected global::FTLiveSimulator.FTLiveSimulator LiveSimulator => _liveSimulator;

		public IReadOnlyDictionary<int, LiveNoteParameter> NoteParameterDictionary => _dynamicParameterDictionary;

		public IReadOnlyExecutorStatus Status => _status;

		public IReadOnlySimulatorStatus SimulatorStatus => (SimulatorStatus)_liveSimulator.Status;

		public IReadOnlyLiveExecutorFrameResult ExecutorFrameResult => _frameResult;

		public IJudgementAreaOffsetProvider OffsetProvider { get; private set; }

		public void Initialize(IReadOnlyLiveSettings liveSettings, IReadOnlyLiveScoreSettings scoreSettings, IReadOnlyLiveMusicScore musicScore, int totalPower, IReadOnlyAssistLiveSettings assistLiveSettings, IComboScoreBonusMasterTable comboScoreBonusMasterTable, bool isMultiLive = false)
		{
			_currentMusicScore = musicScore;
			_scoreReportRecorder = new LiveScoreReportRecorder();
			_judgementTimingController = new JudgementTimingController(liveSettings.NoteSettings.JudgementParameterDictionary);
			_liveSimulator?.Dispose();
			_liveSimulator = new global::FTLiveSimulator.FTLiveSimulator();
			OffsetProvider = CreateJudgementAreaOffsetProvider(liveSettings, musicScore.LaneCount);
			JudgementTimingController judgementTimingController = _judgementTimingController;
			_liveSimulator.Initialize(_currentMusicScore, offsetProvider: OffsetProvider, liveSettings: liveSettings, judgementTimingDictionary: judgementTimingController.JudgementTimingDictionary);
			int musicLevel = musicScore.MusicLevel;
			ValueEnumerable<FromEnumerable<int>, int> valueEnumerable = _liveSimulator.AllNoteDictionary.Keys.AsValueEnumerable();
			ValueEnumerator<FromEnumerable<int>, int> enumerator = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable);
			using (FromEnumerable<int> fromEnumerable = valueEnumerable.Enumerator)
			{
				int current;
				while (fromEnumerable.TryGetNext(out current))
				{
					LiveNoteParameter liveNoteParameter;
					if (_dynamicParameterDictionary.TryGetValue(current, out var value))
					{
						liveNoteParameter = value;
					}
					else
					{
						liveNoteParameter = new LiveNoteParameter(musicLevel);
						_dynamicParameterDictionary.Add(current, liveNoteParameter);
					}
					liveNoteParameter.Clear();
				}
			}
			_liveComboController = new LiveComboController();
			_judgedJudgementNoteCount = 0;
			int baseLife = liveSettings.LifeSettings.BaseLife;
			_liveLifeController = new LiveLifeController(new LifeParameter(baseLife, baseLife), liveSettings.LifeSettings.JudgementDamageDictionary, OnLifeChanged, musicScore.LastTimingNotePosition.TimeMs + 1000);
			float assistModeNoteFactor = ((assistLiveSettings == null) ? 1f : (assistLiveSettings.IsEnableAssistLive ? ((float)assistLiveSettings.AssistScorePercent / 100f) : 1f));
			_liveScoreController = new LiveScoreController(musicScore, scoreSettings.JudgementScoreFactorPercentDictionary, new ScoreParameter(0), totalPower, scoreSettings.ScoreAdjustmentFactor, scoreSettings.NoteScoreLifeOnusFactor, scoreSettings.NoteFactorPercentDictionary, assistModeNoteFactor, (ComboCounter)_liveSimulator.ComboGetter, comboScoreBonusMasterTable);
			if (isMultiLive)
			{
				_soloComboCounter = new ComboCounter(musicScore.JudgementNoteTotalCount);
				_soloScoreController = new LiveScoreController(musicScore, scoreSettings.JudgementScoreFactorPercentDictionary, new ScoreParameter(0), totalPower, scoreSettings.ScoreAdjustmentFactor, scoreSettings.NoteScoreLifeOnusFactor, scoreSettings.NoteFactorPercentDictionary, assistModeNoteFactor, _soloComboCounter, comboScoreBonusMasterTable, allowJustJudgementScore: false);
				_soloJudgementTimingController = new JudgementTimingController(liveSettings.NoteSettings.JudgementParameterDictionary);
			}
			else
			{
				_soloScoreController = null;
				_soloComboCounter = null;
				_soloJudgementTimingController = null;
			}
			global::FTLiveSimulator.FTLiveSimulator liveSimulator = _liveSimulator;
			LiveComboController liveComboController = _liveComboController;
			LiveScoreController liveScoreController = _liveScoreController;
			_status = new ExecutorStatus(lifeParameter: (LifeParameter)_liveLifeController.LifeParameter, simulatorStatus: (SimulatorStatus)liveSimulator.Status, comboParameter: (LiveComboController.Parameter)liveComboController.ComboParameter, scoreParameter: (ScoreParameter)liveScoreController.ScoreParameter);
			global::FTLiveSimulator.FTLiveSimulator liveSimulator2 = _liveSimulator;
			_frameResult = new LiveExecutorFrameResult(judgementTimingDictionary: _judgementTimingController.JudgementTimingDictionary, status: (SimulatorStatus)liveSimulator2.Status, simulateFrameResult: (LiveSimulateFrameResult)liveSimulator2.SimulateFrameResult, initLife: baseLife, noteParameterDictionary: _dynamicParameterDictionary);
			global::FTLiveSimulator.FTLiveSimulator liveSimulator3 = _liveSimulator;
			_frameResult.NoteBeforePlayingTimeMsOffset = liveSimulator3.NoteBeforePlayingTimeMsOffset;
			_noteJudgementConverter = new NoteJudgementConverter();
			_liveSimulator.SetNoteJudgementConverter(_noteJudgementConverter);
			OnInitialize(liveSettings);
		}

		protected virtual void OnInitialize(IReadOnlyLiveSettings liveSettings)
		{
		}

		public void SetGekisouComboInfoGetter(IGekisouComboInfoGetter gekisouComboInfoGetter)
		{
			_liveScoreController?.SetGekisouComboInfoGetter(gekisouComboInfoGetter);
		}

		public void SetSkillOrderIndexList(IReadOnlyList<int> skillOrderIndexList)
		{
			_liveScoreController?.SetSkillOrderIndexList(skillOrderIndexList);
			_soloScoreController?.SetSkillOrderIndexList(skillOrderIndexList);
		}

		public void SetUnitPowerBreakdowns(IReadOnlyList<UnitPowerBreakdown> unitPowerBreakdowns)
		{
			_liveScoreController?.SetUnitPowerBreakdowns(unitPowerBreakdowns);
			_soloScoreController?.SetUnitPowerBreakdowns(unitPowerBreakdowns);
		}

		public int GetBaseJustBeforeMs()
		{
			JudgementTimingController judgementTimingController = _judgementTimingController;
			if (judgementTimingController != null)
			{
				foreach (IJudgementTimingParameter value in judgementTimingController.JudgementTimingDictionary.Values)
				{
					IJudgementTimingUnit[] judgementTimingSortedUnits = value.JudgementTimingSortedUnits;
					if (judgementTimingSortedUnits.Length >= 1)
					{
						long num = 0L;
						int num2 = 0;
						while (true)
						{
							IJudgementTimingUnit judgementTimingUnit = judgementTimingSortedUnits[(nint)num];
							if (judgementTimingUnit.Judgement == NoteSimulateJudgement.Just)
							{
								return judgementTimingUnit.BeforeJudgeTimeMs;
							}
							if (num2 + 1 >= judgementTimingSortedUnits.Length)
							{
								break;
							}
							num = (uint)(num2 + 1);
							num2++;
						}
					}
				}
				return 0;
			}
			return 0;
		}

		public void StartLive()
		{
			_isPlaying = true;
			_isPause = false;
		}

		public IFeverSimulateFrameResult UpdateFever(int syncedTimeMs)
		{
			IFeverSimulateFrameResult feverSimulateFrameResult = _liveSimulator.FeverUpdate(syncedTimeMs);
			_frameResult.FeverSimulateFrameResult = feverSimulateFrameResult;
			return feverSimulateFrameResult;
		}

		public IReadOnlyLiveExecutorFrameResult Update(int syncedTimeMs, float deltaTime, ILiveSimulateInput input)
		{
			if (_isPlaying && !_isPause && (uint)syncedTimeMs >> 31 << 31 == 0)
			{
				_scoreReportRecorder.CountInput(input);
				using (_profiler.BeginSample(LiveExecutorProfiler.Type.Simulator))
				{
					int currentMusicTimeMs = input.CurrentMusicTimeMs;
					ILiveSimulateFrameResult liveSimulateFrameResult = _liveSimulator.Update(input, currentMusicTimeMs);
				}
				IDisposable disposable = _profiler.BeginSample(LiveExecutorProfiler.Type.OnUpdate);
				LiveExecutorFrameResult frameResult = _frameResult;
				try
				{
					OnUpdate(frameResult);
				}
				finally
				{
					disposable?.Dispose();
				}
				IDisposable disposable2 = _profiler.BeginSample(LiveExecutorProfiler.Type.OnAfterUpdate);
				LiveExecutorFrameResult frameResult2 = _frameResult;
				try
				{
					UpdateCurrentFrameParameters(frameResult2);
				}
				finally
				{
					disposable2?.Dispose();
				}
				int currentScore = ((IReadOnlyScoreParameter)(ScoreParameter)_liveScoreController.ScoreParameter).CurrentScore;
				LiveComboController.Parameter parameter = (LiveComboController.Parameter)_liveComboController.ComboParameter;
				_frameResult.CurrentCombo = ((IReadOnlyComboParameter)parameter).CurrentCombo;
				LiveExecutorFrameResult frameResult3 = _frameResult;
				frameResult3.CurrentScore = currentScore;
				LiveScoreController soloScoreController = _soloScoreController;
				frameResult3.CurrentSoloScore = ((soloScoreController != null) ? ((IReadOnlyScoreParameter)(ScoreParameter)soloScoreController.ScoreParameter).CurrentScore : 0);
				LiveScoreController liveScoreController = _liveScoreController;
				_frameResult.CurrentScoreRank = liveScoreController.GetScoreRank(currentScore);
				global::FTLiveSimulator.FTLiveSimulator liveSimulator = _liveSimulator;
				_frameResult.NoteBeforePlayingTimeMsOffset = liveSimulator.NoteBeforePlayingTimeMsOffset;
			}
			return _frameResult;
		}

		protected virtual void OnUpdate(IReadOnlyLiveExecutorFrameResult result)
		{
		}

		public void ResetFrameResult()
		{
			_liveSimulator.ResetFrameResult();
			if (_frameResult == null)
			{
				throw new NullReferenceException();
			}
		}

		public IReadOnlyLiveExecutorFrameResult SetTimeMs(int timeMs)
		{
			ILiveSimulateFrameResult liveSimulateFrameResult = _liveSimulator.Update(_emptyInput, timeMs);
			return _frameResult;
		}

		public void FinishLive()
		{
			if (_isPlaying)
			{
				Action onFinishLive = _onFinishLive;
				_isPlaying = false;
				onFinishLive?.Invoke();
			}
		}

		public void Pause()
		{
			_isPause = true;
		}

		public bool IsPause()
		{
			return _isPause;
		}

		public void Resume()
		{
			_isPause = false;
		}

		public void ResetNoteResultFromTimeMs(int fromMs, int toMs)
		{
			_liveSimulator.ResetNoteResultFromTime(fromMs, toMs);
		}

		private void OnLifeChanged(int life)
		{
			_frameResult.CurrentLife = life;
		}

		private void UpdateCurrentFrameParameters(IReadOnlyLiveExecutorFrameResult frameResult)
		{
			ReadOnlySpan<int> currentFrameJudgementNoteIdList = frameResult.GetCurrentFrameJudgementNoteIdList();
			int num2;
			if (currentFrameJudgementNoteIdList.Length >= 1)
			{
				ExecutorStatus status = _status;
				long num = 0L;
				bool flag = true;
				num2 = -1;
				while (true)
				{
					if (status == null)
					{
						throw new NullReferenceException();
					}
					INoteSimulateResult noteResultById = ((IReadOnlyExecutorStatus)status).GetNoteResultById(currentFrameJudgementNoteIdList[(int)num]);
					ILiveNoteParameter noteParameter = frameResult.GetNoteParameter(noteResultById.NoteId);
					NoteSimulateJudgement judgement = noteResultById.JudgementResult.Judgement;
					_liveLifeController.AddNoteDamage(noteResultById.Note.MusicScorePosition.TimeMs, judgement);
					int timeMs = noteResultById.Note.MusicScorePosition.TimeMs;
					int lifeAtMs = _liveLifeController.GetLifeAtMs(timeMs);
					LiveScoreController liveScoreController = _liveScoreController;
					bool flag2 = _noteJudgementConverter.IsConvertedByGekisou(noteResultById.Note.Id);
					liveScoreController.AddNoteScore(noteResultById, noteParameter, lifeAtMs);
					if (_soloScoreController != null)
					{
						NoteSimulateJudgement soloJudgementForNote = GetSoloJudgementForNote(noteResultById);
						_soloComboCounter.AddJudgement(noteResultById.Note.MusicScorePosition.TimeMs, soloJudgementForNote);
						_soloScoreController.AddNoteScoreWithSoloJudgement(soloJudgementForNote, noteResultById, noteParameter, lifeAtMs);
					}
					_judgementTimingController.OnJudgementNote(noteResultById);
					_soloJudgementTimingController?.OnJudgementNote(noteResultById);
					if (judgement != NoteSimulateJudgement.Wait && judgement != NoteSimulateJudgement.Pass)
					{
						_judgedJudgementNoteCount++;
					}
					if (flag && (uint)(judgement + -1) <= 1u)
					{
						num2 = noteResultById.JudgementResult.JudgementTimeMs;
						flag = (uint)num2 >> 31 != 0;
					}
					if (num + 1L == (uint)currentFrameJudgementNoteIdList.Length)
					{
						break;
					}
					num++;
				}
			}
			else
			{
				num2 = -1;
			}
			LiveExecutorFrameResult frameResult2 = _frameResult;
			int judgedJudgementNoteCount = _judgedJudgementNoteCount;
			LiveScoreReportRecorder scoreReportRecorder = _scoreReportRecorder;
			frameResult2.JudgedJudgementNoteCount = judgedJudgementNoteCount;
			scoreReportRecorder.AddJudgedNoteCount(currentFrameJudgementNoteIdList.Length);
			_judgementTimingController.OnFrameFinish();
			_soloJudgementTimingController?.OnFrameFinish();
			_noteJudgementConverter.OnFrameFinish();
			int simulateTimeMs = frameResult.GetSimulateTimeMs();
			if ((uint)simulateTimeMs >> 31 << 31 == 0)
			{
				bool finishedAllNoteUpdate = frameResult.FinishedAllNoteUpdate;
				int calculationEndTimeMs = _liveScoreController.CalculationEndTimeMs;
				IReadOnlyLiveScoreCalculateResult scoreCalculateResult = _liveScoreController.CalculateLiveScore((!finishedAllNoteUpdate) ? simulateTimeMs : ((simulateTimeMs <= calculationEndTimeMs) ? calculationEndTimeMs : simulateTimeMs));
				_frameResult.ScoreCalculateResult = scoreCalculateResult;
				LiveScoreController soloScoreController = _soloScoreController;
				LiveScoreController liveScoreController2;
				LiveScoreReportRecorder scoreReportRecorder2;
				if (soloScoreController != null)
				{
					IReadOnlyLiveScoreCalculateResult readOnlyLiveScoreCalculateResult = soloScoreController.CalculateLiveScore((!finishedAllNoteUpdate) ? simulateTimeMs : ((simulateTimeMs <= calculationEndTimeMs) ? calculationEndTimeMs : simulateTimeMs));
					liveScoreController2 = _soloScoreController;
					scoreReportRecorder2 = _scoreReportRecorder;
					if (liveScoreController2 == null)
					{
						liveScoreController2 = _liveScoreController;
					}
				}
				else
				{
					scoreReportRecorder2 = _scoreReportRecorder;
					liveScoreController2 = _liveScoreController;
				}
				scoreReportRecorder2.RecordScoreCheckpointsIfReached(((IReadOnlyScoreParameter)(ScoreParameter)liveScoreController2.ScoreParameter).FinalScore);
			}
			if (frameResult.GetCurrentFrameResetCombo())
			{
				_liveComboController.ResetCombo((num2 >= 0) ? num2 : simulateTimeMs);
			}
			LiveComboController liveComboController = _liveComboController;
			int currentFrameAddCombo = frameResult.GetCurrentFrameAddCombo();
			LiveComboController.Parameter parameter = (LiveComboController.Parameter)liveComboController.ComboParameter;
			int num3 = parameter.CurrentCombo;
			int num4 = parameter.MaxCombo;
			parameter.CurrentCombo = num3 + currentFrameAddCombo;
			if (num3 + currentFrameAddCombo > num4)
			{
				parameter.MaxCombo = num3 + currentFrameAddCombo;
			}
			if (!frameResult.IsAllPerfect)
			{
				((LiveComboController.Parameter)_liveComboController.ComboParameter).IsAllPerfect = false;
			}
		}

		public void Recovery(int timeMs, int amount, bool allowOverHeal)
		{
			LiveLifeController liveLifeController = _liveLifeController;
			if (liveLifeController == null)
			{
				throw new NullReferenceException();
			}
			if (amount >= 1)
			{
				liveLifeController.Recovery(timeMs, amount, allowOverHeal);
			}
		}

		public void Damage(int timeMs, int amount, bool safety)
		{
			LiveLifeController liveLifeController = _liveLifeController;
			if (liveLifeController == null)
			{
				throw new NullReferenceException();
			}
			if (amount >= 1)
			{
				liveLifeController.Damage(timeMs, amount, safety);
			}
		}

		public int EnableGuard(int timeMs)
		{
			return _liveLifeController.EnableGuard(timeMs);
		}

		public void DisableGuard(int timeMs, int id)
		{
			_liveLifeController.DisableGuard(timeMs, id);
		}

		public int EnableDamageReduction(int timeMs, int reductionBP)
		{
			return _liveLifeController.EnableDamageReduction(timeMs, reductionBP);
		}

		public void DisableDamageReduction(int timeMs, int id)
		{
			_liveLifeController.DisableDamageReduction(timeMs, id);
		}

		public int GetLifeAtMs(int ms)
		{
			return _liveLifeController.GetLifeAtMs(ms);
		}

		public void SyncCurrentLife(int currentTimeMs)
		{
			_liveLifeController.SyncCurrentLife(currentTimeMs);
		}

		public virtual int EnhanceJudgementTiming(IJudgementTimingChangeParameter parameter, bool isGekisouSkill = false)
		{
			int num = _judgementTimingController.EnhanceJudgement(parameter);
			if (!isGekisouSkill)
			{
				JudgementTimingController soloJudgementTimingController = _soloJudgementTimingController;
				if (soloJudgementTimingController == null)
				{
					return num;
				}
				int value = soloJudgementTimingController.EnhanceJudgement(parameter);
				_soloTimingEnhanceIdMap[num] = value;
			}
			return num;
		}

		public virtual void DisableEnhanceJudgementTiming(int uniqueId)
		{
			_judgementTimingController.DisableChangeJudgement(uniqueId);
			if (_soloTimingEnhanceIdMap.TryGetValue(uniqueId, out var value))
			{
				_soloJudgementTimingController?.DisableChangeJudgement(value);
				bool flag = _soloTimingEnhanceIdMap.Remove(uniqueId);
			}
		}

		public int EnableJudgementRelaxPercentGreaterEquals(float factor, NoteSimulateJudgement minimumJudgement, bool isGekisouSkill = false)
		{
			int num = _judgementTimingController.EnhanceJudgementByPercent(factor, minimumJudgement);
			if (!isGekisouSkill)
			{
				JudgementTimingController soloJudgementTimingController = _soloJudgementTimingController;
				if (soloJudgementTimingController == null)
				{
					return num;
				}
				int value = soloJudgementTimingController.EnhanceJudgementByPercent(factor, minimumJudgement);
				_soloPercentEnhanceIdMap[num] = value;
			}
			return num;
		}

		public void DisableJudgementRelaxPercentGreaterEquals(int uniqueId)
		{
			_judgementTimingController.DisablePercentEnhancement(uniqueId);
			if (_soloPercentEnhanceIdMap.TryGetValue(uniqueId, out var value))
			{
				_soloJudgementTimingController?.DisablePercentEnhancement(value);
				bool flag = _soloPercentEnhanceIdMap.Remove(uniqueId);
			}
		}

		public void SetEnableJudgement(NoteSimulateJudgement judgement, bool isEnable)
		{
			_judgementTimingController.SetEnableJudgement(judgement, isEnable);
			_soloJudgementTimingController?.SetEnableJudgement(judgement, isEnable);
		}

		public int AddNoteScoreUpFactor(int ownerId, int timeMs, float factor, bool isGekisouSkill = false)
		{
			int num = _liveScoreController.AddNoteScoreUpFactor(ownerId, timeMs, factor);
			if (!isGekisouSkill)
			{
				LiveScoreController soloScoreController = _soloScoreController;
				if (soloScoreController == null)
				{
					return num;
				}
				int value = soloScoreController.AddNoteScoreUpFactor(ownerId, timeMs, factor);
				_noteScoreFactorIdMap[num] = value;
			}
			return num;
		}

		public float GetScoreUpFactor(int factorId)
		{
			return _liveScoreController.GetScoreUpFactor(factorId);
		}

		public void DisableNoteScoreUpFactor(int timeMs, int factorId, bool isGekisouSkill = false)
		{
			_liveScoreController.DisableNoteScoreUpFactor(timeMs, factorId);
			if (!isGekisouSkill && _noteScoreFactorIdMap.TryGetValue(factorId, out var value))
			{
				_soloScoreController?.DisableNoteScoreUpFactor(timeMs, value);
				bool flag = _noteScoreFactorIdMap.Remove(factorId);
			}
		}

		public int AddJudgementNoteScoreUpFactor(int ownerId, int timeMs, NoteSimulateJudgement judgement, float factor, bool isGekisouSkill = false)
		{
			int num = _liveScoreController.AddJudgementNoteScoreUpFactor(ownerId, timeMs, judgement, factor);
			if (!isGekisouSkill)
			{
				LiveScoreController soloScoreController = _soloScoreController;
				if (soloScoreController == null)
				{
					return num;
				}
				int value = soloScoreController.AddJudgementNoteScoreUpFactor(ownerId, timeMs, judgement, factor);
				_judgementNoteScoreFactorIdMap[num] = value;
			}
			return num;
		}

		public void DisableJudgementNoteScoreUpFactor(int timeMs, int factorId, bool isGekisouSkill = false)
		{
			_liveScoreController.DisableJudgementNoteScoreUpFactor(timeMs, factorId);
			if (!isGekisouSkill && _judgementNoteScoreFactorIdMap.TryGetValue(factorId, out var value))
			{
				_soloScoreController?.DisableJudgementNoteScoreUpFactor(timeMs, value);
				bool flag = _judgementNoteScoreFactorIdMap.Remove(factorId);
			}
		}

		public int AddComboBonus(int ownerId, int timeMs, float factor, bool isGekisouSkill = false)
		{
			int num = _liveScoreController.AddComboBonus(ownerId, timeMs, factor);
			if (!isGekisouSkill)
			{
				LiveScoreController soloScoreController = _soloScoreController;
				if (soloScoreController == null)
				{
					return num;
				}
				int value = soloScoreController.AddComboBonus(ownerId, timeMs, factor);
				_comboBonusFactorIdMap[num] = value;
			}
			return num;
		}

		public float GetComboBonusFactor(int factorId)
		{
			return _liveScoreController.GetComboBonusFactor(factorId);
		}

		public void DisableComboBonus(int timeMs, int factorId, bool isGekisouSkill = false)
		{
			_liveScoreController.DisableComboBonus(timeMs, factorId);
			if (!isGekisouSkill && _comboBonusFactorIdMap.TryGetValue(factorId, out var value))
			{
				_soloScoreController?.DisableComboBonus(timeMs, value);
				bool flag = _comboBonusFactorIdMap.Remove(factorId);
			}
		}

		public int RegisterConvertJudgementFunc(Func<int, INoteSimulateJudgementResult, NoteSimulateJudgement> onJudgementFunc, bool insertAtHead, bool isGekisouSkill = false)
		{
			return _noteJudgementConverter.RegisterConvertJudgementFunc(onJudgementFunc, insertAtHead, isGekisouSkill);
		}

		public void UnregisterConvertJudgementFunc(int funcId)
		{
			_noteJudgementConverter.UnregisterConvertJudgementFunc(funcId);
		}

		public int AddLifeLimit(int timeMs, int limit)
		{
			return _liveLifeController.AddLifeLimit(timeMs, limit);
		}

		public void SubtractLifeLimit(int timeMs, int factorId)
		{
			_liveLifeController.SubtractLifeLimit(timeMs, factorId);
		}

		public int AddLuckScoreBonus(int timeMs, int bonus)
		{
			return _liveScoreController.AddLuckBonus(timeMs, bonus);
		}

		public void DisableLuckScoreBonus(int timeMs, int factorId)
		{
			_liveScoreController.DisableLuckBonus(timeMs, factorId);
		}

		public void AddFixedScore(int ownerId, int timeMs, int bonus)
		{
			_liveScoreController.AddFixedScore(ownerId, timeMs, bonus);
		}

		private NoteSimulateJudgement GetSoloJudgementForNote(INoteSimulateResult noteResult)
		{
			INoteSimulateJudgementResult judgementResult = noteResult.JudgementResult;
			if (judgementResult.OriginJudgement != NoteSimulateJudgement.Pass && judgementResult.OriginJudgement != NoteSimulateJudgement.Wait)
			{
				if (_soloJudgementTimingController != null)
				{
					NoteSimulateJudgement noteSimulateJudgement = ReEvaluateWithSoloTiming(noteResult);
					if (noteSimulateJudgement != judgementResult.OriginJudgement)
					{
						return noteSimulateJudgement;
					}
				}
				if (!_noteJudgementConverter.IsConvertedByGekisou(noteResult.Note.Id))
				{
					return judgementResult.Judgement;
				}
			}
			return judgementResult.OriginJudgement;
		}

		private NoteSimulateJudgement ReEvaluateWithSoloTiming(INoteSimulateResult noteResult)
		{
			INoteSimulateJudgementResult judgementResult = noteResult.JudgementResult;
			int originJudgementDiffTimeMs = judgementResult.OriginJudgementDiffTimeMs;
			if ((uint)(originJudgementDiffTimeMs + -2147483647) <= 1u)
			{
				return judgementResult.OriginJudgement;
			}
			NoteJudgementType judgementType = judgementResult.JudgementType;
			if (_soloJudgementTimingController.JudgementTimingDictionary.TryGetValue(judgementType, out var value))
			{
				return NoteJudgementLogic.NoteJudgement(noteResult.Note, judgementType, noteResult.Note.MusicScorePosition.TimeMs + originJudgementDiffTimeMs, value).Judgement;
			}
			return judgementResult.OriginJudgement;
		}

		public IReadOnlyList<BattleLiveLogSnapshot> GenerateBattleLiveLogSnapshots(int snapshotIntervalMs, IReadOnlyList<SkillEffectActivationInfo> skillActivationHistory)
		{
			return _liveScoreController.GenerateBattleLiveLogSnapshots(snapshotIntervalMs, skillActivationHistory);
		}

		public void RecalculateScore(int timeMs)
		{
			if ((uint)timeMs >> 31 << 31 == 0)
			{
				bool finishedAllNoteUpdate = _frameResult.FinishedAllNoteUpdate;
				int calculationEndTimeMs = _liveScoreController.CalculationEndTimeMs;
				IReadOnlyLiveScoreCalculateResult scoreCalculateResult = _liveScoreController.CalculateLiveScore((!finishedAllNoteUpdate) ? timeMs : ((timeMs <= calculationEndTimeMs) ? calculationEndTimeMs : timeMs));
				_frameResult.ScoreCalculateResult = scoreCalculateResult;
				LiveScoreController soloScoreController = _soloScoreController;
				if (soloScoreController != null)
				{
					IReadOnlyLiveScoreCalculateResult readOnlyLiveScoreCalculateResult = soloScoreController.CalculateLiveScore((!finishedAllNoteUpdate) ? timeMs : ((timeMs <= calculationEndTimeMs) ? calculationEndTimeMs : timeMs));
				}
				int currentScore = ((IReadOnlyScoreParameter)(ScoreParameter)_liveScoreController.ScoreParameter).CurrentScore;
				LiveExecutorFrameResult frameResult = _frameResult;
				LiveScoreController liveScoreController = _liveScoreController;
				frameResult.CurrentScore = currentScore;
				frameResult.CurrentScoreRank = liveScoreController.GetScoreRank(currentScore);
			}
		}

		public (int startScore, int endScore) GetScoreAtTimeMs(int fromMs, int toMs)
		{
			int currentScore = _liveScoreController.CalculateLiveScore(fromMs).CurrentScore;
			int currentScore2 = _liveScoreController.CalculateLiveScore(toMs).CurrentScore;
			(int, int) tuple = default;
			return (startScore: currentScore, endScore: currentScore2);
		}

		protected virtual IJudgementAreaOffsetProvider CreateJudgementAreaOffsetProvider(IReadOnlyLiveSettings liveSettings, int laneCount)
		{
			return new JudgementAreaOffsetProvider(liveSettings.JudgementAreaOffsetSettings, laneCount);
		}
	}
}
