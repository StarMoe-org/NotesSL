using System;
using System.Collections.Generic;
using System.Linq;
using SiriusAsset;
using UnityEngine;

namespace App.Live.GameView
{
	public abstract class LiveSpritePartsNoteViewBase : LiveNoteViewBase
	{
		[SerializeField]
		protected SpriteRenderer _mainSpriteRenderer;

		[SerializeField]
		protected SpriteRenderer _markSpriteRenderer;

		[SerializeField]
		protected SpriteRenderer _leftSpriteRenderer;

		[SerializeField]
		protected SpriteRenderer _rightSpriteRenderer;

		[SerializeField]
		[Tooltip("傾きごとのスプライト")]
		private NoteSideParts[] _parts;

		[Tooltip("中央からの距離に応じた傾き閾値（昇順で設定）")]
		[SerializeField]
		private TiltThreshold[] _tiltThresholds;

		private Dictionary<int, NoteSideParts> _partDictionary;

		private readonly Dictionary<int, NoteSideParts>[] _partDictionaries = new Dictionary<int, NoteSideParts>[PartDictionaryCount];

		private static readonly int PartDictionaryCount;

		private Sprite _normalMainSprite;

		private Sprite _normalCenterMarkSprite;

		private NoteSideParts[] _normalParts;

		private NoteRhythmType _currentPartsType;

		private bool _isNoteSkinApplied;

		private NoteRhythmSupportSprites _eighthRhythmSupportSprites;

		private NoteRhythmSupportSprites _otherRhythmSupportSprites;

		private bool _prevCritical;

		protected sealed override void SetupNoteSkin(LiveNoteSkinAsset noteSkinAsset)
		{
			NoteSkinAssetUnit targetNoteSkinAssetUnit = GetTargetNoteSkinAssetUnit(noteSkinAsset);
			if (!(targetNoteSkinAssetUnit == null))
			{
				if (_mainSpriteRenderer != null)
				{
					_mainSpriteRenderer.sprite = targetNoteSkinAssetUnit.MainSprite;
				}
				if (_markSpriteRenderer != null)
				{
					_markSpriteRenderer.sprite = targetNoteSkinAssetUnit.CenterMarkSprite;
				}
				_parts = GetNoteParts(noteSkinAsset);
				_tiltThresholds = GetTiltThresholds(noteSkinAsset);
				_isNoteSkinApplied = true;
				_normalMainSprite = targetNoteSkinAssetUnit.MainSprite;
				_normalCenterMarkSprite = targetNoteSkinAssetUnit.CenterMarkSprite;
				_normalParts = _parts;
				Dictionary<int, NoteSideParts>[] partDictionaries = _partDictionaries;
				_currentPartsType = NoteRhythmType.None;
				Array.Clear(partDictionaries, 0, partDictionaries.Length);
				_partDictionary = null;
				_eighthRhythmSupportSprites = GetAvailableSprites(targetNoteSkinAssetUnit.EighthRhythmSupportSprites);
				_otherRhythmSupportSprites = GetAvailableSprites(targetNoteSkinAssetUnit.OtherRhythmSupportSprites);
				OnSetupNoteSkin(noteSkinAsset);
			}
		}

		protected sealed override void OnApplyRhythmType(NoteRhythmType rhythmType)
		{
			if (_isNoteSkinApplied)
			{
				NoteRhythmSupportSprites rhythmSupportSprites = GetRhythmSupportSprites(rhythmType);
				if (_mainSpriteRenderer != null)
				{
					_mainSpriteRenderer.sprite = ((rhythmSupportSprites != null) ? rhythmSupportSprites.MainSprite : _normalMainSprite);
				}
				if (_markSpriteRenderer != null)
				{
					Sprite sprite = rhythmSupportSprites?.CenterMarkSprite;
					_markSpriteRenderer.sprite = ((!(sprite != null)) ? _normalCenterMarkSprite : rhythmSupportSprites.CenterMarkSprite);
				}
				if (_currentPartsType != ((rhythmSupportSprites != null) ? rhythmType : NoteRhythmType.None))
				{
					_currentPartsType = ((rhythmSupportSprites != null) ? rhythmType : NoteRhythmType.None);
					_parts = ((rhythmSupportSprites != null) ? rhythmSupportSprites.Parts : _normalParts);
					_partDictionary = null;
					OnApplyRhythmPartsType((rhythmSupportSprites != null) ? rhythmType : NoteRhythmType.None);
				}
			}
		}

		private static NoteRhythmSupportSprites GetAvailableSprites(NoteRhythmSupportSprites sprites)
		{
			if (sprites != null)
			{
				return (!sprites.HasSprites) ? null : sprites;
			}
			return null;
		}

		private NoteRhythmSupportSprites GetRhythmSupportSprites(NoteRhythmType rhythmType)
		{
			return SelectRhythmSupportSprites(rhythmType, _eighthRhythmSupportSprites, _otherRhythmSupportSprites);
		}

