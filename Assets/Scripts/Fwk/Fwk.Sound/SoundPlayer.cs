using System;
using System.Collections.Generic;
using Common.Master;
using CriWare;
using Fwk.Generic;
using UnityEngine;

namespace Fwk.Sound
{
	[Serializable]
	public class SoundPlayer
	{
		[SerializeField]
		private SoundCache _soundCache;

		[SerializeField]
		private List<SoundInfo> _playingSoundsBgm = new List<SoundInfo>(32);

		[SerializeField]
		private List<SoundInfo> _playingSoundsSe = new List<SoundInfo>(32);

		[SerializeField]
		private List<SoundInfo> _playingSoundsVoice = new List<SoundInfo>(32);

		private int _uniqueSoundId;

		private readonly Dictionary<int, SoundInfo> _playingSoundsLookup = new Dictionary<int, SoundInfo>(32);

		private readonly List<SoundInfo> _soundInfoPool = new List<SoundInfo>(32);

		private readonly List<SoundInfo> _releasingSounds = new List<SoundInfo>(32);

		private int _releasingFrameCount;

		private int _bgmPauseDepth;

		private readonly HashSet<int> _bgmPausedByScope = new HashSet<int>(32);

		public SoundPlayer(SoundCache soundCache)
		{
			_soundCache = soundCache;
			int num = 32;
			while (true)
			{
				_soundInfoPool.Add(new SoundInfo());
				if (num == 1)
				{
					break;
				}
				num += -1;
			}
		}

		public void ClearSoundsAll()
		{
			int num = _playingSoundsBgm.Count;
			if (num + -1 >= 0)
			{
				while (true)
				{
					List<SoundInfo> playingSoundsBgm = _playingSoundsBgm;
					if (playingSoundsBgm.Count > num + -1)
					{
						ClearSoundInternal(playingSoundsBgm[num + -1].MasterSoundId, _playingSoundsBgm);
					}
					if (num + -1 <= 0)
					{
						break;
					}
					num += -1;
				}
			}
			int num2 = _playingSoundsSe.Count;
			if (num2 + -1 >= 0)
			{
				while (true)
				{
					List<SoundInfo> playingSoundsSe = _playingSoundsSe;
					if (playingSoundsSe.Count > num2 + -1)
					{
						ClearSoundInternal(playingSoundsSe[num2 + -1].MasterSoundId, _playingSoundsSe);
					}
					if (num2 + -1 <= 0)
					{
						break;
					}
					num2 += -1;
				}
			}
			int num3 = _playingSoundsVoice.Count;
			if (num3 + -1 >= 0)
			{
				while (true)
				{
					List<SoundInfo> playingSoundsVoice = _playingSoundsVoice;
					if (playingSoundsVoice.Count > num3 + -1)
					{
						ClearSoundInternal(playingSoundsVoice[num3 + -1].MasterSoundId, _playingSoundsVoice);
					}
					if (num3 + -1 <= 0)
					{
						break;
					}
					num3 += -1;
				}
			}
			_playingSoundsLookup.Clear();
			_releasingSounds.Clear();
		}

		public void ClearSounds(long masterSoundId)
		{
			ClearSoundInternal(masterSoundId, _playingSoundsBgm);
			ClearSoundInternal(masterSoundId, _playingSoundsSe);
			ClearSoundInternal(masterSoundId, _playingSoundsVoice);
		}

		private void ClearSoundInternal(long masterSoundId, List<SoundInfo> soundList)
		{
			int count = soundList.Count;
			if (count + -1 < 0)
			{
				return;
			}
			int num = count + -1;
			while (true)
			{
				if (soundList[num].MasterSoundId == masterSoundId)
				{
					SoundInfo soundInfo = soundList[num];
					bool flag = _playingSoundsLookup.Remove(soundInfo.UniqueSoundId);
					bool flag2 = _releasingSounds.Remove(soundInfo);
					soundList.RemoveAt(num);
					soundInfo.Stop();
					((ISoundSource)(SoundSource)soundInfo.Source).Kill();
					ReleaseSoundInfoToPool(soundInfo);
				}
				if (num <= 0)
				{
					break;
				}
				num += -1;
			}
		}

		public SoundInfo GetSound(int uniqueId)
		{
			bool flag = _playingSoundsLookup.TryGetValue(uniqueId, out var value);
			return value;
		}

		private bool TryGetValidCachedSoundSource(long masterSoundId, out SoundSource soundSource, bool loop)
		{
			if (_soundCache.TryGetCachedSoundSource(masterSoundId, out soundSource, loop))
			{
				if (!soundSource.IsUsingDisposedAcb())
				{
					return true;
				}
				soundSource.Kill();
				soundSource = null;
				return false;
			}
			return false;
		}

