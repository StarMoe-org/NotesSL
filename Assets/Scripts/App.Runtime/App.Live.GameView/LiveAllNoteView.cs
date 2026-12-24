using System;
using System.Collections.Generic;
using App.LiveBase;
using App.LiveLogic;
using App.LiveLogic.Gekisou;
using App.Options;
using FTLiveSimulator;
using Fwk.Utility;
using SiriusAsset;
using UnityEngine;
using ZLinq;
using ZLinq.Linq;

namespace App.Live.GameView
{
	public class LiveAllNoteView : MonoBehaviour, ILivePausable
	{
		private static List<int> _intCacheIdList = new List<int>(2);

		[SerializeField]
		private Transform _noteSpawnRoot;

		[SerializeField]
		private LiveAllNoteViewContainer _noteContainer;

		[SerializeField]
		private LiveAllNoteLineViewContainer _lineContainer;

		[SerializeField]
		private LivePairNoteLineViewContainer _pairNoteLineContainer;

		[SerializeField]
		private JudgementPositionsGuide _positionsGuide;

		[SerializeField]
		private JudgementPositionLineRenderer _judgementLineRenderer;

		[SerializeField]
		private LiveAllBarLineView _barLineView;

		[SerializeField]
		private LiveAllSkillLineView _skillLineView;

		[Range(-0.1f, 0.1f)]
		[SerializeField]
		private float _viewProgressOffset;

		private Vector2 _spawnPoint2d;

		[SerializeField]
		private float _viewMinProgress = -0.05f;

		[SerializeField]
		private float _viewMaxProgress = 0.05f;

		private IReadOnlyLiveNoteJudgementRoot _judgementRoot2D;

		private Dictionary<int, LiveNoteViewBase> _currentSpawnNoteDictionary;

		private readonly NoteDrawOrderAllocator<LiveNoteViewBase> _drawOrderAllocator = new NoteDrawOrderAllocator<LiveNoteViewBase>((LiveNoteViewBase view) => view.NoteTimeMs, (LiveNoteViewBase view) => view.LaneCenter, (LiveNoteViewBase view, int rank) =>
		{
			view.SetDrawOrderRank(rank);
		}, LiveNoteViewUtility.LastDrawOrderRank);

		private Dictionary<int, LiveNoteLineViewUnitParamList> _currentSpawnNoteLineUnitsDictionary;

		private Dictionary<int, LiveNoteLineViewBase> _currentSpawnNoteLineDictionary;

		private Dictionary<int, LiveNoteViewBase> _currentSpawnLineBeginNoteDictionary;

		private Dictionary<int, LivePairNoteLineView> _currentSpawnPairNoteLineDictionary;

		[SerializeField]
		private float _oneLaneUnitWidth;

		private readonly LiveGameGenericStack<LiveNoteLineViewUnitParam> _lineUnitParamStack = new LiveGameGenericStack<LiveNoteLineViewUnitParam>(60, 20);

		private readonly LiveGameGenericStack<LiveNoteLineViewUnitParamList> _lineUnitParamListStack = new LiveGameGenericStack<LiveNoteLineViewUnitParamList>(6, 2);

		private Dictionary<NoteSimulateState, Action<INoteSimulateResult, IReadOnlyLiveExecutorFrameResult, IGekisouNoteParameterGetter>> _noteUpdateActionDictionary;

		private IReadOnlyLiveViewSettings _viewSettings;

		private IReadOnlyLaneViewSettings _laneViewSettings;

		private IReadOnlyNoteSettings _noteSettings;

		private int _noteDisplayOffsetMs;

		private int _notePoolMaxInitCapacity = -1;

		private IReadOnlyLiveNoteJudgementRoot _judgementRoot3D;

		private IReadOnlyJudgementAreaOffsetSettings _judgementAreaOffsetSettings;

		private LiveNoteSkinAsset _noteSkinAsset;

		private bool _isShowSimultaneousLine;

		private bool _isRhythmSupport;

		private bool _pendingRespawnPairNoteLines;

		private bool _pendingRespawnNoteLines;

		private float _slideOpacity;

		private float _guideOpacity;

		private float _laneMinPointX;

		private float _laneMaxPointX;

		private IJudgementAreaOffsetProvider _offsetProvider;

		private float _slideNormalMaxAlpha = 1f;

		private float _slideFullOpaqueAlpha = 1f;

		private float _guideNormalMaxAlpha = 1f;

		private IReadOnlyLiveMusicScore _musicScore;

		private HashSet<int> _viewNoteFilter;

		private float _slideOpacityMaxRatio = 1.6666666f;

		private float _guideOpacityMaxRatio = 1.6666666f;

		private float NoteDisplayOffsetSeconds => (float)_noteDisplayOffsetMs / 1000f;

