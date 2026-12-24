using UnityEngine;

namespace App.Live
{
	public class WorldLayoutSuffixElement : MonoBehaviour
	{
		[SerializeField]
		private WorldHorizontalLayoutGroup _layoutGroup;

		[SerializeField]
		private float _offsetPixelX;

		public float LayoutedLocalX { get; private set; }

		public void SetActive(bool isActive)
		{
			gameObject.SetActiveFast(isActive);
			if (isActive)
			{
				_layoutGroup.Layout();
			}
		}

		internal void ApplyPosition(float contentRightPixelX, int pixelsPerUnit)
		{
			if (gameObject.activeSelf)
			{
				Vector3 localPosition = transform.localPosition;
				float offsetPixelX = _offsetPixelX;
				transform.localPosition = new Vector3
				{
					x = (offsetPixelX + contentRightPixelX) / (float)pixelsPerUnit,
					y = localPosition.y,
					z = localPosition.z
				};
				LayoutedLocalX = (offsetPixelX + contentRightPixelX) / (float)pixelsPerUnit;
			}
		}
	}
}
