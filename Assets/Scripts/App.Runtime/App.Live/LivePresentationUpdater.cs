using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using App.Live.Background;
using App.Live.Presenter;
using App.LiveBase;
using App.LiveLogic;
using App.LiveLogic.Gekisou;
using App.LiveLogic.Skill;
using App.Master;
using App.Network;
using Cpp2CS.Layouts;
using FTLiveSimulator;
using UnityEngine;
using ZLinq;

namespace App.Live
{
	public sealed class LivePresentationUpdater : IDisposable
	{
		private readonly LivePresentationFrameResult _frameResult = new LivePresentationFrameResult();

		private readonly LiveStateProperty _property;

		private readonly LiveSoundPlayer _liveSoundPlayer;

		private readonly ComboCharacterLotteryMachine _comboCharacterLotteryMachine;

		private readonly LiveSkillMemberVoiceLotteryMachine _liveSkillVoiceLotteryMachine;

		private readonly GekisouSkillMemberPresentationLottery _gekisouSkillMemberPresentationLottery;

		private readonly LiveMusicEventReceiver _eventReceiver;

		private readonly IReadOnlyMultiPlayNetworkState _multiPlayNetworkState;

		private readonly RhythmUpdater _rhythmUpdater;

		public readonly List<int>[] GekisouSkillExecutorMemberIndexArray;

		private readonly Color[] _characterUniqueColors;

		private readonly float[] _liveSkillEffectLengthArray;

		private readonly Stack<LiveBackgroundMotionCommand> _motionChangeCommands;

		private VocalSectionChangeState _vocalSectionChangeState;

		private readonly float _baseBPM;

		private readonly float _maxRate;

		private readonly int _rankDelayTimeMs;

		private int _Bar;

		private float _currentSmoothedMultiPlayRank;

		private float _remainedTime;

		private Color? _currentOverrideColor;

		private LivePhaseType _nextLivePhase;

		private LiveScoreRank _previousScoreRank;

		private readonly int _outroUseTimeMs;

		private readonly LiveLaneFingerState _liveLaneFingerState;

		public LivePresentationUpdater(LiveStateProperty property, ILiveDataContainer liveDataContainer, IReadOnlyLiveBootGameplayData gameSettings, IRhythmSetting rhythmSettings, LiveSoundPlayer liveSoundPlayer, IJudgementAreaOffsetProvider judgementAreaOffsetProvider, int outroUseTimeMs)
		{
			List<int>[] array = new List<int>[3]
			{
				new List<int>(5),
				null,
				null
			};
			List<int> list = new List<int>(5);
			if (list != null && !(list is List<int>))
			{
				throw new ArrayTypeMismatchException();
			}
			if ((uint)array.Length >> 1 << 1 == 0)
			{
				throw new IndexOutOfRangeException();
			}
			array[1] = list;
			array[2] = new List<int>(5);
			GekisouSkillExecutorMemberIndexArray = array;
			_motionChangeCommands = new Stack<LiveBackgroundMotionCommand>();
			_currentSmoothedMultiPlayRank = 5f;
			_baseBPM = 120f;
			_maxRate = 2f;
			_rankDelayTimeMs = 2000;
			_Bar = -1;
			_property = property;
			_liveSoundPlayer = liveSoundPlayer;
			int laneCountMax = gameSettings.LiveSettings.LaneCountMax;
			_frameResult.CurrentLaneResultStateArray = new LaneResultState[laneCountMax];
			_liveLaneFingerState = new LiveLaneFingerState(laneCountMax, judgementAreaOffsetProvider, gameSettings.LiveSettings.NoteSettings.StopInVainTimeMsDiff);
			_comboCharacterLotteryMachine = new ComboCharacterLotteryMachine(liveDataContainer.ComboCommonVoices, liveDataContainer.ComboFixedVoices);
			_liveSkillVoiceLotteryMachine = new LiveSkillMemberVoiceLotteryMachine(liveDataContainer.LiveSkillCommonVoices, liveDataContainer.LiveSkillFixedVoices);
			_gekisouSkillMemberPresentationLottery = new GekisouSkillMemberPresentationLottery(liveDataContainer);
			_rhythmUpdater = new RhythmUpdater(rhythmSettings);
			IReadOnlyDictionary<long, ICharacterData> characterDataDictionary = liveDataContainer.MemberDataContainer.CharacterDataDictionary;
			_characterUniqueColors = (from x in liveDataContainer.MemberDataContainer.SelfMemberSkillOrderMemberList.AsValueEnumerable()
				select characterDataDictionary[x.CharacterID].MainColor).ToArray();
			_liveSkillEffectLengthArray = GetSkillEffectLength(liveDataContainer);
			_multiPlayNetworkState = property.MultiPlayNetworkState;
			_eventReceiver = new LiveMusicEventReceiver(liveSoundPlayer.IsCurrentMusicPlayback);
			_eventReceiver.OnMotionChangeEvent = (LiveBackgroundMotionCommand x) =>
			{
				_motionChangeCommands.Push(x);
			};
			_eventReceiver.OnVocalSectionChangeEvent = (bool isStart) =>
			{
				_vocalSectionChangeState = (isStart ? VocalSectionChangeState.Started : VocalSectionChangeState.Ended);
			};
			_eventReceiver.OnLivePhaseChangeEvent = (LivePhaseType x) =>
			{
				if (_nextLivePhase <= LivePhaseType.ChorusEnd)
				{
					_nextLivePhase = x;
				}
			};
			_outroUseTimeMs = outroUseTimeMs;
		}

