using System;
using UnityEngine;

namespace App.Live.GameView
{
	public class LiveLaneLine : MonoBehaviour
	{
		private enum Anchor
		{
			Center,
			Left,
			Right
		}

		[SerializeField]
		private LineRenderer _lineRenderer;

		[SerializeField]
		private Gradient _baseGradient;

		private GradientColorKey[] _colorKeys;

		private GradientAlphaKey[] _alphaKeys;

		[SerializeField]
		private Gradient _useGradient;

		[SerializeField]
		private float _alpha = 1f;

		[SerializeField]
		private Anchor _anchor;

		private Gradient UseGradient
		{
			get
			{
				Gradient gradient = _useGradient;
				if (gradient == null)
				{
					gradient = (_useGradient = new Gradient());
				}
				return gradient;
			}
		}

		public LineRenderer LineRenderer => _lineRenderer;

		public void SetWidth(float fromWidth, float toWidth)
		{
			_lineRenderer.startWidth = fromWidth;
			_lineRenderer.endWidth = toWidth;
		}

		public void SetLine(Vector3 startPosition, float length)
		{
			float num;
			switch (_anchor)
			{
			default:
				num = startPosition.x;
				break;
			case Anchor.Left:
			{
				float startWidth = _lineRenderer.startWidth;
				num = startPosition.x + startWidth * 0.5f;
				break;
			}
			case Anchor.Right:
			{
				float startWidth = _lineRenderer.startWidth;
				num = startPosition.x + startWidth * -0.5f;
				break;
			}
			}
			_lineRenderer.SetPosition(0, new Vector3
			{
				x = num,
				y = startPosition.y,
				z = startPosition.z
			});
			_lineRenderer.SetPosition(1, new Vector3
			{
				x = num + 0f,
				y = startPosition.y + 0f,
				z = startPosition.z + length
			});
		}

		public void SetColor(Gradient gradient)
		{
			_baseGradient = gradient;
			int num = gradient.colorKeys.Length;
			_colorKeys = new GradientColorKey[num];
			if (num >= 1)
			{
				long num2 = 0L;
				while (true)
				{
					GradientColorKey[] colorKeys = _colorKeys;
					if (colorKeys == null)
					{
						throw new NullReferenceException();
					}
					GradientColorKey[] colorKeys2 = gradient.colorKeys;
					if ((uint)num2 >= (uint)colorKeys2.Length)
					{
						throw new IndexOutOfRangeException();
					}
					if ((uint)num2 >= (uint)colorKeys.Length)
					{
						throw new IndexOutOfRangeException();
					}
					GradientColorKey[] colorKeys3 = _colorKeys;
					float time = colorKeys2[(nint)num2].time;
					colorKeys[(nint)num2].time = time;
					if (colorKeys3 == null)
					{
						throw new NullReferenceException();
					}
					GradientColorKey[] colorKeys4 = gradient.colorKeys;
					if ((uint)num2 >= (uint)colorKeys4.Length)
					{
						throw new IndexOutOfRangeException();
					}
					if ((uint)num2 >= (uint)colorKeys3.Length)
					{
						throw new IndexOutOfRangeException();
					}
					Color color = colorKeys4[(nint)num2].color;
					colorKeys3[(nint)num2].color = color;
					if ((uint)num == num2 + 1L)
					{
						break;
					}
					num2++;
				}
			}
			int num3 = gradient.alphaKeys.Length;
			_alphaKeys = new GradientAlphaKey[num3];
			if (num3 >= 1)
			{
				long num4 = 0L;
				while (true)
				{
					GradientAlphaKey[] alphaKeys = _alphaKeys;
					if (alphaKeys == null)
					{
						throw new NullReferenceException();
					}
					GradientAlphaKey[] alphaKeys2 = gradient.alphaKeys;
					if ((uint)num4 >= (uint)alphaKeys2.Length)
					{
						throw new IndexOutOfRangeException();
					}
					if ((uint)num4 >= (uint)alphaKeys.Length)
					{
						throw new IndexOutOfRangeException();
					}
					float time2 = alphaKeys2[(nint)num4].time;
					alphaKeys[(nint)num4].time = time2;
					if ((uint)num3 == num4 + 1L)
					{
						break;
					}
					num4++;
				}
				SetAlpha(_alpha);
			}
			else
			{
				SetAlpha(_alpha);
			}
		}

		public void SetAlpha(float alpha)
		{
			GradientAlphaKey[] alphaKeys = _alphaKeys;
			_alpha = alpha;
			if (alphaKeys == null || _baseGradient == null)
			{
				return;
			}
			int num = alphaKeys.Length;
			if (num >= 1)
			{
				long num2 = 0L;
				while (true)
				{
					GradientAlphaKey[] alphaKeys2 = _alphaKeys;
					if (alphaKeys2 == null)
					{
						throw new NullReferenceException();
					}
					GradientAlphaKey[] alphaKeys3 = _baseGradient.alphaKeys;
					if ((uint)num2 >= (uint)alphaKeys3.Length)
					{
						throw new IndexOutOfRangeException();
					}
					if ((uint)num2 >= (uint)alphaKeys2.Length)
					{
						throw new IndexOutOfRangeException();
					}
					float alpha2 = alphaKeys3[(nint)num2].alpha;
					alphaKeys2[(nint)num2].alpha = alpha2 * alpha;
					if ((uint)num == num2 + 1L)
					{
						break;
					}
					num2++;
				}
			}
			Gradient useGradient = UseGradient;
			useGradient.SetKeys(_colorKeys, _alphaKeys);
			_lineRenderer.colorGradient = useGradient;
		}
	}
}