		public int Play(long masterSoundId, MasterSound masterSound, bool isAutoCrossFade, float crossFadeDuration, float startTimeSec, float playbackSpeed, Action<ISoundInfo> onPlayStart = null, bool loop = false, bool forceFadeIn = false, float volume = 1f)
		{
			bool flag;
			if (!isAutoCrossFade)
			{
				flag = forceFadeIn;
			}
			else if (masterSound.Category != SoundCategory.Bgm)
			{
				flag = forceFadeIn;
			}
			else
			{
				int num = _playingSoundsBgm.Count;
				if (num + -1 >= 0)
				{
					while (true)
					{
						StopSound(_playingSoundsBgm[num + -1], _playingSoundsBgm, fadeout: true, crossFadeDuration);
						if (num + -1 <= 0)
						{
							break;
						}
						num += -1;
					}
					flag = true;
				}
				else
				{
					flag = true;
				}
			}
			SoundInfo soundInfo = SetupSoundInfo(masterSoundId, masterSound, (!TryGetValidCachedSoundSource(masterSoundId, out var soundSource, loop)) ? _soundCache.CreateSoundSource(masterSoundId, loop) : soundSource);
			if (crossFadeDuration > 0f && flag)
			{
				soundInfo.StartFadeIn(AppTimeManager.GetTime(), crossFadeDuration);
			}
			onPlayStart?.Invoke(soundInfo);
			soundInfo.Play(startTimeSec, playbackSpeed, volume);
			PauseIfInBgmPauseScope(soundInfo);
			return _uniqueSoundId;
		}

		public int Play(string filePath, SoundCategory category, long dummyMasterSoundID, bool isAutoCrossFade, float crossFadeDuration, Action<ISoundInfo> onPlayStart, bool loop, bool audioSyncedTimerEnabled, float startTimeSec, float playbackSpeed = -1f)
		{
			if ((category == SoundCategory.Bgm) & isAutoCrossFade)
			{
				int num = _playingSoundsBgm.Count;
				if (num + -1 >= 0)
				{
					while (true)
					{
						StopSound(_playingSoundsBgm[num + -1], _playingSoundsBgm, fadeout: true, crossFadeDuration);
						if (num + -1 <= 0)
						{
							break;
						}
						num += -1;
					}
				}
			}
			SoundInfo soundInfo = SetupSoundInfo(dummyMasterSoundID, category, _soundCache.CreateSoundSource(filePath, loop, audioSyncedTimerEnabled));
			if ((((!(crossFadeDuration > 0f)) ? 1 : ((((category == SoundCategory.Bgm) ? 1 : 0) & 1 & (isAutoCrossFade ? 1 : 0)) ^ 1)) & 1) == 0)
			{
				soundInfo.StartFadeIn(AppTimeManager.GetTime(), crossFadeDuration);
			}
			onPlayStart?.Invoke(soundInfo);
			soundInfo.Play(startTimeSec, playbackSpeed);
			PauseIfInBgmPauseScope(soundInfo);
			return _uniqueSoundId;
		}

		private void PauseIfInBgmPauseScope(SoundInfo sound)
		{
			if (_bgmPauseDepth != 0 && sound.IsBgm() && !sound.IsPaused())
			{
				sound.Pause();
				_bgmPausedByScope.Add(sound.UniqueSoundId);
			}
		}

		private SoundInfo SetupSoundInfo(long masterSoundId, MasterSound masterSound, SoundSource soundSource)
		{
			_uniqueSoundId++;
			SoundInfo soundInfoFromPool = GetSoundInfoFromPool();
			soundInfoFromPool.Setup(_uniqueSoundId, masterSoundId, masterSound, soundSource);
			return SetupSoundInfo(soundInfoFromPool);
		}

		private SoundInfo SetupSoundInfo(long masterSoundId, SoundCategory category, SoundSource soundSource)
		{
			_uniqueSoundId++;
			SoundInfo soundInfoFromPool = GetSoundInfoFromPool();
			soundInfoFromPool.Setup(_uniqueSoundId, masterSoundId, category, soundSource);
			return SetupSoundInfo(soundInfoFromPool);
		}

		private SoundInfo SetupSoundInfo(SoundInfo sound)
		{
			List<SoundInfo> list;
			if (sound.IsBgm())
			{
				list = _playingSoundsBgm;
			}
			else if (sound.IsSe())
			{
				list = _playingSoundsSe;
			}
			else
			{
				if (!sound.IsVoice())
				{
					return sound;
				}
				list = _playingSoundsVoice;
			}
			list.Add(sound);
			_playingSoundsLookup[sound.UniqueSoundId] = sound;
			return sound;
		}

