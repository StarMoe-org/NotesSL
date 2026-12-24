using System;
using Cpp2CS;
using SiriusAsset;
using UnityEngine;

namespace App.Live.GameView
{
	public class ArrowGradientAnimator : MonoBehaviour
	{
		private static readonly int GradientOffsetId = Shader.PropertyToID("_GradientOffset");

		private static readonly int BandWidthId = Shader.PropertyToID("_BandWidth");

		private static readonly int MinAlphaId = Shader.PropertyToID("_MinAlpha");

		private static readonly int UvMinId = Shader.PropertyToID("_UvMin");

		private static readonly int UvRangeId = Shader.PropertyToID("_UvRange");

		private static readonly int DirectionalId = Shader.PropertyToID("_Directional");

		private SpriteRenderer _renderer;

		private MaterialPropertyBlock _mpb;

		private FlickNoteSkinAssetUnit _skinAsset;

		private float _time;

		private bool _paused;

		private Sprite _uvCachedSprite;

		private float _uvMin;

		private float _uvRange;

		private bool _directional;

		public void Initialize(SpriteRenderer target, FlickNoteSkinAssetUnit skinAsset)
		{
			_renderer = target;
			_skinAsset = skinAsset;
			_mpb = new MaterialPropertyBlock();
			_uvCachedSprite = null;
			_time = 0f;
			_paused = false;
			_directional = skinAsset.DirectionalGradient;
		}

		public void Pause()
		{
			_paused = true;
		}

		public void Resume()
		{
			_paused = false;
		}

		private void Update()
		{
			if (!_paused && !(_renderer == null) && !(_skinAsset == null))
			{
				UpdateUvRangeIfSpriteChanged();
				float gradientDuration = _skinAsset.GradientDuration;
				float num = NativeImports.fmodf(_time + Time.deltaTime, gradientDuration + _skinAsset.GradientPauseDuration);
				SpriteRenderer renderer = _renderer;
				_time = num;
				renderer.GetPropertyBlock(_mpb);
				_mpb.SetFloat(GradientOffsetId, (num / gradientDuration < 0f) ? 0f : ((!(num / gradientDuration > 1f)) ? (num / gradientDuration) : 1f));
				FlickNoteSkinAssetUnit skinAsset = _skinAsset;
				_mpb.SetFloat(BandWidthId, skinAsset.GradientBandWidth);
				FlickNoteSkinAssetUnit skinAsset2 = _skinAsset;
				_mpb.SetFloat(MinAlphaId, skinAsset2.GradientMinAlpha);
				_mpb.SetFloat(UvMinId, _uvMin);
				_mpb.SetFloat(UvRangeId, _uvRange);
				_mpb.SetFloat(DirectionalId, _directional ? 1f : 0f);
				_renderer.SetPropertyBlock(_mpb);
			}
		}

		private void UpdateUvRangeIfSpriteChanged()
		{
			Sprite sprite = _renderer.sprite;
			if (sprite == _uvCachedSprite)
			{
				return;
			}
			_uvCachedSprite = sprite;
			if (sprite == null)
			{
				_uvMin = 0f;
				_uvRange = 1f;
				return;
			}
			Vector2[] uv = sprite.uv;
			int num = uv.Length;
			float num14;
			float num15;
			if (num >= 1)
			{
				ulong num2 = (uint)num;
				ulong num3 = (uint)(num & ~((int)((uint)num >> 31 << 31) >> 31));
				float num4 = float.MinValue;
				float num5 = float.MaxValue;
				long num6 = (long)num3;
				long num7 = 0L;
				long num8 = (long)num2;
				float x;
				while (true)
				{
					if (num8 == 0L)
					{
						throw new IndexOutOfRangeException();
					}
					x = uv[(nint)num7].x;
					if (num6 + -1L == 0L)
					{
						break;
					}
					long num9 = num8 + -1L;
					long num10 = num7 + 1L;
					long num11 = num6 + -1L;
					float num12 = ((!(x < num5)) ? num5 : x);
					num4 = ((!(x > num4)) ? num4 : x);
					num5 = num12;
					num6 = num11;
					num7 = num10;
					num8 = num9;
				}
				float num13 = ((!(x < num5)) ? num5 : x);
				num14 = ((!(x > num4)) ? num4 : x);
				num15 = num13;
			}
			else
			{
				num15 = float.MaxValue;
				num14 = float.MinValue;
			}
			_uvMin = num15;
			_uvRange = num14 - num15;
		}
	}
}