		public IReadOnlyPresentationFrameResult Update(float deltaTime, IReadOnlyLiveFrameResult liveFrameResult)
		{
			_frameResult.Clear();
			IReadOnlyLiveExecutorFrameResult executorFrameResult = liveFrameResult.ExecutorFrameResult;
			IReadOnlyGekisouFrameResult gekisouFrameResult = liveFrameResult.GekisouFrameResult;
			IReadOnlySkillFrameResult skillFrameResult = liveFrameResult.SkillFrameResult;
			OnUpdateBackgroundColor(deltaTime);
			OnUpdateMusicScore(liveFrameResult, deltaTime);
			OnUpdateJudgement(liveFrameResult, executorFrameResult);
			OnUpdateGekisou(gekisouFrameResult, skillFrameResult);
			OnUpdateComboCharacterLottery(executorFrameResult);
			LivePresentationFrameResult frameResult = _frameResult;
			if ((uint)frameResult.GekisouSkillExecutorMemberIndex >> 31 << 31 == 0)
			{
				_remainedTime = 0f;
				Unsafe.As<Color?, Cpp2CS.Layouts.System_Nullable_1<Color>>(ref _currentOverrideColor).hasValue = false;
				Unsafe.As<Color?, Cpp2CS.Layouts.System_Nullable_1<Color>>(ref _currentOverrideColor).value = default;
				frameResult.IsLiveSkillPresentationSuppressed = true;
			}
			else
			{
				OnUpdateLiveSkillVoiceLottery(executorFrameResult);
			}
			OnUpdateMultiPlay(executorFrameResult, _multiPlayNetworkState);
			LivePresentationFrameResult frameResult2 = _frameResult;
			float uORate = GetUORate(executorFrameResult.CurrentScoreRank);
			LivePresentationFrameResult frameResult3 = _frameResult;
			frameResult2.UOPenlightRate = uORate;
			frameResult3.SetCurrentBackgroundColor(_currentOverrideColor);
			Stack<LiveBackgroundMotionCommand> motionChangeCommands = _motionChangeCommands;
			LivePresentationFrameResult frameResult4;
			while (true)
			{
				bool flag = motionChangeCommands.TryPop(out var result);
				frameResult4 = _frameResult;
				if (!flag)
				{
					break;
				}
				frameResult4.AddMotionCommands(result);
				motionChangeCommands = _motionChangeCommands;
			}
			if (frameResult4 == null)
			{
				throw new NullReferenceException();
			}
			VocalSectionChangeState vocalSectionChangeState = _vocalSectionChangeState;
			_vocalSectionChangeState = VocalSectionChangeState.None;
			frameResult4.VocalSectionChangeState = vocalSectionChangeState;
			return frameResult4;
		}

		public void RestorePhaseFromTimeMs(int timeMs)
		{
			_nextLivePhase = ((_liveSoundPlayer.GetMusicLength() - _outroUseTimeMs >= timeMs) ? LivePhaseType.Playing : LivePhaseType.Outro);
		}

