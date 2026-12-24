using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using App.CardParameter;
using App.LiveBase;
using App.Options;
using App.Utility;
using Cysharp.Text;
using Fwk.Config;
using Fwk.Generic;
using Fwk.Localization;
using Fwk.Master;
using UnityEngine;
using ZLinq;

namespace App.Master
{
	[Serializable]
	public sealed class MasterLiveMusic : MasterDataModel<long>, IReadOnlyLiveMusicData, IReadOnlyLiveMusic, IMusicData, IPeriodMaster
	{
		[Header("曲名のMasterTextID")]
		[SerializeField]
		private string _titleTextID;

		[Header("バンドIDリスト")]
		[SerializeField]
		private List<long> _bandIDs;

		[Header("バンド名テキストID（IDがある場合はバンド名表記はこちらを優先）")]
		[SerializeField]
		private string _bandNameTextID;

		[Header("楽曲のMasterSoundID")]
		[SerializeField]
		private long _musicSoundID;

		[Header("ジングルのMasterSoundID")]
		[SerializeField]
		private long _jingleSoundID;

		[Header("楽曲のカテゴリーリスト")]
		[SerializeField]
		private List<long> _musicCategories;

		[Header("楽曲のタイプ")]
		[SerializeField]
		private LiveMusicType _musicType;

		[Header("得意楽曲タグリスト")]
		[SerializeField]
		private List<long> _bestMusicTagIDs;

		[Header("Easy譜面のID")]
		[SerializeField]
		private long _easyID;

		[Header("Normal譜面のID")]
		[SerializeField]
		private long _normalID;

		[Header("Hard譜面のID")]
		[SerializeField]
		private long _hardID;

		[Header("Expert譜面のID")]
		[SerializeField]
		private long _expertID;

		[Header("スコアランクのグループ")]
		[SerializeField]
		private int _liveScoreRankGroup;

		[Header("配信時点で開放されているかのフラグ")]
		[SerializeField]
		private bool _defaultUnlock;

		[Header("配信開始日時")]
		[SerializeField]
		private string _startAt;

		[Header("ペンライトカラー")]
		[SerializeField]
		private long _liveMusicPenLightColorID;

		[Header("作詞テキストID")]
		[SerializeField]
		private string _lyricistTextID;

		[Header("作曲テキストID")]
		[SerializeField]
		private string _composerTextID;

		[Header("編曲テキストID")]
		[SerializeField]
		private string _arrangerTextID;

		[Header("ジャケットのアセット名")]
		[SerializeField]
		private string _jacketAssetName;

		[Header("MVの動画IDリスト")]
		[SerializeField]
		private List<long> _musicVideoIDs;

		[Header("VJ動画パターン")]
		[SerializeField]
		private LiveVideoPattern _vjVideoPattern;

		[Header("１区間目の激奏ミッション")]
		[SerializeField]
		private GekisouMissionType _gekisouMission1;

		[Header("２区間目の激奏ミッション")]
		[SerializeField]
		private GekisouMissionType _gekisouMission2;

		[Header("３区間目の激奏ミッション")]
		[SerializeField]
		private GekisouMissionType _gekisouMission3;

		[Header("撃奏コールSE")]
		[SerializeField]
		private GekisouCallType _gekisouCallSe;

		[Header("背景カメラ種別")]
		[SerializeField]
		private LiveBackgroundCameraType _backgroundCameraType;

		[Header("ステージライトカラーパターン(通常時)")]
		[SerializeField]
		private long _musicLightColorIDNormal;

		[Header("ステージライトカラーパターン(サビ)")]
		[SerializeField]
		private long _musicLightColorIDChorus;

		[Header("レーザーライトモーションパターン(通常時)")]
		[SerializeField]
		private LiveMusicLightMoveType _lazerLightMotionNormal;

		[Header("レーザーライトモーションパターン(サビ)")]
		[SerializeField]
		private LiveMusicLightMoveType _lazerLightMotionChorus;

		[Header("ステージライトモーションパターン(通常時)")]
		[SerializeField]
		private LiveMusicLightMoveType _stageLightMotionNormal;

		[Header("ステージライトモーションパターン(サビ)")]
		[SerializeField]
		private LiveMusicLightMoveType _stageLightMotionChorus;

		private string? _jacketAssetAddress;

		private string? _smallJacketAssetAddress;

		private DateTime? _startAtUtc;

		public string TitleTextID => _titleTextID;

		public List<long> BandIDs => _bandIDs;

