using System.Collections.Generic;
using App.Live.Background;
using App.Live.Presenter;
using App.LiveLogic;
using App.Master;
using UnityEngine;

namespace App.Live
{
	public class ComboCharacterAnimationSequencer : IComboCutInSequencer, ICancelableLiveSequence, ILivePausable
	{
		private readonly LiveBackgroundCameraController _backgroundCameraController;

		private readonly ComboCharacterAnimationView _comboCharacterAnimationView;

		private readonly LiveSoundPlayer _soundPlayer;

		private readonly LiveBackgroundView _liveBackgroundView;

		private readonly LiveBackgroundViewPresenter _liveBackgroundViewPresenter;

		private int _playingVoice;

		private readonly Dictionary<long, int> _characterIdMemberIndexMap = new Dictionary<long, int>(5);

		private readonly List<long> _characterIdList = new List<long>(2);

		private readonly List<long> _comboVoiceList = new List<long>(2);

		public ComboCharacterAnimationSequencer(LiveBackgroundCameraController backgroundCameraController, ComboCharacterAnimationView comboCharacterAnimationView, LiveBackgroundViewPresenter liveBackgroundViewPresenter, LiveBackgroundView liveBackgroundView, LiveSoundPlayer soundPlayer, RenderTexture[] renderTextures)
		{
			_backgroundCameraController = backgroundCameraController;
			_comboCharacterAnimationView = comboCharacterAnimationView;
			_liveBackgroundViewPresenter = liveBackgroundViewPresenter;
			_liveBackgroundView = liveBackgroundView;
			_soundPlayer = soundPlayer;
			comboCharacterAnimationView.Initialize(renderTextures, OnPlayAnimationEvent, OnComplete, () => _soundPlayer.IsVoicePlaying(_playingVoice), IsCutinMotionPlaying);
			SetLowFPS(isLowFPS: false);
		}

		public void SetMembers(IMemberDataContainer memberDataContainer)
		{
			int count = memberDataContainer.SelfMemberList.Count;
			if (count < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				IMemberData memberData = memberDataContainer.SelfMemberList[num];
				_characterIdMemberIndexMap[memberData.CharacterID] = num;
				if (num + 1 == count)
				{
					break;
				}
				num++;
			}
		}

		public void ManualUpdate(IReadOnlyLiveFrameResult frameResult)
		{
			_comboCharacterAnimationView.ManualUpdate();
			IReadOnlyPresentationFrameResult presentationFrameResult = frameResult.PresentationFrameResult;
			MasterLiveDialogueFixedPair liveDialogueFixedPair = presentationFrameResult.LiveDialogueFixedPair;
			IReadOnlyList<MasterLiveDialogueCommon> liveComboCommonVoices = presentationFrameResult.LiveComboCommonVoices;
			if (liveDialogueFixedPair != null || liveComboCommonVoices.Count >= 1)
			{
				_liveBackgroundViewPresenter.SetComboCutin(isPlaying: true);
				SetLowFPS(isLowFPS: true);
				List<long> characterIdList = _characterIdList;
				List<long> comboVoiceList = _comboVoiceList;
				characterIdList.Clear();
				comboVoiceList.Clear();
				LiveBackgroundViewPresenter liveBackgroundViewPresenter;
				int camera;
				if (liveDialogueFixedPair != null)
				{
					characterIdList.Add(liveDialogueFixedPair.CharacterID01);
					_comboVoiceList.Add(liveDialogueFixedPair.Character01ComboVoiceSoundID);
					Dictionary<long, int> characterIdMemberIndexMap = _characterIdMemberIndexMap;
					long characterID = liveDialogueFixedPair.CharacterID01;
					_liveBackgroundViewPresenter.SetCamera01(characterIdMemberIndexMap[characterID]);
					_characterIdList.Add(liveDialogueFixedPair.CharacterID02);
					_comboVoiceList.Add(liveDialogueFixedPair.Character02ComboVoiceSoundID);
					Dictionary<long, int> characterIdMemberIndexMap2 = _characterIdMemberIndexMap;
					long characterID2 = liveDialogueFixedPair.CharacterID02;
					liveBackgroundViewPresenter = _liveBackgroundViewPresenter;
					camera = characterIdMemberIndexMap2[characterID2];
				}
				else
				{
					characterIdList.Add(liveComboCommonVoices[0].CharacterID);
					_comboVoiceList.Add(liveComboCommonVoices[0].ComboVoiceSoundID);
					_liveBackgroundViewPresenter.SetCamera01(_characterIdMemberIndexMap[liveComboCommonVoices[0].CharacterID]);
					_characterIdList.Add(liveComboCommonVoices[1].CharacterID);
					_comboVoiceList.Add(liveComboCommonVoices[1].ComboVoiceSoundID);
					liveBackgroundViewPresenter = _liveBackgroundViewPresenter;
					camera = _characterIdMemberIndexMap[liveComboCommonVoices[1].CharacterID];
				}
				liveBackgroundViewPresenter.SetCamera02(camera);
				_comboCharacterAnimationView.PlayAnimation();
			}
		}

		public bool IsPlayingSequence()
		{
			return _comboCharacterAnimationView.IsPlayingAnimation();
		}

		public void Pause()
		{
			if (IsPlayingSequence())
			{
				_soundPlayer.PauseVoice(_playingVoice);
				_comboCharacterAnimationView.Pause();
			}
		}

		public void Resume()
		{
			_soundPlayer.ResumeVoice(_playingVoice);
			_comboCharacterAnimationView.Resume();
		}

		public void UpdateExitOnly()
		{
		}

		public void ResetImmediate()
		{
			CancelSequence();
		}

		public void CancelSequence()
		{
			_soundPlayer.StopVoice(_playingVoice, fadeOut: true, 0.2f);
			_comboCharacterAnimationView.CancelAnimation();
			_liveBackgroundViewPresenter.SetComboCutin(isPlaying: false);
			SetLowFPS(isLowFPS: false);
		}

		private void SetLowFPS(bool isLowFPS)
		{
			LiveBackgroundCameraController backgroundCameraController = _backgroundCameraController;
			if (isLowFPS)
			{
				backgroundCameraController.LowerCameraFPS();
			}
			else
			{
				backgroundCameraController.ResetCameraFPS();
			}
		}

		private void OnPlayAnimationEvent(int cutInIndex)
		{
			PlayOneShotMotion(cutInIndex);
			PlayVoice(cutInIndex);
		}

		private void OnComplete()
		{
			_liveBackgroundViewPresenter.SetComboCutin(isPlaying: false);
			SetLowFPS(isLowFPS: false);
		}

		private void PlayOneShotMotion(int cutInIndex)
		{
			long key = _characterIdList[cutInIndex];
			int index = _characterIdMemberIndexMap[key];
			_liveBackgroundViewPresenter.PlayOneShotCharacterMotion(index);
		}

		private bool IsCutinMotionPlaying()
		{
			List<long> characterIdList = _characterIdList;
			int num = 0;
			int count;
			while (true)
			{
				count = characterIdList.Count;
				if (num >= count)
				{
					break;
				}
				if (_characterIdMemberIndexMap.TryGetValue(characterIdList[num], out var value) && _liveBackgroundViewPresenter.IsPlayingOneShotCharacterMotion(value))
				{
					return num < count;
				}
				characterIdList = _characterIdList;
				num++;
			}
			return num < count;
		}

		private void PlayVoice(int cutInIndex)
		{
			long voiceId = _comboVoiceList[cutInIndex];
			_playingVoice = _soundPlayer.PlayVoiceSound(voiceId);
		}
	}
}
