using System;
using System.Collections.Generic;
using App.LiveBase;
using App.LiveLogic;
using App.LiveLogic.Gekisou;
using FTLiveSimulator;
using Fwk.Utility;
using SiriusAsset;
using UnityEngine;

namespace App.Live.GameView
{
	public class LiveAllNoteEffectView : MonoBehaviour, ILivePausable
	{
		[SerializeField]
		private LiveLaneView _laneView;

		[SerializeField]
		private LiveAllNoteEffectViewContainer _noteEffectContainer;

		private readonly List<int> _removeLineIdCache = new List<int>(4);

		private readonly Dictionary<int, LiveGameNoteEffectBase> _lineNoteEffectDictionary = new Dictionary<int, LiveGameNoteEffectBase>(64);

		private readonly HashSet<LiveGameNoteEffectBase> _activeOneShotEffects = new HashSet<LiveGameNoteEffectBase>(16);

		private float _oneWidthUnit;

		private float _laneMinPointX;

		private float _laneMaxPointX;

		private Vector3[] _judgePositionCache;

		private int _maxLaneCount = 24;

		private Vector3 _laneWidth;

		public void FullInitialize(LiveNoteEffectAssetSettings assetSettings)
		{
			LiveLaneView laneView = _laneView;
			_noteEffectContainer.Initialize((float)laneView.LaneWidth, assetSettings);
			IReadOnlyLiveNoteJudgementRoot noteJudgementRoot3D = _laneView.NoteJudgementRoot3D;
			Vector3 noteJudgementPosition = noteJudgementRoot3D.GetNoteJudgementPosition(1);
			Vector3 noteJudgementPosition2 = noteJudgementRoot3D.GetNoteJudgementPosition(0);
			_oneWidthUnit = noteJudgementPosition.x - noteJudgementPosition2.x;
			int num = (_maxLaneCount = noteJudgementRoot3D.LaneCount);
			_laneMinPointX = -0.5f;
			_laneMaxPointX = (float)num + -0.5f;
			_judgePositionCache = new Vector3[num];
			Vector3[] judgePositionCache = _judgePositionCache;
			long num2 = 0L;
			int num3 = 0;
			int num4;
			while (true)
			{
				num4 = judgePositionCache.Length;
				if (num2 >= num4)
				{
					break;
				}
				judgePositionCache[(nint)num2] = noteJudgementRoot3D.GetNoteJudgementPosition(num3);
				judgePositionCache = _judgePositionCache;
				num2++;
				num3++;
			}
			if ((ulong)((uint)num4 >> 1) << 1 == 0L)
			{
				throw new IndexOutOfRangeException();
			}
			float x = judgePositionCache[1].x;
			float y = judgePositionCache[1].y;
			float x2 = judgePositionCache[0].x;
			float y2 = judgePositionCache[0].y;
			float z = judgePositionCache[1].z;
			float z2 = judgePositionCache[0].z;
			_laneWidth = new Vector3
			{
				x = x - x2,
				y = y - y2,
				z = z - z2
			};
			StateInitialize();
		}

		public void StateInitialize()
		{
			foreach (KeyValuePair<int, LiveGameNoteEffectBase> item in _lineNoteEffectDictionary)
			{
				item.Value.RestoreDefaultValues();
				item.Value.Stop();
			}
			_lineNoteEffectDictionary.Clear();
			foreach (LiveGameNoteEffectBase activeOneShotEffect in _activeOneShotEffects)
			{
				activeOneShotEffect.RestoreDefaultValues();
				activeOneShotEffect.Stop();
			}
			_activeOneShotEffects.Clear();
			_removeLineIdCache.Clear();
			_noteEffectContainer.ReturnAll();
		}

