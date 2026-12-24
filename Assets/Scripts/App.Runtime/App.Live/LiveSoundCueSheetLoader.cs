using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using App.LiveLogic;
using App.Master;
using Common.Master;
using Cysharp.Threading.Tasks;
using Fwk.Generic;
using Fwk.Sound;
using UnityEngine;
using ZLinq;
using ZLinq.Linq;

namespace App.Live
{
	public sealed class LiveSoundCueSheetLoader : IDisposable
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		internal struct _003C_003Ec__DisplayClass7_0
		{
			public List<long> voiceSoundIds;

			public bool warnMasterIssues;
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		internal struct _003C_003Ec__DisplayClass8_0
		{
			public List<long> cueSheetIds;

			public Common.Master.MasterLoader ml;

			public bool warnMasterIssues;
		}

		private readonly SoundManager _soundManager;

		private readonly List<long> _cueSheetIds = new List<long>(8);

		private readonly List<string> _splitCueSheetNames = new List<string>(1);

		public LiveSoundCueSheetLoader(SoundManager soundManager)
		{
			_soundManager = soundManager;
		}

		public async UniTask LoadAsync(IReadOnlyLiveBootData bootData, ILiveDataContainer dataContainer, CancellationToken token)
		{
			long musicMasterSoundId = bootData.Music.UseMusic.MusicMasterSoundId;
			long musicSoundId = musicMasterSoundId;
			UniTask uniTask;
			if (musicMasterSoundId > 0L)
			{
				uniTask = LoadSplitCueSheetFromSoundIdAsync(musicMasterSoundId, token);
			}
			else
			{
				_ = UniTask.CompletedTask;
				_ = UniTask.CompletedTask;
				uniTask = UniTask.CompletedTask;
			}
			List<long> failedCueSheetIds = new List<long>();
			UniTask uniTask2 = LoadSeAndVoiceCueSheetsAsync(bootData, dataContainer, failedCueSheetIds, token);
			UniTask[] array = new UniTask[2]
			{
				uniTask,
				default
			};
			if ((uint)array.Length >> 1 << 1 == 0)
			{
				throw new IndexOutOfRangeException();
			}
			array[1] = uniTask2;
			await UniTask.WhenAll(array);
			VerifyCueSheetsLoaded(musicSoundId, failedCueSheetIds);
		}

		private void VerifyCueSheetsLoaded(long musicSoundId, IReadOnlyList<long> failedCueSheetIds)
		{
			string text;
			int num;
			if (musicSoundId >= 1L)
			{
				text = ResolveCueSheetName(musicSoundId);
				if (text == null)
				{
					text = null;
				}
				else if (_soundManager.GetLoadedAcb(text) == null)
				{
					num = 0;
					goto IL_00d9;
				}
			}
			else
			{
				text = null;
			}
			if (failedCueSheetIds.Count == 0)
			{
				return;
			}
			num = 1;
			IL_00d9:
			throw new Exception($"[{typeof(LiveSoundCueSheetLoader)}] キューシートのロードに失敗しました。" + ((num == 0) ? $" 楽曲: {text} (soundId: {musicSoundId})" : string.Empty) + ((failedCueSheetIds.Count <= 0) ? string.Empty : (" SE / ボイス: " + FormatCueSheetNames(failedCueSheetIds))));
		}

		private async UniTask LoadSeAndVoiceCueSheetsAsync(IReadOnlyLiveBootData bootData, ILiveDataContainer dataContainer, List<long> failedCueSheetIds, CancellationToken token)
		{
			List<long> list = CollectSeAndVoiceCueSheetIds(bootData, dataContainer, warnMasterIssues: true);
			List<UniTask> list2 = new List<UniTask>(list.Count);
			foreach (long item in list)
			{
				list2.Add(LoadCueSheetAsync(item, failedCueSheetIds, token));
			}
			await UniTask.WhenAll(list2);
			if (failedCueSheetIds.Count >= 1)
			{
				UnityEngine.Debug.LogWarning($"[{typeof(LiveSoundCueSheetLoader)}]SE・ボイス用キューシートのロードに失敗: {FormatCueSheetNames(failedCueSheetIds)}");
			}
		}

		private static List<long> CollectSeAndVoiceCueSheetIds(IReadOnlyLiveBootData bootData, ILiveDataContainer dataContainer, bool warnMasterIssues)
		{
			IReadOnlyList<IMemberData> selfMemberList = dataContainer.MemberDataContainer.SelfMemberList;
			List<long> list = new List<long>(selfMemberList.Count);
			ValueEnumerable<FromEnumerable<IMemberData>, IMemberData> valueEnumerable = selfMemberList.AsValueEnumerable();
			ValueEnumerator<FromEnumerable<IMemberData>, IMemberData> enumerator = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable);
			using (FromEnumerable<IMemberData> fromEnumerable = valueEnumerable.Enumerator)
			{
				IMemberData current;
				while (fromEnumerable.TryGetNext(out current))
				{
					list.Add(dataContainer.LiveCharacterDictionary[current.CharacterID].LiveVoiceCueSheetID);
				}
			}
			List<long> voiceSoundIds = new List<long>(4);
			MasterLiveStartCharacterVoice confirmStartCharacterVoice = dataContainer.ConfirmStartCharacterVoice;
			long? num;
			if (confirmStartCharacterVoice != null)
			{
				long voiceSoundId = confirmStartCharacterVoice.VoiceSoundId;
				num = null;
				num = voiceSoundId;
			}
			else
			{
				num = null;
			}
			_003C_003Ec__DisplayClass7_0 obj = new _003C_003Ec__DisplayClass7_0
			{
				voiceSoundIds = voiceSoundIds,
				warnMasterIssues = warnMasterIssues
			};
			_003CCollectSeAndVoiceCueSheetIds_003Eg__AddVoiceSoundId_007C7_0(num, "開始ボイス", ref obj);
			MasterCharacterVoice confirmClearCharacterVoice = dataContainer.ConfirmClearCharacterVoice;
			long? num2;
			if (confirmClearCharacterVoice != null)
			{
				long soundId = confirmClearCharacterVoice.SoundId;
				num2 = null;
				num2 = soundId;
			}
			else
			{
				num2 = null;
			}
			_003CCollectSeAndVoiceCueSheetIds_003Eg__AddVoiceSoundId_007C7_0(num2, "クリアボイス", ref obj);
			MasterCharacterVoice confirmFullComboCharacterVoice = dataContainer.ConfirmFullComboCharacterVoice;
			long? num3;
			if (confirmFullComboCharacterVoice != null)
			{
				long soundId2 = confirmFullComboCharacterVoice.SoundId;
				num3 = null;
				num3 = soundId2;
			}
			else
			{
				num3 = null;
			}
			_003CCollectSeAndVoiceCueSheetIds_003Eg__AddVoiceSoundId_007C7_0(num3, "フルコンボボイス", ref obj);
			MasterCharacterVoice confirmAllPerfectCharacterVoice = dataContainer.ConfirmAllPerfectCharacterVoice;
			long? num4;
			if (confirmAllPerfectCharacterVoice != null)
			{
				long soundId3 = confirmAllPerfectCharacterVoice.SoundId;
				num4 = null;
				num4 = soundId3;
			}
			else
			{
				num4 = null;
			}
			_003CCollectSeAndVoiceCueSheetIds_003Eg__AddVoiceSoundId_007C7_0(num4, "オールパーフェクトボイス", ref obj);
			return CollectSeAndVoiceCueSheetIds(bootData.Sound.SoundEffectSet, list, obj.voiceSoundIds, obj.warnMasterIssues);
		}