		private void OnUpdateMusicScore(IReadOnlyLiveFrameResult liveFrameResult, float deltaTime)
		{
			IReadOnlyLiveExecutorFrameResult executorFrameResult = liveFrameResult.ExecutorFrameResult;
			IReadOnlyMusicScorePosition simulatePosition = executorFrameResult.GetSimulatePosition();
			if (executorFrameResult.IsChangeBPM)
			{
				float currentBPM = executorFrameResult.GetCurrentBPM();
				float baseBPM = _baseBPM;
				_frameResult.PlaySpeedAtCurrentBPM = CalculatePlaySpeedAtCurrentBPM(baseBPM, currentBPM);
			}
			if (simulatePosition.Bar != _Bar)
			{
				int bar = simulatePosition.Bar;
				LivePresentationFrameResult frameResult = _frameResult;
				_Bar = bar;
				frameResult.IsBarChanged = true;
			}
			RhythmUpdater rhythmUpdater = _rhythmUpdater;
			if (rhythmUpdater != null)
			{
				rhythmUpdater.UpdateMusicPosition(simulatePosition.Bar, simulatePosition.BarProgress, out var shouldPlay);
				_frameResult.ShouldPlayRhythmAction = shouldPlay;
			}
			LiveSoundPlayer liveSoundPlayer = _liveSoundPlayer;
			LivePhaseType nextLivePhase = _nextLivePhase;
			long musicLength = liveSoundPlayer.GetMusicLength();
			int simulateTimeMs = executorFrameResult.GetSimulateTimeMs();
			LivePhaseType nextLivePhase2 = _nextLivePhase;
			LivePhaseType nextLivePhase3;
			if (nextLivePhase2 > LivePhaseType.Playing)
			{
				if (nextLivePhase2 > LivePhaseType.ChorusPlaying)
				{
					if (nextLivePhase2 == LivePhaseType.ChorusEnd)
					{
						nextLivePhase3 = LivePhaseType.Playing;
						_nextLivePhase = nextLivePhase3;
						goto IL_047e;
					}
					if (nextLivePhase2 != LivePhaseType.Outro)
					{
						if (nextLivePhase2 == LivePhaseType.HideStage && musicLength <= simulateTimeMs)
						{
							nextLivePhase3 = LivePhaseType.AfterEnd;
							_nextLivePhase = nextLivePhase3;
						}
					}
					else if (musicLength + -1000L <= simulateTimeMs)
					{
						nextLivePhase3 = LivePhaseType.HideStage;
						_nextLivePhase = nextLivePhase3;
					}
				}
				else
				{
					if (nextLivePhase2 == LivePhaseType.ChorusStart)
					{
						nextLivePhase3 = LivePhaseType.ChorusPlaying;
						_nextLivePhase = nextLivePhase3;
						goto IL_047e;
					}
					if (nextLivePhase2 == LivePhaseType.ChorusPlaying)
					{
						goto IL_03a9;
					}
				}
			}
			else
			{
				if (nextLivePhase2 <= LivePhaseType.BeforeStart)
				{
					if (nextLivePhase2 != LivePhaseType.None)
					{
						if (nextLivePhase2 != LivePhaseType.BeforeStart || simulateTimeMs < 1)
						{
							goto IL_047e;
						}
						nextLivePhase3 = LivePhaseType.Intro;
					}
					else
					{
						nextLivePhase3 = LivePhaseType.BeforeStart;
					}
				}
				else
				{
					if (nextLivePhase2 != LivePhaseType.Intro)
					{
						if (nextLivePhase2 != LivePhaseType.Playing)
						{
							goto IL_047e;
						}
						goto IL_03a9;
					}
					if (executorFrameResult.GetCurrentFrameJudgementNoteIdList().Length > 0)
					{
						nextLivePhase3 = LivePhaseType.Playing;
					}
					else
					{
						if (!executorFrameResult.FinishedAllNoteUpdate)
						{
							goto IL_047e;
						}
						nextLivePhase3 = LivePhaseType.Playing;
					}
				}
				_nextLivePhase = nextLivePhase3;
			}
			IL_047e:
			LiveScoreRank currentScoreRank = executorFrameResult.CurrentScoreRank;
			if (currentScoreRank != _previousScoreRank)
			{
				_previousScoreRank = currentScoreRank;
			}
			_frameResult.LivePhaseType = nextLivePhase;
			return;
			IL_03a9:
			if (musicLength - _outroUseTimeMs >= simulateTimeMs)
			{
				goto IL_047e;
			}
			nextLivePhase3 = LivePhaseType.Outro;
			_nextLivePhase = nextLivePhase3;
			goto IL_047e;
		}

