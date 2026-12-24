using System;
using System.Collections.Generic;
using App.LiveLogic.Skill;
using Fwk.Master;
using UnityEngine;

namespace App.Master
{
	[Serializable]
	public sealed class MasterBandItemSkillEffect : MasterDataModel<long>
	{
		[Header("効果タイプ")]
		[SerializeField]
		private SkillEffectType _skillEffectType;

		[Header("効果値")]
		[SerializeField]
		private int _effectValue;

		public SkillEffectType SkillEffectType => _skillEffectType;

		public int EffectValue => _effectValue;
	}
}
