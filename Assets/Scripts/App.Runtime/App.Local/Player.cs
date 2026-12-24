using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using App.CardParameter;
using App.Live;
using App.LiveBase;
using App.LiveLogic.Skill;
using App.LiveMusic;
using App.Master;
using App.Network;
using App.Options;
using App.UI;
using App.Utility;
using Cpp2CS;
using Cpp2CS.Layouts;
using Cysharp.Text;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Fwk.Config;
using Fwk.GameLoop;
using Fwk.Generic;
using Fwk.Localization;
using JetBrains.Annotations;
using MessagePack;
using UnityEngine;
using ZLinq;
using ZLinq.Linq;

namespace App.Local
{
	[Serializable]
	public class Player
	{
		private readonly Dictionary<long, PlayerCurrentCostume> _costumeByCharacterId = new Dictionary<long, PlayerCurrentCostume>();

		[SerializeField]
		private List<Character> _characters = new List<Character>();

		[SerializeField]
		private List<MemberCard> _memberCards = new List<MemberCard>();

		[SerializeField]
		private List<SupportCard> _supportCards = new List<SupportCard>();

		[SerializeField]
		private List<Deck> _decks = new List<Deck>();

		[SerializeField]
		private List<LiveMusic> _liveMusics = new List<LiveMusic>();

		[SerializeField]
		private List<LiveMusicResult> _liveMusicResults = new List<LiveMusicResult>();

		[SerializeField]
		private List<LiveLaneSkin> _liveLaneSkins = new List<LiveLaneSkin>();

		[SerializeField]
		private List<LiveNoteSkin> _liveNoteSkins = new List<LiveNoteSkin>();

		[SerializeField]
		private List<LiveNoteEffectSkin> _liveNoteEffectSkins = new List<LiveNoteEffectSkin>();

		[SerializeField]
		private List<LiveNoteSEGroup> _liveNoteSeGroups = new List<LiveNoteSEGroup>();

		[SerializeField]
		private byte[] _optionDataBytes;

		[SerializeField]
		private Memory _memory = new Memory();

		[SerializeField]
		private List<PlayerCurrentCostume> _currentCostumes = new List<PlayerCurrentCostume>();

		private Action _saveMethod;

		private Dictionary<long, List<MasterBandItemSkillEffect>> _characterBandItemEffectMap = new Dictionary<long, List<MasterBandItemSkillEffect>>();

		private Dictionary<long, List<MasterBandItemSkillEffect>> _bandBandItemEffectMap = new Dictionary<long, List<MasterBandItemSkillEffect>>();

		private Dictionary<CardType, List<MasterBandItemSkillEffect>> _cardTypeBandItemEffectMap = new Dictionary<CardType, List<MasterBandItemSkillEffect>>();

		private List<Deck> _arenaDecks = new List<Deck>();

		private Dictionary<int, MemberCard> _memberCardDictionary = new Dictionary<int, MemberCard>();

		private Dictionary<int, SupportCard> _supportCardDictionary = new Dictionary<int, SupportCard>();

		private readonly ActionEvent _onMemberCardCollectionChanged = new ActionEvent();

		private Dictionary<long, LiveLaneSkin> _liveLaneSkinDictionary;

		private Dictionary<long, LiveNoteSkin> _liveNoteSkinDictionary;

		private Dictionary<long, LiveNoteEffectSkin> _liveNoteEffectSkinDictionary;

		private Dictionary<long, LiveNoteSEGroup> _liveNoteSeDictionary;

		private OptionData _optionData;

		public bool CanUseData { get; private set; }

		public int CharacterTotalRank => _characters.Sum((Character c) => c.Rank?.Value ?? 0);

		private readonly Dictionary<long, LiveMusic> _liveMusicCacheById = new Dictionary<long, LiveMusic>();

		private readonly Dictionary<long, LiveMusicResult> _liveMusicResultsMap = new Dictionary<long, LiveMusicResult>();

		private readonly HashSet<long> _serverOwnedLaneSkinIds = new HashSet<long>();

		private readonly HashSet<long> _serverOwnedNoteSkinIds = new HashSet<long>();

		private readonly HashSet<long> _serverOwnedNoteEffectSkinIds = new HashSet<long>();

		private readonly HashSet<long> _serverOwnedNoteSeGroupIds = new HashSet<long>();

