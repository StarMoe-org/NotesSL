using System;
using FTLiveSimulator;
using SiriusAsset;
using UnityEngine;

namespace App.Live.GameView
{
	public class LiveGuideLineViewContainer : LiveViewElementContainerBase<LiveNoteLineViewBase>, ILiveNoteLineViewContainer
	{
		private const int GradientTextureWidth = 256;

		[SerializeField]
		private Color _color;

		private Material _skinMaterial;

		private Vector3 _spawnPosition;

		private IReadOnlyLiveNoteJudgementRoot _judgmentRoot;

		protected IReadOnlyJudgementAreaOffsetSettings _judgementAreaOffsetSettings;

		private float _noteDisplayTimeOffset;

		private float _laneTopPositionY;

		private float _noteSpeed;

		[SerializeField]
		private Texture2D _gradientTexture;

		public float NormalMaxAlpha { get; private set; }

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
				_skinMaterial = noteSkinAsset.SlideLineMaterial;
				if (!noteSkinAsset.OverrideGuideLineColor)
				{
					NormalMaxAlpha = _color.a;
					CreateGradientTexture();
					return;
				}
				Color guideLineColor = noteSkinAsset.GuideLineColor;
				Texture2D gradientTexture = _gradientTexture;
				_color = guideLineColor;
				if (!(gradientTexture != null))
				{
					NormalMaxAlpha = _color.a;
					CreateGradientTexture();
					return;
				}
				UnityEngine.Object.Destroy(_gradientTexture);
				_gradientTexture = null;
			}
			NormalMaxAlpha = _color.a;
			CreateGradientTexture();
		}

		protected override void OnInitializeElementView(LiveNoteLineViewBase view)
		{
			if (_skinMaterial != null)
			{
				view.SetSkinMaterial(_skinMaterial);
			}
			view.SetGlowRangeScale(0f);
			view.SetGradientTexture(_gradientTexture);
			float num = NormalMaxAlpha;
			view.SetAlphaScale((!(num > 0f)) ? 1f : (1f / num));
			view.Initialize(_spawnPosition, _judgmentRoot, _judgementAreaOffsetSettings, _noteDisplayTimeOffset, _laneTopPositionY, _noteSpeed);
		}

		protected override void NotEnoughStacksLog(int currentStackCount, int addStackCount)
		{
			Debug.LogError($"{LiveNoteLineViewType.Guide}：ノーツラインのキャパシティが不足しそうなので初期キャパシティを増やしてください {currentStackCount}->{addStackCount + currentStackCount}");
		}

		private void CreateGradientTexture()
		{
			if (_gradientTexture != null)
			{
				return;
			}
			Texture2D texture2D = new Texture2D(GradientTextureWidth, 3, TextureFormat.RGBA32, mipChain: false);
			texture2D.wrapMode = TextureWrapMode.Clamp;
			texture2D.filterMode = FilterMode.Bilinear;
			_gradientTexture = texture2D;
			Color[] array = new Color[GradientTextureWidth * 3];
			for (int i = 0; i < GradientTextureWidth; i++)
			{
				array[i] = _color;
				array[GradientTextureWidth + i] = _color;
				array[GradientTextureWidth * 2 + i] = _color;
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
