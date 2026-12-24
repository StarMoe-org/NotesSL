using System;
using System.Collections.Generic;
using System.Diagnostics;
using App.Live.Presenter;
using App.Live.View;
using App.LiveBase;
using App.LiveLogic;
using App.LiveLogic.Gekisou;
using App.LiveLogic.Skill;
using App.Local;
using App.Master;
using App.Runtime;
using FTLiveSimulator;
using Fwk;
using Fwk.Generic;
using UnityEngine;
using UnityEngine.Profiling;

namespace App.Live
{
	[Serializable]
	public abstract class LivePlayingStateNodeBase : LiveStateNodeBase
	{
		public sealed class ResumeParam : IStateTransitionParam
		{
		}

		private readonly LivePlayingProfiler _livePlayingProfiler;

		private LivePlayingContext _context;

		private int _lifeQueryTimeMs;

		private float _postMusicElapsedMs;

		[SerializeField]
		private SkillExecuteCounter _skillExecuteCounter;

		[SerializeField]
		private GekisouController _gekisouController;

		private bool _isEnabledGekisou;

		protected IReadOnlyList<IReadOnlyGekisouRange> _gekisouRanges;

		protected IReadOnlyList<int[]> _gekisouRankingScoreBonusPercents;

		protected GekisouRankingFrameResult _gekisouRankingFrameResult;

		private bool _prevFrameGekisouRankConfirmed;

		private int _prevFrameConfirmedMyGekisouRank = -1;

		private ChanceNoteLotResult[] _prevFrameLuckLotResults = Array.Empty<ChanceNoteLotResult>();

		private int _prevFrameLuckLotResultCount;

		private int _prevFrameLuckLotTimeMs;

		private IntCache _gekisouCountIntCache;

		private GekisouCallType _gekisouCallType;

		private IGekisouRankingUpdater _gekisouRankingUpdater;

		protected SkillActivationRecorder _skillActivationRecorder;

		private bool _preserveContextForResume;

		protected readonly LiveFrameResult _frameResult = new LiveFrameResult();

		protected int _musicTimeMsLength;

		protected IFiniteStateMachine _finiteStateMachine;

		private int _offsetSecondsMs;

		private int _chartPositionMs;

		private bool _isAllNoteUpdateFinished;

		private bool _isMusicEnded;

		private bool _isAllDirectionFinished;

		private bool _hasMusicEverPlayed;

		private bool _isPauseStateRequested;

		protected bool IsFinishedAllNote => _isAllNoteUpdateFinished;

		protected bool IsResumedFromPause { get; private set; }

		protected abstract Type LiveCompleteNextStateType { get; }

		protected virtual IStateTransitionParam LiveCompleteNextStateTransitionParam { get; }

		protected abstract int MyPlayerIndex { get; }

		protected virtual int PostMusicBufferMs => 0;

		protected LivePlayingStateNodeBase(LiveStateProperty property)
			: base(property)
		{
			_livePlayingProfiler = new LivePlayingProfiler();
			_skillActivationRecorder = new SkillActivationRecorder();
		}

