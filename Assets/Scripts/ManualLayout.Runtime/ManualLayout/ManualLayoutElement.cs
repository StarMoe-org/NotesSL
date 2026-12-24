using UnityEngine;

namespace ManualLayout
{
	public class ManualLayoutElement : ManualLayoutUIBehaviour
	{
		[SerializeField]
		private bool _controlSize;

		public bool ControlSize => _controlSize;

		public Vector2 Size
		{
			get
			{
				Rect rect = RectTransform.rect;
				return new Vector2
				{
					x = rect.width,
					y = rect.height
				};
			}
		}

		public override bool IsActive()
		{
			return gameObject.activeSelf;
		}
	}
}
