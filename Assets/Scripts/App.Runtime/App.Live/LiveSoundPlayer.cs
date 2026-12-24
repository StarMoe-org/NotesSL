using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using App.LiveBase;
using App.LiveLogic;
using App.LiveLogic.Gekisou;
using App.Master;
using Common.Master;
using FTLiveSimulator;
using Fwk.Generic;
using Fwk.Sound;
using LiveLogger;
using ZLinq;
using ZLinq.Linq;

namespace App.Live
{
	[Serializable]
	public class LiveSoundPlayer
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		internal struct _003C_003Ec__DisplayClass72_0
		{
			public bool isSpecialSe;
		}

		private readonly MusicSyncTimeProvider _musicSyncTimeProvider = new MusicSyncTimeProvider();

		private IReadOnlyDictionary<LiveSeType, long> _seDictionary;

		private IReadOnlyDictionary<LiveNoteSeType, long> _noteSeDictionary;

		private IReadOnlyDictionary<LiveNoteSeType, float> _noteSeVolumeMap;

		private IReadOnlyDictionary<LiveNoteSeType, bool> _noteSeMuteMap;

		private long _gekisouTraceSeId;

		private float _gekisouTraceVolume;

		private bool _gekisouTraceMute;

		private IReadOnlyLiveCharacterVoiceSet _characterVoiceSet;

		private bool[] _playNoteSeArrayCache;

		private int _currentMusicUniqueSoundId;

		private int _noteSeCount;

		private bool _traceIsGekisouThisFrame;

		private IReadOnlyDictionary<int, INoteLine> _noteLineDictionary;

		private bool _longSePlaying;

		private int _longSeUniqueSoundId;

		private LiveNoteSeType _currentLongSeType;

		private bool _isPlayingMusic;

		private ISoundInfo _currentMusicSoundInfo;

		private int _startCheerUniqueSoundId = -1;

		private int _finishCheerUniqueSoundId = -1;

		private long _liveStartVoiceSoundId;

		private long _liveClearVoiceSoundId;

		private long _liveFullComboVoiceSoundId;

		private long _liveAllPerfectVoiceSoundId;

		private long _musicLength = -1L;

		private bool _loggedMusicSourceNull;

		private bool _loggedMusicSoundInfoNull;

		public IMusicSyncTimeProvider MusicSyncTimeProvider => _musicSyncTimeProvider;

		public ISoundInfo CurrentMusicSoundInfo => _currentMusicSoundInfo;

