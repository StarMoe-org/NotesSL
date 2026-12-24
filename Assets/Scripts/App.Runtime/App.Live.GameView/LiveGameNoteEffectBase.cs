using System;
using System.Collections.Generic;
using FTLiveSimulator;
using Fwk.Utility;
using NaughtyAttributes;
using SiriusAsset;
using UnityEngine;
using ZLinq;
using ZLinq.Linq;

namespace App.Live.GameView
{
	public class LiveGameNoteEffectBase : LiveViewElementBase, ILivePausable
	{
		[NaughtyAttributes.ReadOnly]
		[SerializeField]
		private bool _isPlaying;

		[SerializeField]
		private LiveNoteEffectAsset _asset;

		private LiveNoteEffectViewType _viewType;

		private float _baseLaneWidth;

		private Dictionary<LiveNoteEffectAsset.AnimType, AnimationFinishEventTrigger> _animationFinishEventTriggerDictionary;

		private Dictionary<LiveNoteEffectAsset.AnimType, int> _playStateHashDictionary;

		private ParticleSystem[] _particleSystems;

		private Action<LiveGameNoteEffectBase> _onStopCallback;

		public LiveNoteEffectViewType ViewType => _viewType;

		public void SetAsset(LiveNoteEffectAsset asset)
		{
			_asset = asset;
		}

		public void Initialize(LiveNoteEffectViewType viewType, float baseLaneWidth)
		{
			_viewType = viewType;
			_baseLaneWidth = baseLaneWidth;
			_animationFinishEventTriggerDictionary = new Dictionary<LiveNoteEffectAsset.AnimType, AnimationFinishEventTrigger>();
			_playStateHashDictionary = new Dictionary<LiveNoteEffectAsset.AnimType, int>();
			LiveNoteEffectAsset.AnimSet[] animSetArray = _asset.AnimSetArray;
			if (animSetArray.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					LiveNoteEffectAsset.AnimSet animSet = animSetArray[(nint)num];
					Animator animator = _asset.Animator;
					LiveNoteEffectAsset.AnimType animType = animSet.animType;
					AnimationFinishEventTrigger value = new AnimationFinishEventTrigger(animator, animSet.clipName, OnStopCallback);
					_animationFinishEventTriggerDictionary.Add(animType, value);
					int value2 = Animator.StringToHash(animSet.stateName);
					_playStateHashDictionary.Add(animType, value2);
					if (num2 + 1 >= animSetArray.Length)
					{
						break;
					}
					num++;
					num2++;
				}
			}
			ParticleSystem[] particleSystems = _asset.ParticleSystems;
			if (particleSystems != null && particleSystems.Length >= 1)
			{
				_particleSystems = particleSystems;
				return;
			}
			_particleSystems = GetComponentsInChildren<ParticleSystem>(includeInactive: true);
			if (_particleSystems.Length != 0)
			{
				Debug.LogWarning("[LiveGameNoteEffectBase] ParticleSystems not serialized in LiveNoteEffectAsset, falling back to GetComponentsInChildren: " + gameObject.name, this);
			}
		}

