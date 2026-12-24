using UnityEngine;

namespace Fwk.UI
{
	[RequireComponent(typeof(UIButton))]
	public class ButtonActiveState : ButtonState
	{
		[Header("表示変更対象のオブジェクト")]
		[SerializeField]
		private GameObject _target;

		[Header("通常時の表示")]
		[SerializeField]
		private bool _normaledActive = true;

		[Header("ハイライト時の表示")]
		[SerializeField]
		private bool _highlightedActive = true;

		[Header("タップ時の表示")]
		[SerializeField]
		private bool _pressedActive = true;

		[Header("選択時の表示")]
		[SerializeField]
		private bool _selectedActive = true;

		[Header("無効化時の表示")]
		[SerializeField]
		private bool _disabledActive = true;

		private bool _defaultActive;

		protected override void OnSoftReset()
		{
			ResetActive();
		}

		protected override void OnInit()
		{
			if (_target != null)
			{
				_defaultActive = _target.activeSelf;
			}
		}

		protected override void OnChangeNormalState()
		{
			if (_target != null)
			{
				_target.SetActiveFast(_normaledActive);
			}
		}

		protected override void OnChangeHighlightState()
		{
			if (_target != null)
			{
				_target.SetActiveFast(_highlightedActive);
			}
		}

		public override void OnChangePressedState()
		{
			if (_target != null)
			{
				_target.SetActiveFast(_pressedActive);
			}
		}

		protected override void OnChangeSelectedState()
		{
			if (_target != null)
			{
				_target.SetActiveFast(_selectedActive);
			}
		}

		protected override void OnChangeDisabledState()
		{
			if (_target != null)
			{
				_target.SetActiveFast(_disabledActive);
			}
		}

		private void ResetActive()
		{
			if (_target != null)
			{
				_target.SetActiveFast(_defaultActive);
			}
		}
	}
}