		public void UpdateFrame(IReadOnlyLiveFrameResult liveFrameResult)
		{
			IReadOnlyLiveExecutorFrameResult executorFrameResult = liveFrameResult.ExecutorFrameResult;
			IReadOnlyGekisouRangeState currentPlayingGekisouRangeState = GetCurrentPlayingGekisouRangeState(liveFrameResult);
			bool isJustCountGekisou;
			bool isLuckGekisou;
			if (currentPlayingGekisouRangeState != null)
			{
				GekisouMissionType gekisouMissionType = currentPlayingGekisouRangeState.GekisouRange.GekisouMissionType;
				GekisouMissionType gekisouMissionType2 = currentPlayingGekisouRangeState.GekisouRange.GekisouMissionType;
				bool flag = gekisouMissionType == GekisouMissionType.Luck;
				isJustCountGekisou = gekisouMissionType2 == GekisouMissionType.JustCount;
				isLuckGekisou = flag;
			}
			else
			{
				isLuckGekisou = false;
				isJustCountGekisou = false;
			}
			ReadOnlySpan<int> currentFrameJudgementNoteIdList = executorFrameResult.GetCurrentFrameJudgementNoteIdList();
			if (currentFrameJudgementNoteIdList.Length >= 1)
			{
				long num = 0L;
				while (true)
				{
					int noteId = currentFrameJudgementNoteIdList[(int)num];
					INoteSimulateResult noteState = executorFrameResult.GetNoteState(noteId);
					INote note = noteState.Note;
					LiveNoteEffectViewType liveNoteEffectViewType = LiveNoteEffectViewUtility.ConvertToLiveNoteEffectViewType(noteState, executorFrameResult.GetNoteParameter(noteId), liveFrameResult.GekisouFrameResult?.GetGekisouNoteParameter(noteId), isLuckGekisou, isJustCountGekisou);
					if (liveNoteEffectViewType != LiveNoteEffectViewType.None)
					{
						NoteSimulateJudgement judgement = noteState.JudgementResult.Judgement;
						if ((uint)(judgement + -2) <= 4u)
						{
							PlayNoteEffect(liveNoteEffectViewType, judgement, note.LaneStartIndex, note.LaneEndIndex);
						}
					}
					if (num + 1L == (uint)currentFrameJudgementNoteIdList.Length)
					{
						break;
					}
					num++;
				}
			}
			int timeMs = executorFrameResult.GetSimulatePosition().TimeMs;
			ReadOnlySpan<int> currentFrameUpdateLineIdList = executorFrameResult.GetCurrentFrameUpdateLineIdList();
			if (currentFrameUpdateLineIdList.Length >= 1)
			{
				long num2 = 0L;
				while (true)
				{
					int num3 = currentFrameUpdateLineIdList[(int)num2];
					INoteLineState noteLineState = executorFrameResult.GetNoteLineState(num3);
					INoteLine line = noteLineState.Line;
					if (line.LineType == NoteLineType.Long && noteLineState.State == NoteLineSimulateState.Playing && noteLineState.Enabled && line.StartNote.MusicScorePosition.TimeMs < timeMs && timeMs < line.EndNote.MusicScorePosition.TimeMs && !_lineNoteEffectDictionary.ContainsKey(num3))
					{
						LiveGameNoteEffectBase lineEffect = GetLineEffect();
						_lineNoteEffectDictionary[num3] = lineEffect;
					}
					if (num2 + 1L == (uint)currentFrameUpdateLineIdList.Length)
					{
						break;
					}
					num2++;
				}
			}
			_removeLineIdCache.Clear();
			foreach (int key in _lineNoteEffectDictionary.Keys)
			{
				INoteLineState noteLineState2 = executorFrameResult.GetNoteLineState(key);
				INoteLine line2 = noteLineState2.Line;
				LiveGameNoteEffectBase liveGameNoteEffectBase = _lineNoteEffectDictionary[key];
				if (noteLineState2.State == NoteLineSimulateState.Playing && noteLineState2.Enabled)
				{
					LiveGameNoteEffectBase liveGameNoteEffectBase2;
					if (_lineNoteEffectDictionary.TryGetValue(key, out var value))
					{
						liveGameNoteEffectBase2 = value;
					}
					else
					{
						liveGameNoteEffectBase2 = GetLineEffect();
						liveGameNoteEffectBase2.gameObject.SetActive(value: true);
						_lineNoteEffectDictionary[key] = liveGameNoteEffectBase2;
					}
					IReadOnlyList<INoteLineConnectUnit> lineConnectUnitSortedList = line2.LineConnectUnitSortedList;
					int num4 = 0;
					INoteLineConnectUnit noteLineConnectUnit = null;
					while (num4 < lineConnectUnitSortedList.Count)
					{
						INoteLineConnectUnit noteLineConnectUnit2 = lineConnectUnitSortedList[num4];
						int timeMs2 = noteLineConnectUnit2.StartNote.MusicScorePosition.TimeMs;
						int timeMs3 = noteLineConnectUnit2.EndNote.MusicScorePosition.TimeMs;
						int num5 = num4 + 1;
						noteLineConnectUnit = ((timeMs <= timeMs3 && timeMs2 <= timeMs) ? noteLineConnectUnit2 : noteLineConnectUnit);
						num4 = num5;
					}
					if (noteLineConnectUnit != null)
					{
						float noteLineTypeEasing = LiveCalculator.GetNoteLineTypeEasing(LiveNoteLineViewUtility.CalculateConnectUnitProgress(noteLineConnectUnit.StartNote.MusicScorePosition.TimeMs, noteLineConnectUnit.EndNote.MusicScorePosition.TimeMs, timeMs), noteLineConnectUnit.StartNote.LineEaseType);
						float lanePoint = MathUtility.EarlyFloatLerp(noteLineConnectUnit.StartCenterLane, noteLineConnectUnit.EndCenterLane, noteLineTypeEasing);
						float width = MathUtility.EarlyFloatLerp(noteLineConnectUnit.StartWidth, noteLineConnectUnit.EndWidth, noteLineTypeEasing);
						IReadOnlyLiveNoteJudgementRoot noteJudgementRoot3D = _laneView.NoteJudgementRoot3D;
						(float, float) tuple = LiveNoteViewUtility.ClampLaneAndWidth(lanePoint, width, _laneMinPointX, _laneMaxPointX);
						Vector3 noteJudgementPosition = noteJudgementRoot3D.GetNoteJudgementPosition(tuple.Item1);
						float oneWidthUnit = _oneWidthUnit;
						liveGameNoteEffectBase2.SetWidth(tuple.Item2 * oneWidthUnit);
						liveGameNoteEffectBase2.SetPosition(noteJudgementPosition);
						liveGameNoteEffectBase2.gameObject.SetActive(value: true);
					}
				}
				else
				{
					liveGameNoteEffectBase.RestoreDefaultValues();
					liveGameNoteEffectBase.gameObject.SetActive(value: false);
					_noteEffectContainer.Return(liveGameNoteEffectBase.ViewType, liveGameNoteEffectBase);
					_removeLineIdCache.Add(key);
				}
			}
			foreach (int item in _removeLineIdCache)
			{
				bool flag2 = _lineNoteEffectDictionary.Remove(item);
			}
		}

