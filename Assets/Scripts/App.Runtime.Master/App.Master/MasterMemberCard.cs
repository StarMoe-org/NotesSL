using System;
using System.Collections.Generic;
using System.Linq;
using App.LiveBase;
using App.LiveLogic;
using App.LiveLogic.Skill;
using App.Utility;
using Fwk.Config;
using Fwk.Generic;
using Fwk.Localization;
using Fwk.Master;
using Fwk.Resource;
using Fwk.Utility;
using UnityEngine;

namespace App.Master
{
	[Serializable]
	public sealed class MasterMemberCard : MasterDataModel<long>, IMemberData, ISkillMember, IPeriodMaster
	{
		[Header("参照するアセットのID")]
		[SerializeField]
		private long _assetID;

		[Header("キャラクターID")]
		[SerializeField]
		private long _characterID;

		[Header("レアリティ")]
		[SerializeField]
		private CardRarity _rarity;

		[Header("カードタイプ")]
		[SerializeField]
		private CardType _cardType;

		[Header("レベルテーブルのグループ番号")]
		[SerializeField]
		private int _memberCardLevelGroup;

		[Header("覚醒テーブルのグループ番号")]
		[SerializeField]
		private int _memberCardAwakeGroup;

		[Header("ランクテーブルのグループ番号")]
		[SerializeField]
		private int _memberCardRankGroup;

		[Header("パフォーマンス値（レベル最大時）")]
		[SerializeField]
		private int _performancePowerMax;

		[Header("テクニック値（レベル最大時）")]
		[SerializeField]
		private int _technicPowerMax;

		[Header("ビジュアル値（レベル最大時）")]
		[SerializeField]
		private int _visualPowerMax;

		[Header("得意楽曲のTagIDのリスト")]
		[SerializeField]
		private List<long> _bestMusicTagIDs;

		[Header("リーダースキルID")]
		[SerializeField]
		private long _leaderSkillID;

		[Header("ライブスキルID")]
		[SerializeField]
		private long _liveSkillID;

		[Header("撃奏スキルID")]
		[SerializeField]
		private long _gekisouSkillID;

		private IReadOnlyList<SkillEffectType> _liveSkillEffectTypes;

		private IReadOnlyList<SkillCategory> _liveSkillCategories;

		private IReadOnlyList<SkillCategory> _gekisouSkillCategories;

		private GekisouMissionType? _gekisouMissionType;

		private static readonly IReadOnlyList<SkillCategory> EmptyCategories = new SkillCategory[0];

		public static readonly int MaxAwakeCount = 5;

		public static readonly int MaxRank = 5;

		private MasterCharacter? _character;

		private MasterBand? _band;

		private MasterLeaderSkill? _leaderSkill;

		private string? _deckBackgroundSpriteAddressableKey;

		public long AssetID => _assetID;

		public long CharacterID => _characterID;

		public CardRarity Rarity => _rarity;

		public CardType CardType => _cardType;

		public int MemberCardLevelGroup => _memberCardLevelGroup;

		public int MemberCardAwakeGroup => _memberCardAwakeGroup;

		public int MemberCardRankGroup => _memberCardRankGroup;

		public int PerformancePowerMax => _performancePowerMax;

		public int TechnicPowerMax => _technicPowerMax;

		public int VisualPowerMax => _visualPowerMax;

		public List<long> BestMusicTagIDs => _bestMusicTagIDs;

		public long LeaderSkillID => _leaderSkillID;

		public long LiveSkillID => _liveSkillID;

		public long GekisouSkillID => _gekisouSkillID;

		public long ID => GetMasterID();

		/// <summary>ReNotes：让这张卡带另一个技能（离线打歌时技能可以直接选）。</summary>
		public void SetOfflineLiveSkill(long liveSkillId)
		{
			_liveSkillID = liveSkillId;
			_liveSkillEffectTypes = null;
			_liveSkillCategories = null;
		}

		public long BandID => Character?.BandID ?? (-1L);

		public SkillTargetMemberType MemberType
		{
			get
			{
				CardType cardType = _cardType;
				return (SkillTargetMemberType)(((uint)(cardType + -1) < 5u) ? cardType : CardType.None);
			}
		}

		public IReadOnlyList<long> TagIDs => _bestMusicTagIDs;

