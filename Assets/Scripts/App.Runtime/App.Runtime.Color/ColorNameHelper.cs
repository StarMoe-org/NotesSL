using Fwk.UI;
using UnityEngine;

namespace App.Runtime.Color
{
	public static class ColorNameHelper
	{
		public static string ToHtmlString(this ColorName colorName, string fallback = "FFFFFF")
		{
			if (!(ColorDefinition.Instance != null))
			{
				return fallback;
			}
			if (!ColorDefinition.Instance.TryGetColor(colorName.ToIdentifier(), out var value))
			{
				return fallback;
			}
			return ColorUtility.ToHtmlStringRGB(ILSpyHelper_AsRefReadOnly(value.Color));
			static T ILSpyHelper_AsRefReadOnly<T>(T temp) => temp;
		}

		public static UnityEngine.Color ToColor(this ColorName colorName, UnityEngine.Color fallback)
		{
			float a;
			float b2;
			float g2;
			float r2;
			if (!(ColorDefinition.Instance != null))
			{
				float r = fallback.r;
				float g = fallback.g;
				float b = fallback.b;
				a = fallback.a;
				b2 = b;
				g2 = g;
				r2 = r;
			}
			else
			{
				if (!ColorDefinition.Instance.TryGetColor(colorName.ToIdentifier(), out var value))
				{
					float r3 = fallback.r;
					float g3 = fallback.g;
					float b3 = fallback.b;
					a = fallback.a;
					b2 = b3;
					g2 = g3;
					r2 = r3;
					return new UnityEngine.Color
					{
						r = r2,
						g = g2,
						b = b2,
						a = a
					};
				}
				r2 = value.Color.r;
				g2 = value.Color.g;
				b2 = value.Color.b;
				a = value.Color.a;
			}
			return new UnityEngine.Color
			{
				r = r2,
				g = g2,
				b = b2,
				a = a
			};
		}
	}
}
