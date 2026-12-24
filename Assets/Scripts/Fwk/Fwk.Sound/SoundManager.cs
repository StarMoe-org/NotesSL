using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Common.Master;
using Cpp2CS;
using CriWare;
using CriWare.Assets;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Fwk.GameLoop;
using Fwk.Generic;
using Fwk.Utility;
using UnityEngine;

namespace Fwk.Sound
{
	public class SoundManager : SingletonBehaviour<SoundManager>, ISoundManager, ISoundVolumeManager, ISoundPlayOneShot, ISoundPlaySe
	{
		[CompilerGenerated]
		internal sealed class _003C_003Ec__DisplayClass58_0
		{
			public ISoundInfo sound;
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CPlayBgmAsync_003Ed__58 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public SoundManager _003C_003E4__this;

			public long masterSoundId;

			public bool loop;

			public Action<ISoundInfo> onPlayStart;

			internal _003C_003Ec__DisplayClass58_0 _003C_003E8__1;

			internal CancellationToken _003Ctoken_003E5__2;

			internal long _003CcueSheetId_003E5__3;

			internal UniTask.Awaiter _003C_003Eu__1;

			public void MoveNext()
			{
				CancellationToken token = default;
				long soundCueSheetID = default;
				try
				{
					int num = _003C_003E1__state;
					SoundManager soundManager = _003C_003E4__this;
					UniTask.Awaiter awaiter2 = default;
					int num2 = default;
					int num3;
					if (num == 0)
					{
						UniTask.Awaiter awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						_003C_003E1__state = -1;
						awaiter2 = awaiter;
						num2 = -1;
						num3 = 1;
						goto IL_01f7;
					}
					int num4;
					soundCueSheetID = default;
					token = default;
					if ((uint)(num + -3) > 4294967293u)
					{
						num4 = 0;
					}
					else
					{
						soundManager._bgmExternallyStopped = false;
						bool flag = soundManager.IsBgmPlayingByMasterSoundId(masterSoundId);
						CancellationTokenSource playBgmCts = soundManager._playBgmCts;
						if (playBgmCts != null)
						{
							playBgmCts.Cancel();
							soundManager._playBgmCts?.Dispose();
						}
						soundManager._playBgmCts = new CancellationTokenSource();
						_003Ctoken_003E5__2 = soundManager._playBgmCts.Token;
						if (!flag)
						{
							soundCueSheetID = SingletonBase<MasterLoader>.Instance.GetSound(masterSoundId).SoundCueSheetID;
							token = _003Ctoken_003E5__2;
							_003CcueSheetId_003E5__3 = soundCueSheetID;
							num3 = 0;
							goto IL_01f7;
						}
						goto end_IL_0006;
					}
					IL_058d:
					try
					{
						UniTask.Awaiter awaiter3;
						UniTask.Awaiter awaiter5;
						if (num != 1)
						{
							if (num == 2)
							{
								awaiter3 = _003C_003Eu__1;
								_003C_003Eu__1 = default;
								_003C_003E1__state = -1;
								goto IL_08a2;
							}
							_003C_003E8__1 = new _003C_003Ec__DisplayClass58_0();
							_003C_003E8__1.sound = soundManager.GetSound(num4);
							Fwk.Sound.SoundManager._003C_003Ec__DisplayClass58_0 _003C_003E8__1Capture = _003C_003E8__1;
							UniTask task = UniTask.WaitUntil(() => _003C_003E8__1Capture.sound.IsPlaying(), PlayerLoopTiming.Update, _003Ctoken_003E5__2);
							if (task.Status == UniTaskStatus.Pending)
							{
								_003C_003E1__state = 1;
								_003C_003Eu__1 = new UniTask.Awaiter(in task);
								UniTask.Awaiter awaiter4 = new UniTask.Awaiter(in task);
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter4, ref this);
								return;
							}
							awaiter5 = new UniTask.Awaiter(in task);
						}
						else
						{
							awaiter5 = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							_003C_003E1__state = -1;
						}
						awaiter5.GetResult();
						Fwk.Sound.SoundManager._003C_003Ec__DisplayClass58_0 _003C_003E8__1Capture2 = _003C_003E8__1;
						UniTask task2 = UniTask.WaitWhile(() => _003C_003E8__1Capture2.sound.IsPlaying(), PlayerLoopTiming.Update, _003Ctoken_003E5__2);
						if (task2.Status != UniTaskStatus.Pending)
						{
							awaiter3 = new UniTask.Awaiter(in task2);
						}
						else
						{
							_003C_003E1__state = 2;
							_003C_003Eu__1 = new UniTask.Awaiter(in task2);
							UniTask.Awaiter awaiter6 = new UniTask.Awaiter(in task2);
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter6, ref this);
							return;
						}
						IL_08a2:
						awaiter3.GetResult();
						if (SingletonBehaviour<SoundManager>.ExistsInstance() && soundManager._isSetupCompleted && soundManager._currentPlayingBgmMasterSoundId == masterSoundId && !soundManager._bgmExternallyStopped)
						{
							soundManager.UnloadCueSheet(_003CcueSheetId_003E5__3);
							soundManager._currentPlayingBgmMasterSoundId = 0L;
						}
						_003C_003E8__1 = null;
					}
					catch (Exception ex)
					{
						if (!(ex is OperationCanceledException))
						{
							throw ex;
						}
					}
					goto end_IL_0006;
					IL_01f7:
					try
					{
						switch (num3)
						{
						default:
						{
							UniTask task3 = soundManager.LoadCueSheetAsync(soundCueSheetID, token);
							if (task3.Status != UniTaskStatus.Pending)
							{
								UniTask.Awaiter awaiter7 = new UniTask.Awaiter(in task3);
								num2 = num;
								awaiter2 = awaiter7;
								break;
							}
							_003C_003E1__state = 0;
							_003C_003Eu__1 = new UniTask.Awaiter(in task3);
							UniTask.Awaiter awaiter8 = new UniTask.Awaiter(in task3);
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter8, ref this);
							return;
						}
						case 1:
							break;
						}
						awaiter2.GetResult();
					}
					catch (Exception ex2)
					{
						if (!(ex2 is OperationCanceledException))
						{
							throw ex2;
						}
						goto end_IL_0006;
					}
					num4 = soundManager.Play(masterSoundId, isAutoCrossFade: true, 0.3f, 0f, -1f, onPlayStart, loop);
					if (num4 != InvalidSoundId)
					{
						long currentPlayingBgmMasterSoundId = soundManager._currentPlayingBgmMasterSoundId;
						long num5 = (soundManager._currentPlayingBgmMasterSoundId = masterSoundId);
						if (currentPlayingBgmMasterSoundId == 0L)
						{
							num = num2;
						}
						else if (currentPlayingBgmMasterSoundId == num5)
						{
							num = num2;
						}
						else if (!SingletonBehaviour<SoundManager>.ExistsInstance())
						{
							num = num2;
						}
						else
						{
							long soundCueSheetID2 = SingletonBase<MasterLoader>.Instance.GetSound(currentPlayingBgmMasterSoundId).SoundCueSheetID;
							if (soundCueSheetID2 == _003CcueSheetId_003E5__3)
							{
								num = num2;
							}
							else
							{
								soundManager.UnloadCueSheet(soundCueSheetID2);
								num = num2;
							}
						}
						goto IL_058d;
					}
					end_IL_0006:;
				}
				catch (Exception exception)
				{
					_003C_003E1__state = -2;
					_003Ctoken_003E5__2 = default;
					_003C_003Et__builder.SetException(exception);
					return;
				}
				_003Ctoken_003E5__2 = default;
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetResult();
			}

			[DebuggerHidden]
			public void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				_003C_003Et__builder.SetStateMachine(stateMachine);
			}
		}

		private static readonly int InvalidSoundId = -1;

		[SerializeField]
		private SoundVolumeSettings _soundVolumeSettings;

		[SerializeField]
		private SoundCriAtom _criAtom;

		private bool _isSetupCompleted;

		private SoundCache _soundCache;

		private SoundCueSheetLoader _soundCueSheetLoader;

		[SerializeField]
		private SoundPlayer _soundPlayer;

		private SoundVolume _soundVolume;

		private CancellationTokenSource _playBgmCts;

		private long _currentPlayingBgmMasterSoundId;

		private bool _bgmExternallyStopped;

		private CriAtomExWaveVoicePool _waveVoicePool;

		protected override void OnDestroySingleton()
		{
			if (SoftwareReset.IsRequestedOrExecuting && SoundCueSheetLoader.HasCueSheetHandles)
			{
				Debug.LogException(new InvalidOperationException("[SoundManager] リセット中に OnKillAsync でのキューシート解放が完了していません。ResourceManager の強制解放と解放順が入れ替わる可能性があります"));
			}
			RunDestroyStep(UnloadCueSheetsAll, "unload cue sheets");
			RunDestroyStep(() =>
			{
				_waveVoicePool?.Dispose();
			}, "dispose wave voice pool");
			RunDestroyStep(CriLipsAtomPlugin.FinalizeLibrary, "finalize CriLipsAtomPlugin");
			RunDestroyStep(CriAtomPlugin.FinalizeLibrary, "finalize CriAtomPlugin");
		}

		private static void RunDestroyStep(Action step, string label)
		{
			try
			{
				step();
			}
			catch (Exception exception)
			{
				Debug.LogError("[SoundManager] Failed to " + label + " on destroy. Continue remaining cleanup.");
				Debug.LogException(exception);
			}
		}

		public void UnloadCueSheetsAll()
		{
			SoundCueSheetLoader soundCueSheetLoader = _soundCueSheetLoader;
			if (soundCueSheetLoader != null)
			{
				soundCueSheetLoader.UnloadCueSheetsAll();
			}
			else
			{
				SoundCueSheetLoader.UnloadCueSheetHandlesAll();
			}
		}

		protected override async UniTask OnKillAsync(CancellationToken cancellationToken)
		{
			try
			{
				await FadeOutForKillAsync();
			}
			finally
			{
				try
				{
					ClearSoundsAll();
				}
				catch (Exception exception)
				{
					Debug.LogError("[SoundManager] Failed to clear sounds on kill. Continue unloading cue sheets.");
					Debug.LogException(exception);
				}
				try
				{
					UnloadCueSheetsAll();
				}
				catch (Exception exception)
				{
					Debug.LogError("[SoundManager] Failed to unload cue sheets on kill. Continue restoring volume.");
					Debug.LogException(exception);
				}
				RestoreVolume(SoundCategoryNames.All);
				_playBgmCts?.Dispose();
				_playBgmCts = null;
				_isSetupCompleted = false;
			}
		}

		private async UniTask FadeOutForKillAsync()
		{
			if (!_isSetupCompleted)
			{
				return;
			}
			_playBgmCts?.Cancel();
			StopAll(SoundCategory.All, fadeOut: true, 0.15f);
			_isSetupCompleted = false;
			float waitStartedAt = Time.realtimeSinceStartup;
			int i = 0;
			while (Time.realtimeSinceStartup - waitStartedAt < 0.5f && _soundPlayer.HasActiveSounds())
			{
				await UniTask.NextFrame();
				_soundPlayer.OnUpdateSounds();
				int num = i;
				i = num + 1;
				if (num + 1 > 59)
				{
					break;
				}
			}
		}

		public void ClearSoundsAll()
		{
			_soundCache?.ClearCacheAll();
			_soundPlayer?.ClearSoundsAll();
		}

		public void ClearSounds(long masterSoundId)
		{
			_soundCache.ClearCache(masterSoundId);
			_soundPlayer.ClearSounds(masterSoundId);
		}

		public void Boot()
		{
			if (!CriLipsAtomPlugin.IsLibraryInitialized())
			{
				CriLipsAtomPlugin.InitializeLibrary();
			}
			_criAtom.Init();
			_waveVoicePool = new CriAtomExWaveVoicePool(1, 2, 96000, streamingFlag: true);
			_soundVolume = new SoundVolume(_soundVolumeSettings);
			_soundVolume.ChangeVolume(SoundCategoryNames.All, 1f);
			_soundCueSheetLoader = new SoundCueSheetLoader((CriAtomExAcb acb) =>
			{
				_soundCache?.ClearCacheByAcb(acb);
			});
			_soundCache = new SoundCache();
			_soundPlayer = new SoundPlayer(_soundCache);
		}

		public async UniTask LoadCueSheetAsync(long masterCueSheetId, CancellationToken token)
		{
			await _soundCueSheetLoader.LoadCueSheetAsync(masterCueSheetId, token);
		}

		public async UniTask<bool> TryLoadCueSheetAsync(long masterCueSheetId, CancellationToken token)
		{
			return await _soundCueSheetLoader.TryLoadCueSheetAsync(masterCueSheetId, token);
		}

		public async UniTask<bool> TryLoadSplitCueSheetAsync(long masterCueSheetId, CancellationToken token)
		{
			return await _soundCueSheetLoader.TryLoadSplitCueSheetAsync(masterCueSheetId, token);
		}

		public void UnloadCueSheets(List<long> masterCueSheetIds)
		{
			_soundCueSheetLoader.UnloadCueSheets(masterCueSheetIds);
		}

		public void UnloadCueSheet(long masterCueSheetId)
		{
			_soundCueSheetLoader.UnloadCueSheet(masterCueSheetId);
		}

		public void UnloadCueSheet(string cueSheetName)
		{
			_soundCueSheetLoader.UnloadCueSheet(cueSheetName);
		}

		public CriAtomExAcb GetLoadedAcb(string cueSheetName)
		{
			return _soundCueSheetLoader.GetLoadedAcb(cueSheetName);
		}

		private void CompleteSetup()
		{
			_isSetupCompleted = true;
		}

		public async UniTask SetupAsync(List<long> cueSheetIds, CancellationToken token)
		{
			if (!_isSetupCompleted)
			{
				await _soundCueSheetLoader.LoadCueSheetsAsync(cueSheetIds, token);
				CompleteSetup();
			}
		}

		public void Preload(long masterSoundId, int cacheCount = 1, bool loop = false)
		{
			_soundCache.Preload(masterSoundId, cacheCount, loop);
		}

		public ISoundInfo GetSound(int uniqueId)
		{
			return _soundPlayer.GetSound(uniqueId);
		}

		public bool TryGetSound(int uniqueId, out ISoundInfo soundInfo)
		{
			soundInfo = _soundPlayer.GetSound(uniqueId);
			return soundInfo != null;
		}

		public ISoundInfo GetCurrentBgmSound(int index = 0)
		{
			return _soundPlayer.GetCurrentBgmSound(index);
		}

		public void PlayOneShot(long masterSoundId, bool loop = false)
		{
			MasterSound sound = SingletonBase<MasterLoader>.Instance.GetSound(masterSoundId);
			if (ValidatePlaySound(masterSoundId, sound))
			{
				_soundPlayer.Play(masterSoundId, sound, isAutoCrossFade: false, 0.3f, 0f, -1f, null, loop);
			}
		}

		public int Play(long masterSoundId, bool isAutoCrossFade = false, float crossFadeDuration = 0.3f, float startTimeSec = 0f, float playbackSpeed = -1f, Action<ISoundInfo> onPlayStart = null, bool loop = false, bool forceFadeIn = false, float volume = 1f)
		{
			MasterSound sound = SingletonBase<MasterLoader>.Instance.GetSound(masterSoundId);
			if (ValidatePlaySound(masterSoundId, sound))
			{
				return _soundPlayer.Play(masterSoundId, sound, isAutoCrossFade, crossFadeDuration, startTimeSec, playbackSpeed, onPlayStart, loop, forceFadeIn, volume);
			}
			return InvalidSoundId;
		}

		public void PlayBgm(long masterSoundId, bool loop = true, Action<ISoundInfo> onPlayStart = null)
		{
			PlayBgmAsync(masterSoundId, loop, onPlayStart).Forget();
		}

		[AsyncStateMachine(typeof(_003CPlayBgmAsync_003Ed__58))]
		private UniTask PlayBgmAsync(long masterSoundId, bool loop = true, Action<ISoundInfo> onPlayStart = null)
		{
			_003CPlayBgmAsync_003Ed__58 obj = new _003CPlayBgmAsync_003Ed__58
			{
				_003C_003E1__state = -1,
				_003C_003E4__this = this,
				masterSoundId = masterSoundId,
				loop = loop,
				onPlayStart = onPlayStart
			};
			obj.MoveNext();
			return ((AsyncUniTaskMethodBuilder)obj._003C_003Et__builder).Task;
		}

		public int PlayFromRawData(string filePath, SoundCategory category, bool isAutoCrossFade = false, float crossFadeDuration = 0.3f, long dummyMasterSoundId = 0L, Action<ISoundInfo> onPlayStart = null, bool loop = false, bool audioSyncedTimerEnabled = false, float startTimeSec = 0f, float playbackSpeed = -1f)
		{
			if (_isSetupCompleted)
			{
				return _soundPlayer.Play(filePath, category, dummyMasterSoundId, isAutoCrossFade, crossFadeDuration, onPlayStart, loop, audioSyncedTimerEnabled, startTimeSec, playbackSpeed);
			}
			return InvalidSoundId;
		}

		public int PlayBgmFromRawData(string filePath, bool isAutoCrossFade = false, float crossFadeDuration = 0.3f, float startTimeSec = 0f, bool audioSyncedTimerEnabled = false, Action<ISoundInfo> onPlayStart = null, float playbackSpeed = -1f)
		{
			return PlayFromRawData(filePath, SoundCategory.Bgm, isAutoCrossFade, crossFadeDuration, 0L, onPlayStart, loop: false, audioSyncedTimerEnabled, startTimeSec, playbackSpeed);
		}

		private bool ValidatePlaySound(long masterSoundId, MasterSound masterSound)
		{
			if (_isSetupCompleted)
			{
				if (masterSound != null)
				{
					string text;
					string text2;
					if (string.IsNullOrWhiteSpace(masterSound.CueName))
					{
						text = ((long)masterSoundId).ToString();
						text2 = "Could not find master sound. master sound id : ";
					}
					else
					{
						if (masterSound.Category == SoundCategory.Bgm && IsBgmPlayingByMasterSoundId(masterSoundId))
						{
							return false;
						}
						MasterSoundCueSheet soundCueSheet = SingletonBase<MasterLoader>.Instance.GetSoundCueSheet(masterSound.SoundCueSheetID);
						if (soundCueSheet != null)
						{
							if (_soundCueSheetLoader.GetLoadedAcb(soundCueSheet.CueSheetName) != null)
							{
								return true;
							}
							Debug.LogWarning("Could not play sound. ACB is not loaded. cueSheetName: " + soundCueSheet.CueSheetName + ", master sound id: " + (long)masterSoundId);
							return false;
						}
						text = ((long)masterSoundId).ToString();
						text2 = "Could not find master cue sheet. master sound id: ";
					}
					Debug.LogError(text2 + text);
					return false;
				}
				Debug.LogError("Could not find master sound. master sound id : " + (long)masterSoundId);
				return false;
			}
			return false;
		}

		public void Stop(int uniqueSoundId, bool fadeOut = false, float fadeOutDuration = 0.3f)
		{
			if (_isSetupCompleted)
			{
				_soundPlayer.Stop(uniqueSoundId, fadeOut, fadeOutDuration);
			}
		}

		public void StopAll(SoundCategory category, bool fadeOut = false, float fadeOutDuration = 0.3f)
		{
			if (_isSetupCompleted)
			{
				if (category == SoundCategory.All || category == SoundCategory.Bgm)
				{
					_bgmExternallyStopped = true;
				}
				_soundPlayer.StopAll(category, fadeOut, fadeOutDuration);
			}
		}

		public void OnUpdate()
		{
			if (_isSetupCompleted)
			{
				_soundPlayer.OnUpdateSounds();
			}
		}

		public void ChangeConfigVolume(string category, float volume)
		{
			_soundVolume.ChangeConfigVolume(category, volume);
		}

		public void RestoreVolume(string category)
		{
			_soundVolume.RestoreVolume(category);
		}

		public void StopSeByMasterSoundId(long masterSoundId)
		{
			_soundPlayer.StopSeByMasterSoundId(masterSoundId);
		}

		public bool IsSePlayingByMasterSoundId(long masterSoundId)
		{
			return _soundPlayer.IsSePlayingByMasterSoundId(masterSoundId);
		}

		public bool IsBgmPlayingByMasterSoundId(long masterSoundId)
		{
			if (_soundPlayer.GetCurrentBgmSound() == null)
			{
				return false;
			}
			return _currentPlayingBgmMasterSoundId == masterSoundId;
		}
	}
}
