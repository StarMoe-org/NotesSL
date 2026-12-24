using System;
using UnityEngine;

namespace App.Live.Background
{
	public class BlinkLight : MonoBehaviour
	{
		[Serializable]
		private class LightTypeIndex
		{
			public SpriteRenderer Renderer;

			public int ColorIndex;
		}

		[SerializeField]
		private LightTypeIndex[] _lights = Array.Empty<LightTypeIndex>();

		[SerializeField]
		private int _sortingOrder = 7000;

		[SerializeField]
		private float _scatter = 1f;

		public void Initialize()
		{
			SetSortingOrder(_sortingOrder);
		}

		private void SetSortingOrder(int order)
		{
			Span<LightTypeIndex> span = _lights.AsSpan();
			if (span.Length < 1)
			{
				return;
			}
			int num = span.Length;
			int num2 = 0;
			while (true)
			{
				span[num2].Renderer.sortingOrder = order;
				if (num == 1)
				{
					break;
				}
				num2++;
				num += -1;
			}
		}

		public void SetColors(ReadOnlySpan<Color> colors)
		{
			if (colors.Length == 0)
			{
				return;
			}
			LightTypeIndex[] lights = _lights;
			int num = 0;
			long num2 = 0L;
			while (true)
			{
				if (num >= lights.Length)
				{
					return;
				}
				LightTypeIndex lightTypeIndex = lights[(nint)num2];
				int colorIndex = lightTypeIndex.ColorIndex;
				if ((uint)colorIndex >= (uint)colors.Length)
				{
					throw new IndexOutOfRangeException();
				}
				SpriteRenderer renderer = lightTypeIndex.Renderer;
				if (renderer is null)
				{
					break;
				}
				float g = colors[colorIndex].g;
				float b = colors[colorIndex].b;
				float r = colors[colorIndex].r;
				Color color = renderer.color;
				renderer.color = new Color
				{
					r = r,
					g = g,
					b = b,
					a = color.a
				};
				lights = _lights;
				num++;
				num2++;
			}
			throw new NullReferenceException();
		}

		public void SetAlpha(float alpha)
		{
			Span<LightTypeIndex> span = _lights.AsSpan();
			if (span.Length < 1)
			{
				return;
			}
			int num = span.Length;
			int num2 = 0;
			while (true)
			{
				SpriteRenderer renderer = span[num2].Renderer;
				Color color = renderer.color;
				renderer.color = new Color
				{
					r = color.r,
					g = color.g,
					b = color.b,
					a = alpha
				};
				if (num == 1)
				{
					break;
				}
				num2++;
				num += -1;
			}
		}
	}
}
