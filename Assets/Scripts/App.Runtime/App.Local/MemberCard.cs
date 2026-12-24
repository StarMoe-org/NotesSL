using System;
using System.Collections.Generic;
using App.CardParameter;
using App.LiveLogic;
using App.Master;
using App.Sort;
using App.Utility;
using Fwk.Generic;
using UnityEngine;
using ZLinq;

namespace App.Local
{
	[Serializable]
	public class MemberCard : IReadOnlyMemberCard, IMemberCardData, IAcquired, IRelease, ICardRarity, ICardPower, ILevel, ICharacter, IAwake, IRank, IIdentifier, ILiveMemberUserData, ILiveMemberPowerHandler, IEditableMemberCard
	{
		[SerializeField]
		private long _masterId;

		[SerializeField]
		private int _exp;

		[SerializeField]
		private int _awakeCount;

		[SerializeField]
		private int _rank;

		[SerializeField]
		private int _liveSkillLevel = 1;

		[SerializeField]
		private int _performanceSkillLevel = 1;

		private DateTime _gainAtUtc;

		[NonSerialized]
		private MasterMemberCard? _masterMemberCard;

		[NonSerialized]
		private MasterCharacter? _character;

		[NonSerialized]
		private MasterLiveSkill? _liveSkill;

		[NonSerialized]
		private MasterGekisouSkill? _gekisouSkill;

		private MasterMemberCardLevel? _currentMemberCardLevel;

		public int ID => (int)_masterId;

		public long MasterMemberCardId => _masterId;

		public MasterMemberCard MasterMemberCard
		{
			get
			{
				MasterMemberCard masterMemberCard = _masterMemberCard;
				if (masterMemberCard == null)
				{
					masterMemberCard = (_masterMemberCard = SingletonBase<MasterLoader>.Instance.GetMemberCard(_masterId));
				}
				return masterMemberCard;
			}
		}

		public MasterCharacter Character
		{
			get
			{
				MasterCharacter masterCharacter = _character;
				if (masterCharacter == null)
				{
					masterCharacter = (_character = MasterMemberCard.Character);
				}
				return masterCharacter;
			}
		}

		public MasterLeaderSkill LeaderSkill => MasterMemberCard.LeaderSkill;

		public int LeaderSkillLevel => CurrentMemberCardRank.LeaderSkillLevel;

		public MasterLiveSkill LiveSkill
		{
			get
			{
				MasterLiveSkill masterLiveSkill = _liveSkill;
				if (masterLiveSkill == null)
				{
					masterLiveSkill = (_liveSkill = SingletonBase<MasterLoader>.Instance.GetLiveSkill(MasterMemberCard.LiveSkillID));
				}
				return masterLiveSkill;
			}
		}

		public int LiveSkillLevel => _liveSkillLevel;

		public MasterGekisouSkill GekisouSkill
		{
			get
			{
				MasterGekisouSkill masterGekisouSkill = _gekisouSkill;
				if (masterGekisouSkill == null)
				{
					masterGekisouSkill = (_gekisouSkill = SingletonBase<MasterLoader>.Instance.GetGekisouSkill(MasterMemberCard.GekisouSkillID));
				}
				return masterGekisouSkill;
			}
		}

		public int GekisouSkillLevel => _performanceSkillLevel;

		private MasterMemberCardLevel CurrentMemberCardLevel
		{
			get
			{
				MasterMemberCardLevel currentMemberCardLevel = _currentMemberCardLevel;
				if (currentMemberCardLevel == null)
				{
					UpdateLevel();
					currentMemberCardLevel = _currentMemberCardLevel;
				}
				return currentMemberCardLevel;
			}
		}

		private MasterMemberCardLevel AchievableMemberCardLevel => (from x in SingletonBase<MasterLoader>.Instance.Get<MasterMemberCardLevelBox>().AsValueEnumerable()
			where x.Level <= LimitLevel
			orderby x.Level descending
			select x).First();

		private MasterMemberCardAwake CurrentMemberCardAwake
		{
			get
			{
				MasterMemberCardAwakeBox masterMemberCardAwakeBox = SingletonBase<MasterLoader>.Instance.Get<MasterMemberCardAwakeBox>();
				MasterMemberCard masterMemberCard = MasterMemberCard;
				return masterMemberCardAwakeBox.GetMemberCardAwakeByGroupAndAwakeCount(awakeCount: _awakeCount, group: masterMemberCard.MemberCardAwakeGroup);
			}
		}