		public long JingleSoundID => _jingleSoundID;

		public LiveMusicType MusicType => _musicType;

		public bool DefaultUnlock => _defaultUnlock;

		public List<long> MusicVideoIDs => _musicVideoIDs;

		public LiveVideoPattern VjVideoPattern => _vjVideoPattern;

		public GekisouMissionType GekisouMission1 => _gekisouMission1;

		public GekisouMissionType GekisouMission2 => _gekisouMission2;

		public GekisouMissionType GekisouMission3 => _gekisouMission3;

		public GekisouCallType GekisouCallSe => _gekisouCallSe;

		public LiveBackgroundCameraType BackgroundCameraType => _backgroundCameraType;

		public long MusicLightColorIDNormal => _musicLightColorIDNormal;

		public long MusicLightColorIDChorus => _musicLightColorIDChorus;

		public LiveMusicLightMoveType LazerLightMotionNormal => _lazerLightMotionNormal;

		public LiveMusicLightMoveType LazerLightMotionChorus => _lazerLightMotionChorus;

		public LiveMusicLightMoveType StageLightMotionNormal => _stageLightMotionNormal;

		public LiveMusicLightMoveType StageLightMotionChorus => _stageLightMotionChorus;

		public string MusicName => ResolveTitle();

		public SkillTargetMusicType SkillTargetMusicType => _musicType.ToSkillTargetType();

		public long MasterId => GetMasterID();

		public long MusicMasterSoundId => _musicSoundID;

		public string MusicSoundFilePath => string.Empty;

		public IEnumerable<(Color PenColor, int QuantityRatio)> PenlightColorPairs => PenLightColorConfig.PenlightColorPairs;

		public string TitleText => ResolveTitle();

		public string BandNameText
		{
			get
			{
				string bandNameTextId = GetBandNameTextId();
				if (string.IsNullOrEmpty(bandNameTextId))
				{
					return string.Empty;
				}
				return SingletonBehaviour<LocalizeManager>.Instance.GetLocalizedText(bandNameTextId);
			}
		}

		public string LyricistText => SingletonBehaviour<LocalizeManager>.Instance.GetLocalizedText(_lyricistTextID);

		public string ComposerText => SingletonBehaviour<LocalizeManager>.Instance.GetLocalizedText(_composerTextID);

		public string ArrangerText => SingletonBehaviour<LocalizeManager>.Instance.GetLocalizedText(_arrangerTextID);

		public MusicType ParamMusicType => (MusicType)_musicType;

		public IReadOnlyList<long> BestMusicTagIds => _bestMusicTagIDs;

		public bool IsOriginal => _musicCategories.Contains(1L);

		public DateTime StartAtUtc
		{
			get
			{
				DateTime dateTime;
				if (((DateTime?)_startAtUtc).HasValue)
				{
					dateTime = ((DateTime?)_startAtUtc).GetValueOrDefault();
				}
				else
				{
					dateTime = ((!AppTime.IsUnset(_startAt)) ? AppTime.ParseMasterDateTimeToUtc(_startAt) : DateTime.MinValue);
					DateTime? dateTime2 = null;
					_startAtUtc = dateTime;
				}
				return dateTime;
			}
		}

		public bool HasStartAt => !AppTime.IsUnset(_startAt);

		public MasterLiveMusicPenLightColor PenLightColorConfig
		{
			get
			{
				MasterLiveMusicPenLightColor liveMusicPenLightColor = SingletonBase<MasterLoader>.Instance.GetLiveMusicPenLightColor(_liveMusicPenLightColorID);
				if (liveMusicPenLightColor != null)
				{
					return liveMusicPenLightColor;
				}
				return SingletonBase<MasterLoader>.Instance.GetLiveMusicPenLightColor(SingletonBase<MasterLoader>.Instance.GetAllLiveMusicPenLightColorIDs().AsValueEnumerable().First());
			}
		}

		public long GetMusicScoreIdFromDifficulty(LiveDifficulty difficulty)
		{
			return difficulty switch
			{
				LiveDifficulty.Normal => _normalID, 
				LiveDifficulty.Easy => _easyID, 
				LiveDifficulty.Expert => _expertID, 
				LiveDifficulty.Hard => _hardID, 
				_ => throw new ArgumentOutOfRangeException("difficulty", difficulty, null), 
			};
		}

