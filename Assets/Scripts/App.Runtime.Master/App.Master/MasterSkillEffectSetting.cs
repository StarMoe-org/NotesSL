using System;
using App.LiveLogic.Skill;
using Fwk.Master;
using UnityEngine;

namespace App.Master
{
	[Serializable]
	public sealed class MasterSkillEffectSetting : MasterDataModel<long>
	{
		[Header("スキル効果種別")]
		[SerializeField]
		private SkillEffectType _skillEffectType;

		[Header("効果名")]
		[SerializeField]
		private string _nameTextId;

		[Header("フェーズ")]
		[SerializeField]
		private int _phase;

		public SkillEffectType SkillEffectType => _skillEffectType;

		public string NameTextId => _nameTextId;

		public int Phase => _phase;
	}
}
