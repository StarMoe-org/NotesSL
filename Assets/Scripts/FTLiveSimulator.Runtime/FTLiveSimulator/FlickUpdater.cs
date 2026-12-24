using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace FTLiveSimulator
{
	public class FlickUpdater : UpdaterBase
	{
		private bool _isNearPositionFlick;

		private int _nearFlickTimeMs;

		private Vector2 _latestFlickVector;

		private float _latestFlickLane = -1f;

		private bool _isEasyFlicked;

		private int _easyFlickTimeMs;

		private readonly IJudgementTimingUnit _perfectTimingUnit;

		public override bool NeedsPressEnterClaim
		{
			get
			{
				if (_noteSimulateResult.State == NoteSimulateState.Done)
				{
					return false;
				}
				return !_isNearPositionFlick;
			}
		}

		public FlickUpdater(INote note, NoteSimulateResult noteSimulateResult, IReadOnlyDictionary<NoteJudgementType, IJudgementTimingParameter> judgementParameterDictionary, INoteBeforePlayingTimeGetter noteBeforePlayingTimeGetter, IJudgementAreaOffsetProvider offsetProvider, IInputTimingProvider inputTimingProvider)
			: base(note, noteSimulateResult, judgementParameterDictionary, noteBeforePlayingTimeGetter, offsetProvider, inputTimingProvider)
		{
			_perfectTimingUnit = _judgementParameterDictionary[NoteJudgementType].JudgementTimingSortedUnits.FirstOrDefault((IJudgementTimingUnit u) => u.Judgement == NoteSimulateJudgement.Perfect);
		}

		protected override NoteSimulateJudgementResult EditJudgementResultDerivation(NoteSimulateJudgementResult judgementResult, ILiveSimulateAutoInput autoInput)
		{
			if (!autoInput.IsAutoJudgement)
			{
				judgementResult.SetEasyFlickJudgement(!_isNearPositionFlick && _isEasyFlicked);
			}
			return judgementResult;
		}

		public override void Update(IReadOnlyMusicScorePosition currentFrameMusicScorePosition, ILiveSimulateInput input)
		{
			base.Update(currentFrameMusicScorePosition, input);
			TryJudgeReservedFlick(input.AutoInput);
		}

		private void TryJudgeReservedFlick(ILiveSimulateAutoInput autoInput)
		{
			if (_isNearPositionFlick && !autoInput.IsAutoJudgement && (uint)(_noteSimulateResult.State + -3) <= 2u && NoteJudgementLogic.IsTargetLane(_latestFlickLane, _note, _judgementAreaOffsetProvider))
			{
				ExecuteSelfJudgement(_nearFlickTimeMs, autoInput);
			}
		}

		protected override bool IsJudgementDerivation(ILiveSimulateFrameResult frameResult, LiveSimulateInputUnit targetInputUnit, LiveSimulateFlickInputUnit flickInputUnit, int inputMusicTimeMs, ILiveSimulateAutoInput autoInput, out int judgementTimeMs)
		{
			NoteSimulateState state = _noteSimulateResult.State;
			int num;
			bool result;
			if (state != NoteSimulateState.Done)
			{
				if (state == NoteSimulateState.PlayingFirst)
				{
					_isNearPositionFlick = false;
					Vector2 zero = Vector2.zero;
					_latestFlickLane = -1f;
					_isEasyFlicked = false;
					_latestFlickVector = zero;
				}
				IJudgementTimingUnit perfectTimingUnit = _perfectTimingUnit;
				InputState inputState = targetInputUnit.InputState;
				int afterJudgeTimeMs = perfectTimingUnit.AfterJudgeTimeMs;
				int timeMs = _note.MusicScorePosition.TimeMs;
				int beforeJudgeTimeMs = _beforeJudgeTimeMs;
				bool isEasyFlick = autoInput.IsEasyFlick;
				if ((beforeJudgeTimeMs >= 0 - (inputMusicTimeMs - timeMs) && inputMusicTimeMs - timeMs <= afterJudgeTimeMs) & isEasyFlick)
				{
					bool isEasyFlicked = (uint)(inputState + -1) <= 2u && NoteJudgementLogic.IsTargetLane(targetInputUnit.Lane, _note, _judgementAreaOffsetProvider);
					_easyFlickTimeMs = inputMusicTimeMs;
					_isEasyFlicked = isEasyFlicked;
				}
				if (flickInputUnit != null && NoteJudgementLogic.IsNearPositionFlickNote(flickInputUnit, _noteSimulateResult))
				{
					_isNearPositionFlick = true;
					Vector2 moveVector = flickInputUnit.MoveVector;
					_nearFlickTimeMs = inputMusicTimeMs;
					_latestFlickVector = moveVector;
					_latestFlickLane = flickInputUnit.BeginLane;
				}
				if (_isNearPositionFlick && NoteJudgementLogic.IsJudgementFlickNote(_latestFlickLane, targetInputUnit, _note, _noteSimulateResult, _judgementAreaOffsetProvider))
				{
					num = _nearFlickTimeMs;
					result = true;
				}
				else if (!_isEasyFlicked)
				{
					num = -1;
					result = false;
				}
				else if ((((inputState == InputState.PressExit) ? (((beforeJudgeTimeMs >= 0 - (inputMusicTimeMs - timeMs) && inputMusicTimeMs - timeMs <= afterJudgeTimeMs) ? 1 : 0) & 1) : 0) & 1) == 0 && ((((uint)(inputState + -3) < 4294967294u) ? 1 : (((beforeJudgeTimeMs >= 0 - (inputMusicTimeMs - timeMs) && inputMusicTimeMs - timeMs <= afterJudgeTimeMs) ? 1 : 0) & 1)) & 1) != 0)
				{
					num = -1;
					result = false;
				}
				else
				{
					num = _easyFlickTimeMs;
					result = true;
				}
			}
			else
			{
				num = -1;
				result = false;
			}
			judgementTimeMs = num;
			return result;
		}
	}
}
