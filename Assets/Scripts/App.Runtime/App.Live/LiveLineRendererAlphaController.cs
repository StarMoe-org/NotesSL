using System;
using System.Collections.Generic;
using UnityEngine;

namespace App.Live
{
	public class LiveLineRendererAlphaController : MonoBehaviour
	{
		[SerializeField]
		private List<LineRenderer> _renderers;

		[SerializeField]
		private float _baseStartAlpha = 1f;

		[SerializeField]
		private float _baseEndAlpha = 1f;

		[SerializeField]
		private float _animationStartAlpha = 1f;

		[SerializeField]
		private float _animationEndAlpha = 1f;

		private float _prevAnimationStartAlpha;

		private float _prevAnimationEndAlpha;

		public void SetBaseAlpha(float alpha)
		{
			_baseStartAlpha = alpha;
			_baseEndAlpha = alpha;
			_prevAnimationStartAlpha = -1f;
			_prevAnimationEndAlpha = -1f;
			UpdateStartColor();
		}

		public void AddRenderer(LineRenderer targetRenderer)
		{
			_renderers.Add(targetRenderer);
			_prevAnimationStartAlpha = -1f;
			_prevAnimationEndAlpha = -1f;
		}

		public void RemoveRenderer(LineRenderer targetRenderer)
		{
			_renderers.Remove(targetRenderer);
		}

		public void Update()
		{
			float prevAnimationStartAlpha = _prevAnimationStartAlpha;
			float animationStartAlpha = _animationStartAlpha;
			float num = ((!(Math.Abs(prevAnimationStartAlpha) > Math.Abs(animationStartAlpha))) ? Math.Abs(animationStartAlpha) : Math.Abs(prevAnimationStartAlpha)) * 1E-06f;
			float epsilon = Mathf.Epsilon;
			float prevAnimationEndAlpha;
			float animationEndAlpha;
			if (Math.Abs(animationStartAlpha - prevAnimationStartAlpha) < ((!(num > epsilon * 8f)) ? (epsilon * 8f) : num))
			{
				prevAnimationEndAlpha = _prevAnimationEndAlpha;
				animationEndAlpha = _animationEndAlpha;
			}
			else
			{
				UpdateStartColor();
				prevAnimationEndAlpha = _prevAnimationEndAlpha;
				animationEndAlpha = _animationEndAlpha;
			}
			float num2 = ((!(Math.Abs(prevAnimationEndAlpha) > Math.Abs(animationEndAlpha))) ? Math.Abs(animationEndAlpha) : Math.Abs(prevAnimationEndAlpha)) * 1E-06f;
			float epsilon2 = Mathf.Epsilon;
			if (!(Math.Abs(animationEndAlpha - prevAnimationEndAlpha) < ((!(num2 > epsilon2 * 8f)) ? (epsilon2 * 8f) : num2)))
			{
				UpdateEndColor();
			}
		}

		private void UpdateStartColor()
		{
			foreach (LineRenderer renderer in _renderers)
			{
				Color startColor = renderer.startColor;
				float baseStartAlpha = _baseStartAlpha;
				float animationStartAlpha = _animationStartAlpha;
				renderer.startColor = new Color
				{
					r = startColor.r,
					g = startColor.g,
					b = startColor.b,
					a = baseStartAlpha * animationStartAlpha
				};
			}
			_prevAnimationStartAlpha = _animationStartAlpha;
		}

		private void UpdateEndColor()
		{
			foreach (LineRenderer renderer in _renderers)
			{
				Color endColor = renderer.endColor;
				float baseEndAlpha = _baseEndAlpha;
				float animationEndAlpha = _animationEndAlpha;
				renderer.endColor = new Color
				{
					r = endColor.r,
					g = endColor.g,
					b = endColor.b,
					a = baseEndAlpha * animationEndAlpha
				};
			}
			_prevAnimationEndAlpha = _animationEndAlpha;
		}
	}
}