		private void SetupCostume()
		{
			_costumeByCharacterId.Clear();
			foreach (PlayerCurrentCostume currentCostume in _currentCostumes)
			{
				_costumeByCharacterId.Add(currentCostume.CharacterId, currentCostume);
			}
		}

		public long GetCurrentCostumeGroupId(long characterId)
		{
			if (_costumeByCharacterId.TryGetValue(characterId, out PlayerCurrentCostume value))
			{
				return value.CostumeGroupId;
			}
			return (from x in SingletonBase<MasterLoader>.Instance.Get<MasterCharacterCostumeGroupBox>().GetDeliveredChangeableGroups(characterId).AsValueEnumerable()
				where x.IsInitial
				select x).FirstOrDefault()?.GetMasterID() ?? 0L;
		}

		public MasterCharacterCostume? GetCurrentCostume(long characterId, CostumeType costumeType)
		{
			long currentCostumeGroupId = GetCurrentCostumeGroupId(characterId);
			if (currentCostumeGroupId == 0L)
			{
				return null;
			}
			MasterCharacterCostume byGroupAndType = SingletonBase<MasterLoader>.Instance.Get<MasterCharacterCostumeBox>().GetByGroupAndType(characterId, currentCostumeGroupId, costumeType);
			if (byGroupAndType != null)
			{
				return byGroupAndType;
			}
			Debug.LogError($"衣装がマスタにありません characterId={characterId} costumeGroupId={currentCostumeGroupId} costumeType={costumeType}");
			return null;
		}

		public void Setup(Action saveMethod)
		{
			_saveMethod = saveMethod;
			SetupCharacter();
			SetupCards();
			SetupLiveMusic();
			SetupLiveSkin();
			SetupOptionData();
			SetupCostume();
			CanUseData = true;
		}

		private void Save()
		{
			_saveMethod?.Invoke();
		}

		public CardPower GetBandItemEffectCardPower(IReadOnlyMemberCard card)
		{
			if (card != null)
			{
				_003C_003Ec__DisplayClass472_0 obj;
				if (!_characterBandItemEffectMap.TryGetValue(card.Character.GetMasterID(), out var value))
				{
					obj = default;
				}
				else
				{
					obj = default;
					_003CGetBandItemEffectCardPower_003Eg__AddBandItemSkillEffect_007C472_0(value, ref obj);
				}
				if (_bandBandItemEffectMap.TryGetValue(card.Character.BandID, out var value2))
				{
					_003CGetBandItemEffectCardPower_003Eg__AddBandItemSkillEffect_007C472_0(value2, ref obj);
				}
				if (_cardTypeBandItemEffectMap.TryGetValue(card.CardType, out var value3))
				{
					_003CGetBandItemEffectCardPower_003Eg__AddBandItemSkillEffect_007C472_0(value3, ref obj);
				}
				return CardPower.CreateBP(obj.addPerformance, obj.addTechnique, obj.addVisual);
			}
			long bPPerformance = CardPower.Empty.BPPerformance;
			long bPTechnique = CardPower.Empty.BPTechnique;
			long bPVisual = CardPower.Empty.BPVisual;
			return CardPower.Empty;
		}

		private List<Deck> GetDecks(DeckType deckType)
		{
			return deckType switch
			{
				DeckType.Normal => _decks, 
				DeckType.ArenaLive => _arenaDecks, 
				_ => throw new ArgumentOutOfRangeException("deckType"), 
			};
		}

		private long GetSelectedFormationId(DeckType deckType)
		{
			return deckType switch
			{
				DeckType.Normal => SingletonBase<LocalData>.Instance.Cache.LastSelectedFormationId, 
				DeckType.ArenaLive => SingletonBase<LocalData>.Instance.PersistData.GetArenaSelectedData().DeckId, 
				_ => throw new ArgumentOutOfRangeException("deckType"), 
			};
		}

		public IReadOnlyDeck GetCurrentDeck(DeckType deckType = DeckType.Normal)
		{
			List<Deck> decks = GetDecks(deckType);
			long selectedId = GetSelectedFormationId(deckType);
			Deck deck = decks.AsValueEnumerable().FirstOrDefault((Deck deck2) =>
			{
				int iD = deck2.ID;
				return selectedId == iD;
			});
			if (deck != null)
			{
				return deck;
			}
			return decks[0];
		}

		public IReadOnlyDeck GetCurrentDeckByLiveMode(LiveMode liveMode)
		{
			return GetCurrentDeck((liveMode == LiveMode.ArenaLive) ? DeckType.ArenaLive : DeckType.Normal);
		}