		protected static T SelectRhythmSupportSprites<T>(NoteRhythmType rhythmType, T eighthSprites, T otherSprites) where T : class
		{
			return rhythmType switch
			{
				NoteRhythmType.Eighth => eighthSprites, 
				NoteRhythmType.Other => otherSprites, 
				_ => null, 
			};
		}

		protected abstract NoteSkinAssetUnit GetTargetNoteSkinAssetUnit(LiveNoteSkinAsset noteSkinAsset);

		protected abstract NoteSideParts[] GetNoteParts(LiveNoteSkinAsset noteSkinAsset);

		protected abstract TiltThreshold[] GetTiltThresholds(LiveNoteSkinAsset noteSkinAsset);

		protected virtual void OnSetupNoteSkin(LiveNoteSkinAsset noteSkinAsset)
		{
		}

		public virtual void OnApplyRhythmPartsType(NoteRhythmType partsType)
		{
		}

		protected override void OnSetup()
		{
			bool prevCritical = _prevCritical;
			bool isCritical = _isCritical;
			if (prevCritical == isCritical || !_isShowEaseNote)
			{
				return;
			}
			SpriteRenderer markSpriteRenderer = _markSpriteRenderer;
			_prevCritical = isCritical;
			if (markSpriteRenderer != null)
			{
				Transform transform = _markSpriteRenderer.transform;
				bool isCritical2 = _isCritical;
				Vector3 one = Vector3.one;
				float z;
				float y2;
				float x2;
				if (!isCritical2)
				{
					float x = one.x;
					float y = one.y;
					z = one.z;
					y2 = y;
					x2 = x;
				}
				else
				{
					float num = one.x + one.x;
					float num2 = one.y + one.y;
					z = one.z + one.z;
					y2 = num2;
					x2 = num;
				}
				transform.localScale = new Vector3
				{
					x = x2,
					y = y2,
					z = z
				};
				SpriteRenderer markSpriteRenderer2 = _markSpriteRenderer;
				bool isCritical3 = _isCritical;
				markSpriteRenderer2.color = new Color
				{
					r = (isCritical3 ? 0f : 1f),
					g = (isCritical3 ? 0f : 1f),
					b = (isCritical3 ? 0f : 1f),
					a = 1f
				};
			}
		}

		protected override void OnSetViewWidth(float viewWidth)
		{
			if (_mainSpriteRenderer == null || _leftSpriteRenderer == null || _rightSpriteRenderer == null)
			{
				return;
			}
			Dictionary<int, NoteSideParts> partDictionary = GetPartDictionary();
			if (partDictionary.Count == 0)
			{
				return;
			}
			float width = _width;
			float laneCenter = _laneCenter;
			int tiltValue = GetTiltValue(Math.Abs(laneCenter - width * 0.5f + -11.5f));
			int tiltValue2 = GetTiltValue(Math.Abs(laneCenter + width * 0.5f + -11.5f));
			NoteSideParts valueOrDefault = partDictionary.GetValueOrDefault(tiltValue);
			if (valueOrDefault == null)
			{
				valueOrDefault = partDictionary.GetValueOrDefault(0);
			}
			NoteSideParts valueOrDefault2 = partDictionary.GetValueOrDefault(tiltValue2);
			if (valueOrDefault2 == null)
			{
				valueOrDefault2 = partDictionary.GetValueOrDefault(0);
			}
			if (valueOrDefault == null || valueOrDefault2 == null)
			{
				return;
			}
			Sprite sprite;
			float num;
			bool flipX;
			float num2;
			Sprite sprite2;
			bool flipX2;
			if (laneCenter - width * 0.5f < 11.5f && laneCenter + width * 0.5f > 11.5f)
			{
				sprite = valueOrDefault2.RightSprite;
				num = valueOrDefault2.RightOverhang;
				flipX = false;
				num2 = valueOrDefault.RightOverhang;
				sprite2 = valueOrDefault.RightSprite;
				flipX2 = true;
			}
			else if (laneCenter < 11.5f)
			{
				sprite = valueOrDefault2.LeftSprite;
				num = valueOrDefault2.LeftOverhang;
				flipX = true;
				num2 = valueOrDefault.RightOverhang;
				sprite2 = valueOrDefault.RightSprite;
				flipX2 = true;
			}
			else
			{
				num2 = valueOrDefault.LeftOverhang;
				sprite2 = valueOrDefault.LeftSprite;
				sprite = valueOrDefault2.RightSprite;
				num = valueOrDefault2.RightOverhang;
				flipX2 = false;
				flipX = false;
			}
			if (!(sprite2 == null) && !(sprite == null))
			{
				_leftSpriteRenderer.sprite = sprite2;
				_leftSpriteRenderer.flipX = flipX2;
				_leftSpriteRenderer.flipY = false;
				SpriteRenderer leftSpriteRenderer = _leftSpriteRenderer;
				Bounds bounds = sprite2.bounds;
				Bounds bounds2 = sprite2.bounds;
				leftSpriteRenderer.size = new Vector2
				{
					x = bounds.extents.x + bounds.extents.x,
					y = bounds2.extents.y + bounds2.extents.y
				};
				Transform transform = _leftSpriteRenderer.transform;
				Bounds bounds3 = sprite2.bounds;
				transform.localPosition = new Vector3
				{
					x = (bounds3.extents.x + bounds3.extents.x) * 0.5f - viewWidth * 0.5f - num2
				};
				_rightSpriteRenderer.sprite = sprite;
				_rightSpriteRenderer.flipX = flipX;
				_rightSpriteRenderer.flipY = false;
				SpriteRenderer rightSpriteRenderer = _rightSpriteRenderer;
				Bounds bounds4 = sprite.bounds;
				Bounds bounds5 = sprite.bounds;
				rightSpriteRenderer.size = new Vector2
				{
					x = bounds4.extents.x + bounds4.extents.x,
					y = bounds5.extents.y + bounds5.extents.y
				};
				Transform transform2 = _rightSpriteRenderer.transform;
				Bounds bounds6 = sprite.bounds;
				transform2.localPosition = new Vector3
				{
					x = num + (viewWidth * 0.5f - (bounds6.extents.x + bounds6.extents.x) * 0.5f)
				};
				Bounds bounds7 = sprite2.bounds;
				Bounds bounds8 = sprite.bounds;
				Bounds bounds9 = sprite2.bounds;
				Bounds bounds10 = sprite.bounds;
				if ((bool)_mainSpriteRenderer && (bool)_mainSpriteRenderer.sprite)
				{
					SpriteRenderer mainSpriteRenderer = _mainSpriteRenderer;
					Bounds bounds11 = mainSpriteRenderer.sprite.bounds;
					mainSpriteRenderer.size = new Vector2
					{
						x = num + (num2 + (viewWidth - (bounds7.extents.x + bounds7.extents.x) - (bounds8.extents.x + bounds8.extents.x))),
						y = bounds11.extents.y + bounds11.extents.y
					};
					_mainSpriteRenderer.transform.localPosition = new Vector3
					{
						x = (num - num2) * 0.5f + (bounds9.extents.x + bounds9.extents.x - (bounds10.extents.x + bounds10.extents.x)) * 0.5f
					};
				}
			}
		}