		public sealed override void Enter(IFiniteStateMachine finiteStateMachine, IStateTransitionParam param)
		{
			bool flag;
			int num;
			SkillExecutor skillExecutor;
			SkillApplierController skillApplierController;
			SkillInput skillInput;
			if (param != null && param is ResumeParam)
			{
				LivePlayingContext context = _context;
				IsResumedFromPause = true;
				_isPauseStateRequested = false;
				if (context == null)
				{
					flag = true;
					num = 1;
					skillExecutor = null;
					skillApplierController = null;
					skillInput = null;
				}
				else
				{
					skillExecutor = context.SkillExecutor;
					skillInput = context.SkillInput;
					skillApplierController = context.SkillApplierController;
					flag = true;
					num = 1;
				}
			}
			else
			{
				LivePlayingContext context2 = _context;
				IsResumedFromPause = false;
				_isPauseStateRequested = false;
				context2?.Dispose();
				flag = false;
				num = 0;
				skillExecutor = null;
				skillApplierController = null;
				skillInput = null;
			}
			LiveStateProperty property = _property;
			LiveSoundPlayer liveSoundPlayer = property.LiveSoundPlayer;
			IReadOnlyLiveBootData bootData = property.BootData;
			_musicTimeMsLength = (int)(liveSoundPlayer.GetMusicLength() & 0xFFFFFFFFL);
			float offsetMilliseconds = bootData.Music.OffsetMilliseconds;
			int offsetSecondsMs;
			if ((float)Math.Floor(offsetMilliseconds) == float.PositiveInfinity)
			{
				offsetSecondsMs = int.MinValue;
			}
			else
			{
				float num2 = (float)Math.Floor(offsetMilliseconds);
				offsetSecondsMs = ((num2 == num2) ? ((!(num2 < 2.1474836E+09f)) ? int.MaxValue : ((num2 > -2.1474836E+09f) ? ((int)num2) : int.MinValue)) : 0);
			}
			_offsetSecondsMs = offsetSecondsMs;
			_chartPositionMs = bootData.Gameplay.LiveSettings.ChartPositionMs;
			if (!flag)
			{
				SkillActivationRecorder skillActivationRecorder = _skillActivationRecorder;
				_postMusicElapsedMs = 0f;
				_isAllNoteUpdateFinished = false;
				_isMusicEnded = false;
				_isAllDirectionFinished = false;
				_hasMusicEverPlayed = false;
				skillActivationRecorder.Clear();
			}
			_finiteStateMachine = finiteStateMachine;
			AwakeGekisou();
			if (skillExecutor == null)
			{
				LiveStateProperty property2 = _property;
				skillExecutor = LivePlayingSkillUtility.CreateSkillExecutor(property2.LiveDataContainer, property2.UseMusicScore, GetCurrentLife, GetCurrentLifeLimit, GetNearFrameResult, _isEnabledGekisou, () => _frameResult.GekisouFrameResult);
				skillInput = new SkillInput(_property.MultiPlayNetworkState);
				skillInput.MusicLengthMs = _musicTimeMsLength;
			}
			_skillExecuteCounter = _property.SkillExecuteCounter;
			if (!flag)
			{
				_skillExecuteCounter.Reset();
			}
			_gekisouController = _property.GekisouController;
			_property.LiveExecutor.SetEnableJudgement(NoteSimulateJudgement.Just, SingletonBase<LocalData>.Instance.Cache.ForceEnableJustJudgement);
			if (!flag)
			{
				InitializeGekisouSessionState();
			}
			OnEnter();
			if (skillApplierController == null)
			{
				skillApplierController = new SkillApplierController(CreateSkillApplierContainer(skillExecutor));
			}
			LiveStateProperty property3 = _property;
			IJudgementAreaOffsetProvider offsetProvider = property3.LiveExecutor.OffsetProvider;
			ILiveDataContainer liveDataContainer = property3.LiveDataContainer;
			IReadOnlyLiveBootGameplayData gameplay = bootData.Gameplay;
			LiveStateProperty property4 = _property;
			CallRhythmSetting rhythmSettings = new CallRhythmSetting(property4.UseMusicScore.CallChangeEventList);
			LiveSoundPlayer liveSoundPlayer2 = _property.LiveSoundPlayer;
			float liveFinishDirectionDuration = bootData.View.LiveViewSettings.LiveFinishDirectionDuration;
			int outroUseTimeMs;
			if ((float)Math.Floor(liveFinishDirectionDuration * 1000f) == float.PositiveInfinity)
			{
				outroUseTimeMs = int.MinValue;
			}
			else
			{
				float num3 = (float)Math.Floor(liveFinishDirectionDuration * 1000f);
				outroUseTimeMs = ((num3 == num3) ? ((!(num3 < 2.1474836E+09f)) ? int.MaxValue : ((num3 > -2.1474836E+09f) ? ((int)num3) : int.MinValue)) : 0);
			}
			LivePresentationUpdater livePresentationUpdater = new LivePresentationUpdater(property4, liveDataContainer, gameplay, rhythmSettings, liveSoundPlayer2, offsetProvider, outroUseTimeMs);
			_context = new LivePlayingContext(skillExecutor, skillInput, skillApplierController, livePresentationUpdater);
			if (num != 0)
			{
				long musicSyncTimeMillSeconds = _property.LiveSoundPlayer.MusicSyncTimeProvider.GetMusicSyncTimeMillSeconds();
				livePresentationUpdater.RestorePhaseFromTimeMs((int)(((int)(((ulong)musicSyncTimeMillSeconds >> 31) & 1L) << 31 != 0) ? _musicTimeMsLength : (musicSyncTimeMillSeconds & 0xFFFFFFFFL)));
			}
			_gekisouCallType = gameplay.MultiLiveSettings.GekisouLiveSettings.CallSe;
		}

		public override void Exit(IFiniteStateMachine finiteStateMachine)
		{
			OnExit();
			LivePlayingContext context = _context;
			bool preserveContextForResume = _preserveContextForResume;
			_preserveContextForResume = false;
			if (preserveContextForResume)
			{
				context?.DisposePresentationOnly();
				return;
			}
			context?.Dispose();
			_context = null;
		}

