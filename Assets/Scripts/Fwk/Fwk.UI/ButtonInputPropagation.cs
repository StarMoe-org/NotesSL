using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Fwk.UI
{
	public class ButtonInputPropagation
	{
		private ScrollRect _parentScrollRect;

		private bool _ignoreParentScrollOperation;

		public void SoftReset()
		{
			_ignoreParentScrollOperation = false;
		}

		public void Init(UIPart view)
		{
			if (_parentScrollRect == null)
			{
				_parentScrollRect = view.GetComponentInParent<ScrollRect>(includeInactive: true);
			}
		}

		public void SetParentScrollRect(ScrollRect scrollRect)
		{
			_parentScrollRect = scrollRect;
		}

		public void OnPointerDown(PointerEventData eventData)
		{
			if (CanPropagateToParent())
			{
				_parentScrollRect.OnInitializePotentialDrag(eventData);
			}
		}

		private bool CanPropagateToParent()
		{
			if (_ignoreParentScrollOperation)
			{
				return false;
			}
			return _parentScrollRect != null;
		}
	}
}
