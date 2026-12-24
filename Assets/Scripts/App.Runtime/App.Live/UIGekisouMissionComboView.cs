using SiriusAsset;
using UnityEngine;

namespace App.Live
{
	public class UIGekisouMissionComboView : GekisouMissionComboViewBase
	{
		[SerializeField]
		private UISpriteFloatNumberView _gekisouMissionComboScaleCount;

		[SerializeField]
		private UISpriteNumberView _gekisouMissionComboCount;

		[Header("スキル等による直接加算量の表示（配置位置に固定表示）")]
		[SerializeField]
		private UIGekisouSkillAddedValueView _addedValueView;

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
