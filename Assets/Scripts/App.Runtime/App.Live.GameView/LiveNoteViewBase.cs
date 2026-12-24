using System;
using App.Live.View;
using FTLiveSimulator;
using SiriusAsset;
using UnityEngine;
using UnityEngine.Rendering;

namespace App.Live.GameView
{
	public abstract class LiveNoteViewBase : LiveViewElementBase, ILivePausable
	{
		[Header("ノーツ間の描画順を決めるグループ")]
		[SerializeField]
		private SortingGroup _sortingGroup;

		[SerializeField]
		private GameObject _gekisouEffectObject;

		[SerializeField]
		private ParticleSystem _gekisouEffectParticleSystem;

		[SerializeField]
		[Header("一時停止時にPauseする対象")]
		private Animator[] _pauseTargetAnimators;

		[SerializeField]
		private ParticleSystem[] _pauseTargetParticleSystems;

		[SerializeField]
		private LoopAnimationTimeSync[] _pauseTargetLoopAnimations;

		[SerializeField]
		protected float _viewProgress;

		[SerializeField]
		protected float _laneCenter;

		[SerializeField]
		protected long _noteId = -1L;

		protected bool _dirty;

		protected float _width;

		private float _appliedViewWidth = float.NaN;

		private float _appliedLaneCenter = float.NaN;

		private int _appliedSortingOrder = int.MinValue;

		private NoteRhythmType _rhythmType;

		private NoteRhythmType _appliedRhythmType;

		[SerializeField]
		internal float _maxWidth;

		[SerializeField]
		internal float _maxViewWidth;

		[SerializeField]
		protected float _noteOneUnitWidth;

		protected Vector3 _liveNoteSpawnRoot;

		protected IReadOnlyLiveNoteJudgementRoot _liveNoteJudgementRoot;

		protected bool _isCritical;

		protected bool _isShowEaseNote;

		public int NoteTimeMs { get; private set; }

		public float LaneCenter => _laneCenter;

		public void Initialize(float noteOneUnitWidth, Vector3 liveNoteSpawnRoot, IReadOnlyLiveNoteJudgementRoot liveNoteJudgementRoot, LiveNoteSkinAsset noteSkinAsset, bool isShowEaseNote)
		{
			_liveNoteJudgementRoot = liveNoteJudgementRoot;
			_noteOneUnitWidth = noteOneUnitWidth;
			_liveNoteSpawnRoot = liveNoteSpawnRoot;
			_isShowEaseNote = isShowEaseNote;
			int laneCount = liveNoteJudgementRoot.LaneCount;
			float noteOneUnitWidth2 = _noteOneUnitWidth;
			_maxWidth = ((laneCount <= 12) ? 12 : laneCount);
			_maxViewWidth = noteOneUnitWidth2 * (float)((laneCount <= 12) ? 12 : laneCount);
			if (noteSkinAsset != null)
			{
				SetupNoteSkin(noteSkinAsset);
			}
			SetDrawOrderRank(0);
		}

		protected abstract void SetupNoteSkin(LiveNoteSkinAsset noteSkinAsset);

		public void Setup(long noteId, float width, float laneCenter, int noteTimeMs = 0, bool isCritical = false)
		{
			_noteId = noteId;
			_width = width;
			_laneCenter = laneCenter;
			NoteTimeMs = noteTimeMs;
			_isCritical = isCritical;
			OnSetup();
		}

		protected virtual void OnSetup()
		{
		}

		public void SetupRhythmSupport(NoteRhythmType rhythmType, bool isRhythmSupportEnabled)
		{
			_rhythmType = rhythmType;
			SetRhythmSupportEnabled(isRhythmSupportEnabled);
		}

		public void SetRhythmSupportEnabled(bool isEnabled)
		{
			NoteRhythmType noteRhythmType = (isEnabled ? _rhythmType : NoteRhythmType.None);
			if (_appliedRhythmType != noteRhythmType)
			{
				_appliedRhythmType = noteRhythmType;
				OnApplyRhythmType(noteRhythmType);
				_appliedViewWidth = float.NaN;
				_dirty = true;
			}
		}

		protected virtual void OnApplyRhythmType(NoteRhythmType rhythmType)
		{
		}

		public void Reset()
		{
			_rhythmType = NoteRhythmType.None;
			_viewProgress = 0f;
			_laneCenter = 0f;
			_noteId = -1L;
			_dirty = false;
			_appliedLaneCenter = float.NaN;
			_width = 0f;
			_appliedViewWidth = float.NaN;
		}

		public void SetWidth(float width)
		{
			ParticleSystem gekisouEffectParticleSystem = _gekisouEffectParticleSystem;
			_width = width;
			_dirty = true;
			if (gekisouEffectParticleSystem != null)
			{
				ParticleSystem.ShapeModule shape = _gekisouEffectParticleSystem.shape;
				Vector3 scale = shape.scale;
				Vector3 scale2 = shape.scale;
				shape.scale = new Vector3
				{
					x = width + -0.02f,
					y = scale.y,
					z = scale2.z
				};
			}
		}

		public void SetLaneCenter(float laneCenter)
		{
			_laneCenter = laneCenter;
			_dirty = true;
		}

		public void SetViewProgress(float progress)
		{
			_viewProgress = progress;
			_dirty = true;
		}

