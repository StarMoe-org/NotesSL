using System;
using Common.Master;
using CriWare;
using UnityEngine;

namespace Fwk.Sound
{
	[Serializable]
	public class SoundInfo : ISoundInfo
	{
		[SerializeField]
		private SoundSource _source;

		private MasterSound _soundMasterData;

		private Action _onPlayFinished;

		public int UniqueSoundId { get; private set; }

		public long MasterSoundId { get; private set; }

		public ISoundSource Source => _source;

		public SoundFadeStatus FadeStatus { get; private set; }

		public float FadeStartTime { get; private set; }

		public float FadeDuration { get; private set; } = 0.5f;

		public float FadeStartVolume { get; private set; } = 1f;

		public SoundCategory Category { get; private set; }

		public CriAtomExPlayback Playback => ((ISoundSource)_source).Playback;

		public void Reset()
		{
			UniqueSoundId = 0;
			MasterSoundId = 0L;
			_source = null;
			FadeStatus = SoundFadeStatus.NotFading;
			FadeStartVolume = 1f;
			FadeStartTime = 0f;
			FadeDuration = 0.5f;
			_soundMasterData = null;
			_onPlayFinished = null;
		}

		public void Setup(int uniqueSoundId, long masterSoundId, MasterSound masterSound, SoundSource soundSource)
		{
			UniqueSoundId = uniqueSoundId;
			MasterSoundId = masterSoundId;
			_source = soundSource;
			_soundMasterData = masterSound;
			Category = _soundMasterData.Category;
		}

		public void Setup(int uniqueSoundId, long masterSoundId, SoundCategory category, SoundSource soundSource)
		{
			_source = soundSource;
			UniqueSoundId = uniqueSoundId;
			MasterSoundId = masterSoundId;
			Category = category;
		}

		public void StartFadeIn(float currentTime, float duration)
		{
			FadeStartTime = currentTime;
			FadeDuration = duration;
			FadeStatus = SoundFadeStatus.FadingIn;
		}

		public void StartFadeOut(float currentTime, float duration)
		{
			if (FadeStatus != SoundFadeStatus.FadingOut || !(FadeStartTime + FadeDuration <= currentTime + duration))
			{
				SoundSource source = _source;
				FadeStartTime = currentTime;
				FadeDuration = duration;
				FadeStatus = SoundFadeStatus.FadingOut;
				FadeStartVolume = source?.Volume ?? 1f;
			}
		}

		public void StopFade()
		{
			FadeStatus = SoundFadeStatus.NotFading;
		}

		public void ChangeVolume(float volume)
		{
			((ISoundSource)_source)?.SetVolume(volume);
		}

		public void Play(float startTimeSec, float playbackSpeed = -1f, float volume = 1f)
		{
			PlayInternal(volume);
			((ISoundSource)_source).Play(startTimeSec, playbackSpeed);
		}

		private void PlayInternal(float volume = 1f)
		{
			ChangeVolume(volume);
			MasterSound soundMasterData = _soundMasterData;
			if (soundMasterData != null && soundMasterData.IsRandomPitch)
			{
				float minPitch = soundMasterData.MinPitch;
				float maxPitch = soundMasterData.MaxPitch;
				float num = UnityEngine.Random.Range(0f, 1f);
				((ISoundSource)_source).SetPitch(minPitch + (maxPitch - minPitch) * ((num < 0f) ? 0f : ((!(num > 1f)) ? num : 1f)));
			}
		}

		public void Stop()
		{
			SoundSource source = _source;
			if (source != null)
			{
				((ISoundSource)source).Stop();
				_onPlayFinished?.Invoke();
			}
		}

		public void Pause()
		{
			((ISoundSource)_source)?.Pause();
		}

		public void Resume()
		{
			((ISoundSource)_source)?.Resume();
		}

		public bool IsPlaying()
		{
			return ((ISoundSource)_source)?.IsPlaying() ?? false;
		}

		public bool IsPaused()
		{
			return ((ISoundSource)_source)?.IsPaused() ?? false;
		}

		public bool IsBgm()
		{
			return Category == SoundCategory.Bgm;
		}

		public bool IsSe()
		{
			return Category == SoundCategory.Se;
		}

		public bool IsVoice()
		{
			return Category == SoundCategory.Voice;
		}

		public bool IsPlayFinished()
		{
			return ((ISoundSource)_source)?.IsPlayFinished() ?? true;
		}
	}
}