		public sealed override void Update(IFiniteStateMachine finiteStateMachine, float deltaTime)
		{
			LiveExecutor liveExecutor = _property.LiveExecutor;
			liveExecutor.ResetFrameResult();
			IMusicSyncTimeProvider musicSyncTimeProvider = _property.LiveSoundPlayer.MusicSyncTimeProvider;
			long musicSyncTimeMillSeconds = musicSyncTimeProvider.GetMusicSyncTimeMillSeconds();
			bool flag = musicSyncTimeProvider.IsPlayingMusic();
			if (flag)
			{
				_hasMusicEverPlayed = true;
			}
			int num = Math.Max(0, 0 - _chartPositionMs);
			uint num2;
			if (flag && !IsSyncedTimeLostAfterMusicEnd((int)(musicSyncTimeMillSeconds & 0xFFFFFFFFL)))
			{
				num2 = (uint)(musicSyncTimeMillSeconds & 0xFFFFFFFFL);
				flag = true;
			}
			else if (!_hasMusicEverPlayed)
			{
				num2 = (uint)(musicSyncTimeMillSeconds & 0xFFFFFFFFL);
			}
			else if (!ShouldContinueUpdateAfterMusicStop() && num < 1)
			{
				num2 = (uint)(musicSyncTimeMillSeconds & 0xFFFFFFFFL);
			}
			else
			{
				int postMusicBufferMs = PostMusicBufferMs;
				float num3 = _postMusicElapsedMs;
				if (postMusicBufferMs + num >= 1 && num3 < (float)(postMusicBufferMs + num))
				{
					_postMusicElapsedMs = deltaTime * 1000f + num3;
					num3 = deltaTime * 1000f + num3;
				}
				int musicTimeMsLength = _musicTimeMsLength;
				float num4 = Math.Min(num3, postMusicBufferMs + num);
				int num5;
				if (num4 == float.PositiveInfinity)
				{
					num5 = int.MinValue;
				}
				else
				{
					float num6 = num4;
					num5 = ((num6 == num6) ? ((!(num6 < 2.1474836E+09f)) ? int.MaxValue : ((num6 > -2.1474836E+09f) ? ((int)num6) : int.MinValue)) : 0);
				}
				num2 = (uint)(num5 + musicTimeMsLength);
				flag = true;
			}
			if (flag && (int)num2 >= 1)
			{
				using (_livePlayingProfiler.BeginSample(LivePlayingProfiler.Type.LiveBefore))
				{
					OnUpdateLiveBefore(deltaTime);
				}
				int num7 = NormalizeTimeMs((int)num2);
				IFeverSimulateFrameResult feverFrameResult;
				using (_livePlayingProfiler.BeginSample(LivePlayingProfiler.Type.LiveFever))
				{
					feverFrameResult = null;
					feverFrameResult = liveExecutor.UpdateFever(num7);
					OnBeforeUpdateGekisou(deltaTime, feverFrameResult);
				}
				ILiveSimulateInput input;
				IReadOnlyLiveExecutorFrameResult executorFrameResult;
				using (_livePlayingProfiler.BeginSample(LivePlayingProfiler.Type.LiveExecutor))
				{
					input = _property.LiveInputProvider.Update(num7, deltaTime);
					executorFrameResult = liveExecutor.Update(num7, deltaTime, input);
					_frameResult.SetExecutorFrameResult(executorFrameResult);
				}
				IReadOnlySkillFrameResult readOnlySkillFrameResult;
				using (_livePlayingProfiler.BeginSample(LivePlayingProfiler.Type.SkillExecutor))
				{
					_context.SkillInput.Clear();
					OnUpdateSkillInput(deltaTime, input, executorFrameResult);
					LivePlayingContext context = _context;
					context.SkillExecutor.BeginFrame(deltaTime, context.SkillInput);
					LivePlayingContext context2 = _context;
					_lifeQueryTimeMs = context2.SkillInput.TimeMs;
					int[] array = (int[])context2.PhaseResolver.GetOrderedPhases();
					int num8 = 0;
					while (num8 < ((IReadOnlyCollection<int>)array).Count)
					{
						int phase = ((IReadOnlyList<int>)array)[num8];
						IReadOnlySkillFrameResult skillFrameResult = _context.SkillExecutor.UpdatePhase(deltaTime, phase);
						IDisposable disposable = _livePlayingProfiler.BeginSample(LivePlayingProfiler.Type.SkillApply);
						Exception ex2;
						int num9;
						try
						{
							_context.SkillApplierController.Update(skillFrameResult);
						}
						catch (Exception ex)
						{
							ex2 = ex;
							num9 = 0;
							goto IL_0681;
						}
						ex2 = null;
						num9 = 15;
						IL_0681:
						disposable?.Dispose();
						if (ex2 == null)
						{
							num8++;
							continue;
						}
						throw ex2;
					}
					_context.SkillExecutor.EndFrame();
					readOnlySkillFrameResult = _context.SkillExecutor.CollectAllEffectStates();
					_skillExecuteCounter.UpdateCount(readOnlySkillFrameResult);
					_frameResult.SetSkillFrameResult(readOnlySkillFrameResult);
				}
				liveExecutor.SyncCurrentLife(num7);
				if (readOnlySkillFrameResult.GetCurrentFrameUpdateSkillEffect().Length >= 1)
				{
					liveExecutor.RecalculateScore(num7);
				}
				OnUpdateGekisou(feverFrameResult, executorFrameResult);
				IDisposable disposable2 = _livePlayingProfiler.BeginSample(LivePlayingProfiler.Type.LiveAfter);
				LiveFrameResult frameResult = _frameResult;
				try
				{
					OnUpdateLiveAfter(frameResult, deltaTime);
				}
				finally
				{
					disposable2?.Dispose();
				}
				IReadOnlyGekisouFrameResult gekisouFrameResult = _frameResult.GekisouFrameResult;
				UpdatePrevFrameLuckLotResult(gekisouFrameResult, num7);
				UpdateGekisouRanking(gekisouFrameResult);
				IReadOnlyPresentationFrameResult presentationFrameResult = _context.LivePresentationUpdater.Update(deltaTime, _frameResult);
				_frameResult.SetPresentationFrameResult(presentationFrameResult);
				LoopAnimationTimeSync.SetGlobalPlaySpeed(1f);
				IDisposable disposable3 = _livePlayingProfiler.BeginSample(LivePlayingProfiler.Type.UpdateView);
				LiveFrameResult frameResult2 = _frameResult;
				try
				{
					OnUpdateView(deltaTime, frameResult2);
				}
				finally
				{
					disposable3?.Dispose();
				}
				IDisposable disposable4 = _livePlayingProfiler.BeginSample(LivePlayingProfiler.Type.UpdateSE);
				LiveFrameResult frameResult3 = _frameResult;
				try
				{
					OnUpdateSE(frameResult3);
				}
				finally
				{
					disposable4?.Dispose();
				}
				HandleFinishedAllNoteUpdate(_frameResult.ExecutorFrameResult);
			}
			OnFinishCurrentFrame();
			HandleMusicEnded(musicSyncTimeProvider, (int)num2);
			HandleAllDirectionFinished();
		}

