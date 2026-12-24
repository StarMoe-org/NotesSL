using SiriusAsset;
using UnityEngine;

namespace App.Live
{
	public class GekisouMissionJustCountView : GekisouMissionJustCountViewBase
	{
		[SerializeField]
		private WorldSpriteNumberView _gekisouMissionJustCount;

		[SerializeField]
		private WorldSpriteFloatNumberView _justCountFactor;

		[SerializeField]
		[Header("スキル等による直接加算量の表示（JUST数の右端に追従）")]
		private GekisouSkillAddedValueView _addedValueView;

		public override void SetSpriteAssets(GekisouNumberSpriteAsset numberSpriteAsset)
		{
			if (!(numberSpriteAsset == null))
			{
				_gekisouMissionJustCount.SetSprites(numberSpriteAsset.DigitSprites);
				_justCountFactor.SetSprites(numberSpriteAsset.DigitSprites, numberSpriteAsset.DecimalPointSprite);
				_addedValueView.SetSpriteAssets(numberSpriteAsset);
			}
		}

		protected override void InitializeNumberViews()
		{
			_gekisouMissionJustCount.Initialize();
			_justCountFactor.Initialize();
			_addedValueView.Initialize();
		}

		protected override void UpdateJustCount(int count)
		{
			_gekisouMissionJustCount.UpdateView(count);
		}

		protected override void UpdateJustCountBonus(float factor)
		{
			_justCountFactor.UpdateView(factor);
		}

		protected override void ShowAddedJustCount(int addedJustCount, int simulateTimeMs)
		{
			_addedValueView.Show(addedJustCount, simulateTimeMs);
		}

		protected override void UpdateAddedJustCountLifetime(int simulateTimeMs)
		{
			_addedValueView.ManualUpdate(simulateTimeMs);
		}
	}
}