		MemberRarity IMemberData.Rarity
		{
			get
			{
				CardRarity rarity = _rarity;
				return ((uint)(rarity + -2) >= 3u) ? ((MemberRarity)((((rarity == CardRarity.BD) ? 1 : 0) & 1) << 2)) : ((MemberRarity)(rarity + -1));
			}
		}

		public IReadOnlyList<SkillCategory> LiveSkillCategories
		{
			get
			{
				IReadOnlyList<SkillCategory> liveSkillCategories = _liveSkillCategories;
				if (liveSkillCategories == null)
				{
					IReadOnlyList<SkillCategory> liveSkillCategories2;
					if (_liveSkillID > 0L)
					{
						if (!SingletonBase<MasterLoader>.Instance.Get<MasterLiveSkillBox>().TryGet(_liveSkillID, out var data))
						{
							liveSkillCategories2 = EmptyCategories;
						}
						else
						{
							List<SkillCategory> skillCategories = data.SkillCategories;
							liveSkillCategories2 = ((skillCategories == null) ? EmptyCategories : skillCategories);
						}
					}
					else
					{
						liveSkillCategories2 = EmptyCategories;
					}
					_liveSkillCategories = liveSkillCategories2;
					liveSkillCategories = _liveSkillCategories;
				}
				return liveSkillCategories;
			}
		}

		public IReadOnlyList<SkillCategory> GekisouSkillCategories
		{
			get
			{
				IReadOnlyList<SkillCategory> gekisouSkillCategories = _gekisouSkillCategories;
				if (gekisouSkillCategories == null)
				{
					IReadOnlyList<SkillCategory> gekisouSkillCategories2;
					if (_gekisouSkillID > 0L)
					{
						if (!SingletonBase<MasterLoader>.Instance.Get<MasterGekisouSkillBox>().TryGet(_gekisouSkillID, out var data))
						{
							gekisouSkillCategories2 = EmptyCategories;
						}
						else
						{
							List<SkillCategory> skillCategories = data.SkillCategories;
							gekisouSkillCategories2 = ((skillCategories == null) ? EmptyCategories : skillCategories);
						}
					}
					else
					{
						gekisouSkillCategories2 = EmptyCategories;
					}
					_gekisouSkillCategories = gekisouSkillCategories2;
					gekisouSkillCategories = _gekisouSkillCategories;
				}
				return gekisouSkillCategories;
			}
		}

		public GekisouMissionType GekisouMissionType
		{
			get
			{
				if (((GekisouMissionType?)_gekisouMissionType).HasValue)
				{
					return _gekisouMissionType.Value;
				}
				GekisouMissionType value = ((_gekisouSkillID > 0L) ? (SingletonBase<MasterLoader>.Instance.Get<MasterGekisouSkillBox>().TryGet(_gekisouSkillID, out var data) ? data.GekisouMissionType : GekisouMissionType.None) : GekisouMissionType.None);
				GekisouMissionType? gekisouMissionType = null;
				_gekisouMissionType = value;
				return _gekisouMissionType.Value;
			}
		}

		public MasterCharacter Character
		{
			get
			{
				MasterCharacter masterCharacter = _character;
				if (masterCharacter == null)
				{
					masterCharacter = (_character = SingletonBase<MasterLoader>.Instance.GetCharacter(_characterID));
				}
				return masterCharacter;
			}
		}

		public MasterBand Band
		{
			get
			{
				MasterBand masterBand = _band;
				if (masterBand == null)
				{
					masterBand = (_band = SingletonBase<MasterLoader>.Instance.GetBand(Character?.BandID ?? (-1L)));
				}
				return masterBand;
			}
		}

		public MasterLeaderSkill LeaderSkill
		{
			get
			{
				MasterLeaderSkill masterLeaderSkill = _leaderSkill;
				if (masterLeaderSkill == null)
				{
					masterLeaderSkill = (_leaderSkill = SingletonBase<MasterLoader>.Instance.GetLeaderSkill(_leaderSkillID));
				}
				return masterLeaderSkill;
			}
		}

		public string DeckBackgroundSpriteAddressableKey
		{
			get
			{
				string text = _deckBackgroundSpriteAddressableKey;
				if (text == null)
				{
					text = (_deckBackgroundSpriteAddressableKey = ((_rarity != CardRarity.R) ? string.Format(MemberCardAssetPathFormat.MemberBackgroundFormationSpriteAddressFormat, _assetID) : Band.MemberRarityRBackgroundAssetPath));
				}
				return text;
			}
		}
	}
}