		public void Stop(int uniqueSoundID, bool fadeout, float fadeoutDuration)
		{
			if (_playingSoundsLookup.TryGetValue(uniqueSoundID, out var value))
			{
				List<SoundInfo> list;
				List<SoundInfo> referenceHolder = default;
				ref List<SoundInfo> reference = ref referenceHolder;
				switch (value.Category)
				{
				default:
					return;
				case SoundCategory.Bgm:
					list = _playingSoundsBgm;
					reference = ref _playingSoundsBgm;
					break;
				case SoundCategory.Se:
					list = _playingSoundsSe;
					reference = ref _playingSoundsSe;
					break;
				case SoundCategory.Voice:
					list = _playingSoundsVoice;
					reference = ref _playingSoundsVoice;
					break;
				}
				if (list.Contains(value))
				{
					StopSound(value, reference, fadeout, fadeoutDuration);
				}
			}
		}

		public void StopAll(SoundCategory category, bool fadeout, float fadeoutDuration)
		{
			switch (category)
			{
			default:
				return;
			case SoundCategory.Se:
				StopAllSe(fadeout, fadeoutDuration);
				return;
			case SoundCategory.Bgm:
				StopAllBgm(fadeout, fadeoutDuration);
				return;
			case SoundCategory.All:
				StopAllBgm(fadeout, fadeoutDuration);
				StopAllSe(fadeout, fadeoutDuration);
				break;
			case SoundCategory.Voice:
				break;
			}
			StopAllVoice(fadeout, fadeoutDuration);
		}

		private void StopAllBgm(bool fadeout, float fadeoutDuration)
		{
			int num = _playingSoundsBgm.Count;
			if (num + -1 < 0)
			{
				return;
			}
			while (true)
			{
				StopSound(_playingSoundsBgm[num + -1], _playingSoundsBgm, fadeout, fadeoutDuration);
				if (num + -1 <= 0)
				{
					break;
				}
				num += -1;
			}
		}

		private void StopAllSe(bool fadeout, float fadeoutDuration)
		{
			int num = _playingSoundsSe.Count;
			if (num + -1 < 0)
			{
				return;
			}
			while (true)
			{
				StopSound(_playingSoundsSe[num + -1], _playingSoundsSe, fadeout, fadeoutDuration);
				if (num + -1 <= 0)
				{
					break;
				}
				num += -1;
			}
		}

		private void StopAllVoice(bool fadeout, float fadeoutDuration)
		{
			int num = _playingSoundsVoice.Count;
			if (num + -1 < 0)
			{
				return;
			}
			while (true)
			{
				StopSound(_playingSoundsVoice[num + -1], _playingSoundsVoice, fadeout, fadeoutDuration);
				if (num + -1 <= 0)
				{
					break;
				}
				num += -1;
			}
		}

		private void StopSound(SoundInfo sound, List<SoundInfo> list, bool fadeout = false, float fadeoutDuration = 0.3f, bool immediately = true)
		{
			if (fadeoutDuration > 0f && fadeout)
			{
				sound.StartFadeOut(AppTimeManager.GetTime(), fadeoutDuration);
				return;
			}
			if (list != null)
			{
				bool flag = list.Remove(sound);
			}
			if (_playingSoundsLookup.ContainsKey(sound.UniqueSoundId))
			{
				bool flag2 = _playingSoundsLookup.Remove(sound.UniqueSoundId);
			}
			if (immediately)
			{
				sound.Stop();
				SoundSource soundSource = (SoundSource)sound.Source;
				_soundCache.ManageCache((soundSource == null) ? null : (soundSource as SoundSource), sound.MasterSoundId);
				ReleaseSoundInfoToPool(sound);
			}
			else
			{
				_releasingSounds.Add(sound);
				_releasingFrameCount = AppTimeManager.GetFrameCount();
			}
		}

		public void OnUpdateSounds()
		{
			ReleasePlayEndSounds();
			UpdatePlayingSounds();
		}

		public bool HasActiveSounds()
		{
			if (_playingSoundsBgm.Count <= 0)
			{
				if (_playingSoundsSe.Count > 0)
				{
					return true;
				}
				if (_playingSoundsVoice.Count > 0)
				{
					return true;
				}
				return _releasingSounds.Count > 0;
			}
			return true;
		}

		private void ReleasePlayEndSounds()
		{
			if (_releasingFrameCount == AppTimeManager.GetFrameCount())
			{
				return;
			}
			foreach (SoundInfo releasingSound in _releasingSounds)
			{
				releasingSound.Stop();
				SoundSource soundSource = (SoundSource)releasingSound.Source;
				_soundCache.ManageCache((soundSource == null || !(soundSource is SoundSource)) ? null : (soundSource as SoundSource), releasingSound.MasterSoundId);
				ReleaseSoundInfoToPool(releasingSound);
			}
			List<SoundInfo> releasingSounds = _releasingSounds;
			_releasingFrameCount = 0;
			releasingSounds.Clear();
		}