		public void FullInitialize(IReadOnlyLiveViewSettings viewSettings, IReadOnlyLaneViewSettings laneViewSettings, IReadOnlyNoteSettings noteSettings, IReadOnlyLiveNoteJudgementRoot judgementRoot3D, IReadOnlyJudgementAreaOffsetSettings judgementAreaOffsetSettings, Vector2 spawnPoint, float viewProgressOffset, IReadOnlyLiveNoteJudgementRoot judgementRoot2D, LiveNoteSkinAsset noteSkinAsset, IReadOnlyLiveMusicScore musicScore, IJudgementAreaOffsetProvider offsetProvider, int notePoolMaxInitCapacity = -1)
		{
			_notePoolMaxInitCapacity = notePoolMaxInitCapacity;
			_viewSettings = viewSettings;
			_laneViewSettings = laneViewSettings;
			_noteSettings = noteSettings;
			float y = laneViewSettings.LaneBaseVertices[0].y;
			_judgementRoot3D = judgementRoot3D;
			_judgementAreaOffsetSettings = judgementAreaOffsetSettings;
			_noteSkinAsset = noteSkinAsset;
			_musicScore = musicScore;
			_offsetProvider = offsetProvider;
			_isShowSimultaneousLine = viewSettings.IsShowSimultaneousLine;
			_isRhythmSupport = viewSettings.IsRhythmSupport;
			_slideOpacity = noteSettings.SlideNoteLineAlpha;
			float guideOpacity = noteSettings.GuideOpacity;
			Transform noteSpawnRoot = _noteSpawnRoot;
			_guideOpacity = guideOpacity;
			_spawnPoint2d = spawnPoint;
			noteSpawnRoot.localPosition = new Vector3
			{
				x = spawnPoint.x,
				y = spawnPoint.y
			};
			_judgementRoot2D = judgementRoot2D;
			_viewProgressOffset = viewProgressOffset;
			Vector3 noteJudgementPosition = _judgementRoot2D.GetNoteJudgementPosition(0);
			Vector3 noteJudgementPosition2 = _judgementRoot2D.GetNoteJudgementPosition(1);
			IReadOnlyLiveNoteJudgementRoot judgementRoot2D2 = _judgementRoot2D;
			_oneLaneUnitWidth = Math.Abs(noteJudgementPosition.x - noteJudgementPosition2.x);
			int laneCount = judgementRoot2D2.LaneCount;
			Transform noteSpawnRoot2 = _noteSpawnRoot;
			_laneMinPointX = -0.5f;
			_laneMaxPointX = (float)(laneCount + -1) + 0.5f;
			_noteContainer.Initialize(_oneLaneUnitWidth, noteSpawnRoot2.localPosition, _judgementRoot2D, noteSkinAsset, viewSettings.IsShowEaseNote, notePoolMaxInitCapacity);
			RefreshNoteDisplayOffset(noteSettings);
			float noteDisplayOffsetSeconds = NoteDisplayOffsetSeconds;
			Transform noteSpawnRoot3 = _noteSpawnRoot;
			_lineContainer.Initialize(noteSpawnRoot3.localPosition, _judgementRoot2D, judgementAreaOffsetSettings, noteDisplayOffsetSeconds, y, noteSettings.NoteSpeed, noteSkinAsset);
			InitOpacityMaxRatio();
			float slideNormalMaxAlpha = _lineContainer.SlideNormalMaxAlpha;
			LiveAllNoteLineViewContainer lineContainer = _lineContainer;
			_slideNormalMaxAlpha = slideNormalMaxAlpha;
			float slideMinGradientMaxAlpha = lineContainer.SlideMinGradientMaxAlpha;
			float slideFullOpaqueAlpha = ((slideMinGradientMaxAlpha > 0f) ? (_slideNormalMaxAlpha / slideMinGradientMaxAlpha) : 1f);
			LiveAllNoteLineViewContainer lineContainer2 = _lineContainer;
			_slideFullOpaqueAlpha = slideFullOpaqueAlpha;
			float guideNormalMaxAlpha = lineContainer2.GuideNormalMaxAlpha;
			float slideOpacity = _slideOpacity;
			_guideNormalMaxAlpha = guideNormalMaxAlpha;
			float slideOpacity2 = ComputeLineAlpha(slideOpacity, _slideNormalMaxAlpha, _slideOpacityMaxRatio, _slideFullOpaqueAlpha);
			float guideOpacity2 = _guideOpacity;
			_slideOpacity = slideOpacity2;
			float guideOpacity3 = ComputeLineAlpha(guideOpacity2, _guideNormalMaxAlpha, _guideOpacityMaxRatio);
			Transform noteSpawnRoot4 = _noteSpawnRoot;
			_guideOpacity = guideOpacity3;
			_barLineView.Initialize(_oneLaneUnitWidth, noteSpawnRoot4.localPosition, _judgementRoot2D, noteSettings, musicScore);
			_barLineView.SetEnabled(viewSettings.IsShowBarLine);
			if (viewSettings.IsShowSkillLine)
			{
				Transform noteSpawnRoot5 = _noteSpawnRoot;
				_skillLineView.Initialize(_oneLaneUnitWidth, noteSpawnRoot5.localPosition, _judgementRoot2D, noteSettings, musicScore);
			}
			LiveDebugServiceLocator.Service.InitializeNoteDebugViews(transform, _noteSettings, _noteSpawnRoot.localPosition, _judgementRoot2D, noteDisplayOffsetSeconds, y, offsetProvider);
			_pairNoteLineContainer.Initialize();
			_currentSpawnNoteDictionary = new Dictionary<int, LiveNoteViewBase>(128);
			_drawOrderAllocator.Clear();
			_currentSpawnNoteLineDictionary = new Dictionary<int, LiveNoteLineViewBase>(12);
			_currentSpawnNoteLineUnitsDictionary = new Dictionary<int, LiveNoteLineViewUnitParamList>(12);
			_currentSpawnLineBeginNoteDictionary = new Dictionary<int, LiveNoteViewBase>(4);
			_currentSpawnPairNoteLineDictionary = new Dictionary<int, LivePairNoteLineView>(24);
			Dictionary<NoteSimulateState, Action<INoteSimulateResult, IReadOnlyLiveExecutorFrameResult, IGekisouNoteParameterGetter>> dictionary = new Dictionary<NoteSimulateState, Action<INoteSimulateResult, IReadOnlyLiveExecutorFrameResult, IGekisouNoteParameterGetter>>(7);
			dictionary.Add(NoteSimulateState.Wait, UpdateEmpty);
			dictionary.Add(NoteSimulateState.PlayingFirst, UpdatePlayingNote);
			dictionary.Add(NoteSimulateState.PlayingBefore, UpdatePlayingNote);
			dictionary.Add(NoteSimulateState.PlayingJust, UpdatePlayingJust);
			dictionary.Add(NoteSimulateState.PlayingAfter, UpdatePlayingNote);
			dictionary.Add(NoteSimulateState.PlayingLast, UpdateEmpty);
			dictionary.Add(NoteSimulateState.Done, UpdateEmpty);
			_noteUpdateActionDictionary = dictionary;
			_positionsGuide.SetupGuideObjects(_judgementRoot2D);
			SetActiveJudgementLine(laneViewSettings.ShowJudgementLine);
			UpdateJudgementLineEndpoints(judgementRoot2D);
			StateInitialize();
		}

