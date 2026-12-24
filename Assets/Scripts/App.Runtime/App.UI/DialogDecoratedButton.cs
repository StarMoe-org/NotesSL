using Fwk.UI;
using UnityEngine;

namespace App.UI
{
	public class DialogDecoratedButton : UIPart
	{
		[SerializeField]
		private UIDecoratedNormalButton _oneButton;

		[SerializeField]
		private UIDecoratedNormalButton _twoButton;

		[SerializeField]
		private UIDecoratedNormalButton _threeButton;

		public void ChangeOneButtonAppearance(UIDecoratedNormalButton.AppearanceType appearanceType, bool force = false)
		{
			_oneButton.ChangeAppearance(appearanceType, force);
		}

		public void ChangeTwoButtonAppearance(UIDecoratedNormalButton.AppearanceType appearanceType, bool force = false)
		{
			_twoButton.ChangeAppearance(appearanceType, force);
		}

		public void ChangeThreeButtonAppearance(UIDecoratedNormalButton.AppearanceType appearanceType, bool force = false)
		{
			_threeButton.ChangeAppearance(appearanceType, force);
		}
	}
}
