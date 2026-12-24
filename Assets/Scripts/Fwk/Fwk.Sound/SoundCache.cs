using System;
using System.Collections.Generic;
using System.Linq;
using Common.Master;
using CriWare;
using Fwk.Generic;
using NaughtyAttributes;

namespace Fwk.Sound
{
	[Serializable]
	public class SoundCache
	{
		[ShowNonSerializedField]
		public List<SoundSource> CachedSounds = new List<SoundSource>();

		public Dictionary<long, List<SoundSource>> CachedSoundsLookup { get; } = new Dictionary<long, List<SoundSource>>();

		private readonly Dictionary<SoundSource, long> _cachedSoundToMasterIdLookup = new Dictionary<SoundSource, long>();

		public void ClearCacheAll()
		{
			foreach (SoundSource cachedSound in CachedSounds)
			{
				cachedSound.Kill();
			}
			CachedSounds.Clear();
			CachedSoundsLookup.Clear();
			_cachedSoundToMasterIdLookup.Clear();
		}

		public void ClearCache(long masterSoundId)
		{
			if (!CachedSoundsLookup.TryGetValue(masterSoundId, out var value))
			{
				return;
			}
			foreach (SoundSource item in value)
			{
				bool flag = CachedSounds.Remove(item);
				bool flag2 = _cachedSoundToMasterIdLookup.Remove(item);
				item.Kill();
			}
			bool flag3 = CachedSoundsLookup.Remove(masterSoundId);
		}

		public void ClearCacheByAcb(CriAtomExAcb acb)
		{
			if (acb == null)
			{
				return;
			}
			int num = CachedSounds.Count;
			if (num + -1 < 0)
			{
				return;
			}
			while (true)
			{
				SoundSource soundSource = CachedSounds[num + -1];
				if (soundSource.IsUsingAcb(acb))
				{
					RemoveCache(soundSource);
					soundSource.Kill();
				}
				if (num + -1 <= 0)
				{
					break;
				}
				num += -1;
			}
		}

		public void Preload(long masterSoundId, int cacheCount = 1, bool loop = false)
		{
			MasterSound sound = SingletonBase<MasterLoader>.Instance.GetSound(masterSoundId);
			if (sound != null && !string.IsNullOrWhiteSpace(sound.CueName))
			{
				bool flag = CachedSoundsLookup.TryGetValue(masterSoundId, out var value);
				int num = ((value != null) ? Enumerable.Count(source: value, predicate: (SoundSource source) =>
				{
					bool isLoop = source.IsLoop;
					return loop == isLoop;
				}) : 0);
				if (cacheCount - num < 1)
				{
					return;
				}
				int num2 = cacheCount - num;
				while (true)
				{
					AddCache(CreateSoundSource(masterSoundId, loop), masterSoundId);
					if (num2 == 1)
					{
						break;
					}
					num2 += -1;
				}
			}
			else
			{
				Debug.LogError("Could not find master sound. master sound id : " + (long)masterSoundId);
			}
		}

		public SoundSource CreateSoundSource(long masterSoundId, bool loop)
		{
			MasterSound sound = SingletonBase<MasterLoader>.Instance.GetSound(masterSoundId);
			SoundSource soundSource;
			if (sound != null && !string.IsNullOrWhiteSpace(sound.CueName))
			{
				MasterSoundCueSheet soundCueSheet = SingletonBase<MasterLoader>.Instance.GetSoundCueSheet(sound.SoundCueSheetID);
				soundSource = new SoundSource();
				SoundCategory category = sound.Category;
				CriAtomExAcb loadedAcb = SingletonBehaviour<SoundManager>.Instance.GetLoadedAcb(soundCueSheet.CueSheetName);
				if (loadedAcb == null)
				{
					soundSource.Init(audioSyncedTimerEnabled: sound.AudioSyncedTimerEnabled, cacheType: sound.CacheType, cueName: sound.CueName, cueSheetName: soundCueSheet.CueSheetName, loop: loop, voicePriority: category switch
					{
						SoundCategory.Bgm => 100, 
						SoundCategory.Voice => 50, 
						_ => 0, 
					});
				}
				else
				{
					soundSource.Init(audioSyncedTimerEnabled: sound.AudioSyncedTimerEnabled, cacheType: sound.CacheType, acb: loadedAcb, cueName: sound.CueName, loop: loop, voicePriority: category switch
					{
						SoundCategory.Bgm => 100, 
						SoundCategory.Voice => 50, 
						_ => 0, 
					});
				}
			}
			else
			{
				Debug.LogError("Could not find master sound. master sound id : " + (long)masterSoundId);
				soundSource = null;
			}
			return soundSource;
		}