		public override void LateUpdate(IFiniteStateMachine finiteStateMachine, float deltaTime)
		{
			using (_livePlayingProfiler.BeginSample(LivePlayingProfiler.Type.LateUpdateView))
			{
				OnLateUpdateView(deltaTime);
			}
		}

		protected virtual bool IsFinishedAllDirection()
		{
			return _property.LiveViewPresenter.IsFinishedFinishDirection;
		}

		private void HandleFinishedAllNoteUpdate(IReadOnlyLiveExecutorFrameResult executorResult)
		{
			if (executorResult != null && !_isAllNoteUpdateFinished && executorResult.FinishedAllNoteUpdate)
			{
				_isAllNoteUpdateFinished = true;
				OnFinishedAllNoteUpdate(executorResult);
			}
		}

		private void HandleMusicEnded(IMusicSyncTimeProvider musicSyncTimeProvider, int syncedTimeMs)
		{
			if (_isMusicEnded)
			{
				return;
			}
			if (!_hasMusicEverPlayed || musicSyncTimeProvider.IsPlayingMusic())
			{
				if (IsSyncedTimeLostAfterMusicEnd(syncedTimeMs))
				{
					_isMusicEnded = true;
					OnMusicEnded();
				}
				else if (_isAllNoteUpdateFinished && _musicTimeMsLength <= syncedTimeMs)
				{
					_isMusicEnded = true;
					OnMusicEnded();
				}
			}
			else
			{
				_isMusicEnded = true;
				OnMusicEnded();
			}
		}

		private bool IsSyncedTimeLostAfterMusicEnd(int syncedTimeMs)
		{
			if ((uint)syncedTimeMs >> 31 << 31 == 0)
			{
				return false;
			}
			if (_isMusicEnded)
			{
				return true;
			}
			return _isAllNoteUpdateFinished;
		}

		private void HandleAllDirectionFinished()
		{
			if (!_isAllDirectionFinished && _isMusicEnded && IsFinishedAllDirection())
			{
				_isAllDirectionFinished = true;
				OnAllDirectionFinished();
			}
		}

		protected virtual void OnFinishedAllNoteUpdate(IReadOnlyLiveExecutorFrameResult executorResult)
		{
			PlayFinishVoiceAndCheer();
			_property.LiveViewPresenter.StartFinishDirection(executorResult);
		}

		protected virtual void OnMusicEnded()
		{
		}

		protected virtual void OnAllDirectionFinished()
		{
			CompleteLive();
		}

		protected virtual bool ShouldContinueUpdateAfterMusicStop()
		{
			return false;
		}

		protected virtual void OnUpdateView(float deltaTime, IReadOnlyLiveFrameResult frameResult)
		{
			LiveStateProperty property = _property;
			property.LiveViewPresenter.UpdateLiveSimulateFrame(deltaTime, property.MultiPlayNetworkState, frameResult);
			OnUpdateGekisouView();
		}

		protected virtual void OnLateUpdateView(float deltaTime)
		{
			_property.LiveViewPresenter.ManualLateUpdate(deltaTime);
		}