		internal static List<long> CollectSeAndVoiceCueSheetIds(IReadOnlyLiveSoundEffectSet soundEffectSet, IReadOnlyList<long> memberVoiceCueSheetIds, IReadOnlyList<long> voiceSoundIds, bool warnMasterIssues)
		{
			_003C_003Ec__DisplayClass8_0 obj = new _003C_003Ec__DisplayClass8_0
			{
				warnMasterIssues = warnMasterIssues,
				ml = SingletonBase<Common.Master.MasterLoader>.Instance,
				cueSheetIds = new List<long>(16)
			};
			_003CCollectSeAndVoiceCueSheetIds_003Eg__AddCueSheetId_007C8_0(101L, ref obj);
			foreach (long value in soundEffectSet.NoteSeMap.Values)
			{
				_003CCollectSeAndVoiceCueSheetIds_003Eg__AddCueSheetIdFromSoundId_007C8_1(value, ref obj);
			}
			if (soundEffectSet.GekisouTraceSeId >= 1L)
			{
				_003CCollectSeAndVoiceCueSheetIds_003Eg__AddCueSheetIdFromSoundId_007C8_1(soundEffectSet.GekisouTraceSeId, ref obj);
			}
			foreach (long memberVoiceCueSheetId in memberVoiceCueSheetIds)
			{
				_003CCollectSeAndVoiceCueSheetIds_003Eg__AddCueSheetId_007C8_0(memberVoiceCueSheetId, ref obj);
			}
			_003CCollectSeAndVoiceCueSheetIds_003Eg__AddCueSheetId_007C8_0(210L, ref obj);
			foreach (long voiceSoundId in voiceSoundIds)
			{
				_003CCollectSeAndVoiceCueSheetIds_003Eg__AddCueSheetIdFromSoundId_007C8_1(voiceSoundId, ref obj);
			}
			return obj.cueSheetIds;
		}

		public static List<string> GetSeAndVoiceCueSheetAddresses(IReadOnlyLiveBootData bootData, ILiveDataContainer dataContainer)
		{
			Common.Master.MasterLoader instance = SingletonBase<Common.Master.MasterLoader>.Instance;
			List<long> list = CollectSeAndVoiceCueSheetIds(bootData, dataContainer, warnMasterIssues: false);
			List<string> list2 = new List<string>(list.Count);
			foreach (long item in list)
			{
				MasterSoundCueSheet soundCueSheet = instance.GetSoundCueSheet(item);
				if (soundCueSheet != null)
				{
					list2.Add(SoundAssetHelper.GetAcbAddressablePath(soundCueSheet.CueSheetName));
				}
			}
			return list2;
		}

