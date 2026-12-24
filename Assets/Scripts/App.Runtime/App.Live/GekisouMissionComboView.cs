using SiriusAsset;
using UnityEngine;

namespace App.Live
{
	public class GekisouMissionComboView : GekisouMissionComboViewBase
	{
		[SerializeField]
		private WorldSpriteFloatNumberView _gekisouMissionComboScaleCount;

		[SerializeField]
		private WorldSpriteNumberView _gekisouMissionComboCount;

		[Header("スキル等による直接加算量の表示（コンボ数の右端に追従）")]
		[SerializeField]
		private GekisouSkillAddedValueView _addedValueView;

		public override void SetSpriteAssets(GekisouNumberSpriteAsset numberSpriteAsset)
		{
			if (!(numberSpriteAsset == null))
			{
				_gekisouMissionComboScaleCount.SetSprites(numberSpriteAsset.DigitSprites, numberSpriteAsset.DecimalPointSprite);
				_gekisouMissionComboCount.SetSprites(numberSpriteAsset.DigitSprites);
				_addedValueView.SetSpriteAssets(numberSpriteAsset);
			}
		}

		protected override void InitializeNumberViews()
		{
			_gekisouMissionComboScaleCount.Initialize();
			_gekisouMissionComboCount.Initialize();
			_addedValueView.Initialize();
		}

		protected override void UpdateComboBonus(float factor)
		{
			_gekisouMissionComboScaleCount.UpdateView(factor);
		}

		protected override void UpdateComboCount(int count)
		{
			_gekisouMissionComboCount.UpdateView(count);
		}

		protected override void ShowAddedCombo(int addedCombo, int simulateTimeMs)
		{
			_addedValueView.Show(addedCombo, simulateTimeMs);
		}

		protected override void UpdateAddedComboLifetime(int simulateTimeMs)
		{
			_addedValueView.ManualUpdate(simulateTimeMs);
		}
	}
}
