using System;
using App.LiveBase;
using Fwk.Master;
using UnityEngine;

namespace App.Master
{
	[Serializable]
	public sealed class MasterLiveComboScoreBonus : MasterDataModel<long>
	{
		[Header("コンボ種別")]
		[SerializeField]
		private ComboBonusType _comboBonusType;

		[Header("達成コンボ数")]
		[SerializeField]
		private int _requiredComboCount;

		[Header("獲得係数")]
		[SerializeField]
		private float _bonusFactor;

		public ComboBonusType ComboBonusType => _comboBonusType;

		public int RequiredComboCount => _requiredComboCount;

		public float BonusFactor => _bonusFactor;
	}
}
