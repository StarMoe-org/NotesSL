using UnityEngine;

namespace Fwk.UI
{
	[RequireComponent(typeof(RectTransform))]
	public abstract class UIPart : MonoBehaviour
	{
		private RectTransform _rectTransformCache;

		private bool _isKilled;

		public RectTransform RectTransform
		{
			get
			{
				if (_rectTransformCache == null)
				{
					Transform transform = base.transform;
					if (transform is null)
					{
						return null;
					}
					return transform as RectTransform;
				}
				return _rectTransformCache;
			}
		}

		public void Kill()
		{
			if (!_isKilled)
			{
				_rectTransformCache = null;
				_isKilled = true;
				OnKilled();
			}
		}

		protected virtual void OnKilled()
		{
		}

		protected void OnDestroy()
		{
			Kill();
		}

		public void Show()
		{
			gameObject.SetActiveFast(active: true);
			OnShown();
		}

		protected virtual void OnShown()
		{
		}

		public void Hide()
		{
			gameObject.SetActiveFast(active: false);
			OnHidden();
		}

		protected virtual void OnHidden()
		{
		}
	}
}
