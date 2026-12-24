using UnityEngine;

namespace App.Live
{
	public class WorldLayoutGroupElement : MonoBehaviour
	{
		[SerializeField]
		private Vector2 _pixelsize = new Vector2
		{
			x = 100f,
			y = 100f
		};

		public Vector2 PixelSize => _pixelsize;

		public bool IsActive => gameObject.activeSelf;

		public float LayoutedLeftLocalX { get; private set; }

		public float LayoutedRightLocalX { get; private set; }

		internal void ApplyLayoutedRange(float leftPixelX, float rightPixelX, int pixelsPerUnit)
		{
			LayoutedLeftLocalX = leftPixelX / (float)pixelsPerUnit;
			LayoutedRightLocalX = rightPixelX / (float)pixelsPerUnit;
		}
	}
}
