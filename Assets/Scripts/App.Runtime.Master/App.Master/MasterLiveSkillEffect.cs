using System;
using System.Collections.Generic;
using App.LiveLogic.Skill;
using Fwk.Generic;
using Fwk.Master;
using UnityEngine;
using ZLinq;

namespace App.Master
{
	[Serializable]
	public sealed class MasterLiveSkillEffect : MasterDataModel<long>, ISkillEffectData
	{
		[Header("ライブスキルID")]
		[SerializeField]
		private long _liveSkillID;

		[Header("スキルレベル")]
		[SerializeField]
		private int _level;

		[Header("コンディショングループ")]
		[SerializeField]
		private int _skillConditionGroup;

		[Header("終了コンディショングループ")]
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

		[Header("効果値上限")]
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

		private MasterSkillCumulativeCondition _skillCumulativeCondition;

		private MasterSkillTarget[] _skillTargets;

		public long LiveSkillID => _liveSkillID;

		public int Level => _level;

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

		public long ParentSkillId => _liveSkillID;

		public int SkillTriggerConditionGroup => -1;

		public SkillTriggerType SkillTriggerType => SkillTriggerType.OneShot;

		public IReadOnlyList<long> SkillTargetIds => _skillTargetIDs;

		public MasterSkillCumulativeCondition SkillCumulativeCondition
		{
			get
			{
				MasterSkillCumulativeCondition masterSkillCumulativeCondition = _skillCumulativeCondition;
				if (masterSkillCumulativeCondition == null)
				{
					masterSkillCumulativeCondition = (_skillCumulativeCondition = SingletonBase<MasterLoader>.Instance.GetSkillCumulativeCondition(_skillCumulativeConditionID));
				}
				return masterSkillCumulativeCondition;
			}
		}

		public IReadOnlyList<MasterSkillTarget> SkillTargets
		{
			get
			{
				MasterSkillTarget[] array = _skillTargets;
				if (array == null)
				{
					array = (_skillTargets = MasterSkillTarget.GetTargetsAlloc(_skillTargetIDs));
				}
				return array;
			}
		}
	}
}