		public void SetWidth(float width)
		{
			LiveNoteEffectAsset.ParticleShapeScaleXSetParam[] particleShapeWidthSetParams = _asset.ParticleShapeWidthSetParams;
			if (particleShapeWidthSetParams.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					LiveNoteEffectAsset.ParticleShapeScaleXSetParam particleShapeScaleXSetParam = particleShapeWidthSetParams[(nint)num];
					ParticleSystem particleSystem = particleShapeScaleXSetParam.particleSystem;
					float scaleOffset = particleShapeScaleXSetParam.scaleOffset;
					ParticleSystem.ShapeModule shape = particleSystem.shape;
					Vector3 scale = shape.scale;
					Vector3 scale2 = shape.scale;
					shape.scale = new Vector3
					{
						x = ((!(scaleOffset + width < 0f)) ? (scaleOffset + width) : 0f),
						y = scale.y,
						z = scale2.z
					};
					if (num2 + 1 >= particleShapeWidthSetParams.Length)
					{
						break;
					}
					num++;
					num2++;
				}
			}
			LiveNoteEffectAsset.SpriteRendererSizeXSetParam[] spriteRendererWidthSetParams = _asset.SpriteRendererWidthSetParams;
			if (spriteRendererWidthSetParams.Length >= 1)
			{
				long num3 = 0L;
				int num4 = 0;
				while (true)
				{
					LiveNoteEffectAsset.SpriteRendererSizeXSetParam spriteRendererSizeXSetParam = spriteRendererWidthSetParams[(nint)num3];
					SpriteRenderer spriteRenderer = spriteRendererSizeXSetParam.spriteRenderer;
					float sizeOffset = spriteRendererSizeXSetParam.sizeOffset;
					Vector2 size = spriteRenderer.size;
					spriteRenderer.size = new Vector2
					{
						x = ((!(sizeOffset + width < 0f)) ? (sizeOffset + width) : 0f),
						y = size.y
					};
					if (num4 + 1 >= spriteRendererWidthSetParams.Length)
					{
						break;
					}
					num3++;
					num4++;
				}
			}
			LiveNoteEffectAsset.TransformScaleXSetParam[] transformWidthSetParams = _asset.TransformWidthSetParams;
			if (transformWidthSetParams.Length >= 1)
			{
				long num5 = 0L;
				int num6 = 0;
				while (true)
				{
					LiveNoteEffectAsset.TransformScaleXSetParam transformScaleXSetParam = transformWidthSetParams[(nint)num5];
					float scaleOffset2 = transformScaleXSetParam.scaleOffset;
					Transform transform = transformScaleXSetParam.transform;
					Vector3 localScale = transform.localScale;
					Vector3 localScale2 = transformScaleXSetParam.transform.localScale;
					transform.localScale = new Vector3
					{
						x = ((!(scaleOffset2 + width < 0f)) ? (scaleOffset2 + width) : 0f),
						y = localScale.y,
						z = localScale2.z
					};
					if (num6 + 1 >= transformWidthSetParams.Length)
					{
						break;
					}
					num5++;
					num6++;
				}
			}
			LiveNoteEffectAsset.TransformScaleXSetRangeParam[] transformWidthSetRangeParams = _asset.TransformWidthSetRangeParams;
			if (transformWidthSetRangeParams.Length >= 1)
			{
				long num7 = 0L;
				int num8 = 0;
				while (true)
				{
					LiveNoteEffectAsset.TransformScaleXSetRangeParam transformScaleXSetRangeParam = transformWidthSetRangeParams[(nint)num7];
					float num9 = MathUtility.EarlyFloatLerp(transformScaleXSetRangeParam.min, transformScaleXSetRangeParam.max, width / _baseLaneWidth);
					Transform transform2 = transformScaleXSetRangeParam.transform;
					Vector3 localScale3 = transform2.localScale;
					Vector3 localScale4 = transformScaleXSetRangeParam.transform.localScale;
					transform2.localScale = new Vector3
					{
						x = ((!(num9 < 0f)) ? num9 : 0f),
						y = localScale3.y,
						z = localScale4.z
					};
					if (num8 + 1 >= transformWidthSetRangeParams.Length)
					{
						break;
					}
					num7 = (uint)(num8 + 1);
					num8++;
				}
			}
			LiveNoteEffectAsset.LeftCenterPosXSetParam[] leftCenterWidthSetParams = _asset.LeftCenterWidthSetParams;
			if (leftCenterWidthSetParams.Length >= 1)
			{
				long num10 = 0L;
				int num11 = 0;
				while (true)
				{
					LiveNoteEffectAsset.LeftCenterPosXSetParam leftCenterPosXSetParam = leftCenterWidthSetParams[(nint)num10];
					Transform transform3 = leftCenterPosXSetParam.transform;
					float posOffset = leftCenterPosXSetParam.posOffset;
					Vector3 localPosition = transform3.localPosition;
					Vector3 localPosition2 = leftCenterPosXSetParam.transform.localPosition;
					transform3.localPosition = new Vector3
					{
						x = width * 0.5f + posOffset,
						y = localPosition.y,
						z = localPosition2.z
					};
					if (num11 + 1 >= leftCenterWidthSetParams.Length)
					{
						break;
					}
					num10++;
					num11++;
				}
			}
			LiveNoteEffectAsset.RightCenterPosXSetParam[] rightCenterWidthSetParams = _asset.RightCenterWidthSetParams;
			if (rightCenterWidthSetParams.Length < 1)
			{
				return;
			}
			long num12 = 0L;
			int num13 = 0;
			while (true)
			{
				LiveNoteEffectAsset.RightCenterPosXSetParam rightCenterPosXSetParam = rightCenterWidthSetParams[(nint)num12];
				Transform transform4 = rightCenterPosXSetParam.transform;
				float posOffset2 = rightCenterPosXSetParam.posOffset;
				Vector3 localPosition3 = transform4.localPosition;
				Vector3 localPosition4 = rightCenterPosXSetParam.transform.localPosition;
				transform4.localPosition = new Vector3
				{
					x = posOffset2 - width * 0.5f,
					y = localPosition3.y,
					z = localPosition4.z
				};
				if (num13 + 1 >= rightCenterWidthSetParams.Length)
				{
					break;
				}
				num12++;
				num13++;
			}
		}

		public void SetPosition(Vector3 pos)
		{
			transform.position = pos;
		}

		public void RegisterStopCallback(Action<LiveGameNoteEffectBase> completeCallback)
		{
			_onStopCallback = completeCallback;
		}

		public void Play(NoteSimulateJudgement judgement)
		{
			if (_isPlaying)
			{
				Stop();
			}
			LiveNoteEffectAsset asset = _asset;
			_isPlaying = true;
			Animator animator = asset.Animator;
			animator.enabled = true;
			LiveNoteEffectAsset.AnimType key = ConvertAnimType(judgement);
			animator.Play(_playStateHashDictionary[key]);
		}

		public void Stop()
		{
			LiveNoteEffectAsset asset = _asset;
			_isPlaying = false;
			asset.Animator.enabled = false;
		}

		public void RestoreDefaultValues()
		{
			_asset.Animator.WriteDefaultValues();
		}

		public void EnableAnimator()
		{
			_asset.Animator.enabled = true;
		}

		public void Pause()
		{
			if (!gameObject.activeSelf)
			{
				return;
			}
			_asset.Animator.speed = 0f;
			ParticleSystem[] particleSystems = _particleSystems;
			if (particleSystems.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				particleSystems[(nint)num].Pause();
				if (num2 + 1 >= particleSystems.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		public void Resume()
		{
			if (!gameObject.activeSelf)
			{
				return;
			}
			_asset.Animator.speed = 1f;
			ParticleSystem[] particleSystems = _particleSystems;
			if (particleSystems.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				particleSystems[(nint)num].Play();
				if (num2 + 1 >= particleSystems.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		private void OnStopCallback()
		{
			_onStopCallback?.Invoke(this);
		}

		private void OnDestroy()
		{
			Dictionary<LiveNoteEffectAsset.AnimType, AnimationFinishEventTrigger> animationFinishEventTriggerDictionary = _animationFinishEventTriggerDictionary;
			if (animationFinishEventTriggerDictionary == null)
			{
				return;
			}
			using ValueEnumerator<FromDictionary<LiveNoteEffectAsset.AnimType, AnimationFinishEventTrigger>, KeyValuePair<LiveNoteEffectAsset.AnimType, AnimationFinishEventTrigger>> valueEnumerator = animationFinishEventTriggerDictionary.AsValueEnumerable().GetEnumerator<FromDictionary<LiveNoteEffectAsset.AnimType, AnimationFinishEventTrigger>, KeyValuePair<LiveNoteEffectAsset.AnimType, AnimationFinishEventTrigger>>();
			while (true)
			{
				bool flag = valueEnumerator.MoveNext();
				KeyValuePair<LiveNoteEffectAsset.AnimType, AnimationFinishEventTrigger> current = valueEnumerator.Current;
				if (!flag)
				{
					break;
				}
				current.Value.Dispose();
			}
		}

		private static LiveNoteEffectAsset.AnimType ConvertAnimType(NoteSimulateJudgement judgement)
		{
			if ((uint)(judgement + -2) <= 4u)
			{
				return (judgement + -2 == NoteSimulateJudgement.Wait) ? LiveNoteEffectAsset.AnimType.Bad : ((judgement + -2 == NoteSimulateJudgement.Miss) ? LiveNoteEffectAsset.AnimType.Good : ((judgement + -2 != NoteSimulateJudgement.Bad) ? LiveNoteEffectAsset.AnimType.Perfect : LiveNoteEffectAsset.AnimType.Great));
			}
			return LiveNoteEffectAsset.AnimType.None;
		}
	}
}
