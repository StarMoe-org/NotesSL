using UnityEngine;
using UnityEngine.EventSystems;

namespace ManualLayout
{
	[RequireComponent(typeof(RectTransform))]
	public class ManualLayoutUIBehaviour : UIBehaviour
	{
		[SerializeField]
		private RectTransform _rectTransform;

		public RectTransform RectTransform
		{
			get
			{
				if (_rectTransform == null)
				{
					bool flag = TryGetComponent<RectTransform>(out _rectTransform);
				}
				return _rectTransform;
			}
		}
	}
}