		private void RefreshNoteDisplayOffset(IReadOnlyNoteSettings noteSettings)
		{
			_noteDisplayOffsetMs = NoteBeforePlayingTimeGetter.GetNoteDisplayOffsetTimeMs(noteSettings);
		}

		public void StateInitialize()
		{
			foreach (KeyValuePair<int, LiveNoteViewBase> item in _currentSpawnNoteDictionary)
			{
				item.Value.Reset();
			}
			_currentSpawnNoteDictionary.Clear();
			_drawOrderAllocator.Clear();
			foreach (KeyValuePair<int, LiveNoteViewBase> item2 in _currentSpawnLineBeginNoteDictionary)
			{
				item2.Value.Reset();
			}
			_currentSpawnLineBeginNoteDictionary.Clear();
			_currentSpawnNoteLineDictionary.Clear();
			foreach (KeyValuePair<int, LiveNoteLineViewUnitParamList> item3 in _currentSpawnNoteLineUnitsDictionary)
			{
				foreach (LiveNoteLineViewUnitParam unitParam in item3.Value.UnitParamList)
				{
					_lineUnitParamStack.Return(unitParam);
				}
				_lineUnitParamListStack.Return(item3.Value);
			}
			_currentSpawnNoteLineUnitsDictionary.Clear();
			_currentSpawnPairNoteLineDictionary.Clear();
			_noteContainer.ReturnAll();
			_lineContainer.ReturnAll();
			_pairNoteLineContainer.ReturnAll();
			_pendingRespawnNoteLines = true;
		}

		public void Pause()
		{
			using ValueEnumerator<FromDictionary<int, LiveNoteViewBase>, KeyValuePair<int, LiveNoteViewBase>> valueEnumerator = _currentSpawnNoteDictionary.AsValueEnumerable().GetEnumerator<FromDictionary<int, LiveNoteViewBase>, KeyValuePair<int, LiveNoteViewBase>>();
			while (true)
			{
				bool flag = valueEnumerator.MoveNext();
				KeyValuePair<int, LiveNoteViewBase> current = valueEnumerator.Current;
				if (!flag)
				{
					break;
				}
				current.Value.Pause();
			}
		}

		public void Resume()
		{
			using ValueEnumerator<FromDictionary<int, LiveNoteViewBase>, KeyValuePair<int, LiveNoteViewBase>> valueEnumerator = _currentSpawnNoteDictionary.AsValueEnumerable().GetEnumerator<FromDictionary<int, LiveNoteViewBase>, KeyValuePair<int, LiveNoteViewBase>>();
			while (true)
			{
				bool flag = valueEnumerator.MoveNext();
				KeyValuePair<int, LiveNoteViewBase> current = valueEnumerator.Current;
				if (!flag)
				{
					break;
				}
				current.Value.Resume();
			}
		}

		public void UpdateNoteView(IReadOnlyLiveFrameResult frameResult)
		{
			_barLineView.UpdateFrame(frameResult);
			_skillLineView.UpdateFrame(frameResult);
			IReadOnlyLiveExecutorFrameResult executorFrameResult = frameResult.ExecutorFrameResult;
			UpdateNoteView(executorFrameResult, frameResult.GekisouFrameResult);
			IReadOnlyGekisouFrameResult gekisouFrameResult = frameResult.GekisouFrameResult;
			if (gekisouFrameResult != null)
			{
				UpdateGekisouNoteView(executorFrameResult, gekisouFrameResult);
			}
		}

