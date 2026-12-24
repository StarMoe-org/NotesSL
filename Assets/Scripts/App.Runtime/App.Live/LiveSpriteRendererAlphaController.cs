using System;
using UnityEngine;

namespace App.Live
{
	public class LiveSpriteRendererAlphaController : MonoBehaviour
	{
		[SerializeField]
		private SpriteRenderer[] _renderers;

		[SerializeField]
		private float _baseAlpha = 1f;

		[SerializeField]
		private float _animationAlpha = 1f;

		private float _prevAnimationAlpha;

		public void SetBaseAlpha(float alpha)
		{
			_baseAlpha = alpha;
			_prevAnimationAlpha = -1f;
			UpdateColor();
		}

		public void SetAnimationAlpha(float alpha)
		{
			_animationAlpha = alpha;
			UpdateColor();
		}

		public void Update()
		{
			float animationAlpha = _animationAlpha;
			float prevAnimationAlpha = _prevAnimationAlpha;
			float num = ((!(Math.Abs(prevAnimationAlpha) > Math.Abs(animationAlpha))) ? Math.Abs(animationAlpha) : Math.Abs(prevAnimationAlpha)) * 1E-06f;
			float epsilon = Mathf.Epsilon;
			if (!(Math.Abs(animationAlpha - prevAnimationAlpha) < ((!(num > epsilon * 8f)) ? (epsilon * 8f) : num)))
			{
				UpdateColor();
			}
		}

		private void UpdateColor()
		{
			Span<SpriteRenderer> span = _renderers.AsSpan();
			if (span.Length >= 1)
			{
				int num = span.Length;
				int num2 = 0;
				while (true)
				{
					SpriteRenderer spriteRenderer = span[num2];
					Color color = spriteRenderer.color;
					float baseAlpha = _baseAlpha;
					float animationAlpha = _animationAlpha;
					spriteRenderer.color = new Color
					{
						r = color.r,
						g = color.g,
						b = color.b,
						a = baseAlpha * animationAlpha
					};
					if (num == 1)
					{
						break;
					}
					num2++;
					num += -1;
				}
				_prevAnimationAlpha = _animationAlpha;
			}
			else
			{
				_prevAnimationAlpha = _animationAlpha;
			}
		}
	}
}
