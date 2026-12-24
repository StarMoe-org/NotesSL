using UnityEngine;

namespace Live2D.Cubism.Rendering.Masking
{
	public struct CubismMaskTransform
	{
		private static int _uniqueId;

		public Vector2 Offset;

		public float Scale;

		internal static int UniqueId
		{
			get
			{
				int num = _uniqueId;
				if (num >= 1025)
				{
					_uniqueId = 0;
					num = 0;
				}
				_uniqueId = num + 1;
				return num + 1;
			}
		}
	}
}