		private void UpdateNoteView(IReadOnlyLiveExecutorFrameResult frameResult, IGekisouNoteParameterGetter gekisouNoteParameterGetter)
		{
			int simulateTimeMs = frameResult.GetSimulateTimeMs();
			CleanupNoteView(frameResult);
			if (_pendingRespawnPairNoteLines)
			{
				_pendingRespawnPairNoteLines = false;
				foreach (KeyValuePair<int, LiveNoteViewBase> pair in _currentSpawnNoteDictionary.AsValueEnumerable())
				{
					TrySpawnPairNoteLine(pair.Key, frameResult);
				}
			}
			ReadOnlySpan<int> updateNoteIdList = frameResult.GetCurrentFrameUpdateNoteIdList();
			for (int i = 0; i < updateNoteIdList.Length; i++)
			{
				INote note = frameResult.GetNoteState(updateNoteIdList[i]).Note;
				int noteId = note.Id;
				INoteSimulateResult noteState = frameResult.GetNoteState(noteId);
				if (!LiveNoteViewUtility.IsEnableViewNoteViewType(LiveNoteViewUtility.ConvertToLiveNoteViewType(note)))
				{
					continue;
				}
				if (_viewNoteFilter != null && !_viewNoteFilter.Contains(noteId))
				{
					continue;
				}
				if (_noteUpdateActionDictionary.TryGetValue(noteState.State, out Action<INoteSimulateResult, IReadOnlyLiveExecutorFrameResult, IGekisouNoteParameterGetter> updateAction))
				{
					updateAction(noteState, frameResult, gekisouNoteParameterGetter);
				}
			}
			_drawOrderAllocator.Flush();
			foreach (KeyValuePair<int, LiveNoteViewBase> pair in _currentSpawnNoteDictionary.AsValueEnumerable())
			{
				pair.Value.UpdateView();
			}
			foreach (KeyValuePair<int, LivePairNoteLineView> pair in _currentSpawnPairNoteLineDictionary.AsValueEnumerable())
			{
				INoteSimulateResult noteState = frameResult.GetNoteState(pair.Key);
				pair.Value.SetProgress(ConvertNoteViewProgress(noteState.Progress));
			}
			if (_pendingRespawnNoteLines)
			{
				_pendingRespawnNoteLines = false;
				ReadOnlySpan<int> updateLineIdList = frameResult.GetCurrentFrameUpdateLineIdList();
				for (int i = 0; i < updateLineIdList.Length; i++)
				{
					int lineId = updateLineIdList[i];
					if (_currentSpawnNoteLineDictionary.ContainsKey(lineId))
					{
						continue;
					}
					INoteLineState lineState = frameResult.GetNoteLineState(lineId);
					if (lineState.State != NoteLineSimulateState.Playing)
					{
						continue;
					}
					if (_viewNoteFilter != null && !_viewNoteFilter.Contains(lineState.Line.StartNote.Id))
					{
						continue;
					}
					TrySpawnNoteLine(lineState);
					int startNoteId = lineState.Line.StartNote.Id;
					if (!_currentSpawnLineBeginNoteDictionary.ContainsKey(startNoteId) && !_currentSpawnNoteDictionary.ContainsKey(startNoteId))
					{
						LiveNoteViewBase lineBeginNoteView = _noteContainer.Rent(LiveNoteViewType.None);
						lineBeginNoteView.SetActive(true);
						_currentSpawnLineBeginNoteDictionary[startNoteId] = lineBeginNoteView;
					}
				}
			}
			int noteDisplayOffsetMs = frameResult.NoteBeforePlayingTimeMsOffset;
			foreach (KeyValuePair<int, LiveNoteLineViewBase> pair in _currentSpawnNoteLineDictionary.AsValueEnumerable())
			{
				int lineId = pair.Key;
				LiveNoteLineViewBase lineView = pair.Value;
				INoteLineState lineState = frameResult.GetNoteLineState(lineId);
				INoteLine line = lineState.Line;
				IReadOnlyList<LiveNoteLineViewUnitParam> unitParamList = _currentSpawnNoteLineUnitsDictionary[lineId].UnitParamList;
				LiveNoteLineViewUnitParam currentUnitParam = null;
				for (int i = 0; i < unitParamList.Count; i++)
				{
					LiveNoteLineViewUnitParam unitParam = unitParamList[i];
					INoteLineConnectUnit connectUnit = lineState.LineConnectUnitSortedList[i];
					INoteSimulateResult startNoteState = frameResult.GetNoteState(connectUnit.StartNote.Id);
					float beginProgress = LiveNoteLineViewUtility.CalculateUnitNoteProgress(startNoteState.Progress, IsNoteJudged(startNoteState.State), simulateTimeMs, connectUnit.StartNote.MusicScorePosition.TimeMs, noteDisplayOffsetMs);
					INoteSimulateResult endNoteState = frameResult.GetNoteState(connectUnit.EndNote.Id);
					float endProgress = LiveNoteLineViewUtility.CalculateUnitNoteProgress(endNoteState.Progress, IsNoteJudged(endNoteState.State), simulateTimeMs, connectUnit.EndNote.MusicScorePosition.TimeMs, noteDisplayOffsetMs);
					unitParam.BeginProgress = beginProgress;
					unitParam.EndProgress = endProgress;
					if (beginProgress >= 1f && endProgress <= 1f)
					{
						currentUnitParam = unitParam;
					}
				}
				lineView.SetEnable(lineState.Enabled);
				lineView.SetPress(lineState.IsPressed(simulateTimeMs));
				lineView.SetMissed(lineState.Missed);
				lineView.UpdateView(simulateTimeMs);
				if (currentUnitParam != null && _currentSpawnLineBeginNoteDictionary.TryGetValue(line.StartNote.Id, out LiveNoteViewBase lineBeginNoteView))
				{
					float connectUnitProgress = LiveNoteLineViewUtility.CalculateConnectUnitProgress(currentUnitParam.BeginTimeMs, currentUnitParam.EndTimeMs, simulateTimeMs);
					float easedProgress = LiveCalculator.GetNoteLineTypeEasing(connectUnitProgress, currentUnitParam.EaseType);
					float laneCenter = MathUtility.EarlyFloatLerp(currentUnitParam.BeginCenterLane, currentUnitParam.EndCenterLane, easedProgress);
					float laneWidth = MathUtility.EarlyFloatLerp(currentUnitParam.BeginLaneWidth, currentUnitParam.EndLaneWidth, easedProgress);
					(float lanePoint, float width) = LiveNoteViewUtility.ClampLaneAndWidth(laneCenter, laneWidth, _laneMinPointX, _laneMaxPointX);
					lineBeginNoteView.SetViewProgress(1f - _viewProgressOffset);
					lineBeginNoteView.SetWidth(width);
					lineBeginNoteView.SetLaneCenter(lanePoint);
					lineBeginNoteView.UpdateView();
				}
			}
			LiveDebugServiceLocator.Service.UpdateNoteDebugViews(frameResult, _currentSpawnNoteDictionary);
		}