		public virtual void Pause()
		{
			Animator[] pauseTargetAnimators = _pauseTargetAnimators;
			if (pauseTargetAnimators != null && pauseTargetAnimators.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					pauseTargetAnimators[(nint)num].speed = 0f;
					if (num2 + 1 >= pauseTargetAnimators.Length)
					{
						break;
					}
					num++;
					num2++;
				}
			}
			ParticleSystem[] pauseTargetParticleSystems = _pauseTargetParticleSystems;
			if (pauseTargetParticleSystems != null && pauseTargetParticleSystems.Length >= 1)
			{
				long num3 = 0L;
				int num4 = 0;
				while (true)
				{
					pauseTargetParticleSystems[(nint)num3].Pause();
					if (num4 + 1 >= pauseTargetParticleSystems.Length)
					{
						break;
					}
					num3++;
					num4++;
				}
			}
			LoopAnimationTimeSync[] pauseTargetLoopAnimations = _pauseTargetLoopAnimations;
			if (pauseTargetLoopAnimations == null || pauseTargetLoopAnimations.Length < 1)
			{
				return;
			}
			long num5 = 0L;
			int num6 = 0;
			while (true)
			{
				pauseTargetLoopAnimations[(nint)num5].Pause();
				if (num6 + 1 >= pauseTargetLoopAnimations.Length)
				{
					break;
				}
				num5++;
				num6++;
			}
		}

		public virtual void Resume()
		{
			Animator[] pauseTargetAnimators = _pauseTargetAnimators;
			if (pauseTargetAnimators != null && pauseTargetAnimators.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					pauseTargetAnimators[(nint)num].speed = 1f;
					if (num2 + 1 >= pauseTargetAnimators.Length)
					{
						break;
					}
					num++;
					num2++;
				}
			}
			ParticleSystem[] pauseTargetParticleSystems = _pauseTargetParticleSystems;
			if (pauseTargetParticleSystems != null && pauseTargetParticleSystems.Length >= 1)
			{
				long num3 = 0L;
				int num4 = 0;
				while (true)
				{
					pauseTargetParticleSystems[(nint)num3].Play();
					if (num4 + 1 >= pauseTargetParticleSystems.Length)
					{
						break;
					}
					num3++;
					num4++;
				}
			}
			LoopAnimationTimeSync[] pauseTargetLoopAnimations = _pauseTargetLoopAnimations;
			if (pauseTargetLoopAnimations == null || pauseTargetLoopAnimations.Length < 1)
			{
				return;
			}
			long num5 = 0L;
			int num6 = 0;
			while (true)
			{
				pauseTargetLoopAnimations[(nint)num5].Resume();
				if (num6 + 1 >= pauseTargetLoopAnimations.Length)
				{
					break;
				}
				num5++;
				num6++;
			}
		}

		public void SetActiveGekisouEffect(bool isActive)
		{
			if (!(_gekisouEffectObject == null))
			{
				_gekisouEffectObject.SetActive(isActive);
			}
		}

		public void UpdateView()
		{
			if (!_dirty)
			{
				return;
			}
			IReadOnlyLiveNoteJudgementRoot liveNoteJudgementRoot = _liveNoteJudgementRoot;
			Vector3 liveNoteSpawnRoot = _liveNoteSpawnRoot;
			float viewProgress = _viewProgress;
			Vector3 vector = LiveCalculator.EarlyVector3Lerp(liveNoteSpawnRoot, liveNoteJudgementRoot.GetNoteJudgementPosition(_laneCenter), viewProgress, isClamp: false);
			float width = _width;
			float noteOneUnitWidth = _noteOneUnitWidth;
			float x = Vector3.one.x;
			float y = Vector3.one.y;
			float z = Vector3.one.z;
			Transform transform = base.transform;
			transform.localPosition = vector;
			transform.localScale = new Vector3
			{
				x = viewProgress * x,
				y = viewProgress * y,
				z = viewProgress * z
			};
			OnUpdatePosition(vector);
			float appliedViewWidth = _appliedViewWidth;
			float num = ((!(Math.Abs(appliedViewWidth) > Math.Abs(width * noteOneUnitWidth))) ? Math.Abs(width * noteOneUnitWidth) : Math.Abs(appliedViewWidth)) * 1E-06f;
			float epsilon = Mathf.Epsilon;
			if (Math.Abs(width * noteOneUnitWidth - appliedViewWidth) < ((!(num > epsilon * 8f)) ? (epsilon * 8f) : num))
			{
				float laneCenter = _laneCenter;
				float appliedLaneCenter = _appliedLaneCenter;
				float num2 = ((!(Math.Abs(appliedLaneCenter) > Math.Abs(laneCenter))) ? Math.Abs(laneCenter) : Math.Abs(appliedLaneCenter)) * 1E-06f;
				if (Math.Abs(laneCenter - appliedLaneCenter) < ((!(num2 > epsilon * 8f)) ? (epsilon * 8f) : num2))
				{
					goto IL_02b6;
				}
			}
			OnSetViewWidth(width * noteOneUnitWidth);
			float laneCenter2 = _laneCenter;
			_appliedViewWidth = width * noteOneUnitWidth;
			_appliedLaneCenter = laneCenter2;
			IL_02b6:
			_dirty = false;
		}

		public void SetDrawOrderRank(int rank)
		{
			int sortingOrderFromDrawOrderRank = LiveNoteViewUtility.GetSortingOrderFromDrawOrderRank(rank);
			if (_appliedSortingOrder != sortingOrderFromDrawOrderRank)
			{
				SortingGroup sortingGroup = _sortingGroup;
				_appliedSortingOrder = sortingOrderFromDrawOrderRank;
				sortingGroup.sortingOrder = sortingOrderFromDrawOrderRank;
			}
		}

		protected virtual void OnUpdatePosition(Vector3 position)
		{
		}

		protected virtual void OnSetViewWidth(float viewWidth)
		{
		}
	}
}