		protected void PreserveContextForResume()
		{
			_preserveContextForResume = true;
		}

		protected bool TryRequestPauseState()
		{
			if (_isPauseStateRequested)
			{
				return false;
			}
			_isPauseStateRequested = true;
			return true;
		}

		protected virtual void OnEnter()
		{
		}

		protected virtual void OnExit()
		{
		}

		protected virtual void OnUpdateLiveBefore(float deltaTime)
		{
		}

		protected virtual void OnUpdateLiveAfter(IReadOnlyLiveFrameResult frameResult, float deltaTime)
		{
			_skillActivationRecorder.RecordSkillActivations(frameResult?.SkillFrameResult, _property.LiveDataContainer.MemberDataContainer.SelfMemberSkillOrderIndexList);
		}

		private void OnBeforeUpdateGekisou(float deltaTime, IFeverSimulateFrameResult feverFrameResult)
		{
			if (!_isEnabledGekisou)
			{
				return;
			}
			int currentScore = ((IReadOnlyExecutorStatus)(ExecutorStatus)_property.LiveExecutor.Status).ScoreParameter.CurrentScore;
			IReadOnlyGekisouFrameResult readOnlyGekisouFrameResult = _property.GekisouController.BeforeUpdate(deltaTime, feverFrameResult, currentScore);
			_frameResult.SetGekisouFrameResult(readOnlyGekisouFrameResult);
			ReadOnlySpan<int> currentFrameStateUpdateRangeIndexList = readOnlyGekisouFrameResult.CurrentFrameStateUpdateRangeIndexList;
			if (currentFrameStateUpdateRangeIndexList.Length >= 1)
			{
				long num = 0L;
				while (true)
				{
					OnUpdateGekisouRange(readOnlyGekisouFrameResult.GetGekisouRangeState(currentFrameStateUpdateRangeIndexList[(int)num]));
					if (num + 1L == (uint)currentFrameStateUpdateRangeIndexList.Length)
					{
						break;
					}
					num++;
				}
				OnAfterGekisouBeforeUpdate(readOnlyGekisouFrameResult);
			}
			else
			{
				OnAfterGekisouBeforeUpdate(readOnlyGekisouFrameResult);
			}
		}

		protected virtual void OnAfterGekisouBeforeUpdate(IReadOnlyGekisouFrameResult gekisouFrameResult)
		{
		}

		private void OnUpdateGekisou(IFeverSimulateFrameResult feverFrameResult, IReadOnlyLiveExecutorFrameResult executorFrameResult)
		{
			if (_isEnabledGekisou)
			{
				IReadOnlyGekisouFrameResult gekisouFrameResult = _property.GekisouController.Update(feverFrameResult, executorFrameResult);
				_frameResult.SetGekisouFrameResult(gekisouFrameResult);
			}
		}

		private void OnUpdateGekisouRange(IReadOnlyGekisouRangeState rangeState)
		{
			LiveExecutor liveExecutor = _property.LiveExecutor;
			bool isEnable = SingletonBase<LocalData>.Instance.Cache.ForceEnableJustJudgement;
			if (rangeState.GekisouRange.GekisouMissionType == GekisouMissionType.JustCount)
			{
				switch (rangeState.SimulateState)
				{
				default:
					return;
				case GekisouRangeSimulateState.RangeStartFrame:
					isEnable = true;
					break;
				case GekisouRangeSimulateState.RangeEndFrame:
					break;
				}
				liveExecutor.SetEnableJudgement(NoteSimulateJudgement.Just, isEnable);
			}
		}

		protected virtual void OnUpdateSkillInput(float deltaTime, ILiveSimulateInput input, IReadOnlyLiveExecutorFrameResult executorFrameResult)
		{
			int simulateTimeMs = executorFrameResult.GetSimulateTimeMs();
			LiveFrameResult frameResult = _frameResult;
			LivePlayingContext context = _context;
			IReadOnlyGekisouFrameResult gekisouFrameResult = frameResult.GekisouFrameResult;
			SkillInput skillInput = context.SkillInput;
			int musicTimeMsLength = _musicTimeMsLength;
			int currentFrameAddCombo = executorFrameResult.GetCurrentFrameAddCombo();
			int currentCombo = executorFrameResult.CurrentCombo;
			int myPlayerIndex = MyPlayerIndex;
			ReadOnlySpan<SkillExecuteEvent> currentFrameExecuteLiveSkillEventList = executorFrameResult.GetCurrentFrameExecuteLiveSkillEventList();
			bool prevFrameGekisouRankConfirmed = _prevFrameGekisouRankConfirmed;
			int prevFrameConfirmedMyGekisouRank = _prevFrameConfirmedMyGekisouRank;
			ChanceNoteLotResult[] prevFrameLuckLotResults = _prevFrameLuckLotResults;
			int prevFrameLuckLotResultCount = _prevFrameLuckLotResultCount;
			Span<ChanceNoteLotResult> span;
			if (prevFrameLuckLotResults != null)
			{
				if ((uint)prevFrameLuckLotResultCount > (uint)prevFrameLuckLotResults.Length)
				{
					throw new global::System.ArgumentOutOfRangeException();
					return;
				}
				span = new Span<ChanceNoteLotResult>(prevFrameLuckLotResults, 0, prevFrameLuckLotResultCount);
			}
			else
			{
				if (prevFrameLuckLotResultCount != 0)
				{
					throw new global::System.ArgumentOutOfRangeException();
					return;
				}
				span = default;
			}
			skillInput.SetInput(simulateTimeMs, (float)simulateTimeMs / (float)musicTimeMsLength, currentFrameAddCombo, currentCombo, myPlayerIndex, currentFrameExecuteLiveSkillEventList, gekisouFrameResult, prevFrameGekisouRankConfirmed, prevFrameConfirmedMyGekisouRank, span, _prevFrameLuckLotTimeMs);
			_context.SkillInput.IsLiveFinished = executorFrameResult.FinishedAllNoteUpdate;
		}