		public void Initialize(IReadOnlyDictionary<int, INoteLine> noteLineDictionary, IReadOnlyLiveSoundEffectSet soundEffectSet, ILiveDataContainer liveDataContainer)
		{
			_noteLineDictionary = noteLineDictionary;
			_seDictionary = soundEffectSet.SoundEffectMap;
			_noteSeDictionary = soundEffectSet.NoteSeMap;
			_noteSeVolumeMap = soundEffectSet.NoteSeVolumeMap;
			_noteSeMuteMap = soundEffectSet.NoteSeMuteMap;
			_gekisouTraceSeId = soundEffectSet.GekisouTraceSeId;
			_gekisouTraceVolume = soundEffectSet.GekisouTraceVolume;
			_gekisouTraceMute = soundEffectSet.GekisouTraceMute;
			_characterVoiceSet = soundEffectSet.CharacterVoiceSet;
			_playNoteSeArrayCache = new bool[_noteSeCount = Enum.GetValues(typeof(LiveNoteSeType)).Length];
			_liveStartVoiceSoundId = liveDataContainer.ConfirmStartCharacterVoice?.VoiceSoundId ?? (-1L);
			_liveClearVoiceSoundId = liveDataContainer.ConfirmClearCharacterVoice?.SoundId ?? (-1L);
			_liveFullComboVoiceSoundId = liveDataContainer.ConfirmFullComboCharacterVoice?.SoundId ?? (-1L);
			_liveAllPerfectVoiceSoundId = liveDataContainer.ConfirmAllPerfectCharacterVoice?.SoundId ?? (-1L);
			IReadOnlyDictionary<LiveSeType, long> seDictionary = _seDictionary;
			SoundManager instance = SingletonBehaviour<SoundManager>.Instance;
			ValueEnumerable<FromEnumerable<long>, long> valueEnumerable = seDictionary.Values.AsValueEnumerable();
			ValueEnumerator<FromEnumerable<long>, long> enumerator = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable);
			using (FromEnumerable<long> fromEnumerable = valueEnumerable.Enumerator)
			{
				long current;
				while (fromEnumerable.TryGetNext(out current))
				{
					if (current >= 1L)
					{
						instance.Preload(current);
					}
				}
			}
			IEnumerable<long> values = _noteSeDictionary.Values;
			long num = _noteSeDictionary[LiveNoteSeType.Slide];
			long num2 = _noteSeDictionary[LiveNoteSeType.GekisouSlide];
			ValueEnumerable<FromEnumerable<long>, long> valueEnumerable2 = values.AsValueEnumerable();
			ValueEnumerator<FromEnumerable<long>, long> enumerator2 = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable2);
			using (FromEnumerable<long> fromEnumerable2 = valueEnumerable2.Enumerator)
			{
				long current2;
				while (fromEnumerable2.TryGetNext(out current2))
				{
					instance.Preload(current2, (current2 == num || current2 == num2) ? 1 : 2, current2 == num || current2 == num2);
				}
			}
			long gekisouTraceSeId = _gekisouTraceSeId;
			if (gekisouTraceSeId >= 1L)
			{
				instance.Preload(gekisouTraceSeId, 2);
			}
			ValueEnumerable<FromEnumerable<IMemberData>, IMemberData> valueEnumerable3 = liveDataContainer.MemberDataContainer.SelfMemberList.AsValueEnumerable();
			ValueEnumerator<FromEnumerable<IMemberData>, IMemberData> enumerator3 = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable3);
			using (FromEnumerable<IMemberData> fromEnumerable3 = valueEnumerable3.Enumerator)
			{
				IMemberData current3;
				while (fromEnumerable3.TryGetNext(out current3))
				{
					long characterID = current3.CharacterID;
					long liveSkillVoiceId = _characterVoiceSet.GetLiveSkillVoiceId(characterID);
					long gekisouTopVoiceId = _characterVoiceSet.GetGekisouTopVoiceId(characterID);
					IReadOnlyDictionary<GekisouMissionType, long> gekisouVoiceDictionary = _characterVoiceSet.GetGekisouVoiceDictionary(characterID);
					instance.Preload(liveSkillVoiceId);
					instance.Preload(gekisouTopVoiceId);
					ValueEnumerable<FromEnumerable<KeyValuePair<GekisouMissionType, long>>, KeyValuePair<GekisouMissionType, long>> valueEnumerable4 = gekisouVoiceDictionary.AsValueEnumerable();
					ValueEnumerator<FromEnumerable<KeyValuePair<GekisouMissionType, long>>, KeyValuePair<GekisouMissionType, long>> enumerator4 = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable4);
					using FromEnumerable<KeyValuePair<GekisouMissionType, long>> fromEnumerable4 = valueEnumerable4.Enumerator;
					KeyValuePair<GekisouMissionType, long> current4;
					while (fromEnumerable4.TryGetNext(out current4))
					{
						instance.Preload(current4.Value);
					}
				}
			}
			if (liveDataContainer.ComboCommonVoices != null)
			{
				ValueEnumerable<FromEnumerable<MasterLiveDialogueCommon>, MasterLiveDialogueCommon> valueEnumerable5 = liveDataContainer.ComboCommonVoices.AsValueEnumerable();
				ValueEnumerator<FromEnumerable<MasterLiveDialogueCommon>, MasterLiveDialogueCommon> enumerator5 = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable5);
				using FromEnumerable<MasterLiveDialogueCommon> fromEnumerable5 = valueEnumerable5.Enumerator;
				MasterLiveDialogueCommon current5;
				while (fromEnumerable5.TryGetNext(out current5))
				{
					instance.Preload(current5.ComboVoiceSoundID);
				}
			}
			if (liveDataContainer.ComboFixedVoices != null)
			{
				ValueEnumerable<FromEnumerable<MasterLiveDialogueFixedPair>, MasterLiveDialogueFixedPair> valueEnumerable6 = liveDataContainer.ComboFixedVoices.AsValueEnumerable();
				ValueEnumerator<FromEnumerable<MasterLiveDialogueFixedPair>, MasterLiveDialogueFixedPair> enumerator6 = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable6);
				using FromEnumerable<MasterLiveDialogueFixedPair> fromEnumerable6 = valueEnumerable6.Enumerator;
				MasterLiveDialogueFixedPair current6;
				while (fromEnumerable6.TryGetNext(out current6))
				{
					instance.Preload(current6.Character01ComboVoiceSoundID);
					instance.Preload(current6.Character02ComboVoiceSoundID);
				}
			}
			if (liveDataContainer.LiveSkillCommonVoices != null)
			{
				ValueEnumerable<FromEnumerable<MasterLiveDialogueCommon>, MasterLiveDialogueCommon> valueEnumerable7 = liveDataContainer.LiveSkillCommonVoices.AsValueEnumerable();
				ValueEnumerator<FromEnumerable<MasterLiveDialogueCommon>, MasterLiveDialogueCommon> enumerator7 = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable7);
				using FromEnumerable<MasterLiveDialogueCommon> fromEnumerable7 = valueEnumerable7.Enumerator;
				MasterLiveDialogueCommon current7;
				while (fromEnumerable7.TryGetNext(out current7))
				{
					instance.Preload(current7.ComboVoiceSoundID);
				}
			}
			if (liveDataContainer.LiveSkillFixedVoices == null)
			{
				return;
			}
			ValueEnumerable<FromEnumerable<MasterLiveDialogueFixedPair>, MasterLiveDialogueFixedPair> valueEnumerable8 = liveDataContainer.LiveSkillFixedVoices.AsValueEnumerable();
			ValueEnumerator<FromEnumerable<MasterLiveDialogueFixedPair>, MasterLiveDialogueFixedPair> enumerator8 = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable8);
			using FromEnumerable<MasterLiveDialogueFixedPair> fromEnumerable8 = valueEnumerable8.Enumerator;
			MasterLiveDialogueFixedPair current8;
			while (fromEnumerable8.TryGetNext(out current8))
			{
				instance.Preload(current8.Character01ComboVoiceSoundID);
				instance.Preload(current8.Character02ComboVoiceSoundID);
			}
		}

		public void PlayNoteSeFromLaneState(IReadOnlyLiveFrameResult frameResult, IReadOnlyLiveExecutorFrameResult execFrameResult, IReadOnlyGekisouFrameResult gekisouFrameResult)
		{
			ReadOnlySpan<LaneResultState> currentLaneResultStates = frameResult.PresentationFrameResult.CurrentLaneResultStates;
			int noteSeCount = _noteSeCount;
			_traceIsGekisouThisFrame = false;
			if (noteSeCount >= 1)
			{
				bool[] playNoteSeArrayCache = _playNoteSeArrayCache;
				long num = (uint)playNoteSeArrayCache.Length;
				int num2 = 0;
				long num3 = (uint)noteSeCount;
				while (true)
				{
					if (num == 0L)
					{
						throw new IndexOutOfRangeException();
					}
					playNoteSeArrayCache[num2] = false;
					if (num3 == 1L)
					{
						break;
					}
					num += -1L;
					num2++;
					num3 += -1L;
				}
			}
			ReadOnlySpan<int> currentFrameJudgementNoteIdList = execFrameResult.GetCurrentFrameJudgementNoteIdList();
			if (currentFrameJudgementNoteIdList.Length >= 1)
			{
				long num4 = 0L;
				while (true)
				{
					int noteId = currentFrameJudgementNoteIdList[(int)num4];
					INoteSimulateResult noteState = execFrameResult.GetNoteState(noteId);
					ILiveNoteParameter noteParameter = execFrameResult.GetNoteParameter(noteId);
					LiveNoteSeType tapSeType = GetTapSeType(noteState, noteParameter, gekisouFrameResult, execFrameResult);
					_playNoteSeArrayCache[(int)tapSeType] = true;
					if (tapSeType == LiveNoteSeType.Trace)
					{
						INote note = noteState.Note;
						IGekisouNoteParameter gekisouNoteParameter = gekisouFrameResult?.GetGekisouNoteParameter(note.Id);
						if (noteParameter.NoteExType == NoteExType.Groove || (gekisouNoteParameter != null && gekisouNoteParameter.IsGekisou))
						{
							_traceIsGekisouThisFrame = true;
						}
					}
					if (num4 + 1L == (uint)currentFrameJudgementNoteIdList.Length)
					{
						break;
					}
					num4++;
				}
			}
			if (currentLaneResultStates.Length >= 1)
			{
				long num5 = (uint)currentLaneResultStates.Length;
				int num6 = 0;
				while (true)
				{
					if (currentLaneResultStates[num6] == LaneResultState.InVain)
					{
						bool[] playNoteSeArrayCache2 = _playNoteSeArrayCache;
						if ((uint)playNoteSeArrayCache2.Length >> 1 << 1 == 0)
						{
							throw new IndexOutOfRangeException();
						}
						playNoteSeArrayCache2[1] = true;
					}
					if (num5 == 1L)
					{
						break;
					}
					num6++;
					num5 += -1L;
				}
			}
			int noteSeCount2 = _noteSeCount;
			if (noteSeCount2 < 1)
			{
				return;
			}
			long num7 = 0L;
			int num8 = 0;
			int num9 = 0;
			while (true)
			{
				bool[] playNoteSeArrayCache3 = _playNoteSeArrayCache;
				if ((uint)num7 >= (uint)playNoteSeArrayCache3.Length)
				{
					throw new IndexOutOfRangeException();
				}
				if (playNoteSeArrayCache3[num8])
				{
					int num10 = PlayNoteSe((LiveNoteSeType)num9);
					noteSeCount2 = _noteSeCount;
				}
				if (num7 + 1L >= noteSeCount2)
				{
					break;
				}
				num7++;
				num8++;
				num9++;
			}
		}

		public void UpdateLongLineSe(int currentTimeMs, IReadOnlyLiveFrameResult frameResult)
		{
			IReadOnlyLiveExecutorFrameResult executorFrameResult = frameResult.ExecutorFrameResult;
			IReadOnlyDictionary<int, INoteLine> noteLineDictionary = _noteLineDictionary;
			ReadOnlySpan<int> currentFrameUpdateLineIdList = executorFrameResult.GetCurrentFrameUpdateLineIdList();
			bool flag;
			if (currentFrameUpdateLineIdList.Length >= 1)
			{
				long num = 0L;
				flag = false;
				while (true)
				{
					int num2 = currentFrameUpdateLineIdList[(int)num];
					INoteLineState noteLineState = executorFrameResult.GetNoteLineState(num2);
					if (noteLineState.State == NoteLineSimulateState.Playing && noteLineState.Enabled)
					{
						INoteLine noteLine = noteLineDictionary[num2];
						if (noteLine.LineType == NoteLineType.Long)
						{
							int timeMs = noteLine.StartPosition.TimeMs;
							int timeMs2 = noteLine.EndPosition.TimeMs;
							flag = (timeMs <= currentTimeMs && timeMs2 > currentTimeMs) || flag;
						}
					}
					if (num + 1L == (uint)currentFrameUpdateLineIdList.Length)
					{
						break;
					}
					num++;
				}
			}
			else
			{
				flag = false;
			}
			IReadOnlyGekisouFrameResult gekisouFrameResult = frameResult.GekisouFrameResult;
			int num3 = ((gekisouFrameResult == null) ? 7 : ((gekisouFrameResult.CurrentPlayingGekisouRangeIndex >= 1) ? 14 : 7));
			bool longSePlaying = _longSePlaying;
			if ((longSePlaying & flag) && _currentLongSeType != (LiveNoteSeType)num3)
			{
				StopSe(_longSeUniqueSoundId);
				int longSeUniqueSoundId = PlayNoteSe((LiveNoteSeType)num3, loop: true);
				_currentLongSeType = (LiveNoteSeType)num3;
				_longSeUniqueSoundId = longSeUniqueSoundId;
			}
			else if (!longSePlaying || flag)
			{
				if (((flag ? 1 : 0) & ~(longSePlaying ? 1 : 0)) != 0)
				{
					_currentLongSeType = (LiveNoteSeType)num3;
					int longSeUniqueSoundId = PlayNoteSe((LiveNoteSeType)num3, loop: true);
					_longSePlaying = true;
					_longSeUniqueSoundId = longSeUniqueSoundId;
				}
			}
			else
			{
				StopSe(_longSeUniqueSoundId);
				_longSePlaying = false;
				_currentLongSeType = LiveNoteSeType.None;
			}
		}

		public void StopLongLineSe()
		{
			if (_longSePlaying)
			{
				StopSe(_longSeUniqueSoundId);
				_longSePlaying = false;
				_currentLongSeType = LiveNoteSeType.None;
			}
		}

		public bool IsCurrentMusicPlayback(uint playbackId)
		{
			ISoundInfo sound = SingletonBehaviour<SoundManager>.Instance.GetSound(_currentMusicUniqueSoundId);
			if (sound == null)
			{
				return false;
			}
			ISoundSource source = sound.Source;
			if (source == null)
			{
				return false;
			}
			return source.Playback.id == playbackId;
		}

		public void PauseMusic()
		{
			_currentMusicSoundInfo.Pause();
		}

		public void ResumeMusic()
		{
			_currentMusicSoundInfo.Resume();
		}

		public void Shutdown()
		{
			StopMusic();
			IReadOnlyDictionary<LiveSeType, long> seDictionary = _seDictionary;
			if (seDictionary != null)
			{
				ValueEnumerable<FromEnumerable<long>, long> valueEnumerable = seDictionary.Values.AsValueEnumerable();
				ValueEnumerator<FromEnumerable<long>, long> enumerator = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable);
				using FromEnumerable<long> fromEnumerable = valueEnumerable.Enumerator;
				long current;
				while (fromEnumerable.TryGetNext(out current))
				{
					SingletonBehaviour<SoundManager>.Instance.ClearSounds(current);
				}
			}
			IReadOnlyDictionary<LiveNoteSeType, long> noteSeDictionary = _noteSeDictionary;
			if (noteSeDictionary != null)
			{
				ValueEnumerable<FromEnumerable<long>, long> valueEnumerable2 = noteSeDictionary.Values.AsValueEnumerable();
				ValueEnumerator<FromEnumerable<long>, long> enumerator2 = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable2);
				using FromEnumerable<long> fromEnumerable2 = valueEnumerable2.Enumerator;
				long current2;
				while (fromEnumerable2.TryGetNext(out current2))
				{
					SingletonBehaviour<SoundManager>.Instance.ClearSounds(current2);
				}
			}
			if (_gekisouTraceSeId >= 1L)
			{
				SingletonBehaviour<SoundManager>.Instance.ClearSounds(_gekisouTraceSeId);
			}
			IReadOnlyLiveCharacterVoiceSet characterVoiceSet = _characterVoiceSet;
			if (characterVoiceSet == null)
			{
				return;
			}
			ValueEnumerable<FromEnumerable<long>, long> valueEnumerable3 = characterVoiceSet.ChacheCharacterIds.AsValueEnumerable();
			ValueEnumerator<FromEnumerable<long>, long> enumerator3 = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable3);
			using FromEnumerable<long> fromEnumerable3 = valueEnumerable3.Enumerator;
			long current3;
			while (fromEnumerable3.TryGetNext(out current3))
			{
				long liveSkillVoiceId = _characterVoiceSet.GetLiveSkillVoiceId(current3);
				long gekisouTopVoiceId = _characterVoiceSet.GetGekisouTopVoiceId(current3);
				SingletonBehaviour<SoundManager>.Instance.ClearSounds(liveSkillVoiceId);
				SingletonBehaviour<SoundManager>.Instance.ClearSounds(gekisouTopVoiceId);
			}
		}

		public void PlayMusic(long musicMasterSoundId, float startTimeSec = 0f, float playbackSpeed = -1f, float volume = 1f)
		{
			_loggedMusicSourceNull = false;
			_loggedMusicSoundInfoNull = false;
			_musicLength = -1L;
			_currentMusicUniqueSoundId = SingletonBehaviour<SoundManager>.Instance.Play(musicMasterSoundId, isAutoCrossFade: false, 0.3f, startTimeSec, playbackSpeed, null, loop: false, forceFadeIn: false, volume);
			ISoundInfo sound = SingletonBehaviour<SoundManager>.Instance.GetSound(_currentMusicUniqueSoundId);
			if (sound == null)
			{
				string[] array = new string[6]
				{
					$"[PlayMusic] soundInfo is null. musicMasterSoundId={musicMasterSoundId}",
					null,
					null,
					null,
					null,
					null
				};
				string text = $", uniqueSoundId={_currentMusicUniqueSoundId}";
				if ((uint)array.Length >> 1 << 1 == 0)
				{
					throw new IndexOutOfRangeException();
				}
				array[1] = text;
				array[2] = ", ";
				string text2 = BuildMusicCueSheetStateLog(musicMasterSoundId);
				if ((uint)array.Length >> 2 << 2 == 0)
				{
					throw new IndexOutOfRangeException();
				}
				array[3] = text2;
				array[4] = $", isBgmPlayingBySameId={SingletonBehaviour<SoundManager>.Instance.IsBgmPlayingByMasterSoundId(musicMasterSoundId)}";
				array[5] = $", hasCurrentBgm={SingletonBehaviour<SoundManager>.Instance.GetCurrentBgmSound() != null}";
				LiveLog.LogError(string.Concat(array), LiveCategory.Sound, throwException: false);
			}
			_currentMusicSoundInfo = sound;
			MusicSyncTimeProvider musicSyncTimeProvider = _musicSyncTimeProvider;
			_isPlayingMusic = true;
			musicSyncTimeProvider.SetSoundInfo(sound);
		}

		public void PlayMusic(string filePath, float startTimeSec = 0f, float playbackSpeed = -1f)
		{
			_loggedMusicSourceNull = false;
			_loggedMusicSoundInfoNull = false;
			_musicLength = -1L;
			_currentMusicUniqueSoundId = SingletonBehaviour<SoundManager>.Instance.PlayBgmFromRawData(filePath, isAutoCrossFade: false, 0.3f, startTimeSec, audioSyncedTimerEnabled: true, null, playbackSpeed);
			ISoundInfo sound = SingletonBehaviour<SoundManager>.Instance.GetSound(_currentMusicUniqueSoundId);
			if (sound == null)
			{
				LiveLog.LogError("[PlayMusic] soundInfo is null. filePath=" + filePath + $", uniqueSoundId={_currentMusicUniqueSoundId}", LiveCategory.Sound, throwException: false);
			}
			_currentMusicSoundInfo = sound;
			MusicSyncTimeProvider musicSyncTimeProvider = _musicSyncTimeProvider;
			_isPlayingMusic = true;
			musicSyncTimeProvider.SetSoundInfo(sound);
		}

		private static string BuildMusicCueSheetStateLog(long musicMasterSoundId)
		{
			MasterSound sound = SingletonBase<Common.Master.MasterLoader>.Instance.GetSound(musicMasterSoundId);
			if (sound != null)
			{
				MasterSoundCueSheet soundCueSheet = SingletonBase<Common.Master.MasterLoader>.Instance.GetSoundCueSheet(sound.SoundCueSheetID);
				if (soundCueSheet != null)
				{
					return string.Format("cueSheet={0}, acbLoaded={1}", soundCueSheet.CueSheetName, SingletonBehaviour<SoundManager>.Instance.GetLoadedAcb(soundCueSheet.CueSheetName) != null);
				}
				return $"cueSheet=(MasterSoundCueSheet なし id={sound.SoundCueSheetID}), acbLoaded=n/a";
			}
			return "cueSheet=(MasterSound なし), acbLoaded=n/a";
		}

		public void StopMusic()
		{
			SingletonBehaviour<SoundManager>.Instance.Stop(_currentMusicUniqueSoundId);
			_isPlayingMusic = false;
		}

		public long GetMusicLength()
		{
			ISoundInfo currentMusicSoundInfo = _currentMusicSoundInfo;
			long num;
			if (currentMusicSoundInfo != null)
			{
				if (currentMusicSoundInfo.Source != null)
				{
					num = _musicLength;
					if (num + 1L == 0L)
					{
						num = (_musicLength = _currentMusicSoundInfo.Source.GetSourceLength());
					}
				}
				else if (!_loggedMusicSourceNull)
				{
					_loggedMusicSourceNull = true;
					num = _musicLength;
				}
				else
				{
					num = _musicLength;
				}
			}
			else if (_loggedMusicSoundInfoNull)
			{
				num = _musicLength;
			}
			else
			{
				_loggedMusicSoundInfoNull = true;
				num = _musicLength;
			}
			return num;
		}

		public void PlayCharacterGekisouTopVoice(long characterId)
		{
			long gekisouTopVoiceId = _characterVoiceSet.GetGekisouTopVoiceId(characterId);
			if (gekisouTopVoiceId >= 1L)
			{
				SingletonBehaviour<SoundManager>.Instance.Play(gekisouTopVoiceId);
			}
		}

		public void PlayGekisouVoiceSound(long characterId, GekisouMissionType missionType)
		{
			long num = _characterVoiceSet.GetGekisouVoiceDictionary(characterId)[missionType];
			if (num >= 1L)
			{
				SingletonBehaviour<SoundManager>.Instance.Play(num);
			}
		}

		public void PlayStartCheer()
		{
			if (_seDictionary.TryGetValue(LiveSeType.StartCheers, out var value))
			{
				_startCheerUniqueSoundId = SingletonBehaviour<SoundManager>.Instance.Play(value);
			}
		}

		public void StopStartCheer(float fadeDuration = 1f)
		{
			if ((uint)_startCheerUniqueSoundId >> 31 << 31 == 0)
			{
				SingletonBehaviour<SoundManager>.Instance.Stop(_startCheerUniqueSoundId, fadeDuration > 0f, fadeDuration);
				_startCheerUniqueSoundId = -1;
			}
		}

		public void PlayFinishCheer()
		{
			if (_seDictionary.TryGetValue(LiveSeType.FinishCheers, out var value))
			{
				_finishCheerUniqueSoundId = SingletonBehaviour<SoundManager>.Instance.Play(value);
			}
		}

		public void StopFinishCheer(float fadeDuration = 1f)
		{
			if ((uint)_finishCheerUniqueSoundId >> 31 << 31 == 0)
			{
				SingletonBehaviour<SoundManager>.Instance.Stop(_finishCheerUniqueSoundId, fadeDuration > 0f, fadeDuration);
				_finishCheerUniqueSoundId = -1;
			}
		}

		public void ClearCheerCache()
		{
			if (_seDictionary.TryGetValue(LiveSeType.StartCheers, out var value))
			{
				SingletonBehaviour<SoundManager>.Instance.ClearSounds(value);
			}
			if (_seDictionary.TryGetValue(LiveSeType.FinishCheers, out var value2))
			{
				SingletonBehaviour<SoundManager>.Instance.ClearSounds(value2);
			}
			_startCheerUniqueSoundId = -1;
			_finishCheerUniqueSoundId = -1;
		}

		public void PauseStartCheer()
		{
			if ((uint)_startCheerUniqueSoundId >> 31 << 31 == 0 && SingletonBehaviour<SoundManager>.Instance.TryGetSound(_startCheerUniqueSoundId, out var soundInfo))
			{
				soundInfo.Pause();
			}
		}

		public void ResumeStartCheer()
		{
			if ((uint)_startCheerUniqueSoundId >> 31 << 31 == 0 && SingletonBehaviour<SoundManager>.Instance.TryGetSound(_startCheerUniqueSoundId, out var soundInfo))
			{
				soundInfo.Resume();
			}
		}

		public void PauseFinishCheer()
		{
			if ((uint)_finishCheerUniqueSoundId >> 31 << 31 == 0 && SingletonBehaviour<SoundManager>.Instance.TryGetSound(_finishCheerUniqueSoundId, out var soundInfo))
			{
				soundInfo.Pause();
			}
		}

		public void ResumeFinishCheer()
		{
			if ((uint)_finishCheerUniqueSoundId >> 31 << 31 == 0 && SingletonBehaviour<SoundManager>.Instance.TryGetSound(_finishCheerUniqueSoundId, out var soundInfo))
			{
				soundInfo.Resume();
			}
		}

		public int PlaySe(LiveSeType seType)
		{
			if (seType != LiveSeType.None)
			{
				if (!_seDictionary.TryGetValue(seType, out var value))
				{
					return -1;
				}
				if (value < 1L)
				{
					return -1;
				}
				return SingletonBehaviour<SoundManager>.Instance.Play(value);
			}
			return -1;
		}

		public int PlayNoteSe(LiveNoteSeType noteSeType, bool loop = false)
		{
			if (noteSeType != LiveNoteSeType.None)
			{
				if (noteSeType == LiveNoteSeType.Trace && _traceIsGekisouThisFrame)
				{
					if (_gekisouTraceMute)
					{
						return -1;
					}
					long gekisouTraceSeId = _gekisouTraceSeId;
					if (gekisouTraceSeId <= 0L)
					{
						gekisouTraceSeId = _noteSeDictionary.GetValueOrDefault(LiveNoteSeType.Trace, -1L);
						if (gekisouTraceSeId >= 1L)
						{
							return SingletonBehaviour<SoundManager>.Instance.Play(gekisouTraceSeId, isAutoCrossFade: false, 0.3f, 0f, -1f, null, loop, forceFadeIn: false, _gekisouTraceVolume);
						}
						return -1;
					}
					return SingletonBehaviour<SoundManager>.Instance.Play(gekisouTraceSeId, isAutoCrossFade: false, 0.3f, 0f, -1f, null, loop, forceFadeIn: false, _gekisouTraceVolume);
				}
				if (_noteSeMuteMap.TryGetValue(noteSeType, out var value) && value)
				{
					return -1;
				}
				bool flag = _noteSeVolumeMap.TryGetValue(noteSeType, out var value2);
				if (!_noteSeDictionary.TryGetValue(noteSeType, out var value3))
				{
					return -1;
				}
				return SingletonBehaviour<SoundManager>.Instance.Play(value3, isAutoCrossFade: false, 0.3f, 0f, -1f, null, loop, forceFadeIn: false, (!flag) ? 1f : value2);
			}
			return -1;
		}

		public int PlayVoiceSound(long voiceId)
		{
			return SingletonBehaviour<SoundManager>.Instance.Play(voiceId);
		}

		public void PauseVoice(int uniqueSoundId)
		{
			if (SingletonBehaviour<SoundManager>.Instance.TryGetSound(uniqueSoundId, out var soundInfo))
			{
				soundInfo.Pause();
			}
		}

		public void ResumeVoice(int uniqueSoundId)
		{
			if (SingletonBehaviour<SoundManager>.Instance.TryGetSound(uniqueSoundId, out var soundInfo))
			{
				soundInfo.Resume();
			}
		}

		public void StopVoice(int uniqueSoundId, bool fadeOut = false, float duration = 0.1f)
		{
			SingletonBehaviour<SoundManager>.Instance.Stop(uniqueSoundId, fadeOut, duration);
		}

		public bool IsVoicePlaying(int uniqueSoundId)
		{
			if (uniqueSoundId != 0)
			{
				if (!SingletonBehaviour<SoundManager>.Instance.TryGetSound(uniqueSoundId, out var soundInfo))
				{
					return false;
				}
				return !soundInfo.IsPlayFinished();
			}
			return false;
		}

		public void PlayLiveStartVoice()
		{
			SingletonBehaviour<SoundManager>.Instance.Play(_liveStartVoiceSoundId);
		}

		public void PlayLiveClearVoice()
		{
			SingletonBehaviour<SoundManager>.Instance.Play(_liveClearVoiceSoundId);
		}

		public void PlayLiveFullComboVoice()
		{
			SingletonBehaviour<SoundManager>.Instance.Play(_liveFullComboVoiceSoundId);
		}

		public void PlayLiveAllPerfectVoice()
		{
			SingletonBehaviour<SoundManager>.Instance.Play(_liveAllPerfectVoiceSoundId);
		}

		private void StopSe(int uniqueSoundId)
		{
			SingletonBehaviour<SoundManager>.Instance.Stop(uniqueSoundId);
		}

		private bool IsEnableSeJudgement(NoteSimulateJudgement judgement)
		{
			if ((uint)judgement < 8u)
			{
				return ((120u >> (int)judgement) & 1) != 0;
			}
			throw new ArgumentOutOfRangeException("judgement", judgement, null);
		}

		private LiveNoteSeType GetJudgementSeType(INoteSimulateResult noteSimulateResult)
		{
			INoteSimulateJudgementResult judgementResult = noteSimulateResult.JudgementResult;
			NoteSimulateJudgement judgement = judgementResult.Judgement;
			if ((uint)(judgement + -3) < 4u)
			{
				return (judgement + -3 == NoteSimulateJudgement.Wait) ? LiveNoteSeType.Good : ((judgement + -3 == NoteSimulateJudgement.Miss) ? LiveNoteSeType.Great : ((judgement + -3 != NoteSimulateJudgement.Bad) ? LiveNoteSeType.Just : LiveNoteSeType.Perfect));
			}
			Debug.LogError(string.Format("SEを取得しようとしないで{0}で判定してください。{1}", "IsEnableSeJudgement", judgementResult.Judgement));
			return LiveNoteSeType.None;
		}

		private LiveNoteSeType GetTapSeType(INoteSimulateResult noteSimulateResult, ILiveNoteParameter noteParameter, IReadOnlyGekisouFrameResult gekisouFrameResult, IReadOnlyLiveExecutorFrameResult liveExecutorFrameResult)
		{
			_003C_003Ec__DisplayClass72_0 obj = default;
			bool flag;
			if (IsEnableSeJudgement(noteSimulateResult.JudgementResult.Judgement))
			{
				INote note = noteSimulateResult.Note;
				IGekisouNoteParameter gekisouNoteParameter = gekisouFrameResult?.GetGekisouNoteParameter(note.Id);
				NoteExType noteExType = noteParameter.NoteExType;
				_003C_003Ec__DisplayClass72_0 referenceHolder = default;
				ref _003C_003Ec__DisplayClass72_0 reference = ref referenceHolder;
				if (noteExType == NoteExType.Groove)
				{
					flag = (noteExType & NoteExType.Groove) != 0;
					reference = ref obj;
				}
				else if (gekisouNoteParameter != null)
				{
					flag = gekisouNoteParameter.IsGekisou;
					reference = ref obj;
				}
				else
				{
					flag = false;
					reference = ref obj;
				}
				reference = new _003C_003Ec__DisplayClass72_0
				{
					isSpecialSe = flag
				};
				NoteOperateType noteOperateType = note.NoteOperateType;
				if (noteOperateType > NoteOperateType.SlideEnd)
				{
					if ((uint)noteOperateType > 63u)
					{
						if ((uint)(noteOperateType + -104) < 2u)
						{
							return LiveNoteSeType.Trace;
						}
						if (noteOperateType != NoteOperateType.GuideBeginFlick)
						{
							if (noteOperateType == NoteOperateType.GuideBeginNormal)
							{
								goto IL_038a;
							}
							return LiveNoteSeType.None;
						}
					}
					else if ((uint)(noteOperateType + -43) <= 4294967292u)
					{
						if ((~(((uint)noteOperateType >> 2) & 0xF) & 0xF) << 2 == 0)
						{
							return LiveNoteSeType.Trace;
						}
						return LiveNoteSeType.None;
					}
					return _003CGetTapSeType_003Eg__GetFlickSeType_007C72_0(note, ref obj);
				}
				if (noteOperateType <= NoteOperateType.SlideBegin)
				{
					if (noteOperateType != NoteOperateType.Normal && noteOperateType != NoteOperateType.SlideBegin)
					{
						return LiveNoteSeType.None;
					}
				}
				else
				{
					switch (noteOperateType)
					{
					default:
						return LiveNoteSeType.None;
					case NoteOperateType.SlideEnd:
						break;
					case NoteOperateType.SlideConnection:
						return LiveNoteSeType.SlideConnect;
					}
				}
			}
			else
			{
				return LiveNoteSeType.None;
			}
			IL_038a:
			if (flag)
			{
				if (noteSimulateResult.JudgementResult.Judgement == NoteSimulateJudgement.Just)
				{
					return GetJudgementSeType(noteSimulateResult);
				}
				return LiveNoteSeType.GekisouTap;
			}
			return GetJudgementSeType(noteSimulateResult);
		}

		[CompilerGenerated]
		private static LiveNoteSeType _003CGetTapSeType_003Eg__GetFlickSeType_007C72_0(INote note, ref _003C_003Ec__DisplayClass72_0 P_1)
		{
			NoteDirection direction = note.Direction;
			_003C_003Ec__DisplayClass72_0 obj = P_1;
			return (!obj.isSpecialSe) ? ((direction != NoteDirection.Normal) ? LiveNoteSeType.FlickDirection : LiveNoteSeType.Flick) : ((direction != NoteDirection.Normal) ? LiveNoteSeType.GekisouFlickDirection : LiveNoteSeType.GekisouFlick);
		}
	}
}
