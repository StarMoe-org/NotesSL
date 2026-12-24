using System;
using Fwk.UI;
using UnityEngine;
using UnityEngine.UI;

namespace App.UI
{
	public class UIToggleButtonFrame : UIPart
	{
		public enum ToggleVisualType
		{
			Radio,
			Checkbox
		}

		public enum State
		{
			Active,
			Inactive
		}

		[Serializable]
		internal struct ToggleResourceSet
		{
			public ToggleVisualType VisualType;

			public State State;

			public Sprite ToggleSprite;

			public Sprite ShadowSprite;
		}

		[SerializeField]
		private ToggleVisualType _toggleVisualType;

		[SerializeField]
		private State _state;

		[Header("パターンごとのトグル画像")]
		[SerializeField]
		private ToggleResourceSet[] _toggleImages = Array.Empty<ToggleResourceSet>();

		[Header("設定先参照")]
		[SerializeField]
		private Image _shadowImage;

		[SerializeField]
		private Image _frameImage;

		protected override void OnShown()
		{
			base.OnShown();
		}

		protected override void OnHidden()
		{
			base.OnHidden();
		}
	}
}
