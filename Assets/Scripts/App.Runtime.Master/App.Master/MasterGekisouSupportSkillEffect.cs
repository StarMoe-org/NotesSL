using System;
using System.Collections.Generic;
using App.LiveLogic.Skill;
using Fwk.Master;
using UnityEngine;

namespace App.Master
{
	[Serializable]
	public sealed class MasterGekisouSupportSkillEffect : MasterDataModel<long>, ISkillEffectData
	{
		[Header("撃奏スキルID")]
		[SerializeField]
		private long _gekisouSupportSkillID;

		[Header("スキルレベル")]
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

		[Header("スキルターゲットIDs")]
		[SerializeField]
		private List<long> _skillTargetIDs;

		[Header("効果タイプ")]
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

		[Header("効果上限")]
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

		public long GekisouSupportSkillID => _gekisouSupportSkillID;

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

		public long ParentSkillId => _gekisouSupportSkillID;

		public IReadOnlyList<long> SkillTargetIds => _skillTargetIDs;
	}
}