		private void OnUpdateJudgement(IReadOnlyLiveFrameResult liveFrameResult, IReadOnlyLiveExecutorFrameResult executorFrameResult)
		{
			if (!executorFrameResult.FinishedAllNoteUpdate)
			{
				if (executorFrameResult.GetCurrentInput() == null)
				{
					_frameResult.ClearLaneResultStates();
					return;
				}
				LivePresentationFrameResult frameResult = _frameResult;
				_liveLaneFingerState.OnUpdateJudgement(liveFrameResult, executorFrameResult, frameResult.CurrentLaneResultStateArray);
			}
			else
			{
				_frameResult.ClearLaneResultStates();
			}
		}

		private void OnUpdateGekisou(IReadOnlyGekisouFrameResult gekisouFrameResult, IReadOnlySkillFrameResult skillFrameResult)
		{
			IReadOnlyGekisouRangeState currentGekisouRangeState = gekisouFrameResult.GetCurrentGekisouRangeState();
			if (currentGekisouRangeState == null)
			{
				return;
			}
			GekisouMissionType gekisouMissionType = currentGekisouRangeState.GekisouRange.GekisouMissionType;
			if (currentGekisouRangeState.SimulateState == GekisouRangeSimulateState.RangeStartFrame)
			{
				IReadOnlyList<IMemberData> gekisouSkillExecutors = _gekisouSkillMemberPresentationLottery.GetGekisouSkillExecutors(gekisouMissionType);
				_frameResult.IsGekisouSkillExecutorExists = gekisouSkillExecutors.Count > 0;
				(IMemberData, int) tuple = LotteryGekisouSkillExecutorMember(gekisouMissionType);
				(_frameResult.GekisouSkillExecutorMember, _) = tuple;
				_frameResult.GekisouSkillExecutorMemberIndex = tuple.Item2;
			}
			AddGekisouSkillExecutorMembers(gekisouFrameResult.CurrentPlayingGekisouRangeIndex, skillFrameResult);
		}

		private void AddGekisouSkillExecutorMembers(int rangeIndex, IReadOnlySkillFrameResult skillFrameResult)
		{
			List<int>[] gekisouSkillExecutorMemberIndexArray = GekisouSkillExecutorMemberIndexArray;
			if ((uint)rangeIndex >= (uint)gekisouSkillExecutorMemberIndexArray.Length)
			{
				throw new IndexOutOfRangeException();
			}
			ILiveDataContainer liveDataContainer = _property.LiveDataContainer;
			if (liveDataContainer == null)
			{
				throw new NullReferenceException();
			}
			List<int> list = gekisouSkillExecutorMemberIndexArray[rangeIndex];
			IReadOnlyList<int> selfMemberSkillOrderIndexList = liveDataContainer.MemberDataContainer.SelfMemberSkillOrderIndexList;
			ReadOnlySpan<IReadOnlySkillState> currentFrameUpdateSkill = skillFrameResult.GetCurrentFrameUpdateSkill();
			if (currentFrameUpdateSkill.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				IReadOnlySkillState readOnlySkillState = currentFrameUpdateSkill[(int)num];
				if (readOnlySkillState.Skill.Type == SkillType.Gekisou && readOnlySkillState.SkillEffectStateList.AsValueEnumerable().Any((IReadOnlySkillEffectState effect) => effect.SimulateState == SkillSimulateState.ExecuteFrame))
				{
					int item = selfMemberSkillOrderIndexList[readOnlySkillState.Skill.MemberSkillIndex];
					if (!list.Contains(item))
					{
						list.Add(item);
					}
				}
				if (num + 1L == (uint)currentFrameUpdateSkill.Length)
				{
					break;
				}
				num++;
			}
		}

