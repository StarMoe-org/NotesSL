using UnityEngine;

namespace SiriusAsset
{
	public class FlickNoteSkinAssetUnit : NoteSkinAssetUnit
	{
		[SerializeField]
		[Tooltip("矢印")]
		private NoteArrowParts[] _arrowAssets;

		[SerializeField]
		[Tooltip("矢印ループアニメーション")]
		private AnimationClip _arrowLoopAnimation;

		[SerializeField]
		[Tooltip("矢印をレーンに沿って変形する")]
		private bool _arrowTiltEnabled;

		[SerializeField]
		[Tooltip("矢印変形の傾き強度")]
		private float _arrowTiltSlope = 0.6f;

		[SerializeField]
		[Tooltip("矢印変形用マテリアル")]
		private Material _arrowTiltMaterial;

		[SerializeField]
		[Tooltip("グラデーション演出設定（複数のFlickNoteSkinAssetUnitで同じアセットを参照すると一括管理できる）")]
		private ArrowGradientSettings _gradientSettings;

		[SerializeField]
		[Tooltip("一方向グラデーション")]
		private bool _directionalGradient;

		[Header("サブ矢印設定（設定時のみ表示）")]
		[SerializeField]
		[Tooltip("サブ矢印（幅変動なし・アニメなし）")]
		private Sprite _subArrowSprite;

		[Header("リズムサポートの矢印（未設定なら通常の矢印のまま表示する。本体の画像セットが未設定の分類では使わない）")]
		[SerializeField]
		[Tooltip("8分の拍位置のノーツの矢印")]
		private NoteRhythmSupportArrowSprites _eighthRhythmSupportArrowSprites;

		[SerializeField]
		[Tooltip("4分・8分のどちらにも当たらない拍位置のノーツの矢印")]
		private NoteRhythmSupportArrowSprites _otherRhythmSupportArrowSprites;

		public Sprite SubArrowSprite => _subArrowSprite;

		public NoteArrowParts[] ArrowAssets => _arrowAssets;

		public AnimationClip ArrowLoopAnimation => _arrowLoopAnimation;

		public bool ArrowTiltEnabled => _arrowTiltEnabled;

		public float ArrowTiltSlope => _arrowTiltSlope;

		public Material ArrowTiltMaterial => _arrowTiltMaterial;

		public Material ArrowGradientMaterial
		{
			get
			{
				if (!(_gradientSettings != null))
				{
					return null;
				}
				return _gradientSettings.ArrowGradientMaterial;
			}
		}

		public float GradientDuration
		{
			get
			{
				if (!(_gradientSettings != null))
				{
					return 1f;
				}
				return _gradientSettings.GradientDuration;
			}
		}

		public float GradientPauseDuration
		{
			get
			{
				if (!(_gradientSettings != null))
				{
					return 0f;
				}
				return _gradientSettings.GradientPauseDuration;
			}
		}

		public float GradientBandWidth
		{
			get
			{
				if (_gradientSettings != null)
				{
					return _gradientSettings.GradientBandWidth;
				}
				return 0.4f;
			}
		}

		public float GradientMinAlpha
		{
			get
			{
				if (!(_gradientSettings != null))
				{
					return 0.5f;
				}
				return _gradientSettings.GradientMinAlpha;
			}
		}

		public bool DirectionalGradient => _directionalGradient;

		public NoteRhythmSupportArrowSprites EighthRhythmSupportArrowSprites => _eighthRhythmSupportArrowSprites;

		public NoteRhythmSupportArrowSprites OtherRhythmSupportArrowSprites => _otherRhythmSupportArrowSprites;
	}
}
