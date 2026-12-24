using System;
using FTLiveSimulator;
using SiriusAsset;
using UnityEngine;

namespace App.Live.GameView
{
	public class LiveSlideLineViewContainer : LiveViewElementContainerBase<LiveNoteLineViewBase>, ILiveNoteLineViewContainer
	{
		private const int GradientTextureWidth = 256;

		private Gradient _gradient;

		private Gradient _pressedGradient;

		private Gradient _disableGradient;

		private Material _skinMaterial;

		private float _widthScale = 1f;

		private float _glowRangeScale = 1f;

		private Vector3 _spawnPosition;

		private IReadOnlyLiveNoteJudgementRoot _judgmentRoot;

		protected IReadOnlyJudgementAreaOffsetSettings _judgementAreaOffsetSettings;

		private float _noteDisplayTimeOffset;

		private float _laneTopPositionY;

		private float _noteSpeed;

		private Texture2D _gradientTexture;

		public float NormalMaxAlpha { get; private set; }

		public float MinGradientMaxAlpha { get; private set; }

		public void BeforeInitializeSetup(Vector3 spawnPosition, IReadOnlyLiveNoteJudgementRoot judgmentRoot, IReadOnlyJudgementAreaOffsetSettings judgementAreaOffsetSettings, float noteDisplayTimeOffset, float laneTopPositionY, float noteSpeed, LiveNoteSkinAsset noteSkinAsset = null)
		{
			_spawnPosition = spawnPosition;
			_judgmentRoot = judgmentRoot;
			_judgementAreaOffsetSettings = judgementAreaOffsetSettings;
			_noteDisplayTimeOffset = noteDisplayTimeOffset;
			_laneTopPositionY = laneTopPositionY;
			_noteSpeed = noteSpeed;
			if (noteSkinAsset != null)
			{
				_gradient = noteSkinAsset.SlideLineGradient;
				_pressedGradient = noteSkinAsset.SlideLinePressedGradient;
				_disableGradient = noteSkinAsset.SlideLineDisableGradient;
				_skinMaterial = noteSkinAsset.SlideLineMaterial;
				float slideLineWidthScale = noteSkinAsset.SlideLineWidthScale;
				float slideLineGlowRangeScale = noteSkinAsset.SlideLineGlowRangeScale;
				Texture2D gradientTexture = _gradientTexture;
				_widthScale = slideLineWidthScale;
				_glowRangeScale = slideLineGlowRangeScale;
				if (!(gradientTexture != null))
				{
					CreateGradientTexture();
					return;
				}
				UnityEngine.Object.Destroy(_gradientTexture);
				_gradientTexture = null;
			}
			CreateGradientTexture();
		}

		protected override void OnInitializeElementView(LiveNoteLineViewBase view)
		{
			if (_skinMaterial != null)
			{
				view.SetSkinMaterial(_skinMaterial);
			}
			view.SetGradientTexture(_gradientTexture);
			float num = NormalMaxAlpha;
			view.SetAlphaScale((!(num > 0f)) ? 1f : (1f / num));
			view.SetWidthScale(_widthScale);
			view.SetGlowRangeScale(_glowRangeScale);
			view.Initialize(_spawnPosition, _judgmentRoot, _judgementAreaOffsetSettings, _noteDisplayTimeOffset, _laneTopPositionY, _noteSpeed);
		}

		protected override void NotEnoughStacksLog(int currentStackCount, int addStackCount)
		{
			Debug.LogError($"{LiveNoteLineViewType.Slide}：ノーツラインのキャパシティが不足しそうなので初期キャパシティを増やしてください {currentStackCount}->{addStackCount + currentStackCount}");
		}

		private void CreateGradientTexture()
		{
			if (_gradientTexture != null)
			{
				return;
			}
			if (_gradient == null || _pressedGradient == null || _disableGradient == null)
			{
				NormalMaxAlpha = 0f;
				MinGradientMaxAlpha = 0f;
				return;
			}
			float normalMaxAlpha = 0f;
			float pressedMaxAlpha = 0f;
			float disableMaxAlpha = 0f;
			for (int i = 0; i < GradientTextureWidth; i++)
			{
				float time = (float)i / 255f;
				normalMaxAlpha = Mathf.Max(normalMaxAlpha, _gradient.Evaluate(time).a);
				pressedMaxAlpha = Mathf.Max(pressedMaxAlpha, _pressedGradient.Evaluate(time).a);
				disableMaxAlpha = Mathf.Max(disableMaxAlpha, _disableGradient.Evaluate(time).a);
			}
			NormalMaxAlpha = normalMaxAlpha;
			MinGradientMaxAlpha = Mathf.Min(normalMaxAlpha, Mathf.Min(pressedMaxAlpha, disableMaxAlpha));
			Texture2D texture2D = new Texture2D(GradientTextureWidth, 3, TextureFormat.RGBA32, mipChain: false);
			texture2D.wrapMode = TextureWrapMode.Clamp;
			texture2D.filterMode = FilterMode.Bilinear;
			_gradientTexture = texture2D;
			Color[] array = new Color[GradientTextureWidth * 3];
			for (int i = 0; i < GradientTextureWidth; i++)
			{
				float time = (float)i / 255f;
				array[i] = _disableGradient.Evaluate(time);
				array[GradientTextureWidth + i] = _gradient.Evaluate(time);
				array[GradientTextureWidth * 2 + i] = _pressedGradient.Evaluate(time);
			}
			_gradientTexture.SetPixels(array);
			_gradientTexture.Apply();
		}

		private void OnDestroy()
		{
			if (_gradientTexture != null)
			{
				UnityEngine.Object.Destroy(_gradientTexture);
				_gradientTexture = null;
			}
		}
	}
}