		private void UpdateGekisouNoteView(IReadOnlyLiveExecutorFrameResult executorFrameResult, IReadOnlyGekisouFrameResult gekisouFrameResult)
		{
		}

		public void SetActiveJudgementGuide(bool isActive)
		{
			_positionsGuide.gameObject.SetActive(isActive);
		}

		public void SetActiveJudgementLine(bool isActive)
		{
			_judgementLineRenderer.SetActive(isActive);
		}

		private void UpdateJudgementLineEndpoints(IReadOnlyLiveNoteJudgementRoot judgementRoot2D)
		{
			Transform parent = _noteSpawnRoot.parent;
			if (!(parent == null))
			{
				Vector3 noteJudgementPosition = judgementRoot2D.GetNoteJudgementPosition(0);
				Vector3 noteJudgementPosition2 = judgementRoot2D.GetNoteJudgementPosition(judgementRoot2D.LaneCount + -1);
				Vector3 startWorld = parent.TransformPoint(noteJudgementPosition);
				Vector3 endWorld = parent.TransformPoint(noteJudgementPosition2);
				_judgementLineRenderer.UpdateEndpointsViaCameraProjection(startWorld, endWorld);
			}
		}

		public void SetNoteViewProgressOffset(float offset, IReadOnlyLiveNoteJudgementRoot judgementRoot2D)
		{
			IReadOnlyLiveViewSettings viewSettings = _viewSettings;
			IReadOnlyLaneViewSettings laneViewSettings = _laneViewSettings;
			IReadOnlyLiveNoteJudgementRoot judgementRoot3D = _judgementRoot3D;
			IReadOnlyJudgementAreaOffsetSettings judgementAreaOffsetSettings = _judgementAreaOffsetSettings;
			Vector2 spawnPoint2d = _spawnPoint2d;
			IReadOnlyNoteSettings noteSettings = _noteSettings;
			LiveNoteSkinAsset noteSkinAsset = _noteSkinAsset;
			IReadOnlyLiveMusicScore musicScore = _musicScore;
			IJudgementAreaOffsetProvider offsetProvider = _offsetProvider;
			int notePoolMaxInitCapacity = _notePoolMaxInitCapacity;
			bool isRhythmSupport = _isRhythmSupport;
			FullInitialize(viewSettings, laneViewSettings, noteSettings, judgementRoot3D, judgementAreaOffsetSettings, spawnPoint2d, offset, judgementRoot2D, noteSkinAsset, musicScore, offsetProvider, notePoolMaxInitCapacity);
			_isRhythmSupport = isRhythmSupport;
		}

		public void SetNoteViewProgressOffset(float offset)
		{
			SetNoteViewProgressOffset(offset, _judgementRoot2D);
		}

