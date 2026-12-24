using System;
using System.Collections.Generic;
using App.LiveLogic.Skill;
using Fwk.Generic;
using Fwk.Master;
using UnityEngine;

namespace App.Master
{
	[Serializable]
	public sealed class MasterLeaderSkillEffect : MasterDataModel<long>, ISkillEffectData
	{
		[Header("リーダースキルID")]
		[SerializeField]
		private long _leaderSkillID;

		[Header("スキルレベル")]
		[SerializeField]
		private int _level;

		[Header("コンディショングループ")]
		[SerializeField]
		private int _skillConditionGroup;

		[Header("スキルターゲットID")]
		[SerializeField]
		private List<long> _skillTargetIDs;

		[Header("効果タイプ")]
		[SerializeField]
		private SkillEffectType _skillEffectType;

		[Header("効果値")]
		[SerializeField]
		private int _effectValue;

		[Header("累積コンディションID")]
		[SerializeField]
		private long _skillCumulativeConditionID;

		[Header("効果の発動回数上限")]
		[SerializeField]
		private int _effectExecuteLimitCount;

		[Header("効果の発動回数をリセットする条件")]
		[SerializeField]
		private int _effectExecuteLimitResetConditionGroup;

		public long LeaderSkillID => _leaderSkillID;

		public int Level => _level;

		public int SkillConditionGroup => _skillConditionGroup;

		public List<long> SkillTargetIDs => _skillTargetIDs;

		public SkillEffectType SkillEffectType => _skillEffectType;

		public int EffectValue => _effectValue;

		public long SkillCumulativeConditionID => _skillCumulativeConditionID;

		public int EffectExecuteLimitCount => _effectExecuteLimitCount;

		public int EffectExecuteLimitResetConditionGroup => _effectExecuteLimitResetConditionGroup;

		public long ID => GetMasterID();

		public long ParentSkillId => _leaderSkillID;

		public int SkillTriggerConditionGroup => -1;

		public SkillTriggerType SkillTriggerType => SkillTriggerType.OneShot;

		public int SkillReleaseConditionGroup => -1;

		public IReadOnlyList<long> SkillTargetIds => _skillTargetIDs;

		public float ActivationTimeSecond => -1f;

		public int MaxEffectValue => -1;

		public int MaxCumulativeCount => -1;

		public int EffectLimitCount => -1;
	}
}