		public SoundSource CreateSoundSource(string filePath, bool loop = false, bool audioSyncedTimerEnabled = false)
		{
			SoundSource soundSource = new SoundSource();
			soundSource.Init(filePath, loop, audioSyncedTimerEnabled);
			return soundSource;
		}

		public bool TryGetCachedSoundSource(long masterSoundId, out SoundSource soundSource, bool loop = false)
		{
			soundSource = null;
			if (CachedSoundsLookup.TryGetValue(masterSoundId, out var value))
			{
				if (value.Count == 0)
				{
					return false;
				}
				Predicate<SoundSource> match = (SoundSource source) =>
				{
					bool isLoop = source.IsLoop;
					return loop == isLoop;
				};
				int num = value.FindLastIndex(match);
				if ((uint)num >> 31 << 31 != 0)
				{
					return false;
				}
				soundSource = value[num];
				value.RemoveAt(num);
				bool flag = CachedSounds.Remove(soundSource);
				return true;
			}
			return false;
		}

		public void ManageCache(SoundSource soundSource, long masterSoundId)
		{
			SoundCacheType cacheType = soundSource.CacheType;
			if (cacheType != SoundCacheType.NoCache)
			{
				if ((uint)cacheType >= 3u)
				{
					return;
				}
				List<SoundSource> cachedSounds = CachedSounds;
				if (cachedSounds.Count >= 50)
				{
					List<SoundSource>.Enumerator enumerator = cachedSounds.GetEnumerator();
					while (true)
					{
						try
						{
							if (enumerator.MoveNext())
							{
								if (enumerator.Current == null)
								{
									throw new NullReferenceException();
								}
								goto IL_0101;
							}
						}
						catch (Exception ex)
						{
							enumerator.Dispose();
							if (ex == null)
							{
								break;
							}
							throw;
						}
						enumerator.Dispose();
						break;
						IL_0101:
						if (enumerator.Current.CacheType == SoundCacheType.PermanentCache)
						{
							continue;
						}
						((List<SoundSource>.Enumerator)enumerator).Dispose();
						RemoveCache(enumerator.Current);
						enumerator.Current.Kill();
						break;
					}
				}
				if (!CachedSounds.Contains(soundSource))
				{
					AddCache(soundSource, masterSoundId);
				}
			}
			else
			{
				soundSource.Kill();
				RemoveCache(soundSource);
			}
		}

		private void AddCache(SoundSource source, long masterSoundId)
		{
			CachedSounds.Add(source);
			List<SoundSource> list;
			if (CachedSoundsLookup.TryGetValue(masterSoundId, out var value))
			{
				list = value;
			}
			else
			{
				list = new List<SoundSource>();
				CachedSoundsLookup[masterSoundId] = list;
			}
			list.Add(source);
			_cachedSoundToMasterIdLookup[source] = masterSoundId;
		}

		private void RemoveCache(SoundSource source)
		{
			if (CachedSounds.Contains(source))
			{
				bool flag = CachedSounds.Remove(source);
			}
			bool flag2 = _cachedSoundToMasterIdLookup.TryGetValue(source, out var value);
			if (CachedSoundsLookup.TryGetValue(value, out var value2))
			{
				bool flag3 = value2.Remove(source);
				bool flag4 = _cachedSoundToMasterIdLookup.Remove(source);
			}
			if (value2 != null)
			{
				if (value2.Count <= 0)
				{
					bool flag5 = CachedSoundsLookup.Remove(value);
				}
			}
			else
			{
				bool flag5 = CachedSoundsLookup.Remove(value);
			}
		}
	}
}