		public void Pause()
		{
			foreach (KeyValuePair<int, LiveGameNoteEffectBase> item in _lineNoteEffectDictionary)
			{
				item.Value.Pause();
			}
			foreach (LiveGameNoteEffectBase activeOneShotEffect in _activeOneShotEffects)
			{
				activeOneShotEffect.Pause();
			}
		}

		public void Resume()
		{
			foreach (KeyValuePair<int, LiveGameNoteEffectBase> item in _lineNoteEffectDictionary)
			{
				item.Value.Resume();
			}
			foreach (LiveGameNoteEffectBase activeOneShotEffect in _activeOneShotEffects)
			{
				activeOneShotEffect.Resume();
			}
		}

		public void PlayNoteEffect(LiveNoteEffectViewType effectViewType, NoteSimulateJudgement judgement, int fromLaneIndex, int toLaneIndex)
		{
			int num = Math.Max(fromLaneIndex, 0);
			int num2 = Math.Min(toLaneIndex, _maxLaneCount + -1);
			Vector3[] judgePositionCache = _judgePositionCache;
			int num3 = judgePositionCache.Length;
			if ((uint)num >= (uint)num3)
			{
				throw new IndexOutOfRangeException();
			}
			if ((uint)num2 >= (uint)num3)
			{
				throw new IndexOutOfRangeException();
			}
			float x = _laneWidth.x;
			float x2 = judgePositionCache[num].x;
			float x3 = judgePositionCache[num2].x;
			float y = judgePositionCache[num2].y;
			float z = judgePositionCache[num2].z;
			float x4 = MathUtility.EarlyFloatLerp(x2, x3, 0.5f);
			LiveGameNoteEffectBase liveGameNoteEffectBase = _noteEffectContainer.Rent(effectViewType);
			liveGameNoteEffectBase.SetWidth(x3 - x2 + x);
			liveGameNoteEffectBase.SetPosition(new Vector3
			{
				x = x4,
				y = y,
				z = z
			});
			liveGameNoteEffectBase.gameObject.SetActive(value: true);
			bool flag = _activeOneShotEffects.Add(liveGameNoteEffectBase);
			liveGameNoteEffectBase.RegisterStopCallback(OnStopEffect);
			liveGameNoteEffectBase.Play(judgement);
		}

		public LiveGameNoteEffectBase GetLineEffect()
		{
			LiveGameNoteEffectBase liveGameNoteEffectBase = _noteEffectContainer.Rent(LiveNoteEffectViewType.SlideLoop);
			liveGameNoteEffectBase.EnableAnimator();
			return liveGameNoteEffectBase;
		}

		private void OnStopEffect(LiveGameNoteEffectBase effect)
		{
			bool flag = _activeOneShotEffects.Remove(effect);
			effect.RestoreDefaultValues();
			effect.gameObject.SetActive(value: false);
			_noteEffectContainer.Return(effect.ViewType, effect);
		}

		private IReadOnlyGekisouRangeState GetCurrentPlayingGekisouRangeState(IReadOnlyLiveFrameResult liveFrameResult)
		{
			IReadOnlyGekisouFrameResult gekisouFrameResult = liveFrameResult.GekisouFrameResult;
			if (gekisouFrameResult != null)
			{
				int currentPlayingGekisouRangeIndex = gekisouFrameResult.CurrentPlayingGekisouRangeIndex;
				if ((uint)currentPlayingGekisouRangeIndex >> 31 << 31 != 0)
				{
					return null;
				}
				return gekisouFrameResult.GetGekisouRangeState(currentPlayingGekisouRangeIndex);
			}
			return null;
		}
	}
}