		private void UpdatePlayingSounds()
		{
			int num = _playingSoundsSe.Count;
			if (num + -1 >= 0)
			{
				while (true)
				{
					UpdateSound(_playingSoundsSe[num + -1], _playingSoundsSe);
					if (num + -1 <= 0)
					{
						break;
					}
					num += -1;
				}
			}
			int num2 = _playingSoundsVoice.Count;
			if (num2 + -1 >= 0)
			{
				while (true)
				{
					UpdateSound(_playingSoundsVoice[num2 + -1], _playingSoundsVoice);
					if (num2 + -1 <= 0)
					{
						break;
					}
					num2 += -1;
				}
			}
			int num3 = _playingSoundsBgm.Count;
			if (num3 + -1 < 0)
			{
				return;
			}
			while (true)
			{
				UpdateSound(_playingSoundsBgm[num3 + -1], _playingSoundsBgm);
				if (num3 + -1 <= 0)
				{
					break;
				}
				num3 += -1;
			}
		}

		private void UpdateSound(SoundInfo sound, List<SoundInfo> list)
		{
			if (sound.IsPlayFinished())
			{
				StopSound(sound, list, fadeout: false, 0.3f, immediately: false);
			}
			else if (sound.FadeStatus != SoundFadeStatus.NotFading)
			{
				UpdateFade(sound, list);
			}
		}

		private void UpdateFade(SoundInfo sound, List<SoundInfo> list)
		{
			if (sound.FadeStatus == SoundFadeStatus.NotFading || sound.FadeDuration <= 0f)
			{
				return;
			}
			float time = AppTimeManager.GetTime();
			float fadeStartTime = sound.FadeStartTime;
			float volume;
			switch (sound.FadeStatus)
			{
			case SoundFadeStatus.FadingIn:
			{
				float fadeDuration2 = sound.FadeDuration;
				if (!((time - fadeStartTime) / fadeDuration2 >= 1f))
				{
					volume = (time - fadeStartTime) / fadeDuration2;
					goto IL_017b;
				}
				sound.ChangeVolume(1f);
				sound.StopFade();
				break;
			}
			case SoundFadeStatus.FadingOut:
				{
					float fadeDuration = sound.FadeDuration;
					float num = sound.FadeStartVolume * (1f - (time - fadeStartTime) / fadeDuration);
					if (!(num <= 0f))
					{
						volume = num;
						goto IL_017b;
					}
					StopSound(sound, list, fadeout: false, 0.3f, immediately: false);
					break;
				}
				IL_017b:
				sound.ChangeVolume(volume);
				break;
			}
		}

		public SoundInfo GetCurrentBgmSound(int index = 0)
		{
			List<SoundInfo> playingSoundsBgm = _playingSoundsBgm;
			if (playingSoundsBgm.Count > index)
			{
				return playingSoundsBgm[index];
			}
			return null;
		}

		private SoundInfo GetSoundInfoFromPool()
		{
			List<SoundInfo> soundInfoPool = _soundInfoPool;
			int count = soundInfoPool.Count;
			SoundInfo result;
			if (count >= 1)
			{
				result = soundInfoPool[count + -1];
				List<SoundInfo> soundInfoPool2 = _soundInfoPool;
				soundInfoPool2.RemoveAt(soundInfoPool2.Count + -1);
			}
			else
			{
				result = new SoundInfo();
			}
			return result;
		}

		private void ReleaseSoundInfoToPool(SoundInfo soundInfo)
		{
			soundInfo.Reset();
			_soundInfoPool.Add(soundInfo);
		}

		public void StopSeByMasterSoundId(long masterSoundId)
		{
			int num = _playingSoundsSe.Count;
			if (num + -1 < 0)
			{
				return;
			}
			while (true)
			{
				if (_playingSoundsSe[num + -1].MasterSoundId == masterSoundId)
				{
					StopSound(_playingSoundsSe[num + -1], _playingSoundsSe, fadeout: false, 0f);
				}
				if (num + -1 <= 0)
				{
					break;
				}
				num += -1;
			}
		}

		public bool IsSePlayingByMasterSoundId(long masterSoundId)
		{
			bool flag;
			using (List<SoundInfo>.Enumerator enumerator = _playingSoundsSe.GetEnumerator())
			{
				SoundInfo current;
				do
				{
					flag = enumerator.MoveNext();
					if (!flag)
					{
						break;
					}
					current = enumerator.Current;
				}
				while (current.MasterSoundId != masterSoundId || current.IsPlayFinished());
			}
			return flag;
		}
	}
}
