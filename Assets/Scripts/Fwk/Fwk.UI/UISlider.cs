using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Fwk.UI
{
	[DisallowMultipleComponent]
	public sealed class UISlider : UIPart, IPointerUpHandler, IEventSystemHandler
	{
		[SerializeField]
		private Slider _slider;

		private Action<float> _onValueChanged;

		private Action<float> _onPointerUp;

		public float Value => _slider.value;

		protected override void OnKilled()
		{
			_onValueChanged = null;
			_onPointerUp = null;
		}

		private void Awake()
		{
			_slider.onValueChanged.AddListener(OnValueChanged);
		}

		public void Setup(float minValue, float maxValue, float value, bool wholeNumbers = false)
		{
			_slider.wholeNumbers = wholeNumbers;
			_slider.minValue = minValue;
			_slider.maxValue = maxValue;
			_slider.value = value;
		}

		public void SetValue(float value)
		{
			_slider.value = value;
		}

		private void OnValueChanged(float value)
		{
			_onValueChanged?.Invoke(value);
		}

		void IPointerUpHandler.OnPointerUp(PointerEventData eventData)
		{
			_onPointerUp?.Invoke(_slider.value);
		}
	}
}