		private void SetupCards()
		{
			_memberCardDictionary.Clear();
			foreach (MemberCard memberCard in _memberCards)
			{
				_memberCardDictionary.Add(memberCard.ID, memberCard);
			}
			_supportCardDictionary.Clear();
			foreach (SupportCard supportCard in _supportCards)
			{
				_supportCardDictionary.Add(supportCard.ID, supportCard);
			}
		}

		private void AddMemberCard(MemberCard memberCard)
		{
			_memberCards.Add(memberCard);
			_memberCardDictionary.Add(memberCard.ID, memberCard);
			_onMemberCardCollectionChanged.Invoke();
		}

		public IReadOnlyMemberCard? GetMemberCard(int id)
		{
			return _memberCardDictionary.GetValueOrDefault(id);
		}

		/// <summary>ReNotes：不连服务器时，把这几张成员卡（练满，技能等级另给）给玩家并编成当前队伍；全部歌曲解锁。</summary>
		public void SetOfflineDeck(IReadOnlyList<long> memberCardIds, IReadOnlyList<int> liveSkillLevels)
		{
			MasterLoader masters = SingletonBase<MasterLoader>.Instance;
			List<int> members = new List<int>(5);
			foreach (long id in memberCardIds)
			{
				MasterMemberCard master = masters.GetMemberCard(id);
				if (master == null || members.Count == 5)
				{
					continue;
				}
				// 每次都换成新的一张：卡片记着自己上次的技能
				if (_memberCardDictionary.Remove((int)id, out MemberCard old))
				{
					_memberCards.Remove(old);
				}
				AddMemberCard(new MemberCard(id, int.MaxValue / 2, MasterMemberCard.MaxAwakeCount, MasterMemberCard.MaxRank, liveSkillLevels[members.Count], 5, AppTime.UtcNow));
				members.Add((int)id);
			}
			while (members.Count < 5)
			{
				members.Add(-1);
			}
			List<int> supports = new List<int> { -1, -1, -1, -1, -1 };
			if (_decks.Count == 0)
			{
				_decks.Add(new Deck(1, "NotesSL", members, supports));
			}
			else
			{
				_decks[0].SetDeck(members, supports);
			}
			SingletonBase<LocalData>.Instance.Cache.SetLastSelectedFormationId(_decks[0].ID);
			foreach (LiveMusic music in _liveMusicCacheById.Values)
			{
				music.Unlock();
			}
		}

		public IReadOnlySupportCard? GetSupportCard(int id)
		{
			return _supportCardDictionary.GetValueOrDefault(id);
		}

		private void SetupCharacter()
		{
			foreach (MasterCharacter playableCharacter in SingletonBase<MasterLoader>.Instance.Get<MasterCharacterBox>().GetPlayableCharacters())
			{
				if (GetCharacter(playableCharacter.GetMasterID()) == null)
				{
					AddCharacter(playableCharacter.GetMasterID());
				}
			}
			foreach (Character character in _characters)
			{
				character.Setup();
			}
		}

		public Character GetCharacter(long masterId)
		{
			List<Character> characters = _characters;
			long masterId2 = masterId;
			return characters.FirstOrDefault((Character c) => c.MasterId == masterId2);
		}

		public Character AddCharacter(long masterId)
		{
			List<Character> characters = _characters;
			long masterId2 = masterId;
			if (!characters.Any((Character c) => c.MasterId == masterId2))
			{
				Character character = new Character(masterId2);
				_characters.Add(character);
				return character;
			}
			throw new Exception($"Character {masterId2} exists");
		}

		private void SetupLiveMusic()
		{
			Array values = Enum.GetValues(typeof(LiveMusic.FavoriteGroup));
			_liveMusicCacheById.Clear();
			DateTime utcNow = AppTime.UtcNow;
			DateTime now = AppTime.Now;
			foreach (MasterLiveMusic item in SingletonBase<MasterLoader>.Instance.Get<MasterLiveMusicBox>())
			{
				long masterID = item.GetMasterID();
				AddLiveMusicInternal(masterID);
				LiveMusic liveMusic = _liveMusicCacheById[masterID];
				bool flag = UpdateLiveMusicStatusInternal(liveMusic, utcNow, now);
				foreach (object item2 in values)
				{
					if (item2 == null)
					{
						throw new NullReferenceException();
					}
					if (false)
					{
						throw new InvalidCastException();
					}
					LiveMusic.FavoriteGroup favoriteGroup = (LiveMusic.FavoriteGroup)item2;
					liveMusic.SetFavorite(favoriteGroup, SingletonBase<LocalData>.Instance.Cache.IsFavoriteLiveMusic(masterID, favoriteGroup));
				}
			}
			Save();
		}

