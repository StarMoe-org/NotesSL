using DG.Tweening;
using Fwk.Utility;
using UnityEngine;
using UnityEngine.Serialization;

namespace App.Live.GameView
{
	public class LiveLaneView : MonoBehaviour
	{
		[SerializeField]
		private LiveLaneLineView _laneLineView;

		[SerializeField]
		private LiveNoteSpawnRoot _noteSpawnRootRoot;

		[SerializeField]
		[FormerlySerializedAs("_noteJudgementRoot")]
		private LiveNoteJudgementRoot3D noteJudgementRoot3D;

		[SerializeField]
		private SpriteRenderer _laneBaseSpriteRenderer;

		[SerializeField]
		private LiveSpriteRendererAlphaController laneAlphaController;

		[SerializeField]
		private SpriteRenderer _tapAreaSpriteRenderer;

		[SerializeField]
		private LiveSpriteRendererAlphaController _tapAreaAlphaController;

		[SerializeField]
		private float _tapAreaFadeInDuration = 0.6f;

		[SerializeField]
		private Ease _tapAreaFadeInEase = Ease.InSine;

		[SerializeField]
		private Transform _lineRoot;

		[SerializeField]
		private double _laneWidth = 19.2;

		[SerializeField]
		private float _lineLength = 217.6f;

		[SerializeField]
		private int _laneCount = 14;

		[SerializeField]
		private SpriteMask _laneMask3d;

		[SerializeField]
		private SpriteRenderer _laneMaskSpriteRenderer;

		[SerializeField]
		private float _maskRatio = 1f;

		private float _mask2dLength;

		private float _maskBaseLocalY;

		private bool _maskBaseLocalYCaptured;

		private Tween _tapAreaFadeInTween;

		private bool _isTapAreaFadeInReserved;

		public int LaneCount => _laneCount;

		public double LaneWidth => _laneWidth;

		public IReadOnlyLiveNoteJudgementRoot NoteJudgementRoot3D => noteJudgementRoot3D;

		public void Initialize(int laneCount, LiveLaneSplitCountType splitCountType, float alpha, Texture outSideLineTexture, float judgementScreenBottomPosition, float noteStartPositionRatio = 0f)
		{
			LiveNoteSpawnRoot noteSpawnRootRoot = _noteSpawnRootRoot;
			_laneCount = laneCount;
			noteSpawnRootRoot.Initialize(laneCount, (float)_laneWidth, _lineLength);
			noteJudgementRoot3D.Initialize(laneCount, (float)_laneWidth);
			Vector3 noteJudgementPosition = noteJudgementRoot3D.GetNoteJudgementPosition(0);
			_laneLineView.Initialize(laneCount, (float)_laneWidth, _lineLength, noteJudgementPosition.z, splitCountType, alpha, outSideLineTexture);
			_maskRatio = noteStartPositionRatio;
			UpdateMaskSizeAndPosition(judgementScreenBottomPosition);
		}

		private void UpdateMaskSizeAndPosition(float judgementScreenBottomPosition)
		{
			int width = Screen.width;
			int height = Screen.height;
			float num = (((float)width / (float)height < 1.7777778f) ? (1920f / ((float)width / (float)height) + -1080f) : 0f);
			float mask2dLength = MathUtility.EarlyFloatLerp(0f, num + 1080f + judgementScreenBottomPosition * -100f, _maskRatio, isClamp: false);
			SpriteRenderer laneMaskSpriteRenderer = _laneMaskSpriteRenderer;
			_mask2dLength = mask2dLength;
			Vector2 size = laneMaskSpriteRenderer.size;
			SpriteRenderer laneMaskSpriteRenderer2 = _laneMaskSpriteRenderer;
			float mask2dLength2 = _mask2dLength;
			laneMaskSpriteRenderer2.size = new Vector2
			{
				x = size.x,
				y = mask2dLength2
			};
			Transform transform = _laneMaskSpriteRenderer.transform;
			if (_maskBaseLocalYCaptured)
			{
				Vector3 localPosition = transform.localPosition;
				float maskBaseLocalY = _maskBaseLocalY;
				transform.localPosition = new Vector3
				{
					x = localPosition.x,
					y = num + maskBaseLocalY,
					z = localPosition.z
				};
			}
			else
			{
				_maskBaseLocalY = transform.localPosition.y;
				_maskBaseLocalYCaptured = true;
				Vector3 localPosition = transform.localPosition;
				float maskBaseLocalY = _maskBaseLocalY;
				transform.localPosition = new Vector3
				{
					x = localPosition.x,
					y = num + maskBaseLocalY,
					z = localPosition.z
				};
			}
		}

		public void SetBGSprite(Sprite sprite)
		{
			_laneBaseSpriteRenderer.SetSpritePreservingSize(sprite);
		}

		public void SerTapAreaSprite(Sprite sprite)
		{
			_tapAreaSpriteRenderer.SetSpritePreservingSize(sprite);
		}

		public void SetBGAlpha(float alpha)
		{
			laneAlphaController.SetBaseAlpha(alpha);
		}

		public void ReserveTapAreaFadeIn()
		{
			_tapAreaFadeInTween?.Kill();
			_tapAreaFadeInTween = null;
			_tapAreaAlphaController.SetAnimationAlpha(0f);
			if (isActiveAndEnabled)
			{
				PlayTapAreaFadeIn();
			}
			else
			{
				_isTapAreaFadeInReserved = true;
			}
		}

		private void OnEnable()
		{
			if (_isTapAreaFadeInReserved)
			{
				_isTapAreaFadeInReserved = false;
				PlayTapAreaFadeIn();
			}
		}

		private void OnDisable()
		{
			Tween tapAreaFadeInTween = _tapAreaFadeInTween;
			if (tapAreaFadeInTween != null)
			{
				bool flag = tapAreaFadeInTween.IsActive();
				_tapAreaFadeInTween.Kill();
				_tapAreaFadeInTween = null;
				if (flag)
				{
					_tapAreaAlphaController.SetAnimationAlpha(0f);
					_isTapAreaFadeInReserved = true;
				}
			}
		}

		private void PlayTapAreaFadeIn()
		{
			_tapAreaFadeInTween = DOVirtual.Float(0f, 1f, _tapAreaFadeInDuration, _tapAreaAlphaController.SetAnimationAlpha).SetEase(_tapAreaFadeInEase);
		}
	}
}