		protected virtual void OnUpdateSE(IReadOnlyLiveFrameResult frameResult)
		{
			LiveSoundPlayer liveSoundPlayer = _property.LiveSoundPlayer;
			IReadOnlyLiveExecutorFrameResult executorFrameResult = frameResult.ExecutorFrameResult;
			liveSoundPlayer.PlayNoteSeFromLaneState(frameResult, executorFrameResult, frameResult.GekisouFrameResult);
			liveSoundPlayer.UpdateLongLineSe(executorFrameResult.GetSimulateTimeMs(), frameResult);
			OnUpdateGekisouSE();
		}

		protected virtual void PlayFinishVoiceAndCheer()
		{
			LiveStateProperty property = _property;
			LiveExecutor liveExecutor = property.LiveExecutor;
			IReadOnlyLiveBootData bootData = property.BootData;
			LiveSoundPlayer liveSoundPlayer = property.LiveSoundPlayer;
			ExecutorStatus executorStatus = (ExecutorStatus)liveExecutor.Status;
			bool flag;
			bool flag2;
			bool flag3;
			if (bootData.Gameplay.AssistLiveSettings.IsEnableAssistLive)
			{
				flag = ((IReadOnlyExecutorStatus)executorStatus).ComboParameter.IsFullCombo;
				flag2 = false;
				flag3 = false;
			}
			else
			{
				flag3 = ((IReadOnlyExecutorStatus)executorStatus).ComboParameter.IsFullCombo;
				flag2 = ((IReadOnlyExecutorStatus)executorStatus).ComboParameter.IsAllPerfect;
				flag = false;
			}
			int currentLife = ((IReadOnlyExecutorStatus)executorStatus).LifeParameter.CurrentLife;
			if (flag2)
			{
				liveSoundPlayer.PlayLiveAllPerfectVoice();
			}
			else if (flag3 || flag)
			{
				liveSoundPlayer.PlayLiveFullComboVoice();
			}
			else if (currentLife >= 1)
			{
				liveSoundPlayer.PlayLiveClearVoice();
			}
			liveSoundPlayer.PlayFinishCheer();
			liveSoundPlayer.PlaySe(GetClearDirectionSeType(currentLife, flag3, flag2, flag));
		}

		private static LiveSeType GetClearDirectionSeType(int currentLife, bool isFullCombo, bool isAllPerfect, bool isAssistFullCombo)
		{
			return (currentLife < 1 || isAllPerfect || isFullCombo) ? ((currentLife >= 1) ? ((!isAllPerfect) ? LiveSeType.FullComboDirection : LiveSeType.AllPerfectDirection) : LiveSeType.None) : ((!isAssistFullCombo) ? LiveSeType.LiveClearDirection : LiveSeType.AssistFullComboDirection);
		}

		protected virtual void OnFinishCurrentFrame()
		{
			_context.SkillInput.Clear();
			_frameResult.Clear();
		}

		protected void CompleteLive()
		{
			OnCompleteLive();
			_finiteStateMachine.ChangeState(LiveCompleteNextStateType, LiveCompleteNextStateTransitionParam);
		}

		protected virtual void OnCompleteLive()
		{
			_property.LiveViewPresenter.OnFinishMusicScore();
		}

		private SkillApplierContainer CreateSkillApplierContainer(SkillExecutor skillExecutor)
		{
			SkillApplierContainerBuilder skillApplierContainerBuilder = new SkillApplierContainerBuilder(64);
			LiveExecutor liveExecutor = _property.LiveExecutor;
			LivePlayingSkillUtility.AppendCommonSkillApplier(skillApplierContainerBuilder, liveExecutor, LivePlayingSkillUtility.BuildNoJustJudgementTypeSet(), skillExecutor);
			if (_isEnabledGekisou)
			{
				LiveStateProperty property = _property;
				LivePlayingSkillUtility.AppendGekisouSkillApplier(skillApplierContainerBuilder, property.BootData, liveExecutor, property.GekisouController);
			}
			return skillApplierContainerBuilder.ToContainer();
		}