		private void AddLiveMusicInternal(long masterId, bool persistUnlocked = false)
		{
			MasterLiveMusic liveMusic = SingletonBase<MasterLoader>.Instance.GetLiveMusic(masterId);
			LiveMusic value2;
			if (liveMusic.DefaultUnlock)
			{
				if (!_liveMusicCacheById.TryGetValue(liveMusic.MasterId, out var _))
				{
					value2 = new LiveMusic(liveMusic.MasterId);
					_liveMusicCacheById[masterId] = value2;
				}
				return;
			}
			value2 = _liveMusics.AsValueEnumerable().FirstOrDefault((LiveMusic x) => x.MasterId == masterId);
			if (value2 != null)
			{
				_liveMusicCacheById[masterId] = value2;
				return;
			}
			value2 = new LiveMusic(masterId);
			if (!persistUnlocked)
			{
				_liveMusicCacheById[masterId] = value2;
				return;
			}
			_liveMusics.Add(value2);
			_liveMusicCacheById[masterId] = value2;
		}

		public IReadOnlyLiveMusic GetLiveMusic(long masterId)
		{
			return _liveMusicCacheById.GetValueOrDefault(masterId);
		}

		public IReadOnlyCollection<IReadOnlyLiveMusic> GetAllLiveMusics()
		{
			return _liveMusicCacheById.Values;
		}

		private bool UpdateLiveMusicStatusInternal(LiveMusic liveMusic, DateTime nowUtc, DateTime nowServiceTime)
		{
			MasterLiveMusic liveMusic2 = SingletonBase<MasterLoader>.Instance.GetLiveMusic(liveMusic.MasterId);
			if (LiveMusicHelper.IsDeliveredLiveMusic(liveMusic2, nowUtc))
			{
				if (!liveMusic2.DefaultUnlock)
				{
					bool hasValue = liveMusic.UnlockedAt.HasValue;
					DateTime? unlockedAt = liveMusic.UnlockedAt;
					if (!hasValue || !(unlockedAt.Value <= nowServiceTime))
					{
						if (liveMusic.IsLocked)
						{
							return false;
						}
						liveMusic.Lock();
						return true;
					}
				}
				if (!liveMusic.IsUnlocked)
				{
					liveMusic.Unlock();
					return true;
				}
			}
			else if (!liveMusic.IsNotDelivered)
			{
				liveMusic.NotDelivered();
				return true;
			}
			return false;
		}

		private void AddLiveMusicResult(LiveMusicResult liveMusicResult)
		{
			_liveMusicResults.Add(liveMusicResult);
			_liveMusicResultsMap.Add(liveMusicResult.MasterLiveMusicId, liveMusicResult);
		}

		public IReadOnlyLiveMusicResult GetLiveMusicResult(long mLiveMusicId)
		{
			LiveMusicResult liveMusicResult;
			if (_liveMusicResultsMap.TryGetValue(mLiveMusicId, out LiveMusicResult value))
			{
				liveMusicResult = value;
			}
			else
			{
				liveMusicResult = new LiveMusicResult(mLiveMusicId);
				AddLiveMusicResult(liveMusicResult);
			}
			return liveMusicResult;
		}

