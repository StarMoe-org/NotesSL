using UnityEngine;

namespace Fwk.UI
{
	public class UIToggle : UIToggleBase
	{
		[SerializeField]
		private GameObject _checked;

		[SerializeField]
		private GameObject _unchecked;

		[SerializeField]
		private UIText _message;

		protected override void SwitchObjects(bool isOn)
		{
			_checked.SetActiveFast(isOn);
			if ((bool)_unchecked)
			{
				_unchecked.SetActiveFast(!isOn);
			}
		}
	}
}
