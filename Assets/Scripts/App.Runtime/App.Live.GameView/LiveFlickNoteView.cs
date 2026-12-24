using System;
using App.Live.View;
using SiriusAsset;
using UnityEngine;

namespace App.Live.GameView
{
	public class LiveFlickNoteView : LiveSpritePartsNoteViewBase
	{
		[SerializeField]
		protected SpriteRenderer _flickArrowSpriteRenderer;

		[SerializeField]
		private LoopAnimationTimeSync _loopAnimationTimeSync;

		[SerializeField]
		private float _minArrowScale = 1f;

		[SerializeField]
		private float _maxArrowScale = 2f;

		private NoteArrowParts[] _arrowAssets;

		private FlickNoteSkinAssetUnit _flickAssetUnit;

		private NoteRhythmSupportArrowSprites _eighthRhythmSupportArrowSprites;

		private NoteRhythmSupportArrowSprites _otherRhythmSupportArrowSprites;

		private MaterialPropertyBlock _arrowMpb;

		private ArrowGradientAnimator _arrowGradientAnimator;

		private static readonly int SlopeId = Shader.PropertyToID("_Slope");

		private static readonly int CenterId = Shader.PropertyToID("_Center");

		private static readonly int HalfScaleId = Shader.PropertyToID("_HalfScale");

		protected override NoteSkinAssetUnit GetTargetNoteSkinAssetUnit(LiveNoteSkinAsset noteSkinAsset)
		{
			return noteSkinAsset.FlickNoteAsset;
		}

		protected override NoteSideParts[] GetNoteParts(LiveNoteSkinAsset noteSkinAsset)
		{
			return noteSkinAsset.FlickNoteAsset.Parts;
		}

		protected override TiltThreshold[] GetTiltThresholds(LiveNoteSkinAsset noteSkinAsset)
		{
			return noteSkinAsset.FlickNoteAsset.TiltThresholds;
		}

		protected override void OnSetupNoteSkin(LiveNoteSkinAsset noteSkinAsset)
		{
			FlickNoteSkinAssetUnit flickNoteAsset = noteSkinAsset.FlickNoteAsset;
			_arrowAssets = flickNoteAsset.ArrowAssets;
			_flickAssetUnit = flickNoteAsset;
			_eighthRhythmSupportArrowSprites = GetAvailableArrowSprites(flickNoteAsset.EighthRhythmSupportArrowSprites);
			_otherRhythmSupportArrowSprites = GetAvailableArrowSprites(flickNoteAsset.OtherRhythmSupportArrowSprites);
			if (_loopAnimationTimeSync != null && flickNoteAsset.ArrowLoopAnimation != null)
			{
				_loopAnimationTimeSync.OverrideLoopAnimation(flickNoteAsset.ArrowLoopAnimation);
			}
			if (flickNoteAsset.ArrowTiltEnabled && _flickArrowSpriteRenderer != null && flickNoteAsset.ArrowTiltMaterial != null)
			{
				_flickArrowSpriteRenderer.sharedMaterial = flickNoteAsset.ArrowTiltMaterial;
				_arrowMpb = new MaterialPropertyBlock();
				_arrowMpb.SetFloat(value: flickNoteAsset.ArrowTiltSlope, nameID: SlopeId);
			}
			if (flickNoteAsset.ArrowGradientMaterial != null && _flickArrowSpriteRenderer != null)
			{
				_flickArrowSpriteRenderer.sharedMaterial = flickNoteAsset.ArrowGradientMaterial;
				ArrowGradientAnimator arrowGradientAnimator = GetComponent<ArrowGradientAnimator>();
				if (arrowGradientAnimator is null)
				{
					arrowGradientAnimator = gameObject.AddComponent<ArrowGradientAnimator>();
				}
				_arrowGradientAnimator = arrowGradientAnimator;
				_arrowGradientAnimator.Initialize(_flickArrowSpriteRenderer, flickNoteAsset);
			}
		}

		public override void OnApplyRhythmPartsType(NoteRhythmType partsType)
		{
			NoteRhythmSupportArrowSprites noteRhythmSupportArrowSprites = LiveSpritePartsNoteViewBase.SelectRhythmSupportSprites(partsType, _eighthRhythmSupportArrowSprites, _otherRhythmSupportArrowSprites);
			_arrowAssets = ((noteRhythmSupportArrowSprites == null) ? _flickAssetUnit.ArrowAssets : noteRhythmSupportArrowSprites.ArrowAssets);
		}