		private (IMemberData member, int index) LotteryGekisouSkillExecutorMember(GekisouMissionType gekisouMissionType)
		{
			IMemberData memberData = _gekisouSkillMemberPresentationLottery.GetMember(gekisouMissionType);
			IReadOnlyList<int> selfMemberSkillOrderIndexList = _property.LiveDataContainer.MemberDataContainer.SelfMemberSkillOrderIndexList;
			IReadOnlyList<IMemberData> selfMemberSkillOrderMemberList = _property.LiveDataContainer.MemberDataContainer.SelfMemberSkillOrderMemberList;
			int num = 0;
			int item;
			while (true)
			{
				if (num < selfMemberSkillOrderMemberList.Count)
				{
					if (selfMemberSkillOrderMemberList[num].CharacterID != memberData.CharacterID)
					{
						num++;
						continue;
					}
					item = selfMemberSkillOrderIndexList[num];
					break;
				}
				memberData = null;
				item = -1;
				break;
			}
			(IMemberData, int) tuple = default;
			return (member: memberData, index: item);
		}

		private void OnUpdateComboCharacterLottery(IReadOnlyLiveExecutorFrameResult liveExecutorResult)
		{
			if (!IsOverThresholdCurrentFrame(liveExecutorResult))
			{
				return;
			}
			MasterLiveDialogueCommon voice;
			if (_comboCharacterLotteryMachine.TryPopFixedVoice(out var pair))
			{
				_frameResult.LiveDialogueFixedPair = pair;
			}
			else if (_comboCharacterLotteryMachine.TryPopCommonVoice(out voice, LiveDialogueCallType.Call, -1L, shortageRefresh: true))
			{
				_frameResult.AddCommonComboVoice(voice);
				if (_comboCharacterLotteryMachine.TryPopCommonVoice(out var voice2, LiveDialogueCallType.Response, voice.CharacterID, shortageRefresh: true))
				{
					_frameResult.AddCommonComboVoice(voice2);
				}
			}
			bool IsOverThresholdCurrentFrame(IReadOnlyLiveExecutorFrameResult frameResult)
			{
				if (frameResult.IsUpdatedCombo())
				{
					int comboCallDisableLastNNotes = _property.BootData.View.LiveViewSettings.ComboCallDisableLastNNotes;
					int judgementNoteTotalCount = _property.UseMusicScore.JudgementNoteTotalCount;
					int judgedJudgementNoteCount = frameResult.JudgedJudgementNoteCount;
					if (comboCallDisableLastNNotes >= 1 && judgementNoteTotalCount - judgedJudgementNoteCount <= comboCallDisableLastNNotes)
					{
						return false;
					}
					int num = frameResult.CurrentCombo;
					int currentFrameAddCombo = frameResult.GetCurrentFrameAddCombo();
					if (currentFrameAddCombo < 1)
					{
						return false;
					}
					int num2 = currentFrameAddCombo + -1;
					int num3;
					while (true)
					{
						num3 = num - ((int)(((long)((ulong)(num * 1374389535L) >> 37 << 37) >> 37) & 0xFFFFFFFFL) + (int)((ulong)(num * 1374389535L) >> 63)) * 100;
						if (num3 == 0 || num2 == 0)
						{
							break;
						}
						num += -1;
						num2 += -1;
					}
					return num3 == 0;
				}
				return false;
			}
		}

		private void OnUpdateLiveSkillVoiceLottery(IReadOnlyLiveExecutorFrameResult liveExecutorResult)
		{
			ReadOnlySpan<SkillExecuteEvent> currentFrameExecuteLiveSkillEventList = liveExecutorResult.GetCurrentFrameExecuteLiveSkillEventList();
			if (currentFrameExecuteLiveSkillEventList.Length >= 1)
			{
				ILiveDataContainer liveDataContainer = _property.LiveDataContainer;
				if (liveDataContainer == null)
				{
					throw new NullReferenceException();
				}
				int index = currentFrameExecuteLiveSkillEventList[0].Index;
				long characterID = liveDataContainer.MemberDataContainer.SelfMemberSkillOrderMemberList[index].CharacterID;
				if (_liveSkillVoiceLotteryMachine.TryPopFixedVoice(characterID, out var pair))
				{
					_frameResult.LiveSkillFixedVoice = pair;
				}
				else
				{
					bool flag = _liveSkillVoiceLotteryMachine.TryPopCommonVoiceCharacter(characterID, LiveDialogueCallType.Call, out var voice, shortageRefresh: true);
					_frameResult.AddCommonLiveSkillVoice(voice);
					bool flag2 = _liveSkillVoiceLotteryMachine.TryPopCommonVoiceIgnoreCharacter(characterID, LiveDialogueCallType.Response, out var voice2, shortageRefresh: true);
					_frameResult.AddCommonLiveSkillVoice(voice2);
				}
				Color value = _characterUniqueColors[index];
				Color? color = null;
				color = value;
				float[] liveSkillEffectLengthArray = _liveSkillEffectLengthArray;
				_currentOverrideColor = color;
				_remainedTime = liveSkillEffectLengthArray[index];
			}
		}

