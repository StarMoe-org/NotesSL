using System;
using System.Collections.Generic;
using App.LiveBase;
using App.LiveLogic;
using App.Master;
using App.Utility;
using FTLiveSimulator;
using UnityEngine;

namespace App.Live
{
	public class HapticFeedbackPlayer : MonoBehaviour
	{
		private IReadOnlyLiveHapticFeedbackParameter _parameter;

		private IReadOnlyDictionary<int, INoteLine> _longDictionary;

		private bool _longNotesTapping;

		private bool _isVibrationEnabled;

		public void Initialize(IReadOnlyLiveHapticFeedbackParameter hapticFeedbackParameter, IReadOnlyMusicScore musicScore)
		{
			HapticFeedbacker.Release();
			_parameter = hapticFeedbackParameter;
			_isVibrationEnabled = hapticFeedbackParameter.IsVibrationEnabled;
			_longDictionary = musicScore.NoteLineDictionary;
		}

		private void Generate(LiveHapticType type)
		{
			if (!_isVibrationEnabled)
			{
				return;
			}
			IReadOnlyLiveHapticFeedbackParameter parameter = _parameter;
			if (parameter != null)
			{
				ref readonly HapticPlayConfig config = ref parameter.GetConfig(type);
				if (!config.IsNone)
				{
					HapticPlayer.Play(in config);
				}
			}
		}

		private static LiveHapticType ToSlot(LiveHapticType firstOfGroup, NoteSimulateJudgement judgement)
		{
			if (judgement > NoteSimulateJudgement.Good)
			{
				return judgement switch
				{
					NoteSimulateJudgement.Just => firstOfGroup + 4, 
					NoteSimulateJudgement.Perfect => firstOfGroup + 3, 
					NoteSimulateJudgement.Great => firstOfGroup + 2, 
					_ => LiveHapticType.None, 
				};
			}
			return judgement switch
			{
				NoteSimulateJudgement.Good => firstOfGroup + 1, 
				NoteSimulateJudgement.Bad => firstOfGroup, 
				_ => LiveHapticType.None, 
			};
		}

		public void UpdateLiveSimulateFrame(IReadOnlyLiveFrameResult frameResult)
		{
			IReadOnlyLiveExecutorFrameResult executorFrameResult = frameResult.ExecutorFrameResult;
			ReadOnlySpan<int> currentFrameJudgementNoteIdList = executorFrameResult.GetCurrentFrameJudgementNoteIdList();
			if (currentFrameJudgementNoteIdList.Length >= 1)
			{
				long num = 0L;
				while (true)
				{
					INoteSimulateResult noteState = executorFrameResult.GetNoteState(currentFrameJudgementNoteIdList[(int)num]);
					NoteSimulateJudgement judgement = noteState.JudgementResult.Judgement;
					INote note = noteState.Note;
					ILiveNoteParameter noteParameter = executorFrameResult.GetNoteParameter(note.Id);
					NoteOperateType noteOperateType = executorFrameResult.GetNoteState(note.Id).GetNoteOperateType();
					if ((uint)(noteOperateType + -60) < 3u)
					{
						GenerateFeedbackForTraceNote(judgement);
					}
					else
					{
						switch (noteOperateType)
						{
						case NoteOperateType.Flick:
							GenerateFeedbackForFlickNote(judgement);
							break;
						default:
							GenerateFeedbackForNormalNote(judgement);
							break;
						case NoteOperateType.Combo:
							GenerateFeedbackForSlideComboNote(judgement);
							break;
						}
					}
					if (num + 1L == (uint)currentFrameJudgementNoteIdList.Length)
					{
						break;
					}
					num++;
				}
			}
			ReadOnlySpan<LaneResultState> currentLaneResultStates = frameResult.PresentationFrameResult.CurrentLaneResultStates;
			if (currentLaneResultStates.Length >= 1)
			{
				long num2 = (uint)currentLaneResultStates.Length;
				int num3 = 0;
				while (true)
				{
					if (currentLaneResultStates[num3] == LaneResultState.InVain && _isVibrationEnabled)
					{
						Generate(LiveHapticType.InVain);
					}
					if (num2 == 1L)
					{
						break;
					}
					num3++;
					num2 += -1L;
				}
				UpdateLongLine(executorFrameResult);
			}
			else
			{
				UpdateLongLine(executorFrameResult);
			}
		}

		public void Play(ChanceNoteLotResult lotResult, float duration)
		{
			if (!_isVibrationEnabled)
			{
				return;
			}
			LiveHapticType type;
			switch (lotResult)
			{
			default:
				return;
			case ChanceNoteLotResult.Critical:
				type = LiveHapticType.LuckCritical;
				break;
			case ChanceNoteLotResult.SuperHit:
				type = LiveHapticType.LuckSuperHit;
				break;
			}
			IReadOnlyLiveHapticFeedbackParameter parameter = _parameter;
			if (parameter != null)
			{
				ref readonly HapticPlayConfig config = ref parameter.GetConfig(type);
				if (!config.IsNone)
				{
					HapticPlayer.Play(in config, duration);
				}
			}
		}

		public void Finish()
		{
			HapticFeedbacker.Release();
		}

		private void UpdateLongLine(IReadOnlyLiveExecutorFrameResult frameResult)
		{
			IReadOnlyDictionary<int, INoteLine> longDictionary = _longDictionary;
			int simulateTimeMs = frameResult.GetSimulateTimeMs();
			ReadOnlySpan<int> currentFrameUpdateLineIdList = frameResult.GetCurrentFrameUpdateLineIdList();
			if (currentFrameUpdateLineIdList.Length >= 1)
			{
				long num = 0L;
				bool flag = false;
				while (true)
				{
					int num2 = currentFrameUpdateLineIdList[(int)num];
					INoteLineState noteLineState = frameResult.GetNoteLineState(num2);
					if (noteLineState.State == NoteLineSimulateState.Playing && noteLineState.Enabled)
					{
						INoteLine noteLine = longDictionary[num2];
						if (noteLine.LineType == NoteLineType.Long)
						{
							int timeMs = noteLine.StartPosition.TimeMs;
							int timeMs2 = noteLine.EndPosition.TimeMs;
							flag = (timeMs <= simulateTimeMs && simulateTimeMs < timeMs2) || flag;
						}
					}
					if (num + 1L == (uint)currentFrameUpdateLineIdList.Length)
					{
						break;
					}
					num++;
				}
				if (!_longNotesTapping)
				{
					if (flag)
					{
						bool isVibrationEnabled = _isVibrationEnabled;
						_longNotesTapping = true;
						if (isVibrationEnabled)
						{
							Generate(LiveHapticType.BeginLong);
						}
					}
					return;
				}
				if (flag)
				{
					return;
				}
			}
			else if (!_longNotesTapping)
			{
				return;
			}
			_longNotesTapping = false;
		}

		private void GenerateFeedbackForFlickNote(NoteSimulateJudgement judgement)
		{
			Generate(ToSlot(LiveHapticType.FlickBad, judgement));
		}

		private void GenerateFeedbackForTraceNote(NoteSimulateJudgement judgement)
		{
			Generate(ToSlot(LiveHapticType.TraceBad, judgement));
		}

		private void GenerateFeedbackForSlideComboNote(NoteSimulateJudgement judgement)
		{
			Generate(ToSlot(LiveHapticType.SlideComboBad, judgement));
		}

		private void GenerateFeedbackForNormalNote(NoteSimulateJudgement judgement)
		{
			Generate(ToSlot(LiveHapticType.NormalBad, judgement));
		}
	}
}