		private static string FormatCueSheetNames(IReadOnlyList<long> cueSheetIds)
		{
			Common.Master.MasterLoader instance = SingletonBase<Common.Master.MasterLoader>.Instance;
			List<string> list = new List<string>(cueSheetIds.Count);
			foreach (long cueSheetId in cueSheetIds)
			{
				string text = instance.GetSoundCueSheet(cueSheetId)?.CueSheetName;
				list.Add(string.Format("{0}({1})", (text != null) ? text : "(unknown)", cueSheetId));
			}
			return string.Join(", ", list);
		}

		public void Dispose()
		{
			_soundManager.UnloadCueSheets(_cueSheetIds);
			using (List<long>.Enumerator enumerator = _cueSheetIds.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
				}
			}
			foreach (string splitCueSheetName in _splitCueSheetNames)
			{
				_soundManager.UnloadCueSheet(splitCueSheetName);
			}
			_cueSheetIds.Clear();
			_splitCueSheetNames.Clear();
		}

		public async UniTask LoadSplitCueSheetFromSoundIdAsync(long masterSoundId, CancellationToken token)
		{
			long masterCueSheetId = ResolveCueSheetId(masterSoundId);
			string cueSheetName = ResolveCueSheetName(masterSoundId);
			if (await _soundManager.TryLoadSplitCueSheetAsync(masterCueSheetId, token))
			{
				_splitCueSheetNames.Add(cueSheetName);
			}
		}

		public static string GetCueSheetAddressFromSoundId(long masterSoundId)
		{
			return SoundAssetHelper.GetAcbAddressablePath(ResolveCueSheetName(masterSoundId));
		}

		private static string ResolveCueSheetName(long masterSoundId)
		{
			long num = ResolveCueSheetId(masterSoundId);
			MasterSoundCueSheet soundCueSheet = SingletonBase<Common.Master.MasterLoader>.Instance.GetSoundCueSheet(num);
			if (soundCueSheet != null)
			{
				return soundCueSheet.CueSheetName;
			}
			throw new Exception($"[{typeof(LiveSoundCueSheetLoader)}] cueSheetId: {num} is not found.");
		}

		private static long ResolveCueSheetId(long masterSoundId)
		{
			MasterSound sound = SingletonBase<Common.Master.MasterLoader>.Instance.GetSound(masterSoundId);
			if (sound != null)
			{
				return sound.SoundCueSheetID;
			}
			throw new Exception($"[{typeof(LiveSoundCueSheetLoader)}] soundId: {masterSoundId} is not found.");
		}

		private async UniTask LoadCueSheetAsync(long cueSheetId, List<long> failedCueSheetIds, CancellationToken token)
		{
			if (SingletonBase<Common.Master.MasterLoader>.Instance.GetSoundCueSheet(cueSheetId) == null)
			{
				failedCueSheetIds.Add(cueSheetId);
			}
			else if (await _soundManager.TryLoadCueSheetAsync(cueSheetId, token))
			{
				_cueSheetIds.Add(cueSheetId);
			}
			else
			{
				failedCueSheetIds.Add(cueSheetId);
			}
		}

		[CompilerGenerated]
		private static void _003CCollectSeAndVoiceCueSheetIds_003Eg__AddVoiceSoundId_007C7_0(long? soundId, string label, ref _003C_003Ec__DisplayClass7_0 P_2)
		{
			if (soundId.HasValue)
			{
				P_2.voiceSoundIds.Add(((long?)soundId).Value);
			}
			else if (P_2.warnMasterIssues)
			{
				UnityEngine.Debug.LogWarning(label + "が未設定です");
			}
		}

		[CompilerGenerated]
		private static void _003CCollectSeAndVoiceCueSheetIds_003Eg__AddCueSheetId_007C8_0(long cueSheetId, ref _003C_003Ec__DisplayClass8_0 P_1)
		{
			if (!P_1.cueSheetIds.Contains(cueSheetId))
			{
				P_1.cueSheetIds.Add(cueSheetId);
			}
		}

		[CompilerGenerated]
		private static void _003CCollectSeAndVoiceCueSheetIds_003Eg__AddCueSheetIdFromSoundId_007C8_1(long soundId, ref _003C_003Ec__DisplayClass8_0 P_1)
		{
			MasterSound sound = P_1.ml.GetSound(soundId);
			if (sound != null)
			{
				_003CCollectSeAndVoiceCueSheetIds_003Eg__AddCueSheetId_007C8_0(sound.SoundCueSheetID, ref P_1);
			}
			else if (P_1.warnMasterIssues)
			{
				UnityEngine.Debug.LogWarning($"[{typeof(LiveSoundCueSheetLoader)}] soundId: {soundId} がマスタにありません");
			}
		}
	}
}