		private float[] GetSkillEffectLength(ILiveDataContainer liveDataContainer)
		{
			float[] array = new float[5];
			IReadOnlyDictionary<SkillType, IReadOnlyDictionary<long, ISkillEffectData>> effectDictionary = liveDataContainer.SkillDataContainer.EffectDictionary;
			IReadOnlyList<ILiveSkillData> liveSkillOrder = liveDataContainer.SkillDataContainer.LiveSkillOrder;
			if (liveSkillOrder.AsValueEnumerable().Count() >= 1)
			{
				int num = 0;
				long num2 = 0L;
				while (true)
				{
					long id = liveSkillOrder[num].Id;
					if (effectDictionary.TryGetValue(SkillType.Live, out var value) && value.TryGetValue(id, out var value2))
					{
						array[(nint)num2] = value2.ActivationTimeSecond;
					}
					if (num2 + 1L >= liveSkillOrder.AsValueEnumerable().Count())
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

		private void OnUpdateBackgroundColor(float deltaTime)
		{
			float remainedTime = _remainedTime;
			if (remainedTime > 0f)
			{
				_remainedTime = remainedTime - deltaTime;
				if (remainedTime - deltaTime < 0f)
				{
					_currentOverrideColor = null;
				}
			}
		}

		private void OnUpdateMultiPlay(IReadOnlyLiveExecutorFrameResult executorFrameResult, IReadOnlyMultiPlayNetworkState networkState)
		{
			if (networkState != null)
			{
				int simulateTimeMs = executorFrameResult.GetSimulateTimeMs();
				int myPlayerRank = networkState.GetMyPlayerRank(_rankDelayTimeMs + simulateTimeMs);
				float currentSmoothedMultiPlayRank = _currentSmoothedMultiPlayRank;
				_currentSmoothedMultiPlayRank = currentSmoothedMultiPlayRank + ((float)myPlayerRank - currentSmoothedMultiPlayRank) * 0.5f;
			}
		}

		private float CalculatePlaySpeedAtCurrentBPM(float baseBPM, float currentBPM)
		{
			if (baseBPM <= 0f)
			{
				return 1f;
			}
			float maxRate = _maxRate;
			if (!(currentBPM / baseBPM > maxRate))
			{
				return currentBPM / baseBPM;
			}
			float num = currentBPM / baseBPM;
			while (num * 0.5f > maxRate)
			{
				num *= 0.5f;
			}
			return num * 0.5f;
		}

		private float GetUORate(LiveScoreRank liveScoreRank)
		{
			int value;
			if (_multiPlayNetworkState == null)
			{
				value = (((uint)(liveScoreRank + -4) < 4u) ? ((liveScoreRank + -4 == LiveScoreRank.None) ? 1036831949 : ((liveScoreRank + -4 == LiveScoreRank.E) ? 1045220557 : ((liveScoreRank + -4 != LiveScoreRank.D) ? 1056964608 : 1050253722))) : 0);
			}
			else
			{
				float currentSmoothedMultiPlayRank = _currentSmoothedMultiPlayRank;
				value = ((!(currentSmoothedMultiPlayRank + -0.1f < 3f)) ? ((currentSmoothedMultiPlayRank + -0.1f < 4f) ? 1036831949 : 0) : ((!(currentSmoothedMultiPlayRank + -0.1f < 1f)) ? ((!(currentSmoothedMultiPlayRank + -0.1f < 2f)) ? 1045220557 : 1050253722) : 1056964608));
			}
			return BitConverter.Int32BitsToSingle(value);
		}

		public void Dispose()
		{
			_eventReceiver?.Dispose();
		}
	}
}
