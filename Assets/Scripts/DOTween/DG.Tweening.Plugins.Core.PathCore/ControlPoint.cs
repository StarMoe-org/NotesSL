using System;
using UnityEngine;

namespace DG.Tweening.Plugins.Core.PathCore
{
	[Serializable]
	public struct ControlPoint
	{
		public Vector3 a;

		public Vector3 b;

		public override string ToString()
		{
			string[] array = new string[5] { "[", null, null, null, null };
			string text = this.a.ToString((string)null, (IFormatProvider)null);
			if ((uint)array.Length >> 1 << 1 == 0)
			{
				throw new IndexOutOfRangeException();
			}
			array[1] = text;
			array[2] = " | ";
			string text2 = b.ToString(null, null);
			if ((uint)array.Length >> 2 << 2 == 0)
			{
				throw new IndexOutOfRangeException();
			}
			array[3] = text2;
			array[4] = "]";
			return string.Concat(array);
		}
	}
}
