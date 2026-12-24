using System;
using System.Collections.Generic;
using App.CardParameter;
using App.LiveLogic;
using App.Master;
using App.Sort;
using App.Utility;
using Cysharp.Text;
using Fwk.Generic;
using UnityEngine;
using ZLinq;

namespace App.Local
{
	[Serializable]
	public class SupportCard : IReadOnlySupportCard, ISupportData, ISupportCardData, ILiveSupportUserData, IAcquired, IRelease, ICardRarity, ICardPower, ILevel, IRank, IIdentifier, IEditableSupportCard
	{
		[SerializeField]
		private long _masterId;

		[SerializeField]
		private int _exp;

		[SerializeField]
		private int _rank;

		[NonSerialized]
		private MasterSupportCard? _masterSupportCard;

		private MasterSupportCardLevel? _currentSupportCardLevel;

		private MasterSupportCard MasterSupportCard
		{
			get
			{
				MasterSupportCard masterSupportCard = _masterSupportCard;
				if (masterSupportCard == null)
				{
					masterSupportCard = (_masterSupportCard = SingletonBase<MasterLoader>.Instance.GetSupportCard(_masterId));
				}
				return masterSupportCard;
			}
		}

		public int ID => (int)_masterId;

		public long MasterSupportCardId => _masterId;

		public long MasterSupportCardAssetId => MasterSupportCard.AssetID;

		private MasterSupportCardLevel CurrentSupportCardLevel
		{
			get
			{
				MasterSupportCardLevel currentSupportCardLevel = _currentSupportCardLevel;
				if (currentSupportCardLevel == null)
				{
					UpdateLevel();
					currentSupportCardLevel = _currentSupportCardLevel;
				}
				return currentSupportCardLevel;
			}
		}

		private MasterSupportCardRank CurrentSupportCardRank
		{
			get
			{
				MasterSupportCardRankBox masterSupportCardRankBox = SingletonBase<MasterLoader>.Instance.Get<MasterSupportCardRankBox>();
				MasterSupportCard masterSupportCard = MasterSupportCard;
				return masterSupportCardRankBox.GetByGroupAndRank(rank: _rank, group: masterSupportCard.SupportCardRankGroup);
			}
		}

		public int Rank => _rank;

		public int RankGroup => MasterSupportCard.SupportCardRankGroup;

		public CardPower PowerBonusPercent => CurrentSupportCardLevel.CalcPower(MasterSupportCard.PerformancePowerMax, MasterSupportCard.TechnicPowerMax, MasterSupportCard.VisualPowerMax);

		public ParamCardType ParamCardType => (ParamCardType)MasterSupportCard.CardType;

		public long SupportSkillId01 => MasterSupportCard.SupportSkillId01;

		public long SupportSkillId02 => MasterSupportCard.SupportSkillId02;

		public int SupportSkill01Level => CurrentSupportCardRank.SupportSkill01Level;

		public int SupportSkill02Level => CurrentSupportCardRank.SupportSkill02Level;

		public long GekisouSupportSkillId01 => MasterSupportCard.GekisouSupportSkillId01;

		public long GekisouSupportSkillId02 => MasterSupportCard.GekisouSupportSkillId02;

		public int GekisouSupportSkill01Level => CurrentSupportCardRank.GekisouSupportSkill01Level;

		public int GekisouSupportSkill02Level => CurrentSupportCardRank.GekisouSupportSkill02Level;

		private void UpdateLevel()
		{
			MasterSupportCardLevelBox masterSupportCardLevelBox = SingletonBase<MasterLoader>.Instance.Get<MasterSupportCardLevelBox>();
			MasterSupportCard masterSupportCard = MasterSupportCard;
			_currentSupportCardLevel = masterSupportCardLevelBox.GetByGroupAndExp(exp: _exp, group: masterSupportCard.SupportCardLevelGroup);
		}
	}
}
