using System;
using Live2D.Cubism.Core;

namespace Live2D.Cubism.Framework
{
	public static class CubismParameterExtensionMethods
	{
		public static void AddToValue(this CubismParameter parameter, float value, float weight = 1f)
		{
			if (!(parameter == null))
			{
				parameter.OverrideValue(value * weight + parameter.Value);
			}
		}

		public static void MultiplyValueBy(this CubismParameter parameter, float value, float weight = 1f)
		{
			if (!(parameter == null))
			{
				parameter.OverrideValue(((value + -1f) * weight + 1f) * parameter.Value);
			}
		}

		public static void OverrideValue(this CubismParameter parameter, float value, float weight = 1f)
		{
			if (!(parameter == null))
			{
				parameter.Value = ((!parameter.IsRepeat()) ? parameter.GetParameterClampValue(value) : parameter.GetParameterRepeatValue(value)) * weight + (1f - weight) * parameter.Value;
			}
		}

		public static void BlendToValue(this CubismParameter self, CubismParameterBlendMode mode, float value, float weight = 1f)
		{
			if (!(self == null))
			{
				switch (mode)
				{
				case CubismParameterBlendMode.Additive:
					self.AddToValue(value, weight);
					break;
				default:
					self.OverrideValue(value * weight + (1f - weight) * self.Value);
					break;
				case CubismParameterBlendMode.Multiply:
					self.MultiplyValueBy(value, weight);
					break;
				}
			}
		}

		public static void BlendToValue(this CubismParameter[] self, CubismParameterBlendMode mode, float value, float weight = 1f)
		{
			if (self == null)
			{
				return;
			}
			Span<CubismParameter> span = self.AsSpan();
			switch (mode)
			{
			case CubismParameterBlendMode.Multiply:
			{
				if (span.Length < 1)
				{
					return;
				}
				long num3 = (uint)span.Length;
				int num4 = 0;
				while (true)
				{
					span[num4].MultiplyValueBy(value, weight);
					if (num3 == 1L)
					{
						break;
					}
					num4++;
					num3 += -1L;
				}
				return;
			}
			case CubismParameterBlendMode.Additive:
			{
				if (span.Length < 1)
				{
					return;
				}
				long num = (uint)span.Length;
				int num2 = 0;
				while (true)
				{
					span[num2].AddToValue(value, weight);
					if (num == 1L)
					{
						break;
					}
					num2++;
					num += -1L;
				}
				return;
			}
			}
			if (span.Length < 1)
			{
				return;
			}
			long num5 = (uint)span.Length;
			int num6 = 0;
			while (true)
			{
				span[num6].OverrideValue(value, weight);
				if (num5 == 1L)
				{
					break;
				}
				num6++;
				num5 += -1L;
			}
		}
	}
}
