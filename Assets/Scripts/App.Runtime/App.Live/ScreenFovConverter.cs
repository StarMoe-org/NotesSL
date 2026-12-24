using System;
using Cpp2CS;
using UnityEngine;

namespace App.Live
{
	public static class ScreenFovConverter
	{
		public static Vector2 ConvertScreenPosition(Vector2 originalPos, float origFov, int origWidth, int origHeight, float newFov, int newWidth, int newHeight)
		{
			float num = NativeImports.tanf(newFov * 0.5f * (MathF.PI / 180f));
			float num2 = NativeImports.tanf(origFov * 0.5f * (MathF.PI / 180f));
			float num3 = ((!((float)newWidth / (float)origWidth < (float)newHeight / (float)origHeight)) ? ((float)newHeight / (float)origHeight) : ((float)newWidth / (float)origWidth)) * (num / num2);
			return new Vector2
			{
				x = originalPos.x * num3,
				y = originalPos.y * num3
			};
		}
	}
}
