using System.Collections.Generic;
using App.LiveLogic;
using App.Master;
using UnityEngine;

namespace App.Live
{
	public sealed class ComboCardCutInSequencer : IComboCutInSequencer, ICancelableLiveSequence, ILivePausable
	{
		internal enum Phase
		{
			Idle,
			LeftTalk,
			RightTalk,
			Out
		}

		private readonly UIComboCardCutInView _view;

		private readonly LiveSoundPlayer _soundPlayer;

		private readonly Dictionary<long, long> _characterIdMemberIdMap = new Dictionary<long, long>(5);

		private readonly long[] _memberIds = new long[2];

		private readonly long[] _voiceIds = new long[2];

		private bool _hasRight;

		private Phase _phase;

		private int _playingVoice;

		private float _voiceWaitElapsed;

		private float _phaseElapsed;

		private bool _isPaused;

		public ComboCardCutInSequencer(UIComboCardCutInView view, LiveSoundPlayer soundPlayer, ILiveResourceContainer resourceContainer, IMemberDataContainer memberDataContainer, IReadOnlyLiveNoteJudgementRoot judgementRoot, Camera laneRenderCamera, RectTransform laneAreaRect)
		{
			_view = view;
			_soundPlayer = soundPlayer;
			_view.Initialize(resourceContainer, memberDataContainer, judgementRoot, laneRenderCamera, laneAreaRect);
		}

		public void SetMembers(IMemberDataContainer memberDataContainer)
		{
			_characterIdMemberIdMap.Clear();
			IReadOnlyList<IMemberData> selfMemberList = memberDataContainer.SelfMemberList;
			for (int num = 0; num < selfMemberList.Count; num++)
			{
				_characterIdMemberIdMap[selfMemberList[num].CharacterID] = selfMemberList[num].ID;
			}
		}

		public void ManualUpdate(IReadOnlyLiveFrameResult frameResult)
		{
			_view.ManualUpdate();
			UpdatePhase();
			IReadOnlyPresentationFrameResult presentationFrameResult = frameResult.PresentationFrameResult;
			if ((presentationFrameResult.LiveDialogueFixedPair != null || presentationFrameResult.LiveComboCommonVoices.Count >= 1) && TryResolveCast(presentationFrameResult))
			{
				if (IsPlayingSequence())
				{
					ResetImmediate();
				}
				long[] memberIds = _memberIds;
				int num = memberIds.Length;
				bool hasRight = _hasRight;
				UIComboCardCutInView view = _view;
				long leftMemberId = memberIds[0];
				long? num2;
				if (hasRight)
				{
					long value = memberIds[1];
					num2 = null;
					num2 = value;
				}
				else
				{
					num2 = null;
				}
				view.Show(leftMemberId, num2);
				PlayVoice(0);
				SetPhase(Phase.LeftTalk);
			}
		}

		public bool IsPlayingSequence()
		{
			return _view.IsPlaying();
		}

		public void Pause()
		{
			_isPaused = true;
			if (IsPlayingSequence())
			{
				_soundPlayer.PauseVoice(_playingVoice);
				_view.Pause();
			}
		}

		public void Resume()
		{
			LiveSoundPlayer soundPlayer = _soundPlayer;
			_isPaused = false;
			soundPlayer.ResumeVoice(_playingVoice);
			_view.Resume();
		}

		public void CancelSequence()
		{
			if (_phase != Phase.Out)
			{
				StopVoice();
				_view.CancelWithOut();
				SetPhase(Phase.Out);
			}
		}

		public void UpdateExitOnly()
		{
			if (_phase == Phase.Out)
			{
				_view.ManualUpdate();
				if (_view.IsPlaying())
				{
					TryAbortOnPhaseTimeout();
					return;
				}
				StopVoice();
				SetPhase(Phase.Idle);
			}
		}

		public void ResetImmediate()
		{
			StopVoice();
			_view.Cancel();
			SetPhase(Phase.Idle);
		}

