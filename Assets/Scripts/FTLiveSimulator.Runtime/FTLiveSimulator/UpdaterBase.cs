using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace FTLiveSimulator
{
	public abstract class UpdaterBase : IUpdaterElement, ILiveNoteJudgement
	{
		protected readonly NoteSimulateResult _noteSimulateResult;

		protected readonly IReadOnlyDictionary<NoteJudgementType, IJudgementTimingParameter> _judgementParameterDictionary;

		private readonly INoteBeforePlayingTimeGetter _noteBeforePlayingTimeGetter;

		protected readonly IJudgementAreaOffsetProvider _judgementAreaOffsetProvider;

		protected readonly IInputTimingProvider _inputTimingProvider;

		private Action<INote> _onUpdate;

		private Action<INote> _onNoteUpdateState;

		protected Action<INote> _onNoteJudgement;

		protected readonly INote _note;

		protected int _beforeJudgeTimeMs;

		protected int _afterJudgementTimeMs;

		private IReadOnlyDictionary<NoteJudgementType, IJudgementTimingParameter> _effectiveTimingDictionary;

		private int _judgementTimeMs;

		public NoteJudgementType NoteJudgementType => NoteJudgementTypeMap.ConvertJudgementType(_note.NoteOperateType, _note.IsCritical);

		protected virtual bool IsAutoJudgementNote => true;

		public virtual bool NeedsPressEnterClaim => false;

		public INote Note => _note;

		public int UpdatePriority => 1;

		protected UpdaterBase(INote note, NoteSimulateResult noteSimulateResult, IReadOnlyDictionary<NoteJudgementType, IJudgementTimingParameter> judgementParameterDictionary, INoteBeforePlayingTimeGetter noteBeforePlayingTimeGetter, IJudgementAreaOffsetProvider judgementAreaOffsetProvider, IInputTimingProvider inputTimingProvider)
		{
			_note = note;
			_noteSimulateResult = noteSimulateResult;
			_judgementParameterDictionary = judgementParameterDictionary;
			_noteBeforePlayingTimeGetter = noteBeforePlayingTimeGetter;
			_judgementAreaOffsetProvider = judgementAreaOffsetProvider;
			_inputTimingProvider = inputTimingProvider;
			IJudgementTimingParameter judgementTimingParameter = judgementParameterDictionary[NoteJudgementType];
			_beforeJudgeTimeMs = judgementTimingParameter.JudgementTimingSortedUnits.Max((IJudgementTimingUnit u) => u.BeforeJudgeTimeMs);
			int afterJudgementTimeMs = judgementTimingParameter.JudgementTimingSortedUnits.Max((IJudgementTimingUnit u) => u.AfterJudgeTimeMs);
			_effectiveTimingDictionary = judgementParameterDictionary;
			_afterJudgementTimeMs = afterJudgementTimeMs;
		}

		public void SetEffectiveTimingDictionary(IReadOnlyDictionary<NoteJudgementType, IJudgementTimingParameter> dict)
		{
			_effectiveTimingDictionary = dict;
		}

		public void RegisterOnUpdate(Action<INote> onUpdate)
		{
			_onUpdate = onUpdate;
		}

		public void RegisterOnUpdateState(Action<INote> onUpdateState)
		{
			_onNoteUpdateState = onUpdateState;
		}

		public void RegisterOnJudgement(Action<INote> onJudgement)
		{
			_onNoteJudgement = onJudgement;
		}

		public bool IsJudgement(ILiveSimulateFrameResult frameResult, LiveSimulateInputUnit targetInputUnit, LiveSimulateFlickInputUnit flickInputUnit, int inputMusicTimeMs, ILiveSimulateAutoInput autoInput)
		{
			NoteSimulateResult noteSimulateResult = _noteSimulateResult;
			if (autoInput.IsAutoJudgement)
			{
				_judgementTimeMs = inputMusicTimeMs;
				if (IsAutoJudgementNote)
				{
					NoteSimulateState state = noteSimulateResult.State;
					if (state == NoteSimulateState.PlayingBefore)
					{
						return true;
					}
					return (uint)(state + -3) < 2u;
				}
				return false;
			}
			return IsJudgementDerivation(frameResult, targetInputUnit, flickInputUnit, inputMusicTimeMs, autoInput, out _judgementTimeMs);
		}

		public INoteSimulateJudgementResult UpdateJudgement(ILiveSimulateAutoInput autoInput)
		{
			NoteSimulateJudgementResult noteSimulateJudgementResult = (NoteSimulateJudgementResult)_noteSimulateResult.JudgementResult;
			NoteSimulateJudgementResult noteSimulateJudgementResult2 = noteSimulateJudgementResult as NoteSimulateJudgementResult;
			if (noteSimulateJudgementResult != null)
			{
				bool flag = noteSimulateJudgementResult is NoteSimulateJudgementResult;
				if (!flag)
				{
					throw new InvalidCastException();
				}
				if (!flag)
				{
					throw new InvalidCastException();
				}
			}
			NoteSimulateJudgementResult noteSimulateJudgementResult3 = noteSimulateJudgementResult2;
			JudgementResultInfo judgementResultInfo = GetJudgementResultInfo(_judgementTimeMs);
			NoteSimulateJudgement judgement;
			int num;
			if (autoInput.IsAutoJudgement)
			{
				if (autoInput.IsAutoOverrideJudgementDiffTimeMs)
				{
					judgement = judgementResultInfo.Judgement;
					num = 1;
				}
				else
				{
					judgement = autoInput.Judgement;
					num = 0;
				}
			}
			else
			{
				judgement = judgementResultInfo.Judgement;
				num = 1;
			}
			NoteSimulateJudgement minimumJudgement = autoInput.MinimumJudgement;
			NoteSimulateJudgementResult result;
			if ((((minimumJudgement == NoteSimulateJudgement.None) ? 1 : (num ^ 1)) & 1) == 0 && judgement != NoteSimulateJudgement.Wait && judgement < minimumJudgement)
			{
				result = null;
			}
			else
			{
				noteSimulateJudgementResult3.SetInfo(judgementResultInfo.JudgementType, judgement, judgementResultInfo.JudgementTimeMs, judgementResultInfo.Timing, (num == 0) ? int.MaxValue : judgementResultInfo.JudgementDiffMs);
				result = EditJudgementResultDerivation(noteSimulateJudgementResult3, autoInput);
				SetState(NoteSimulateState.Done);
				_onNoteJudgement?.Invoke(_note);
			}
			return result;
		}

		protected INoteSimulateJudgementResult ExecuteSelfJudgement(int judgementTimeMs, ILiveSimulateAutoInput autoInput)
		{
			_judgementTimeMs = judgementTimeMs;
			return UpdateJudgement(autoInput);
		}

		public virtual void Update(IReadOnlyMusicScorePosition currentFrameMusicScorePosition, ILiveSimulateInput input)
		{
			NoteSimulateResult noteSimulateResult = _noteSimulateResult;
			int timeMs = currentFrameMusicScorePosition.TimeMs;
			int timeMs2 = _note.MusicScorePosition.TimeMs;
			if (_noteBeforePlayingTimeGetter.NoteBeforePlayingTimeMsOffset + timeMs > timeMs2)
			{
				UpdatePlayingNote(_note, noteSimulateResult, currentFrameMusicScorePosition, timeMs - timeMs2 - (_inputTimingProvider?.TimingAdjustmentMs ?? 0));
			}
			else if (noteSimulateResult.State != NoteSimulateState.Wait)
			{
				SetState(NoteSimulateState.Wait);
			}
		}

		protected virtual NoteSimulateJudgementResult EditJudgementResultDerivation(NoteSimulateJudgementResult judgementResult, ILiveSimulateAutoInput autoInput)
		{
			return judgementResult;
		}

		private JudgementResultInfo GetJudgementResultInfo(int inputMusicTimeMs)
		{
			return NoteJudgementLogic.NoteJudgement(_note, NoteJudgementType, inputMusicTimeMs, _judgementParameterDictionary[NoteJudgementType]);
		}

		protected virtual bool IsJudgementDerivation(ILiveSimulateFrameResult frameResult, LiveSimulateInputUnit targetInputUnit, LiveSimulateFlickInputUnit flickInputUnit, int inputMusicTimeMs, ILiveSimulateAutoInput autoInput, out int judgementTimeMs)
		{
			judgementTimeMs = -1;
			return false;
		}

		private void UpdatePlayingNote(INote note, INoteSimulateResult simulateResult, IReadOnlyMusicScorePosition currentPosition, int offsetJudgeTimeMs)
		{
			NoteSimulateState state = simulateResult.State;
			if (state > NoteSimulateState.PlayingBefore)
			{
				switch (state)
				{
				case NoteSimulateState.PlayingAfter:
					OnUpdatePlayingAfter(note, currentPosition, offsetJudgeTimeMs);
					return;
				case NoteSimulateState.PlayingJust:
					OnUpdatePlayingJust(note, currentPosition, offsetJudgeTimeMs);
					return;
				case NoteSimulateState.Done:
					return;
				case NoteSimulateState.PlayingLast:
					OnUpdatePlayingLast(note, currentPosition, offsetJudgeTimeMs);
					return;
				}
			}
			else
			{
				switch (state)
				{
				case NoteSimulateState.PlayingBefore:
					OnUpdatePlayingBefore(note, currentPosition, offsetJudgeTimeMs);
					return;
				case NoteSimulateState.PlayingFirst:
					OnUpdatePlayingFirst(note, currentPosition, offsetJudgeTimeMs);
					return;
				case NoteSimulateState.Wait:
					OnUpdatePlayingWait(note, currentPosition, offsetJudgeTimeMs);
					return;
				}
			}
			throw new ArgumentOutOfRangeException();
		}

		protected virtual void OnUpdatePlayingWait(INote note, IReadOnlyMusicScorePosition currentPosition, int offsetJudgeTime)
		{
			float progress = GetProgress(currentPosition, note);
			int state;
			if (IsGreaterEqualLastTiming(progress: GetJudgementProgress(currentPosition, note), simulateResult: _noteSimulateResult, currentPosition: currentPosition, offsetJudgeTimeMs: offsetJudgeTime))
			{
				state = 5;
			}
			else
			{
				SetProgress(progress);
				SetOffsetJudgementTimeMs(offsetJudgeTime);
				int num = _inputTimingProvider?.TimingAdjustmentMs ?? 0;
				int timeMs = note.MusicScorePosition.TimeMs;
				if (timeMs + num < currentPosition.TimeMs)
				{
					state = 4;
				}
				else
				{
					int timeMs2 = currentPosition.TimeMs;
					float num2 = ((!(Math.Abs((float)(timeMs + num)) > Math.Abs((float)timeMs2))) ? Math.Abs((float)timeMs2) : Math.Abs((float)(timeMs + num))) * 1E-06f;
					float epsilon = Mathf.Epsilon;
					state = ((!(Math.Abs((float)timeMs2 - (float)(timeMs + num)) < ((!(num2 > epsilon * 8f)) ? (epsilon * 8f) : num2))) ? 1 : 3);
				}
			}
			SetState((NoteSimulateState)state);
		}

		protected virtual void OnUpdatePlayingFirst(INote note, IReadOnlyMusicScorePosition currentPosition, int offsetJudgeTimeMs)
		{
			SetProgress(GetProgress(currentPosition, note));
			SetOffsetJudgementTimeMs(offsetJudgeTimeMs);
			SetState(NoteSimulateState.PlayingBefore);
		}

		protected virtual void OnUpdatePlayingBefore(INote note, IReadOnlyMusicScorePosition currentPosition, int offsetJudgeTimeMs)
		{
			SetProgress(GetProgress(currentPosition, note));
			SetOffsetJudgementTimeMs(offsetJudgeTimeMs);
			if (GetJudgementProgress(currentPosition, note) >= 1f)
			{
				SetState(NoteSimulateState.PlayingJust);
			}
		}

		protected virtual void OnUpdatePlayingJust(INote note, IReadOnlyMusicScorePosition currentPosition, int offsetJudgeTimeMs)
		{
			SetProgress(GetProgress(currentPosition, note));
			SetOffsetJudgementTimeMs(offsetJudgeTimeMs);
			SetState(NoteSimulateState.PlayingAfter);
		}

		protected virtual void OnUpdatePlayingAfter(INote note, IReadOnlyMusicScorePosition currentPosition, int offsetJudgeTimeMs)
		{
			float progress = GetProgress(currentPosition, note);
			float judgementProgress = GetJudgementProgress(currentPosition, note);
			SetProgress(progress);
			SetOffsetJudgementTimeMs(offsetJudgeTimeMs);
			if (IsGreaterEqualLastTiming(_noteSimulateResult, currentPosition, offsetJudgeTimeMs, judgementProgress))
			{
				SetState(NoteSimulateState.PlayingLast);
			}
		}

		protected virtual void OnUpdatePlayingLast(INote note, IReadOnlyMusicScorePosition currentPosition, int offsetJudgeTimeMs)
		{
			NoteJudgementType noteJudgementType = NoteJudgementType;
			int timeMs = currentPosition.TimeMs;
			SetLastJudgement(new JudgementResultInfo
			{
				JudgementType = noteJudgementType,
				Judgement = NoteSimulateJudgement.Miss,
				JudgementTimeMs = timeMs,
				Timing = NoteSimulateJudgementTiming.LastTiming,
				JudgementDiffMs = int.MaxValue
			});
		}

		protected virtual bool IsGreaterEqualLastTiming(INoteSimulateResult simulateResult, IReadOnlyMusicScorePosition currentPosition, int offsetJudgeTimeMs, float progress)
		{
			return _effectiveTimingDictionary[NoteJudgementType].AfterMaxTimeMs < offsetJudgeTimeMs && progress >= 1.1f;
		}

		protected float GetProgress(IReadOnlyMusicScorePosition position, INote note)
		{
			int timeMs = position.TimeMs;
			int timeMs2 = note.MusicScorePosition.TimeMs;
			int noteBeforePlayingTimeMsOffset = _noteBeforePlayingTimeGetter.NoteBeforePlayingTimeMsOffset;
			float num = (float)(timeMs - timeMs2 + noteBeforePlayingTimeMsOffset) / (float)noteBeforePlayingTimeMsOffset;
			float num2 = 0f;
			float num3 = num;
			uint num4 = (uint)BitConverter.SingleToInt32Bits(num3);
			uint num5 = (uint)BitConverter.SingleToInt32Bits(num2);
			return (num3 == num2) ? BitConverter.Int32BitsToSingle((int)(num4 & num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? (((num5 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num5)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? (((num4 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num4)) : ((!(num3 > num2)) ? num2 : num3)))));
		}

		private float GetJudgementProgress(IReadOnlyMusicScorePosition position, INote note)
		{
			int num = position.TimeMs;
			int timeMs = note.MusicScorePosition.TimeMs;
			IInputTimingProvider inputTimingProvider = _inputTimingProvider;
			int num2;
			if (inputTimingProvider != null)
			{
				num2 = inputTimingProvider.TimingAdjustmentMs;
				num = ((inputTimingProvider != null) ? num : 0);
			}
			else
			{
				num2 = 0;
			}
			int noteBeforePlayingTimeMsOffset = _noteBeforePlayingTimeGetter.NoteBeforePlayingTimeMsOffset;
			float num3 = (float)(num - (timeMs + num2) + noteBeforePlayingTimeMsOffset) / (float)noteBeforePlayingTimeMsOffset;
			float num4 = 0f;
			float num5 = num3;
			uint num6 = (uint)BitConverter.SingleToInt32Bits(num5);
			uint num7 = (uint)BitConverter.SingleToInt32Bits(num4);
			return (num5 == num4) ? BitConverter.Int32BitsToSingle((int)(num6 & num7)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? (((num7 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num7)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? (((num6 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num6)) : ((!(num5 > num4)) ? num4 : num5)))));
		}

		protected void SetState(NoteSimulateState state)
		{
			NoteSimulateResult noteSimulateResult = _noteSimulateResult;
			if (noteSimulateResult.State != state)
			{
				Action<INote> onUpdate = _onUpdate;
				noteSimulateResult.SetState(state);
				onUpdate?.Invoke(_note);
				_onNoteUpdateState?.Invoke(_note);
			}
		}

		protected void SetLastJudgement(JudgementResultInfo judgementResult)
		{
			((NoteSimulateJudgementResult)_noteSimulateResult.JudgementResult).SetInfo(judgementResult.JudgementType, judgementResult.Judgement, judgementResult.JudgementTimeMs, judgementResult.Timing, judgementResult.JudgementDiffMs);
			_onUpdate?.Invoke(_note);
			_onNoteJudgement?.Invoke(_note);
			SetState(NoteSimulateState.Done);
		}

		protected void SetProgress(float progress)
		{
			_onUpdate?.Invoke(_note);
			_noteSimulateResult.SetProgress(progress);
		}

		protected void SetOffsetJudgementTimeMs(int offsetJudgementTimeMs)
		{
			NoteSimulateResult noteSimulateResult = _noteSimulateResult;
			if (noteSimulateResult.OffsetJudgementTimeMs != offsetJudgementTimeMs)
			{
				Action<INote> onUpdate = _onUpdate;
				if (onUpdate != null)
				{
					onUpdate(_note);
					noteSimulateResult = _noteSimulateResult;
				}
				noteSimulateResult.SetOffsetJudgementTimeMs(offsetJudgementTimeMs);
			}
		}
	}
}
