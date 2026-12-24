using System;
using Fwk.UI;
using UnityEngine;

namespace App.UI
{
	public class UILivePauseDialogWidget : UIDialogWidget
	{
		[SerializeField]
		private UIToggleGroup? _challengeAssistToggleGroup;

		[SerializeField]
		private GameObject? _challengeAssistArea;

		private Action<DialogButtonType>? _onButtonTapped;

		private RenderMode _originalRenderMode;

		protected override void Awake()
		{
			base.Awake();
			RegisterButtonTappedFunction(OnButtonTapped);
		}

		public void Init(Action<DialogButtonType> onButtonTapped)
		{
			Init();
			_onButtonTapped = onButtonTapped;
		}

		public void SetOnButtonTapped(Action<DialogButtonType> onButtonTapped)
		{
			_onButtonTapped = onButtonTapped;
		}

		public void SetupChallengeAssistToggles(bool showToggles, int selectedIndex, Action<int, bool>? onToggleChanged)
		{
			if (_challengeAssistArea != null)
			{
				_challengeAssistArea.SetActiveFast(showToggles);
			}
			if (showToggles && !(_challengeAssistToggleGroup == null))
			{
				if (onToggleChanged != null)
				{
					_challengeAssistToggleGroup.RegisterToggleFunction(onToggleChanged);
				}
				_challengeAssistToggleGroup.SetToggle(selectedIndex, isOn: true);
			}
		}

		public void DisableBlur()
		{
			SetUseBlur(useBlur: false);
		}

		public void SetOverlay()
		{
			_originalRenderMode = GetRenderMode();
			SetRenderMode(RenderMode.ScreenSpaceOverlay);
		}

		public void RestoreRenderMode()
		{
			SetRenderMode(_originalRenderMode);
		}

		private void OnButtonTapped(DialogButtonType type)
		{
			_onButtonTapped?.Invoke(type);
		}

		protected override void OnKilled()
		{
			_onButtonTapped = null;
			if (_challengeAssistToggleGroup != null)
			{
				_challengeAssistToggleGroup.UnregisterToggleFunction();
			}
			base.OnKilled();
		}
	}
}
