using DG.Tweening.Core;
using DG.Tweening.Core.Easing;
using DG.Tweening.Plugins;
using DG.Tweening.Plugins.Core.PathCore;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace DG.Tweening
{
	public static class TweenSettingsExtensions
	{
		public static T SetAutoKill<T>(this T t, bool autoKillOnCompletion) where T : Tween
		{
			if (t != null)
			{
				if (!t.active)
				{
					return t;
				}
				if (t.creationLocked)
				{
					return t;
				}
				t.autoKill = autoKillOnCompletion;
				return t;
			}
			return t;
		}

		public static T SetId<T>(this T t, string stringId) where T : Tween
		{
			if (t != null)
			{
				if (!t.active)
				{
					return t;
				}
				t.stringId = stringId;
			}
			return t;
		}

		public static T SetLink<T>(this T t, GameObject gameObject) where T : Tween
		{
			if (t != null)
			{
				if (!t.active)
				{
					return t;
				}
				if (t.isSequenced)
				{
					return t;
				}
				if (gameObject == null)
				{
					return t;
				}
				TweenManager.AddTweenLink(t, new TweenLink(gameObject, LinkBehaviour.KillOnDestroy));
			}
			return t;
		}

		public static T SetTarget<T>(this T t, object target) where T : Tween
		{
			if (t != null)
			{
				if (!t.active)
				{
					return t;
				}
				if (DOTween.debugStoreTargetId)
				{
					Component component = ((target == null) ? null : (target as Component));
					t.debugTargetId = ((!(component != null)) ? target.ToString() : component.name);
				}
				t.target = target;
			}
			return t;
		}

		public static T SetLoops<T>(this T t, int loops, LoopType loopType) where T : Tween
		{
			if (t != null)
			{
				if (!t.active)
				{
					return t;
				}
				if (t.creationLocked)
				{
					return t;
				}
				TweenType tweenType = t.tweenType;
				t.loops = ((loops < -1) ? (-1) : (((uint)loops <= 1u) ? 1 : loops));
				t.loopType = loopType;
				if (tweenType != TweenType.Tweener)
				{
					return t;
				}
				t.fullDuration = (((uint)((loops < -1) ? (-1) : (((uint)loops <= 1u) ? 1 : loops)) >> 31 << 31 != 0) ? float.PositiveInfinity : (t.duration * (float)((loops < -1) ? (-1) : (((uint)loops <= 1u) ? 1 : loops))));
				return t;
			}
			return t;
		}

		public static T SetEase<T>(this T t, Ease ease) where T : Tween
		{
			if (t != null)
			{
				if (!t.active)
				{
					return t;
				}
				t.easeType = ease;
				if (EaseManager.IsFlashEase(ease))
				{
					float easeOvershootOrAmplitude = t.easeOvershootOrAmplitude;
					float easeOvershootOrAmplitude2;
					if (easeOvershootOrAmplitude == float.PositiveInfinity)
					{
						easeOvershootOrAmplitude2 = -2.1474836E+09f;
					}
					else
					{
						float num = easeOvershootOrAmplitude;
						easeOvershootOrAmplitude2 = ((num == num) ? ((!(num < 2.1474836E+09f)) ? int.MaxValue : ((num > -2.1474836E+09f) ? ((int)num) : int.MinValue)) : 0);
					}
					t.easeOvershootOrAmplitude = easeOvershootOrAmplitude2;
				}
				t.customEase = null;
			}
			return t;
		}

		public static T SetEase<T>(this T t, AnimationCurve animCurve) where T : Tween
		{
			if (t != null)
			{
				if (!t.active)
				{
					return t;
				}
				t.easeType = Ease.INTERNAL_Custom;
				t.customEase = new EaseCurve(animCurve).Evaluate;
			}
			return t;
		}

		public static T SetUpdate<T>(this T t, bool isIndependentUpdate) where T : Tween
		{
			if (t != null)
			{
				if (!t.active)
				{
					return t;
				}
				TweenManager.SetUpdateType(t, DOTween.defaultUpdateType, isIndependentUpdate);
			}
			return t;
		}

		public static T OnStart<T>(this T t, TweenCallback action) where T : Tween
		{
			if (t != null)
			{
				if (!t.active)
				{
					return t;
				}
				t.onStart = action;
			}
			return t;
		}

		public static T OnPlay<T>(this T t, TweenCallback action) where T : Tween
		{
			if (t != null)
			{
				if (!t.active)
				{
					return t;
				}
				t.onPlay = action;
			}
			return t;
		}

		public static T OnRewind<T>(this T t, TweenCallback action) where T : Tween
		{
			if (t != null)
			{
				if (!t.active)
				{
					return t;
				}
				t.onRewind = action;
			}
			return t;
		}

		public static T OnUpdate<T>(this T t, TweenCallback action) where T : Tween
		{
			if (t != null)
			{
				if (!t.active)
				{
					return t;
				}
				t.onUpdate = action;
			}
			return t;
		}

		public static T OnStepComplete<T>(this T t, TweenCallback action) where T : Tween
		{
			if (t != null)
			{
				if (!t.active)
				{
					return t;
				}
				t.onStepComplete = action;
			}
			return t;
		}

		public static T OnComplete<T>(this T t, TweenCallback action) where T : Tween
		{
			if (t != null)
			{
				if (!t.active)
				{
					return t;
				}
				t.onComplete = action;
			}
			return t;
		}

		public static T OnKill<T>(this T t, TweenCallback action) where T : Tween
		{
			if (t != null)
			{
				if (!t.active)
				{
					return t;
				}
				t.onKill = action;
			}
			return t;
		}

		public static Sequence Append(this Sequence s, Tween t)
		{
			if (ValidateAddToSequence(s, t))
			{
				Sequence sequence = Sequence.DoInsert(s, t, s.duration);
			}
			return s;
		}

		public static Sequence Join(this Sequence s, Tween t)
		{
			if (ValidateAddToSequence(s, t))
			{
				Sequence sequence = Sequence.DoInsert(s, t, s.lastTweenInsertTime);
			}
			return s;
		}

		public static Sequence Insert(this Sequence s, float atPosition, Tween t)
		{
			if (ValidateAddToSequence(s, t))
			{
				Sequence sequence = Sequence.DoInsert(s, t, atPosition);
			}
			return s;
		}

		public static Sequence AppendInterval(this Sequence s, float interval)
		{
			if (ValidateAddToSequence(s, null, ignoreTween: true))
			{
				s.duration = (s.lastTweenInsertTime = s.duration) + interval;
			}
			return s;
		}

		public static Sequence PrependInterval(this Sequence s, float interval)
		{
			if (ValidateAddToSequence(s, null, ignoreTween: true))
			{
				Sequence sequence = Sequence.DoPrependInterval(s, interval);
			}
			return s;
		}

		public static Sequence InsertCallback(this Sequence s, float atPosition, TweenCallback callback)
		{
			bool flag = ValidateAddToSequence(s, null, ignoreTween: true);
			if (callback != null && flag)
			{
				Sequence sequence = Sequence.DoInsertCallback(s, callback, atPosition);
			}
			return s;
		}

		private static bool ValidateAddToSequence(Sequence s, Tween t, bool ignoreTween = false)
		{
			if (s != null)
			{
				if (s.active)
				{
					if (s.creationLocked)
					{
						Debugger.Sequence.LogAddToLockedSequence();
						return false;
					}
					if (!ignoreTween)
					{
						if (t != null)
						{
							if (t.active)
							{
								if (!t.isSequenced)
								{
									return true;
								}
								Debugger.Sequence.LogAddAlreadySequencedTween(t);
								return false;
							}
							Debugger.Sequence.LogAddInactiveTween(t);
							return false;
						}
						Debugger.Sequence.LogAddNullTween();
						return false;
					}
					return true;
				}
				Debugger.Sequence.LogAddToInactiveSequence();
				return false;
			}
			Debugger.Sequence.LogAddToNullSequence();
			return false;
		}

		public static T From<T>(this T t, bool isRelative) where T : Tweener
		{
			return t.From(true, isRelative);
		}

		public static T From<T>(this T t, bool setImmediately, bool isRelative) where T : Tweener
		{
			if (t != null)
			{
				if (!t.active)
				{
					return t;
				}
				if (t.creationLocked)
				{
					return t;
				}
				if (!t.isFromAllowed)
				{
					return t;
				}
				t.isFrom = true;
				if (setImmediately)
				{
					bool flag = isRelative && !t.isBlendable;
					Tweener tweener = t.SetFrom(flag);
				}
				else
				{
					t.isRelative = isRelative;
				}
			}
			return t;
		}

		public static T SetDelay<T>(this T t, float delay) where T : Tween
		{
			if (t != null)
			{
				if (!t.active)
				{
					return t;
				}
				if (t.creationLocked)
				{
					return t;
				}
				if (t.tweenType == TweenType.Sequence)
				{
					Sequence sequence = (t as Sequence).PrependInterval(delay);
				}
				else
				{
					t.delay = delay;
					t.delayComplete = delay <= 0f;
				}
			}
			return t;
		}

		public static T SetRelative<T>(this T t, bool isRelative) where T : Tween
		{
			if (t != null)
			{
				if (!t.active)
				{
					return t;
				}
				if (t.creationLocked)
				{
					return t;
				}
				if (t.isFrom)
				{
					return t;
				}
				if (t.isBlendable)
				{
					return t;
				}
				t.isRelative = isRelative;
				return t;
			}
			return t;
		}

		public static T SetSpeedBased<T>(this T t) where T : Tween
		{
			if (t != null)
			{
				if (!t.active)
				{
					return t;
				}
				if (t.creationLocked)
				{
					return t;
				}
				t.isSpeedBased = true;
				return t;
			}
			return t;
		}

		public static Tweener SetOptions(this TweenerCore<Vector2, Vector2, VectorOptions> t, bool snapping)
		{
			if (t != null)
			{
				if (!t.active)
				{
					return t;
				}
				t.plugOptions.snapping = snapping;
			}
			return t;
		}

		public static Tweener SetOptions(this TweenerCore<Vector2, Vector2, VectorOptions> t, AxisConstraint axisConstraint, bool snapping = false)
		{
			if (t != null)
			{
				if (!t.active)
				{
					return t;
				}
				t.plugOptions.axisConstraint = axisConstraint;
				t.plugOptions.snapping = snapping;
			}
			return t;
		}

		public static Tweener SetOptions(this TweenerCore<Vector3, Vector3, VectorOptions> t, bool snapping)
		{
			if (t != null)
			{
				if (!t.active)
				{
					return t;
				}
				t.plugOptions.snapping = snapping;
			}
			return t;
		}

		public static Tweener SetOptions(this TweenerCore<string, string, StringOptions> t, bool richTextEnabled, ScrambleMode scrambleMode = ScrambleMode.None, string scrambleChars = null)
		{
			if (t != null)
			{
				if (!t.active)
				{
					return t;
				}
				t.plugOptions.richTextEnabled = richTextEnabled;
				t.plugOptions.scrambleMode = scrambleMode;
				if (string.IsNullOrEmpty(scrambleChars))
				{
					return t;
				}
				char[] scrambledChars = ((scrambleChars.Length <= 1) ? (scrambleChars + scrambleChars) : scrambleChars).ToCharArray();
				t.plugOptions.scrambledChars = scrambledChars;
				t.plugOptions.scrambledChars.ScrambleChars();
			}
			return t;
		}

		public static Tweener SetOptions(this TweenerCore<Vector3, Vector3[], Vector3ArrayOptions> t, bool snapping)
		{
			if (t != null)
			{
				if (!t.active)
				{
					return t;
				}
				t.plugOptions.snapping = snapping;
			}
			return t;
		}
	}
}