		private void CleanupNoteView(IReadOnlyLiveExecutorFrameResult frameResult)
		{
			ReadOnlySpan<int> currentFrameUpdateNoteIdList = frameResult.GetCurrentFrameUpdateNoteIdList();
			if (currentFrameUpdateNoteIdList.Length >= 1)
			{
				long num = 0L;
				while (true)
				{
					INoteSimulateResult noteState = frameResult.GetNoteState(currentFrameUpdateNoteIdList[(int)num]);
					NoteSimulateState state = noteState.State;
					INote note;
					bool forceRelease;
					if (state != NoteSimulateState.Wait)
					{
						if (state != NoteSimulateState.Done)
						{
							if (state == NoteSimulateState.PlayingJust)
							{
								TryReleasePairNoteLine(noteState.NoteId, frameResult);
							}
							goto IL_013e;
						}
						note = noteState.Note;
						forceRelease = false;
					}
					else
					{
						note = noteState.Note;
						forceRelease = true;
					}
					TryReleaseNote(note, frameResult, forceRelease);
					IL_013e:
					if (num + 1L == (uint)currentFrameUpdateNoteIdList.Length)
					{
						break;
					}
					num++;
				}
			}
			_intCacheIdList.Clear();
			using (ValueEnumerator<FromDictionary<int, LiveNoteViewBase>, KeyValuePair<int, LiveNoteViewBase>> valueEnumerator = _currentSpawnLineBeginNoteDictionary.AsValueEnumerable().GetEnumerator<FromDictionary<int, LiveNoteViewBase>, KeyValuePair<int, LiveNoteViewBase>>())
			{
				while (true)
				{
					bool flag = valueEnumerator.MoveNext();
					KeyValuePair<int, LiveNoteViewBase> current = valueEnumerator.Current;
					if (!flag)
					{
						break;
					}
					INoteSimulateResult noteState2 = frameResult.GetNoteState(current.Key);
					int num2 = 0;
					while (num2 < noteState2.Note.LineIdList.Count)
					{
						if ((frameResult.GetNoteLineState(noteState2.Note.LineIdList[num2]).State | NoteLineSimulateState.Done) == NoteLineSimulateState.Done)
						{
							_intCacheIdList.Add(noteState2.NoteId);
							num2++;
						}
						else
						{
							num2++;
						}
					}
				}
			}
			foreach (int intCacheId in _intCacheIdList)
			{
				if (_currentSpawnLineBeginNoteDictionary.Remove(intCacheId, out var value))
				{
					value.SetActive(isActive: false);
					value.Reset();
					_noteContainer.Return(LiveNoteViewType.None, value);
				}
			}
		}

		private void TrySpawnNote(INoteSimulateResult noteResult, IReadOnlyLiveExecutorFrameResult frameResult, IGekisouNoteParameterGetter gekisouNoteParameterGetter)
		{
			INote note = noteResult.Note;
			int id = note.Id;
			if (_currentSpawnNoteDictionary.TryGetValue(id, out var _))
			{
				return;
			}
			LiveNoteViewBase liveNoteViewBase = _noteContainer.Rent(note);
			liveNoteViewBase.SetActive(isActive: true);
			(float, float) tuple = LiveNoteViewUtility.ClampLaneAndWidth(MathUtility.EarlyFloatLerp(note.LaneStartFloat, note.LaneEndFloat, 0.5f), note.Width, _laneMinPointX, _laneMaxPointX);
			liveNoteViewBase.Setup(noteTimeMs: note.MusicScorePosition.TimeMs, isCritical: note.IsCritical, noteId: id, width: tuple.Item2, laneCenter: tuple.Item1);
			liveNoteViewBase.SetupRhythmSupport(NoteRhythmClassifier.Classify(note.NoteOperateType, note.MusicScorePosition.Rhythm), _isRhythmSupport);
			if (gekisouNoteParameterGetter != null)
			{
				liveNoteViewBase.SetActiveGekisouEffect(gekisouNoteParameterGetter.GetGekisouNoteParameter(id).IsGekisou);
			}
			_currentSpawnNoteDictionary.Add(id, liveNoteViewBase);
			_drawOrderAllocator.Add(liveNoteViewBase);
			if (IsLineBeginNoteType(note.NoteOperateType))
			{
				ValueEnumerable<FromEnumerable<int>, int> valueEnumerable = note.LineIdList.AsValueEnumerable();
				ValueEnumerator<FromEnumerable<int>, int> enumerator = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable);
				using (FromEnumerable<int> fromEnumerable = valueEnumerable.Enumerator)
				{
					int current;
					while (fromEnumerable.TryGetNext(out current))
					{
						TrySpawnNoteLine(frameResult.GetNoteLineState(current));
					}
				}
				TrySpawnPairNoteLine(id, frameResult);
			}
			else
			{
				TrySpawnPairNoteLine(id, frameResult);
			}
		}