		private int GetTiltValue(float distanceFromCenter)
		{
			TiltThreshold[] tiltThresholds = _tiltThresholds;
			if (tiltThresholds != null)
			{
				int num = tiltThresholds.Length;
				if (num == 0)
				{
					return 0;
				}
				if (num >= 1)
				{
					long num2 = 0L;
					uint num3 = (uint)num;
					TiltThreshold tiltThreshold;
					while (true)
					{
						tiltThreshold = tiltThresholds[(nint)num2];
						if (tiltThreshold.Distance >= distanceFromCenter)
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
						return tiltThresholds[num + -1].TiltValue;
					}
					return tiltThreshold.TiltValue;
				}
				if (num == 0)
				{
					throw new IndexOutOfRangeException();
				}
				return tiltThresholds[num + -1].TiltValue;
			}
			return 0;
		}

		private Dictionary<int, NoteSideParts> GetPartDictionary()
		{
			Dictionary<int, NoteSideParts> partDictionary = _partDictionary;
			if (partDictionary == null)
			{
				Dictionary<int, NoteSideParts>[] partDictionaries = _partDictionaries;
				NoteRhythmType currentPartsType = _currentPartsType;
				_partDictionary = partDictionaries[(int)currentPartsType];
				partDictionary = _partDictionary;
				if (partDictionary != null)
				{
					return partDictionary;
				}
				_partDictionary = new Dictionary<int, NoteSideParts>();
				NoteSideParts[] parts = _parts;
				if (parts != null && parts.Length >= 1)
				{
					long num = 0L;
					int num2 = 0;
					while (true)
					{
						NoteSideParts noteSideParts = parts[(nint)num];
						_partDictionary[noteSideParts.TiltValue] = noteSideParts;
						if (num2 + 1 >= parts.Length)
						{
							break;
						}
						num++;
						num2++;
					}
				}
				Dictionary<int, NoteSideParts>[] partDictionaries2 = _partDictionaries;
				if (partDictionaries2 == null)
				{
					throw new NullReferenceException();
				}
				Dictionary<int, NoteSideParts> partDictionary2 = _partDictionary;
				if (partDictionary2 != null)
				{
					object obj = partDictionary2;
					if (((!partDictionaries2.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
					{
						throw new ArrayTypeMismatchException();
					}
					partDictionaries2[(int)currentPartsType] = partDictionary2;
					partDictionary = _partDictionary;
				}
				else
				{
					partDictionaries2[(int)currentPartsType] = partDictionary2;
					partDictionary = _partDictionary;
				}
			}
			return partDictionary;
		}

		static LiveSpritePartsNoteViewBase()
		{
			Array values = Enum.GetValues(typeof(NoteRhythmType));
			Func<NoteRhythmType, int> selector = (NoteRhythmType type) => (int)type;
			NoteRhythmType[] array;
			if (values != null)
			{
				array = values as NoteRhythmType[];
				if (array == null)
				{
					throw new InvalidCastException();
				}
			}
			else
			{
				array = null;
			}
			PartDictionaryCount = array.Max(selector) + 1;
		}
	}
}
