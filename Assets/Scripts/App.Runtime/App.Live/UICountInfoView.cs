using System.Collections.Generic;
using UnityEngine;

namespace App.Live
{
	public class UICountInfoView : MonoBehaviour
	{
		[SerializeField]
		private UICountInfoElement _infoElement;

		[SerializeField]
		private int _elementCount = 3;

		private readonly List<UICountInfoElement> _reusableInfoElements = new List<UICountInfoElement>();

		private int _currentIndex;

		public bool Pause
		{
			set
			{
				foreach (UICountInfoElement reusableInfoElement in _reusableInfoElements)
				{
					reusableInfoElement.Pause = value;
				}
			}
		}

		public void Initialize()
		{
			_infoElement.Hide();
			if (_elementCount >= 1)
			{
				int num = 0;
				while (true)
				{
					UICountInfoElement uICountInfoElement = Object.Instantiate(_infoElement, transform);
					_reusableInfoElements.Add(uICountInfoElement);
					uICountInfoElement.Hide();
					if (num + 1 >= _elementCount)
					{
						break;
					}
					num++;
				}
				_infoElement.gameObject.SetActiveFast(active: false);
			}
			else
			{
				_infoElement.gameObject.SetActiveFast(active: false);
			}
		}

		public void ShowCount(int count)
		{
			PopReusableInfoElement().Play(count);
		}

		private UICountInfoElement PopReusableInfoElement()
		{
			UICountInfoElement result = _reusableInfoElements[_currentIndex];
			int currentIndex = _currentIndex;
			_currentIndex = ((currentIndex + 1 < _elementCount) ? (currentIndex + 1) : 0);
			return result;
		}
	}
}