		private void TryReleaseNote(INote note, IReadOnlyLiveExecutorFrameResult frameResult, bool forceRelease = false)
		{
			int id = note.Id;
			if (!_currentSpawnNoteDictionary.Remove(id, out var value))
			{
				return;
			}
			_drawOrderAllocator.Remove(value);
			TryReleasePairNoteLine(id, frameResult);
			value.SetActive(isActive: false);
			value.Reset();
			_noteContainer.Return(note, value);
			if (!forceRelease && IsLineBeginNoteType(note.NoteOperateType))
			{
				LiveNoteViewBase liveNoteViewBase = _noteContainer.Rent(LiveNoteViewType.None);
				liveNoteViewBase.SetActive(isActive: true);
				_currentSpawnLineBeginNoteDictionary[id] = liveNoteViewBase;
			}
			else
			{
				if (!IsLineEndNoteType(note.NoteOperateType))
				{
					return;
				}
				ValueEnumerable<FromEnumerable<int>, int> valueEnumerable = note.LineIdList.AsValueEnumerable();
				ValueEnumerator<FromEnumerable<int>, int> enumerator = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable);
				using FromEnumerable<int> fromEnumerable = valueEnumerable.Enumerator;
				int current;
				while (fromEnumerable.TryGetNext(out current))
				{
					if (!forceRelease || frameResult.GetNoteLineState(current).State != NoteLineSimulateState.Playing)
					{
						TryReleaseNoteLine(current, frameResult);
					}
				}
			}
		}

		private void TrySpawnNoteLine(INoteLineState noteLineState)
		{
			if (_currentSpawnNoteLineDictionary.ContainsKey(noteLineState.LineId))
			{
				return;
			}
			INoteLine line = noteLineState.Line;
			LiveNoteLineViewUnitParamList liveNoteLineViewUnitParamList = _lineUnitParamListStack.Rent();
			ValueEnumerable<FromEnumerable<INoteLineConnectUnit>, INoteLineConnectUnit> valueEnumerable = line.LineConnectUnitSortedList.AsValueEnumerable();
			ValueEnumerator<FromEnumerable<INoteLineConnectUnit>, INoteLineConnectUnit> enumerator = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable);
			using (FromEnumerable<INoteLineConnectUnit> fromEnumerable = valueEnumerable.Enumerator)
			{
				INoteLineConnectUnit current;
				while (fromEnumerable.TryGetNext(out current))
				{
					LiveNoteLineViewUnitParam liveNoteLineViewUnitParam = _lineUnitParamStack.Rent();
					liveNoteLineViewUnitParam.BeginTimeMs = current.StartNote.MusicScorePosition.TimeMs;
					liveNoteLineViewUnitParam.EndTimeMs = current.EndNote.MusicScorePosition.TimeMs;
					liveNoteLineViewUnitParam.BeginCenterLane = current.StartCenterLane;
					liveNoteLineViewUnitParam.EndCenterLane = current.EndCenterLane;
					liveNoteLineViewUnitParam.BeginLaneWidth = current.StartWidth;
					liveNoteLineViewUnitParam.EndLaneWidth = current.EndWidth;
					liveNoteLineViewUnitParam.BeginJudgementScreenPosition = _judgementRoot2D.GetNoteJudgementPosition(current.StartCenterLane);
					liveNoteLineViewUnitParam.EndJudgementScreenPosition = _judgementRoot2D.GetNoteJudgementPosition(current.EndCenterLane);
					liveNoteLineViewUnitParam.EaseType = current.StartNote.LineEaseType;
					liveNoteLineViewUnitParam.EaseTypeR = current.StartNote.LineEaseTypeR;
					liveNoteLineViewUnitParam.ConvertNoteViewProgressFunc = ConvertNoteViewProgress;
					liveNoteLineViewUnitParam.IsHiddenEnd = current.EndNote.NoteOperateType == NoteOperateType.HiddenSlideEnd;
					liveNoteLineViewUnitParamList.AddUnitParam(liveNoteLineViewUnitParam);
				}
			}
			LiveNoteLineViewBase liveNoteLineViewBase = _lineContainer.Rent(line.StartNote);
			float slideAlpha = LiveNoteLineViewUtility.ConvertToLiveNoteLineViewType(line.StartNote) switch
			{
				LiveNoteLineViewType.Guide => _guideOpacity, 
				LiveNoteLineViewType.Slide => _slideOpacity, 
				_ => 1f, 
			};
			_currentSpawnNoteLineUnitsDictionary[line.LineId] = liveNoteLineViewUnitParamList;
			liveNoteLineViewBase.SetActiveLineView(active: true);
			liveNoteLineViewBase.SetSlideAlpha(slideAlpha);
			liveNoteLineViewBase.ApplyNoteLine(liveNoteLineViewUnitParamList.UnitParamList);
			_currentSpawnNoteLineDictionary.Add(line.LineId, liveNoteLineViewBase);
		}

		private void TryReleaseNoteLine(int lineId, IReadOnlyLiveExecutorFrameResult frameResult)
		{
			if (_currentSpawnNoteLineDictionary.Remove(lineId, out var value))
			{
				INoteLineState noteLineState = frameResult.GetNoteLineState(lineId);
				INoteLine line = noteLineState.Line;
				if (_currentSpawnLineBeginNoteDictionary.Remove(line.StartNote.Id, out var value2))
				{
					value2.SetActive(isActive: false);
					value2.Reset();
					_noteContainer.Return(LiveNoteViewType.None, value2);
				}
				LiveNoteLineViewType type = LiveNoteLineViewUtility.ConvertToLiveNoteLineViewType(noteLineState.Line.StartNote);
				value.SetActiveLineView(active: false);
				_lineContainer.Return(type, value);
			}
		}

		private void TrySpawnPairNoteLine(int noteId, IReadOnlyLiveExecutorFrameResult frameResult)
		{
			if (!_isShowSimultaneousLine || _currentSpawnPairNoteLineDictionary.ContainsKey(noteId))
			{
				return;
			}
			INote note = frameResult.GetNoteState(noteId).Note;
			if (note.ContainsPairNote)
			{
				INoteSimulateResult noteState = frameResult.GetNoteState(note.PairNoteId);
				if (noteState != null && noteState.State != NoteSimulateState.Done)
				{
					int noteId2 = noteState.NoteId;
					LivePairNoteLineView livePairNoteLineView = _pairNoteLineContainer.Rent();
					livePairNoteLineView.SetActive(isActive: true);
					Vector3 noteJudgementPosition = _judgementRoot2D.GetNoteJudgementPosition(note.LaneStartIndex, note.LaneEndIndex);
					Vector3 noteJudgementPosition2 = _judgementRoot2D.GetNoteJudgementPosition(noteState.Note.LaneStartIndex, noteState.Note.LaneEndIndex);
					livePairNoteLineView.Setup(_noteSpawnRoot.localPosition, LiveCalculator.EarlyVector3Lerp(noteJudgementPosition, noteJudgementPosition2, 0.5f), Math.Abs(noteJudgementPosition.x - noteJudgementPosition2.x));
					_currentSpawnPairNoteLineDictionary[noteId] = livePairNoteLineView;
					_currentSpawnPairNoteLineDictionary[noteId2] = livePairNoteLineView;
				}
			}
		}

		private void TryReleasePairNoteLine(int noteId, IReadOnlyLiveExecutorFrameResult frameResult)
		{
			if (_currentSpawnPairNoteLineDictionary.Remove(noteId, out var value))
			{
				INoteSimulateResult noteState = frameResult.GetNoteState(frameResult.GetNoteState(noteId).Note.PairNoteId);
				value.SetActive(isActive: false);
				_pairNoteLineContainer.Return(value);
				int noteId2 = noteState.NoteId;
				bool flag = _currentSpawnPairNoteLineDictionary.Remove(noteId2);
			}
		}

		private static void UpdateEmpty(INoteSimulateResult noteResult, IReadOnlyLiveExecutorFrameResult frameResult, IGekisouNoteParameterGetter gekisouNoteParameterGetter)
		{
		}

		private void UpdatePlayingNote(INoteSimulateResult noteResult, IReadOnlyLiveExecutorFrameResult frameResult, IGekisouNoteParameterGetter gekisouNoteParameterGetter)
		{
			int noteId = noteResult.NoteId;
			TrySpawnNote(noteResult, frameResult, gekisouNoteParameterGetter);
			float viewProgress = ConvertNoteViewProgress(noteResult.Progress);
			_currentSpawnNoteDictionary[noteId].SetViewProgress(viewProgress);
		}

		private void UpdatePlayingJust(INoteSimulateResult noteResult, IReadOnlyLiveExecutorFrameResult frameResult, IGekisouNoteParameterGetter gekisouNoteParameterGetter)
		{
			UpdatePlayingNote(noteResult, frameResult, gekisouNoteParameterGetter);
			INote note = noteResult.Note;
			if (!IsLineEndNoteType(note.NoteOperateType))
			{
				return;
			}
			foreach (int lineId in note.LineIdList.AsValueEnumerable())
			{
				TryReleaseNoteLine(lineId, frameResult);
			}
		}

		private float ConvertNoteViewProgress(float progress)
		{
			return LiveGameCurveUtility.ConvertNoteViewProgress(progress);
		}

		private static bool IsLineBeginNoteType(NoteOperateType operateType)
		{
			if (operateType > NoteOperateType.SlideBeginTrace)
			{
				if ((uint)(operateType + -80) < 25u)
				{
					return ((24117253u >> (int)(operateType + -80)) & 1) != 0;
				}
			}
			else if ((uint)operateType < 62u)
			{
				return ((2305845208237998080uL >> (int)operateType) & 1L) != 0L;
			}
			return false;
		}

		private static bool IsLineEndNoteType(NoteOperateType operateType)
		{
			if (operateType > NoteOperateType.SlideEndTrace)
			{
				if ((uint)(operateType + -82) < 24u)
				{
					return ((10485761u >> (int)(operateType + -82)) & 1) != 0;
				}
			}
			else if ((uint)operateType < 63u)
			{
				return ((4611690416478093312uL >> (int)operateType) & 1L) != 0L;
			}
			return false;
		}

		private static bool IsNoteJudged(NoteSimulateState state)
		{
			return (uint)(state + -3) < 4u;
		}

		private void InitOpacityMaxRatio()
		{
			if (OptionRangeHelper.TryGetRange(OptionItemType.SlideOpacity, out var _, out var max) && OptionRangeHelper.TryGetDefaultInt(OptionItemType.SlideOpacity, out var value) && value >= 1)
			{
				_slideOpacityMaxRatio = (float)max / (float)value;
			}
			if (OptionRangeHelper.TryGetRange(OptionItemType.GuideOpacity, out var _, out var max2) && OptionRangeHelper.TryGetDefaultInt(OptionItemType.GuideOpacity, out var value2) && value2 >= 1)
			{
				_guideOpacityMaxRatio = (float)max2 / (float)value2;
			}
		}

		private float ComputeLineAlpha(float ratio, float normalMaxAlpha, float opacityMaxRatio, float fullOpaqueAlpha = 1f)
		{
			if (!(ratio <= 1f))
			{
				return (ratio + -1f) / (opacityMaxRatio + -1f) * (fullOpaqueAlpha - normalMaxAlpha) + normalMaxAlpha;
			}
			return ratio * normalMaxAlpha;
		}
	}
}
