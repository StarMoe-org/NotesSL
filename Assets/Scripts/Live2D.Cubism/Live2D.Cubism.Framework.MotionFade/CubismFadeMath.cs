using System;
using Cpp2CS;

namespace Live2D.Cubism.Framework.MotionFade
{
	public static class CubismFadeMath
	{
		public static float GetEasingSine(float value)
		{
			if (value < 0f)
			{
				return 0f;
			}
			if (value > 1f)
			{
				return 1f;
			}
			return (float)(0.5 - NativeImports.cos(value * MathF.PI) * 0.5);
		}
	}
}