		private void SetupLiveSkin()
		{
			MasterLoader instance = SingletonBase<MasterLoader>.Instance;
			if (_liveLaneSkinDictionary == null)
			{
				_liveLaneSkinDictionary = new Dictionary<long, LiveLaneSkin>();
			}
			ValueEnumerable<FromEnumerable<long>, long> valueEnumerable = instance.GetAllLiveLaneSkinIDs().AsValueEnumerable();
			ValueEnumerator<FromEnumerable<long>, long> enumerator = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable);
			using (FromEnumerable<long> fromEnumerable = valueEnumerable.Enumerator)
			{
				long current;
				while (fromEnumerable.TryGetNext(out current))
				{
					if (!_liveLaneSkinDictionary.ContainsKey(current))
					{
						LiveLaneSkin liveLaneSkin = new LiveLaneSkin(unlocked: IsSkinUnlocked(instance.GetLiveLaneSkin(current).IsInitialOwnership, _serverOwnedLaneSkinIds, current), masterId: current);
						_liveLaneSkins.Add(liveLaneSkin);
						_liveLaneSkinDictionary.Add(current, liveLaneSkin);
					}
				}
			}
			if (_liveNoteSkinDictionary == null)
			{
				_liveNoteSkinDictionary = new Dictionary<long, LiveNoteSkin>();
			}
			ValueEnumerable<FromEnumerable<long>, long> valueEnumerable2 = instance.GetAllLiveNoteSkinIDs().AsValueEnumerable();
			ValueEnumerator<FromEnumerable<long>, long> enumerator2 = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable2);
			using (FromEnumerable<long> fromEnumerable2 = valueEnumerable2.Enumerator)
			{
				long current2;
				while (fromEnumerable2.TryGetNext(out current2))
				{
					if (!_liveNoteSkinDictionary.ContainsKey(current2))
					{
						LiveNoteSkin liveNoteSkin = new LiveNoteSkin(unlocked: IsSkinUnlocked(instance.GetLiveNoteSkin(current2).IsInitialOwnership, _serverOwnedNoteSkinIds, current2), masterId: current2);
						_liveNoteSkins.Add(liveNoteSkin);
						_liveNoteSkinDictionary.Add(current2, liveNoteSkin);
					}
				}
			}
			if (_liveNoteEffectSkinDictionary == null)
			{
				_liveNoteEffectSkinDictionary = new Dictionary<long, LiveNoteEffectSkin>();
			}
			ValueEnumerable<FromEnumerable<long>, long> valueEnumerable3 = instance.GetAllLiveNoteEffectSkinIDs().AsValueEnumerable();
			ValueEnumerator<FromEnumerable<long>, long> enumerator3 = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable3);
			using (FromEnumerable<long> fromEnumerable3 = valueEnumerable3.Enumerator)
			{
				long current3;
				while (fromEnumerable3.TryGetNext(out current3))
				{
					if (!_liveNoteEffectSkinDictionary.ContainsKey(current3))
					{
						LiveNoteEffectSkin liveNoteEffectSkin = new LiveNoteEffectSkin(unlocked: IsSkinUnlocked(instance.GetLiveNoteEffectSkin(current3).IsInitialOwnership, _serverOwnedNoteEffectSkinIds, current3), masterId: current3);
						_liveNoteEffectSkins.Add(liveNoteEffectSkin);
						_liveNoteEffectSkinDictionary.Add(current3, liveNoteEffectSkin);
					}
				}
			}
			if (_liveNoteSeDictionary == null)
			{
				_liveNoteSeDictionary = new Dictionary<long, LiveNoteSEGroup>();
			}
			ValueEnumerable<FromEnumerable<long>, long> valueEnumerable4 = instance.GetAllLiveNoteSeGroupIDs().AsValueEnumerable();
			ValueEnumerator<FromEnumerable<long>, long> enumerator4 = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable4);
			using FromEnumerable<long> fromEnumerable4 = valueEnumerable4.Enumerator;
			long current4;
			while (fromEnumerable4.TryGetNext(out current4))
			{
				if (!_liveNoteSeDictionary.ContainsKey(current4))
				{
					LiveNoteSEGroup liveNoteSEGroup = new LiveNoteSEGroup(unlocked: IsSkinUnlocked(instance.GetLiveNoteSeGroup(current4).IsInitialOwnership, _serverOwnedNoteSeGroupIds, current4), masterId: current4);
					_liveNoteSeGroups.Add(liveNoteSEGroup);
					_liveNoteSeDictionary.Add(current4, liveNoteSEGroup);
				}
			}
		}

		private static bool IsSkinUnlocked(bool isInitialOwnership, HashSet<long> serverOwnedIds, long masterId)
		{
			if (isInitialOwnership)
			{
				return true;
			}
			return serverOwnedIds.Contains(masterId);
		}

		public CardPower CalcMemoryPowerBonus(IReadOnlyMemberCard member)
		{
			Memory memory = _memory;
			long bPPerformance = CardPower.Empty.BPPerformance;
			long bPTechnique = CardPower.Empty.BPTechnique;
			long bPVisual = CardPower.Empty.BPVisual;
			ValueEnumerator<Where<FromEnumerable<IReadOnlyMemoryMusicGroup>, IReadOnlyMemoryMusicGroup>, IReadOnlyMemoryMusicGroup> enumerator = (from x in memory.MusicGroups.AsValueEnumerable()
				where x.CurrentBonus != null
				select x).GetEnumerator<Where<FromEnumerable<IReadOnlyMemoryMusicGroup>, IReadOnlyMemoryMusicGroup>, IReadOnlyMemoryMusicGroup>();
			CardPower empty = CardPower.Empty;
			try
			{
				while (true)
				{
					bool flag = enumerator.MoveNext();
					IReadOnlyMemoryMusicGroup current = enumerator.Current;
					if (!flag)
					{
						break;
					}
					MasterSkillTarget[] targetsAlloc = MasterSkillTarget.GetTargetsAlloc(current.Master.SkillTargetIds);
					int num = targetsAlloc.Length;
					if (num < 1)
					{
						continue;
					}
					long num2 = 0L;
					uint num3 = (uint)num;
					while (true)
					{
						if ((uint)num2 >= num3)
						{
							throw new IndexOutOfRangeException();
						}
						if (member == null)
						{
							throw new NullReferenceException();
						}
						if (!targetsAlloc[(nint)num2].IsTargetMember(member.MasterMemberCard))
						{
							int num4 = targetsAlloc.Length;
							if (num2 + 1L >= num4)
							{
								break;
							}
							num2++;
							num3 = (uint)num4;
							continue;
						}
						empty += current.CurrentBonus.GetPowerBonus();
						break;
					}
				}
			}
			finally
			{
				enumerator.Dispose();
			}
			CardPower memberCurrentBonus = _memory.MemberCurrentBonus;
			return empty + memberCurrentBonus + _memory.SupportCurrentBonus;
		}

		private void SetupOptionData()
		{
			MasterLoader instance = SingletonBase<MasterLoader>.Instance;
			MasterOptionPresetDefault[] presetDefaults = instance.GetAllOptionPresetDefaultIDs().AsValueEnumerable().Select(instance.GetOptionPresetDefault)
				.ToArray();
			MasterOptionDefault[] array = instance.GetAllOptionDefaultIDs().AsValueEnumerable().Select(instance.GetOptionDefault)
				.ToArray();
			int num = ((array.Length == 0) ? 1 : array.AsValueEnumerable().Max((MasterOptionDefault x) => x.AddedOptionVersion));
			byte[] array2 = SingletonBase<LocalData>.Instance.PersistData.OptionDataBytes;
			OptionData optionData;
			if (array2 == null || array2.Length == 0)
			{
				byte[] optionDataBytes = _optionDataBytes;
				if (optionDataBytes != null && optionDataBytes.Length != 0)
				{
					array2 = optionDataBytes;
				}
				else if (array2 == null || array2.Length == 0)
				{
					optionData = CreateFromMaster(presetDefaults, array);
					optionData.OptionVersion = num;
					TryApplySongTitleFirstLocaleDefaultAtLoad(optionData);
					SaveOptionData(optionData);
					SyncSongTitleDisplaySetting();
					return;
				}
			}
			OptionData existingData;
			try
			{
				ReadOnlyMemory<byte> buffer = array2;
				RuntimeHelpers.RunClassConstructor(typeof(MessagePackSerializer).TypeHandle);
				existingData = MessagePackSerializer.Deserialize<OptionData>(buffer);
			}
			catch (Exception ex)
			{
				if (ex is MessagePackSerializationException)
				{
					UnityEngine.Debug.LogWarning("[PlayerOption] 旧スキーマのオプションデータを検出。マスタから再生成します。");
					OptionData optionData2 = CreateFromMaster(presetDefaults, array);
					optionData2.OptionVersion = num;
					TryApplySongTitleFirstLocaleDefaultAtLoad(optionData2);
					SaveOptionData(optionData2);
					return;
				}
				throw ex;
			}
			optionData = OptionMerger.MergeWithDefaults(existingData, presetDefaults, array, num);
			TryApplySongTitleFirstLocaleDefaultAtLoad(optionData);
			SaveOptionData(optionData);
			SyncSongTitleDisplaySetting();
		}

		private void TryApplySongTitleFirstLocaleDefaultAtLoad(OptionData optionData)
		{
			try
			{
				LocalPersistData persistData = SingletonBase<LocalData>.Instance.PersistData;
				if (persistData == null || persistData.HasSongTitleLocaleDefaultApplied)
				{
					return;
				}
				LocalCacheData cache = SingletonBase<LocalData>.Instance.Cache;
				if (cache == null)
				{
					return;
				}
				int languageMode = cache.LanguageMode;
				if ((languageMode == 4 || languageMode == 1) && optionData != null)
				{
					OptionPresetData currentPreset = optionData.GetCurrentPreset();
					if (currentPreset != null && currentPreset.Values != null)
					{
						persistData.MarkSongTitleLocaleDefaultApplied();
						currentPreset.SetBool(OptionItemType.SongTitleDisplay, value: true);
						UnityEngine.Debug.Log($"[PlayerOption] 读取设置时语言为 {languageMode}：SongTitleDisplay 默认覆盖为 翻译曲名");
					}
				}
			}
			catch (Exception arg)
			{
				UnityEngine.Debug.LogError($"[PlayerOption] TryApplySongTitleFirstLocaleDefaultAtLoad 失败: {arg}");
			}
		}

		private static OptionData CreateFromMaster(IReadOnlyList<IOptionPresetDefault> presetDefaults, IReadOnlyList<IOptionItemDefault> masterDefaults)
		{
			return OptionInitializer.CreateFromDefaults(presetDefaults, masterDefaults);
		}

		public void SaveOptionData(OptionData optionData)
		{
			if (optionData != null)
			{
				_optionData = optionData;
				byte[] optionDataBytes = MessagePackSerializer.Serialize(optionData);
				SingletonBase<LocalData>.Instance.PersistData.SetOptionDataBytes(optionDataBytes);
				_optionDataBytes = null;
				Save();
			}
		}

		public OptionData GetOptionData()
		{
			return _optionData;
		}

		private void SyncSongTitleDisplaySetting()
		{
			OptionData optionData = _optionData;
			bool initialValue = optionData != null && (optionData.GetCurrentPreset()?.GetBool(OptionItemType.SongTitleDisplay) ?? false);
			RuntimeHelpers.RunClassConstructor(typeof(SongTitleDisplaySetting).TypeHandle);
			SongTitleDisplaySetting.SetInitialValue(initialValue);
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		internal struct _003C_003Ec__DisplayClass472_0
		{
			public int addPerformance;

			public int addTechnique;

			public int addVisual;
		}

		[CompilerGenerated]
		private static void _003CGetBandItemEffectCardPower_003Eg__AddBandItemSkillEffect_007C472_0(IEnumerable<MasterBandItemSkillEffect> effects, ref _003C_003Ec__DisplayClass472_0 P_1)
		{
			foreach (MasterBandItemSkillEffect effect in effects)
			{
				SkillEffectType skillEffectType = effect.SkillEffectType;
				int num;
				int num4;
				_003C_003Ec__DisplayClass472_0 referenceHolder = default;
				ref _003C_003Ec__DisplayClass472_0 reference = ref referenceHolder;
				if (skillEffectType <= SkillEffectType.BPMemberTechniqueUp)
				{
					if (skillEffectType == SkillEffectType.BPMemberAllParameterUp)
					{
						num = effect.EffectValue;
						int num2 = P_1.addPerformance;
						int num3 = P_1.addTechnique;
						P_1.addPerformance = num2 + num;
						P_1.addTechnique = num3 + num;
						num4 = P_1.addVisual;
						reference = ref Unsafe.AddByteOffset(ref P_1, (nint)8);
						goto IL_01e2;
					}
					if (skillEffectType != SkillEffectType.BPMemberTechniqueUp)
					{
						continue;
					}
					num = P_1.addTechnique;
					num4 = effect.EffectValue;
					reference = ref Unsafe.AddByteOffset(ref P_1, (nint)4);
				}
				else
				{
					if (skillEffectType == SkillEffectType.BPMemberVisualUp)
					{
						num = P_1.addVisual;
						num4 = effect.EffectValue;
						reference = ref Unsafe.AddByteOffset(ref P_1, (nint)8);
						goto IL_01e2;
					}
					if (skillEffectType != SkillEffectType.BPMemberPerformanceUp)
					{
						continue;
					}
					num = P_1.addPerformance;
					num4 = effect.EffectValue;
					reference = ref P_1;
				}
				IL_01e2:
				reference.addPerformance = num4 + num;
			}
		}
	}
}
