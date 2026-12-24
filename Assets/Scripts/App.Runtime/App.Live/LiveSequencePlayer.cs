using System;
using System.Threading;
using App.LiveLogic;
using App.LiveLogic.Gekisou;
using Cysharp.Threading.Tasks;

namespace App.Live
{
	public class LiveSequencePlayer : ILivePausable
	{
		private readonly IComboCutInSequencer _comboCutInSequencer;

		private readonly LiveSkillCutInSequence _skillCutInSequence;

		private readonly GekisouStartSequence _gekisouSequence;

		private readonly bool _isGekisouEffectEnabled;

		private readonly ICancelableLiveSequence[] _forbiddenSequencesInGekisou;

		private bool _isComboCutInClosed;

		public LiveSequencePlayer(IComboCutInSequencer comboCutInSequencer, LiveSkillCutInSequence skillCutInSequence, GekisouStartSequence gekisouSequence, bool isGekisouEffectEnabled)
		{
			_comboCutInSequencer = comboCutInSequencer;
			_skillCutInSequence = skillCutInSequence;
			_gekisouSequence = gekisouSequence;
			_isGekisouEffectEnabled = isGekisouEffectEnabled;
			ICancelableLiveSequence[] array = new ICancelableLiveSequence[2] { _skillCutInSequence, null };
			IComboCutInSequencer comboCutInSequencer2 = _comboCutInSequencer;
			if (comboCutInSequencer2 != null && !(comboCutInSequencer2 is ICancelableLiveSequence))
			{
				throw new ArrayTypeMismatchException();
			}
			if ((uint)array.Length >> 1 << 1 == 0)
			{
				throw new IndexOutOfRangeException();
			}
			array[1] = comboCutInSequencer2;
			_forbiddenSequencesInGekisou = array;
		}

		public void Initialize(IMemberDataContainer memberDataContainer, ILiveResourceContainer liveResourceContainer, IReadOnlyLiveViewSettings viewSettings)
		{
			_skillCutInSequence.Initialize(memberDataContainer, liveResourceContainer, viewSettings.IsShowLiveSkillEffect);
			_comboCutInSequencer.SetMembers(memberDataContainer);
		}

		public async UniTask RenderOneFrame(CancellationToken ct)
		{
			await _skillCutInSequence.RenderOneFrame(ct);
		}

		public void CancelAll()
		{
			_skillCutInSequence.CancelIfPlaying();
			_comboCutInSequencer.ResetImmediate();
			_isComboCutInClosed = false;
		}

		public void CloseComboCutIn()
		{
			IComboCutInSequencer comboCutInSequencer = _comboCutInSequencer;
			_isComboCutInClosed = true;
			comboCutInSequencer.CancelIfPlaying();
		}

		public void Pause()
		{
			_skillCutInSequence.Pause();
			_comboCutInSequencer.Pause();
		}

		public void Resume()
		{
			_skillCutInSequence.Resume();
			_comboCutInSequencer.Resume();
		}

		public void ManualUpdate(IReadOnlyLiveFrameResult frameResult)
		{
			if (UpdateGekisouGate(frameResult))
			{
				_comboCutInSequencer.UpdateExitOnly();
				return;
			}
			_skillCutInSequence.UpdateLiveSimulateFrame(frameResult);
			if (_skillCutInSequence.IsPlayingSequence())
			{
				_comboCutInSequencer.CancelIfPlaying();
				_comboCutInSequencer.UpdateExitOnly();
				return;
			}
			bool isComboCutInClosed = _isComboCutInClosed;
			IComboCutInSequencer comboCutInSequencer = _comboCutInSequencer;
			if (isComboCutInClosed)
			{
				comboCutInSequencer.UpdateExitOnly();
			}
			else
			{
				comboCutInSequencer.ManualUpdate(frameResult);
			}
		}

		private bool UpdateGekisouGate(IReadOnlyLiveFrameResult frameResult)
		{
			IReadOnlyGekisouFrameResult gekisouFrameResult = frameResult.GekisouFrameResult;
			if (gekisouFrameResult != null)
			{
				int currentPlayingGekisouRangeIndex = gekisouFrameResult.CurrentPlayingGekisouRangeIndex;
				if ((uint)currentPlayingGekisouRangeIndex >> 31 << 31 != 0)
				{
					return false;
				}
				bool isGekisouEffectEnabled = _isGekisouEffectEnabled;
				if (isGekisouEffectEnabled)
				{
					if (gekisouFrameResult.GetGekisouSimulateState(currentPlayingGekisouRangeIndex) != GekisouRangeSimulateState.RangeStartFrame)
					{
						_gekisouSequence.ManualUpdate(frameResult);
						return isGekisouEffectEnabled;
					}
					ICancelableLiveSequence[] forbiddenSequencesInGekisou = _forbiddenSequencesInGekisou;
					if (forbiddenSequencesInGekisou.Length < 1)
					{
						_gekisouSequence.ManualUpdate(frameResult);
						return isGekisouEffectEnabled;
					}
					long num = 0L;
					while (true)
					{
						forbiddenSequencesInGekisou[(nint)num].CancelIfPlaying();
						if (num + 1L >= forbiddenSequencesInGekisou.Length)
						{
							break;
						}
						num++;
					}
					_gekisouSequence.ManualUpdate(frameResult);
					return isGekisouEffectEnabled;
				}
				_gekisouSequence.ManualUpdate(frameResult);
				return isGekisouEffectEnabled;
			}
			return false;
		}
	}
}