		protected int NormalizeTimeMs(int timeMs)
		{
			return Math.Max(_offsetSecondsMs + timeMs + _chartPositionMs, 0);
		}

		protected void MarkMusicRestarted()
		{
			_hasMusicEverPlayed = false;
		}

		protected int GetCurrentLife()
		{
			return _property.LiveExecutor.GetLifeAtMs(_lifeQueryTimeMs);
		}

		protected int GetCurrentLifeLimit()
		{
			return ((IReadOnlyExecutorStatus)(ExecutorStatus)_property.LiveExecutor.Status).LifeParameter.MaxLife;
		}

		protected ISkillConditionLiveFrameResult GetNearFrameResult()
		{
			return (LiveExecutorFrameResult)_property.LiveExecutor.ExecutorFrameResult;
		}

		private void AwakeGekisou()
		{
			if (_isEnabledGekisou = _property.BootData.Gameplay.LivePlaySettings.IsGekisouEnabled)
			{
				_gekisouRanges = _property.UseMusicScore.GetGekisouRanges();
			}
		}

		private void InitializeGekisouSessionState()
		{
			if (_isEnabledGekisou)
			{
				_gekisouRankingScoreBonusPercents = _property.BootData.Gameplay.MultiLiveSettings.GekisouLiveSettings.RankingScoreBonusFactors;
				_gekisouRankingFrameResult = new GekisouRankingFrameResult();
				_gekisouCountIntCache = new IntCache();
				_gekisouRankingUpdater = CreateGekisouRankingUpdater();
			}
		}

		protected virtual IGekisouRankingUpdater CreateGekisouRankingUpdater()
		{
			return null;
		}

		private void UpdatePrevFrameLuckLotResult(IReadOnlyGekisouFrameResult gekisouResult, int timeMs)
		{
			_prevFrameLuckLotResultCount = 0;
			_prevFrameLuckLotTimeMs = 0;
			if (gekisouResult == null)
			{
				return;
			}
			ReadOnlySpan<ChanceNoteLotResult> lotResultList = gekisouResult.LuckEvent.GetLotResultList();
			if (lotResultList.Length != 0)
			{
				ChanceNoteLotResult[] prevFrameLuckLotResults = _prevFrameLuckLotResults;
				int num = prevFrameLuckLotResults.Length;
				if (lotResultList.Length > num)
				{
					_prevFrameLuckLotResults = new ChanceNoteLotResult[lotResultList.Length];
					prevFrameLuckLotResults = _prevFrameLuckLotResults;
				}
				lotResultList.CopyTo(prevFrameLuckLotResults);
				_prevFrameLuckLotResultCount = lotResultList.Length;
				_prevFrameLuckLotTimeMs = timeMs;
			}
		}

		protected virtual void UpdateGekisouRanking(IReadOnlyGekisouFrameResult gekisouResult)
		{
			if (_isEnabledGekisou)
			{
				_prevFrameGekisouRankConfirmed = false;
				_prevFrameConfirmedMyGekisouRank = -1;
				int num = OnUpdateGekisouRanking(gekisouResult);
				if (num >= 1)
				{
					_prevFrameConfirmedMyGekisouRank = num;
					_prevFrameGekisouRankConfirmed = true;
				}
			}
		}

		protected virtual int OnUpdateGekisouRanking(IReadOnlyGekisouFrameResult gekisouResult)
		{
			_gekisouRankingFrameResult.Clear();
			_frameResult.SetGekisouRankingFrameResult(_gekisouRankingFrameResult);
			return _gekisouRankingUpdater?.UpdateRanking(gekisouResult, _gekisouRankingFrameResult) ?? (-1);
		}

		protected void OnUpdateGekisouView()
		{
			if (!_isEnabledGekisou)
			{
				return;
			}
			LiveFrameResult frameResult = _frameResult;
			LiveStateProperty property = _property;
			IReadOnlyGekisouFrameResult gekisouFrameResult = frameResult.GekisouFrameResult;
			LiveViewPresenter liveViewPresenter = property.LiveViewPresenter;
			ReadOnlySpan<int> currentFrameStateUpdateRangeIndexList = gekisouFrameResult.CurrentFrameStateUpdateRangeIndexList;
			if (currentFrameStateUpdateRangeIndexList.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				liveViewPresenter.OnUpdateGekisouRange(gekisouFrameResult.GetGekisouRangeState(currentFrameStateUpdateRangeIndexList[(int)num]).SimulateState);
				if (num + 1L == (uint)currentFrameStateUpdateRangeIndexList.Length)
				{
					break;
				}
				num++;
			}
		}

