using System;

namespace App
{
	[Serializable]
	public sealed class SerializeVector2
	{
		public float x;

		public float y;

		public SerializeVector2(float x, float y)
		{
			this.x = x;
			this.y = y;
		}
	}
}