		private bool TryResolveCast(IReadOnlyPresentationFrameResult pfr)
		{
			MasterLiveDialogueFixedPair liveDialogueFixedPair = pfr.LiveDialogueFixedPair;
			long num;
			long num2;
			long num3;
			long num4;
			int num5;
			bool hasRight;
			if (liveDialogueFixedPair != null)
			{
				num = liveDialogueFixedPair.CharacterID01;
				num2 = liveDialogueFixedPair.Character01ComboVoiceSoundID;
				num3 = liveDialogueFixedPair.CharacterID02;
				num4 = liveDialogueFixedPair.Character02ComboVoiceSoundID;
				num5 = 1;
				hasRight = true;
			}
			else
			{
				IReadOnlyList<MasterLiveDialogueCommon> liveComboCommonVoices = pfr.LiveComboCommonVoices;
				MasterLiveDialogueCommon masterLiveDialogueCommon = liveComboCommonVoices[0];
				if (masterLiveDialogueCommon == null)
				{
					Debug.LogError("[ComboCardCutInSequencer] 共通ボイスの 1 件目が引けないためコンボカットインを出しません。");
					return false;
				}
				num = masterLiveDialogueCommon.CharacterID;
				num2 = masterLiveDialogueCommon.ComboVoiceSoundID;
				if (liveComboCommonVoices.Count >= 2)
				{
					MasterLiveDialogueCommon masterLiveDialogueCommon2 = liveComboCommonVoices[1];
					if (masterLiveDialogueCommon2 == null)
					{
						num5 = 0;
						num3 = 0L;
						num4 = 0L;
						hasRight = false;
					}
					else
					{
						num3 = masterLiveDialogueCommon2.CharacterID;
						num4 = masterLiveDialogueCommon2.ComboVoiceSoundID;
						num5 = 1;
						hasRight = true;
					}
				}
				else
				{
					num5 = 0;
					num3 = 0L;
					num4 = 0L;
					hasRight = false;
				}
			}
			if (_characterIdMemberIdMap.TryGetValue(num, out var value))
			{
				long num6;
				if (num5 == 0)
				{
					num6 = 0L;
				}
				else
				{
					if (!_characterIdMemberIdMap.TryGetValue(num3, out var value2))
					{
						goto IL_0321;
					}
					num6 = value2;
				}
				long[] memberIds = _memberIds;
				int num7 = memberIds.Length;
				memberIds[0] = value;
				memberIds[1] = num6;
				long[] voiceIds = _voiceIds;
				int num8 = voiceIds.Length;
				voiceIds[0] = num2;
				voiceIds[1] = num4;
				_hasRight = hasRight;
				return true;
			}
			num3 = num;
			IL_0321:
			Debug.LogError(string.Format("[{0}] キャラクター {1} が編成に見つからないためコンボカットインを出しません。", "ComboCardCutInSequencer", num3));
			return false;
		}

		private void SetPhase(Phase phase)
		{
			_phase = phase;
			_phaseElapsed = 0f;
		}

		private bool TryAbortOnPhaseTimeout()
		{
			bool isPaused = _isPaused;
			float num = _phaseElapsed;
			if (!isPaused)
			{
				float deltaTime = Time.deltaTime;
				_phaseElapsed = num + deltaTime;
				num += deltaTime;
			}
			if (num < 10f)
			{
				return false;
			}
			Debug.LogError(string.Format("[{0}] {1} が {2} 秒進まなかったためコンボカットインを打ち切ります。", "ComboCardCutInSequencer", _phase, 10f));
			ResetImmediate();
			return true;
		}

		private void UpdatePhase()
		{
			if (_phase == Phase.Idle)
			{
				return;
			}
			Phase phase;
			if (_view.IsPlaying())
			{
				if (TryAbortOnPhaseTimeout())
				{
					return;
				}
				switch (_phase)
				{
				default:
					return;
				case Phase.LeftTalk:
				{
					if (!IsVoiceFinished())
					{
						return;
					}
					bool hasRight = _hasRight;
					UIComboCardCutInView view = _view;
					if (hasRight)
					{
						view.PlayRightIn();
						PlayVoice(1);
						phase = Phase.RightTalk;
					}
					else
					{
						view.RequestOut();
						phase = Phase.Out;
					}
					break;
				}
				case Phase.RightTalk:
					if (!IsVoiceFinished())
					{
						return;
					}
					_view.RequestOut();
					phase = Phase.Out;
					break;
				}
			}
			else
			{
				StopVoice();
				phase = Phase.Idle;
			}
			SetPhase(phase);
		}

		private bool IsVoiceFinished()
		{
			bool isPaused = _isPaused;
			float num = _voiceWaitElapsed;
			if (!isPaused)
			{
				float deltaTime = Time.deltaTime;
				_voiceWaitElapsed = num + deltaTime;
				num += deltaTime;
			}
			if (!(num >= 6f))
			{
				return !_soundPlayer.IsVoicePlaying(_playingVoice);
			}
			return true;
		}

		private void PlayVoice(int index)
		{
			StopVoice();
			long[] voiceIds = _voiceIds;
			_voiceWaitElapsed = 0f;
			long num = voiceIds[index];
			if (num >= 1L)
			{
				_playingVoice = _soundPlayer.PlayVoiceSound(num);
			}
		}

		private void StopVoice()
		{
			int playingVoice = _playingVoice;
			if (playingVoice != 0)
			{
				_soundPlayer.StopVoice(playingVoice, fadeOut: true, 0.2f);
				_playingVoice = 0;
			}
		}
	}
}
