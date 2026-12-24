using System;
using System.Collections.Generic;
using App.LiveBase;
using App.LiveLogic.Skill;
using Fwk.Generic;
using Fwk.Master;
using UnityEngine;

namespace App.Master
{
	[Serializable]
	public sealed class MasterGekisouSkillEffect : MasterDataModel<long>, ISkillEffectData
	{
		[Header("撃奏スキルID")]
		[SerializeField]
		private long _gekisouSkillID;

		[Header("レベル")]
		[SerializeField]
		private int _level;

		[Header("トリガーコンディショングループ")]
		[SerializeField]
		private int _skillTriggerConditionGroup;

		[Header("トリガー種別")]
		[SerializeField]
		private SkillTriggerType _skillTriggerType;

		[Header("コンディショングループ")]
		[SerializeField]
		private int _skillConditionGroup;

		[Header("スキル終了条件グループ")]
		[SerializeField]
		private int _skillReleaseConditionGroup;

		[Header("スキル対象IDリスト")]
		[SerializeField]
		private List<long> _skillTargetIDs;

		[Header("スキル効果")]
		[SerializeField]
		private SkillEffectType _skillEffectType;

		[Header("効果時間")]
		[SerializeField]
		private float _activationTimeSecond;

		[Header("効果値")]
		[SerializeField]
		private int _effectValue;

		[Header("最大効果値")]
		[SerializeField]
		private int _maxEffectValue;

		[Header("効果発動制限回数")]
		[SerializeField]
		private int _effectLimitCount;

		[Header("累積コンディションID")]
		[SerializeField]
		private long _skillCumulativeConditionID;

		[Header("効果の発動回数上限")]
		[SerializeField]
		private int _effectExecuteLimitCount;

		[Header("効果の発動回数をリセットする条件")]
		[SerializeField]
		private int _effectExecuteLimitResetConditionGroup;

		public long GekisouSkillID => _gekisouSkillID;

		public int Level => _level;

		public int SkillTriggerConditionGroup => _skillTriggerConditionGroup;

		public SkillTriggerType SkillTriggerType => _skillTriggerType;

		public int SkillConditionGroup => _skillConditionGroup;

		public int SkillReleaseConditionGroup => _skillReleaseConditionGroup;

		public SkillEffectType SkillEffectType => _skillEffectType;

		public float ActivationTimeSecond => _activationTimeSecond;

		public int EffectValue => _effectValue;

		public int MaxEffectValue => _maxEffectValue;

		public int EffectLimitCount => _effectLimitCount;

		public long SkillCumulativeConditionID => _skillCumulativeConditionID;

		public int EffectExecuteLimitCount => _effectExecuteLimitCount;

		public int EffectExecuteLimitResetConditionGroup => _effectExecuteLimitResetConditionGroup;

		public long ID => GetMasterID();

		public long ParentSkillId => _gekisouSkillID;

		public IReadOnlyList<long> SkillTargetIds => _skillTargetIDs;

		public int MaxCumulativeCount => -1;

		public string EffectValueLabel
		{
			get
			{
				SkillEffectType skillEffectType = _skillEffectType;
				int effectValue = _effectValue;
				if (skillEffectType == SkillEffectType.GekisouLuckMinimumResult)
				{
					return ((ChanceNoteLotResult)(effectValue + -1)).ToString();
				}
				return effectValue.ToString();
			}
		}
	}
}
