using Fwk.UI;
using UnityEngine;
using UnityEngine.UI;

namespace App.Live
{
	public class UILuckGauge : MonoBehaviour
	{
		[SerializeField]
		private UISlider _gaugeSlider;

		[SerializeField]
		private Image _rushGaugeImage;

		[SerializeField]
		private Animator _animator;

		public void Initialize()
		{
			_gaugeSlider.Setup(0f, 1f, 0f);
		}

		public void SetGauge(float normalizedValue, bool isRush = false)
		{
			if (isRush)
			{
				_animator.Play(0, -1, 0f);
			}
			_gaugeSlider.SetValue((normalizedValue < 0f) ? 0f : ((!(normalizedValue > 1f)) ? normalizedValue : 1f));
			if (_rushGaugeImage.enabled)
			{
				_rushGaugeImage.fillAmount = ((normalizedValue < 0f) ? 0f : ((!(normalizedValue > 1f)) ? normalizedValue : 1f));
			}
		}

		public void SetRushMode(bool isOn)
		{
			_rushGaugeImage.enabled = isOn;
			_rushGaugeImage.fillAmount = (isOn ? _gaugeSlider.Value : 0f);
		}
	}
}