		private static NoteRhythmSupportArrowSprites GetAvailableArrowSprites(NoteRhythmSupportArrowSprites sprites)
		{
			if (sprites != null)
			{
				return (!sprites.HasSprites) ? null : sprites;
			}
			return null;
		}

		public override void Pause()
		{
			base.Pause();
			_arrowGradientAnimator?.Pause();
		}

		public override void Resume()
		{
			base.Resume();
			_arrowGradientAnimator?.Resume();
		}

		protected override void OnUpdatePosition(Vector3 position)
		{
		}

		protected override void OnSetViewWidth(float viewWidth)
		{
			base.OnSetViewWidth(viewWidth);
			Sprite sprite = GetSprite(viewWidth);
			if (!(sprite == null) && _flickArrowSpriteRenderer != null)
			{
				_flickArrowSpriteRenderer.sprite = sprite;
				SpriteRenderer flickArrowSpriteRenderer = _flickArrowSpriteRenderer;
				Bounds bounds = sprite.bounds;
				Bounds bounds2 = sprite.bounds;
				flickArrowSpriteRenderer.size = new Vector2
				{
					x = bounds.extents.x + bounds.extents.x,
					y = bounds2.extents.y + bounds2.extents.y
				};
			}
		}

		private void LateUpdate()
		{
			if (_flickAssetUnit == null || !_flickAssetUnit.ArrowTiltEnabled || _flickArrowSpriteRenderer == null || _maxWidth <= 0f)
			{
				return;
			}
			if (_arrowMpb == null)
			{
				if (_flickAssetUnit.ArrowTiltMaterial == null)
				{
					return;
				}
				FlickNoteSkinAssetUnit flickAssetUnit = _flickAssetUnit;
				_flickArrowSpriteRenderer.sharedMaterial = flickAssetUnit.ArrowTiltMaterial;
				_arrowMpb = new MaterialPropertyBlock();
			}
			Vector3 position = _flickArrowSpriteRenderer.transform.position;
			Vector3 position2 = transform.position;
			Vector3 localScale = transform.localScale;
			float num;
			if (!(localScale.x > 0f))
			{
				num = 0f;
			}
			else
			{
				float noteOneUnitWidth = _noteOneUnitWidth;
				num = ((noteOneUnitWidth > 0f) ? ((position.x - position2.x) / (localScale.x * noteOneUnitWidth)) : 0f);
			}
			float laneCenter = _laneCenter;
			float maxWidth = _maxWidth;
			float width = _width;
			_arrowMpb.SetFloat(value: _flickAssetUnit.ArrowTiltSlope, nameID: SlopeId);
			_arrowMpb.SetFloat(CenterId, ((num + laneCenter) / maxWidth < 0f) ? 0f : ((!((num + laneCenter) / maxWidth > 1f)) ? ((num + laneCenter) / maxWidth) : 1f));
			_arrowMpb.SetFloat(HalfScaleId, width / (maxWidth + maxWidth));
			_flickArrowSpriteRenderer.SetPropertyBlock(_arrowMpb);
		}

		private Sprite GetSprite(float viewWidth)
		{
			NoteArrowParts[] arrowAssets = _arrowAssets;
			if (arrowAssets != null)
			{
				int num = arrowAssets.Length;
				if (num == 0)
				{
					return null;
				}
				if (num >= 1)
				{
					float noteOneUnitWidth = _noteOneUnitWidth;
					long num2 = 0L;
					uint num3 = (uint)num;
					NoteArrowParts noteArrowParts;
					while (true)
					{
						noteArrowParts = arrowAssets[(nint)num2];
						float maxWidth = noteArrowParts.MaxWidth;
						if (viewWidth / noteOneUnitWidth < maxWidth)
						{
							break;
						}
						if (num3 != 1)
						{
							num2++;
							num3 += uint.MaxValue;
							continue;
						}
						if (num == 0)
						{
							throw new IndexOutOfRangeException();
						}
						return arrowAssets[num + -1].Sprite;
					}
					return noteArrowParts.Sprite;
				}
				if (num == 0)
				{
					throw new IndexOutOfRangeException();
				}
				return arrowAssets[num + -1].Sprite;
			}
			return null;
		}
	}
}