		private void OnUpdateGekisouSE()
		{
			if (!_isEnabledGekisou)
			{
				return;
			}
			LiveStateProperty property = _property;
			ILiveDataContainer liveDataContainer = property.LiveDataContainer;
			LiveSoundPlayer liveSoundPlayer = property.LiveSoundPlayer;
			IMemberDataContainer memberDataContainer = liveDataContainer.MemberDataContainer;
			IReadOnlyGekisouFrameResult gekisouFrameResult = _frameResult.GekisouFrameResult;
			int completedGekisouCount = gekisouFrameResult.CompletedGekisouCount;
			if (completedGekisouCount < _gekisouRanges.Count)
			{
				float num = (float)Math.Floor((float)gekisouFrameResult.GetGekisouRangeState(completedGekisouCount).TimeToGekisouRangeMs / 1000f);
				int num2;
				if (num == float.PositiveInfinity)
				{
					num2 = 1;
				}
				else
				{
					float num3 = num;
					uint num4 = ((num3 == num3) ? ((!(num3 < 2.1474836E+09f)) ? 2147483647u : ((num3 > -2.1474836E+09f) ? ((uint)(int)num3) : 2147483648u)) : 0u);
					float num5 = num;
					num2 = ((int)num4 & ~((int)((uint)((num5 == num5) ? ((!(num5 < 2.1474836E+09f)) ? int.MaxValue : ((num5 > -2.1474836E+09f) ? ((int)num5) : int.MinValue)) : 0) >> 31 << 31) >> 31)) + 1;
				}
				int num6 = num2;
				_gekisouCountIntCache.Update(num6);
				if (_gekisouCountIntCache.IsChanged && num6 <= LivePresenterConstants.GekisouCountDownMax)
				{
					int num7 = liveSoundPlayer.PlaySe(LiveSeType.GekisouCountDown);
				}
			}
			GekisouRankingFrameResult gekisouRankingFrameResult = _gekisouRankingFrameResult;
			if (gekisouRankingFrameResult == null || !gekisouRankingFrameResult.CurrentFrameConfirm)
			{
				return;
			}
			IMemberData memberData;
			if (IsPlayVoiceRank(gekisouRankingFrameResult.MyPlayerRanking))
			{
				int gekisouIndex = _gekisouRankingFrameResult.CurrentFrameConfirmGekisouRanking.GekisouIndex;
				LivePresentationUpdater livePresentationUpdater = _context.LivePresentationUpdater;
				if (livePresentationUpdater != null)
				{
					List<int>[] gekisouSkillExecutorMemberIndexArray = livePresentationUpdater.GekisouSkillExecutorMemberIndexArray;
					if (gekisouSkillExecutorMemberIndexArray != null && gekisouIndex < gekisouSkillExecutorMemberIndexArray.Length)
					{
						List<int> list = gekisouSkillExecutorMemberIndexArray[gekisouIndex];
						int count = list.Count;
						if (count >= 1)
						{
							int index = list[LiveRandom.Range(LiveRandomType.Presentation, count)];
							memberData = memberDataContainer.SelfMemberList[index];
							goto IL_046d;
						}
					}
				}
				IReadOnlyList<IMemberData> selfMemberList = memberDataContainer.SelfMemberList;
				memberData = selfMemberList[LiveRandom.Range(LiveRandomType.Presentation, selfMemberList.Count)];
				goto IL_046d;
			}
			IL_048d:
			int myPlayerRanking = _gekisouRankingFrameResult.MyPlayerRanking;
			if (IsPlayCheerSeRank(myPlayerRanking))
			{
				liveSoundPlayer.PlaySe((myPlayerRanking != 1) ? LiveSeType.GekisouOthersCheers : LiveSeType.GekisouFirstCheers);
			}
			return;
			IL_046d:
			liveSoundPlayer.PlayCharacterGekisouTopVoice(memberData.CharacterID);
			goto IL_048d;
		}

		private static bool IsPlayVoiceRank(int rank)
		{
			return rank == 1;
		}

		private static bool IsPlayCheerSeRank(int rank)
		{
			return rank < 4;
		}

		protected void OnChangeLifeDiff(int diff)
		{
			LiveStateProperty property = _property;
			LivePlayingContext context = _context;
			LiveExecutor liveExecutor = property.LiveExecutor;
			int timeMs;
			if (context != null)
			{
				SkillInput skillInput = context.SkillInput;
				if (skillInput == null)
				{
					timeMs = 0;
				}
				else
				{
					int timeMs2 = skillInput.TimeMs;
					int? num = null;
					timeMs = new int?(timeMs2).GetValueOrDefault();
				}
			}
			else
			{
				timeMs = 0;
			}
			if (diff >= 1)
			{
				liveExecutor.Recovery(timeMs, diff, allowOverHeal: false);
			}
			else if (diff != 0)
			{
				liveExecutor.Damage(timeMs, 0 - diff, safety: false);
			}
		}
	}
}