		private MasterMemberCardRank CurrentMemberCardRank
		{
			get
			{
				MasterMemberCardRankBox masterMemberCardRankBox = SingletonBase<MasterLoader>.Instance.Get<MasterMemberCardRankBox>();
				MasterMemberCard masterMemberCard = MasterMemberCard;
				return masterMemberCardRankBox.GetByGroupAndRank(rank: _rank, group: masterMemberCard.MemberCardRankGroup);
			}
		}

		private MasterMemberCardLevelLimit CurrentMemberCardLevelLimit
		{
			get
			{
				MasterMemberCardLevelLimitBox masterMemberCardLevelLimitBox = SingletonBase<MasterLoader>.Instance.Get<MasterMemberCardLevelLimitBox>();
				MasterMemberCard masterMemberCard = MasterMemberCard;
				return masterMemberCardLevelLimitBox.GetByRarityAndAwakeCount(awakeCount: _awakeCount, rarity: masterMemberCard.Rarity);
			}
		}

		public ParamCardType ParamCardType => (ParamCardType)MasterMemberCard.CardType;

		public CardType CardType => MasterMemberCard.CardType;

		public MusicType MusicType => (MusicType)MasterMemberCard.CardType;

		public int LimitLevel => CurrentMemberCardLevelLimit.LimitLevel;

		public int Rank => _rank;

		public int RankGroup => MasterMemberCard.MemberCardRankGroup;

		public IReadOnlyList<long> BestMusicTagIds => MasterMemberCard.BestMusicTagIDs;

		public int CharacterRank => SingletonBase<LocalData>.Instance.Cache.Player.GetCharacter(_character?.GetMasterID() ?? 0L)?.Rank.Value ?? 1;

		public int CharacterTotalRank => SingletonBase<LocalData>.Instance.Cache.Player.CharacterTotalRank;

		public CardPower Power
		{
			get
			{
				if (CurrentMemberCardLevel == null)
				{
					UpdateLevel();
				}
				CardPower cardPower = CurrentMemberCardLevel.CalcPower(MasterMemberCard.PerformancePowerMax, MasterMemberCard.TechnicPowerMax, MasterMemberCard.VisualPowerMax);
				CardPower cardPower2 = CurrentMemberCardAwake.CalcPowerBonus(MasterMemberCard.PerformancePowerMax, MasterMemberCard.TechnicPowerMax, MasterMemberCard.VisualPowerMax);
				CardPower cardPower3 = CurrentMemberCardRank.CalcPowerBonus(MasterMemberCard.PerformancePowerMax, MasterMemberCard.TechnicPowerMax, MasterMemberCard.VisualPowerMax);
				CardPower cardPower4 = SingletonBase<LocalData>.Instance.Cache.Player.CalcMemoryPowerBonus(this);
				return cardPower + cardPower2 + cardPower3 + cardPower4;
			}
		}

		public MemberCard(long masterId, int exp, int awakeCount, int rank, int liveSkillLevel, int performanceSkillLevel, DateTime gainAt)
		{
			_masterId = masterId;
			_exp = exp;
			_awakeCount = awakeCount;
			_rank = rank;
			_liveSkillLevel = liveSkillLevel;
			_performanceSkillLevel = performanceSkillLevel;
			_gainAtUtc = gainAt;
			ClampExpByLevelLimit();
			UpdateLevel();
		}

		public bool HasTag(long tagId)
		{
			return BestMusicTagIds.AsValueEnumerable().Contains(tagId);
		}

		private void UpdateLevel()
		{
			MasterMemberCardLevelBox masterMemberCardLevelBox = SingletonBase<MasterLoader>.Instance.Get<MasterMemberCardLevelBox>();
			MasterMemberCard masterMemberCard = MasterMemberCard;
			_currentMemberCardLevel = masterMemberCardLevelBox.GetMemberCardLevelByGroupAndExp(exp: _exp, group: masterMemberCard.MemberCardLevelGroup);
		}

		private void ClampExpByLevelLimit()
		{
			MasterMemberCardLevel achievableMemberCardLevel = AchievableMemberCardLevel;
			int exp = _exp;
			int exp2 = achievableMemberCardLevel.Exp;
			if (exp > exp2)
			{
				_exp = exp2;
			}
		}
	}
}