		private string ResolveTitle()
		{
			RuntimeHelpers.RunClassConstructor(typeof(SongTitleDisplaySetting).TypeHandle);
			if (!SongTitleDisplaySetting.UseTranslation)
			{
				IMasterLocalizationLoader masterLocalizationLoader = SingletonBehaviour<LocalizeManager>.Instance.MasterLocalizationLoader;
				if (masterLocalizationLoader != null)
				{
					return masterLocalizationLoader.GetLocalizedText(_titleTextID, LanguageMode.Japanese);
				}
			}
			return SingletonBehaviour<LocalizeManager>.Instance.GetLocalizedText(_titleTextID);
		}

		public bool ExistsDifficulty(LiveDifficulty difficulty)
		{
			return difficulty switch
			{
				LiveDifficulty.Normal => _normalID, 
				LiveDifficulty.Easy => _easyID, 
				LiveDifficulty.Expert => _expertID, 
				LiveDifficulty.Hard => _hardID, 
				_ => throw new ArgumentOutOfRangeException("difficulty", difficulty, null), 
			} > 0L;
		}

		public float GetMusicScoreDisplayLevel(LiveDifficulty difficulty)
		{
			switch (difficulty)
			{
			case LiveDifficulty.Normal:
				if (_normalID < 1L)
				{
					break;
				}
				return SingletonBase<MasterLoader>.Instance.GetLiveMusicScore(_normalID).MusicScoreDisplayLevel;
			case LiveDifficulty.Easy:
				if (_easyID < 1L)
				{
					break;
				}
				return SingletonBase<MasterLoader>.Instance.GetLiveMusicScore(_easyID).MusicScoreDisplayLevel;
			case LiveDifficulty.Expert:
				if (_expertID < 1L)
				{
					break;
				}
				return SingletonBase<MasterLoader>.Instance.GetLiveMusicScore(_expertID).MusicScoreDisplayLevel;
			default:
				throw new ArgumentOutOfRangeException("difficulty", difficulty, null);
			case LiveDifficulty.Hard:
				if (_hardID < 1L)
				{
					break;
				}
				return SingletonBase<MasterLoader>.Instance.GetLiveMusicScore(_hardID).MusicScoreDisplayLevel;
			}
			return 0f;
		}

		public int GetMusicScoreDisplayLevelInt(LiveDifficulty difficulty)
		{
			float musicScoreDisplayLevel = GetMusicScoreDisplayLevel(difficulty);
			int result;
			if (musicScoreDisplayLevel == float.PositiveInfinity)
			{
				result = int.MinValue;
			}
			else
			{
				float num = musicScoreDisplayLevel;
				result = ((num == num) ? ((!(num < 2.1474836E+09f)) ? int.MaxValue : ((num > -2.1474836E+09f) ? ((int)num) : int.MinValue)) : 0);
			}
			return result;
		}

		public string GetBandNameTextId()
		{
			if (string.IsNullOrEmpty(_bandNameTextID))
			{
				if (_bandIDs.Count >= 1)
				{
					return SingletonBase<MasterLoader>.Instance.GetBand(_bandIDs[0]).NameTextID;
				}
				return string.Empty;
			}
			return _bandNameTextID;
		}

		private static string JacketAssetNameToAssetAddress(string assetName)
		{
			return ZString.Concat("Image/Jacket", "/", assetName);
		}

		private static string JacketAssetNameToSmallAssetAddress(string assetName)
		{
			return ZString.Concat("Image/Jacket/small", "/", assetName);
		}

		public string GetJacketAssetAddress()
		{
			string result;
			if (string.IsNullOrWhiteSpace(_jacketAssetName))
			{
				result = null;
			}
			else
			{
				result = _jacketAssetAddress;
				if (result != null)
				{
					return result;
				}
				result = (_jacketAssetAddress = JacketAssetNameToAssetAddress(_jacketAssetName));
			}
			return result;
		}

		public string GetSmallJacketAssetAddress()
		{
			string result;
			if (string.IsNullOrWhiteSpace(_jacketAssetName))
			{
				result = null;
			}
			else
			{
				result = _smallJacketAssetAddress;
				if (result != null)
				{
					return result;
				}
				result = (_smallJacketAssetAddress = JacketAssetNameToSmallAssetAddress(_jacketAssetName));
			}
			return result;
		}

		public IEnumerable<MasterLiveScoreRank> GetMasterLiveScoreRanks()
		{
			return SingletonBase<MasterLoader>.Instance.Get<MasterLiveScoreRankBox>().GetByGroup(_liveScoreRankGroup);
		}
	}
}
