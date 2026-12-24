using System;
using System.Collections.Generic;
using FTLiveSimulator;
using UnityEngine;

namespace App.Live.GameView
{
	public class LiveGuideNoteLineView : LiveNoteLineViewBase
	{
		private static readonly int GradientTexPropertyId = Shader.PropertyToID("_GradientTex");

		[SerializeField]
		private Color _lineColor;

		[SerializeField]
		private AnimationCurve _guideAlphaCurve;

		[SerializeField]
		private int _fadeStartBeforeEndMs = 500;

		private Texture2D _solidColorTexture;

		public override LiveNoteLineViewType LineType => LiveNoteLineViewType.Guide;

		protected override void OnInitialize(Vector3 spawnPosition, IReadOnlyLiveNoteJudgementRoot judgmentRoot, IReadOnlyJudgementAreaOffsetSettings judgementAreaOffsetSettings, float noteDisplayTimeOffset, float laneTopPositionY, float noteSpeed)
		{
			CreateSolidColorTexture();
		}

		protected override void OnApplyNoteLine(IReadOnlyList<LiveNoteLineViewUnitParam> unitParamList)
		{
			ApplySolidColorTexture();
		}

		private void CreateSolidColorTexture()
		{
			if (_solidColorTexture != null)
			{
				return;
			}
			Texture2D texture2D = new Texture2D(2, 3, TextureFormat.RGBA32, mipChain: false);
			texture2D.wrapMode = TextureWrapMode.Clamp;
			texture2D.filterMode = FilterMode.Point;
			_solidColorTexture = texture2D;
			Color[] array = new Color[6];
			long num = 0L;
			while (true)
			{
				if ((uint)num >= (uint)array.Length)
				{
					throw new IndexOutOfRangeException();
				}
				array[(nint)num] = _lineColor;
				if (num + 1L == 6L)
				{
					break;
				}
				num++;
			}
			_solidColorTexture.SetPixels(array);
			_solidColorTexture.Apply();
		}

		private void ApplySolidColorTexture()
		{
			if (_solidColorTexture == null)
			{
				CreateSolidColorTexture();
			}
			if (_meshRenderer != null && _meshRenderer.material != null)
			{
				_meshRenderer.material.SetTexture(GradientTexPropertyId, _solidColorTexture);
			}
		}

		private void OnDestroy()
		{
			if (_solidColorTexture != null)
			{
				UnityEngine.Object.Destroy(_solidColorTexture);
				_solidColorTexture = null;
			}
		}

		protected override float ModifyAlpha(int timeMs, int lineEndTimeMs)
		{
			int fadeStartBeforeEndMs = _fadeStartBeforeEndMs;
			if (lineEndTimeMs - timeMs < fadeStartBeforeEndMs)
			{
				return _guideAlphaCurve.Evaluate(1f - (float)(lineEndTimeMs - timeMs) / (float)fadeStartBeforeEndMs);
			}
			return 1f;
		}
	}
}
