using System;
using DG.Tweening.Core;
using DG.Tweening.Core.Enums;
using DG.Tweening.Plugins;
using DG.Tweening.Plugins.Core.PathCore;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace DG.Tweening
{
	public static class ShortcutExtensions
	{
		public static TweenerCore<float, float, FloatOptions> DOAspect(this Camera target, float endValue, float duration)
		{
			TweenerCore<float, float, FloatOptions> tweenerCore = DOTween.To(() => target.aspect, (float x) =>
			{
				target.aspect = x;
			}, endValue, duration);
			TweenerCore<float, float, FloatOptions> tweenerCore2 = tweenerCore.SetTarget(target);
			return tweenerCore;
		}

		public static TweenerCore<Color, Color, ColorOptions> DOColor(this Camera target, Color endValue, float duration)
		{
			TweenerCore<Color, Color, ColorOptions> tweenerCore = DOTween.To(() => target.backgroundColor, (Color x) =>
			{
				target.backgroundColor = x;
			}, endValue, duration);
			TweenerCore<Color, Color, ColorOptions> tweenerCore2 = tweenerCore.SetTarget(target);
			return tweenerCore;
		}

		public static TweenerCore<float, float, FloatOptions> DOFieldOfView(this Camera target, float endValue, float duration)
		{
			TweenerCore<float, float, FloatOptions> tweenerCore = DOTween.To(() => target.fieldOfView, (float x) =>
			{
				target.fieldOfView = x;
			}, endValue, duration);
			TweenerCore<float, float, FloatOptions> tweenerCore2 = tweenerCore.SetTarget(target);
			return tweenerCore;
		}

		public static TweenerCore<float, float, FloatOptions> DOOrthoSize(this Camera target, float endValue, float duration)
		{
			TweenerCore<float, float, FloatOptions> tweenerCore = DOTween.To(() => target.orthographicSize, (float x) =>
			{
				target.orthographicSize = x;
			}, endValue, duration);
			TweenerCore<float, float, FloatOptions> tweenerCore2 = tweenerCore.SetTarget(target);
			return tweenerCore;
		}

		public static TweenerCore<Rect, Rect, RectOptions> DOPixelRect(this Camera target, Rect endValue, float duration)
		{
			TweenerCore<Rect, Rect, RectOptions> tweenerCore = DOTween.To(() => target.pixelRect, (Rect x) =>
			{
				target.pixelRect = x;
			}, endValue, duration);
			TweenerCore<Rect, Rect, RectOptions> tweenerCore2 = tweenerCore.SetTarget(target);
			return tweenerCore;
		}

		public static TweenerCore<Rect, Rect, RectOptions> DORect(this Camera target, Rect endValue, float duration)
		{
			TweenerCore<Rect, Rect, RectOptions> tweenerCore = DOTween.To(() => target.rect, (Rect x) =>
			{
				target.rect = x;
			}, endValue, duration);
			TweenerCore<Rect, Rect, RectOptions> tweenerCore2 = tweenerCore.SetTarget(target);
			return tweenerCore;
		}

		public static TweenerCore<Color, Color, ColorOptions> DOColor(this Light target, Color endValue, float duration)
		{
			TweenerCore<Color, Color, ColorOptions> tweenerCore = DOTween.To(() => target.color, (Color x) =>
			{
				target.color = x;
			}, endValue, duration);
			TweenerCore<Color, Color, ColorOptions> tweenerCore2 = tweenerCore.SetTarget(target);
			return tweenerCore;
		}

		public static TweenerCore<float, float, FloatOptions> DOIntensity(this Light target, float endValue, float duration)
		{
			TweenerCore<float, float, FloatOptions> tweenerCore = DOTween.To(() => target.intensity, (float x) =>
			{
				target.intensity = x;
			}, endValue, duration);
			TweenerCore<float, float, FloatOptions> tweenerCore2 = tweenerCore.SetTarget(target);
			return tweenerCore;
		}

		public static TweenerCore<Color, Color, ColorOptions> DOColor(this Material target, Color endValue, float duration)
		{
			TweenerCore<Color, Color, ColorOptions> tweenerCore = DOTween.To(() => target.color, (Color x) =>
			{
				target.color = x;
			}, endValue, duration);
			TweenerCore<Color, Color, ColorOptions> tweenerCore2 = tweenerCore.SetTarget(target);
			return tweenerCore;
		}

		public static TweenerCore<Color, Color, ColorOptions> DOFade(this Material target, float endValue, float duration)
		{
			TweenerCore<Color, Color, ColorOptions> tweenerCore = DOTween.ToAlpha(() => target.color, (Color x) =>
			{
				target.color = x;
			}, endValue, duration);
			TweenerCore<Color, Color, ColorOptions> tweenerCore2 = tweenerCore.SetTarget(target);
			return tweenerCore;
		}

		public static TweenerCore<Vector3, Vector3, VectorOptions> DOMove(this Transform target, Vector3 endValue, float duration, bool snapping = false)
		{
			TweenerCore<Vector3, Vector3, VectorOptions> tweenerCore = DOTween.To(() => target.position, (Vector3 x) =>
			{
				target.position = x;
			}, endValue, duration);
			Tweener tweener;
			if (tweenerCore != null)
			{
				if (!tweenerCore.active)
				{
					tweener = ((Tweener)tweenerCore).SetTarget((object)target);
					return tweenerCore;
				}
				tweenerCore.plugOptions.snapping = snapping;
			}
			tweener = ((Tweener)tweenerCore).SetTarget((object)target);
			return tweenerCore;
		}

		public static TweenerCore<Vector3, Vector3, VectorOptions> DOLocalMove(this Transform target, Vector3 endValue, float duration, bool snapping = false)
		{
			TweenerCore<Vector3, Vector3, VectorOptions> tweenerCore = DOTween.To(() => target.localPosition, (Vector3 x) =>
			{
				target.localPosition = x;
			}, endValue, duration);
			Tweener tweener;
			if (tweenerCore != null)
			{
				if (!tweenerCore.active)
				{
					tweener = ((Tweener)tweenerCore).SetTarget((object)target);
					return tweenerCore;
				}
				tweenerCore.plugOptions.snapping = snapping;
			}
			tweener = ((Tweener)tweenerCore).SetTarget((object)target);
			return tweenerCore;
		}

		public static TweenerCore<Vector3, Vector3, VectorOptions> DOLocalMoveX(this Transform target, float endValue, float duration, bool snapping = false)
		{
			TweenerCore<Vector3, Vector3, VectorOptions> tweenerCore = DOTween.To(() => target.localPosition, (Vector3 x) =>
			{
				target.localPosition = x;
			}, new Vector3
			{
				x = endValue
			}, duration);
			Tweener tweener;
			if (tweenerCore != null)
			{
				if (!tweenerCore.active)
				{
					tweener = ((Tweener)tweenerCore).SetTarget((object)target);
					return tweenerCore;
				}
				tweenerCore.plugOptions.axisConstraint = AxisConstraint.X;
				tweenerCore.plugOptions.snapping = snapping;
			}
			tweener = ((Tweener)tweenerCore).SetTarget((object)target);
			return tweenerCore;
		}

		public static TweenerCore<Quaternion, Vector3, QuaternionOptions> DORotate(this Transform target, Vector3 endValue, float duration, RotateMode mode = RotateMode.Fast)
		{
			TweenerCore<Quaternion, Vector3, QuaternionOptions> tweenerCore = DOTween.To(() => target.rotation, (Quaternion x) =>
			{
				target.rotation = x;
			}, endValue, duration);
			TweenerCore<Quaternion, Vector3, QuaternionOptions> tweenerCore2 = tweenerCore.SetTarget(target);
			tweenerCore.plugOptions.rotateMode = mode;
			return tweenerCore;
		}

		public static TweenerCore<Quaternion, Vector3, QuaternionOptions> DOLocalRotate(this Transform target, Vector3 endValue, float duration, RotateMode mode = RotateMode.Fast)
		{
			TweenerCore<Quaternion, Vector3, QuaternionOptions> tweenerCore = DOTween.To(() => target.localRotation, (Quaternion x) =>
			{
				target.localRotation = x;
			}, endValue, duration);
			TweenerCore<Quaternion, Vector3, QuaternionOptions> tweenerCore2 = tweenerCore.SetTarget(target);
			tweenerCore.plugOptions.rotateMode = mode;
			return tweenerCore;
		}

		public static TweenerCore<Vector3, Vector3, VectorOptions> DOScale(this Transform target, Vector3 endValue, float duration)
		{
			TweenerCore<Vector3, Vector3, VectorOptions> tweenerCore = DOTween.To(() => target.localScale, (Vector3 x) =>
			{
				target.localScale = x;
			}, endValue, duration);
			TweenerCore<Vector3, Vector3, VectorOptions> tweenerCore2 = tweenerCore.SetTarget(target);
			return tweenerCore;
		}

		public static TweenerCore<Vector3, Vector3, VectorOptions> DOScale(this Transform target, float endValue, float duration)
		{
			TweenerCore<Vector3, Vector3, VectorOptions> tweenerCore = DOTween.To(() => target.localScale, (Vector3 x) =>
			{
				target.localScale = x;
			}, new Vector3
			{
				x = endValue,
				y = endValue,
				z = endValue
			}, duration);
			TweenerCore<Vector3, Vector3, VectorOptions> tweenerCore2 = tweenerCore.SetTarget(target);
			return tweenerCore;
		}

		public static Tweener DOPunchPosition(this Transform target, Vector3 punch, float duration, int vibrato = 10, float elasticity = 1f, bool snapping = false)
		{
			TweenerCore<Vector3, Vector3[], Vector3ArrayOptions> tweenerCore;
			if (!(duration <= 0f))
			{
				tweenerCore = DOTween.Punch(() => target.localPosition, (Vector3 x) =>
				{
					target.localPosition = x;
				}, punch, duration, vibrato, elasticity).SetTarget(target);
				if (tweenerCore == null)
				{
					tweenerCore = null;
				}
				else
				{
					if (!tweenerCore.active)
					{
						return tweenerCore;
					}
					tweenerCore.plugOptions.snapping = snapping;
				}
			}
			else
			{
				if (Debugger.logPriority >= 1)
				{
					Debug.LogWarning("DOPunchPosition: duration can't be 0, returning NULL without creating a tween");
				}
				tweenerCore = null;
			}
			return tweenerCore;
		}

		public static Tweener DOPunchScale(this Transform target, Vector3 punch, float duration, int vibrato = 10, float elasticity = 1f)
		{
			if (!(duration <= 0f))
			{
				return DOTween.Punch(() => target.localScale, (Vector3 x) =>
				{
					target.localScale = x;
				}, punch, duration, vibrato, elasticity).SetTarget(target);
			}
			if (Debugger.logPriority >= 1)
			{
				Debug.LogWarning("DOPunchScale: duration can't be 0, returning NULL without creating a tween");
			}
			return null;
		}

		public static Tweener DOPunchRotation(this Transform target, Vector3 punch, float duration, int vibrato = 10, float elasticity = 1f)
		{
			if (!(duration <= 0f))
			{
				return DOTween.Punch(() => target.localEulerAngles, (Vector3 x) =>
				{
					target.localRotation = Quaternion.Euler(x.x, x.y, x.z);
				}, punch, duration, vibrato, elasticity).SetTarget(target);
			}
			if (Debugger.logPriority >= 1)
			{
				Debug.LogWarning("DOPunchRotation: duration can't be 0, returning NULL without creating a tween");
			}
			return null;
		}

		public static Tweener DOShakePosition(this Transform target, float duration, Vector3 strength, int vibrato = 10, float randomness = 90f, bool snapping = false, bool fadeOut = true, ShakeRandomnessMode randomnessMode = ShakeRandomnessMode.Full)
		{
			TweenerCore<Vector3, Vector3[], Vector3ArrayOptions> tweenerCore;
			if (!(duration <= 0f))
			{
				tweenerCore = DOTween.Shake(() => target.localPosition, (Vector3 x) =>
				{
					target.localPosition = x;
				}, duration, strength, vibrato, randomness, fadeOut, randomnessMode).SetTarget(target).SetSpecialStartupMode(SpecialStartupMode.SetShake);
				if (tweenerCore == null)
				{
					tweenerCore = null;
				}
				else
				{
					if (!tweenerCore.active)
					{
						return tweenerCore;
					}
					tweenerCore.plugOptions.snapping = snapping;
				}
			}
			else
			{
				if (Debugger.logPriority >= 1)
				{
					Debug.LogWarning("DOShakePosition: duration can't be 0, returning NULL without creating a tween");
				}
				tweenerCore = null;
			}
			return tweenerCore;
		}

		public static Tweener DOShakeRotation(this Transform target, float duration, Vector3 strength, int vibrato = 10, float randomness = 90f, bool fadeOut = true, ShakeRandomnessMode randomnessMode = ShakeRandomnessMode.Full)
		{
			if (!(duration <= 0f))
			{
				return DOTween.Shake(() => target.localEulerAngles, (Vector3 x) =>
				{
					target.localRotation = Quaternion.Euler(x.x, x.y, x.z);
				}, duration, strength, vibrato, randomness, fadeOut, randomnessMode).SetTarget(target).SetSpecialStartupMode(SpecialStartupMode.SetShake);
			}
			if (Debugger.logPriority >= 1)
			{
				Debug.LogWarning("DOShakeRotation: duration can't be 0, returning NULL without creating a tween");
			}
			return null;
		}

		public static Tweener DOShakeScale(this Transform target, float duration, Vector3 strength, int vibrato = 10, float randomness = 90f, bool fadeOut = true, ShakeRandomnessMode randomnessMode = ShakeRandomnessMode.Full)
		{
			if (!(duration <= 0f))
			{
				return DOTween.Shake(() => target.localScale, (Vector3 x) =>
				{
					target.localScale = x;
				}, duration, strength, vibrato, randomness, fadeOut, randomnessMode).SetTarget(target).SetSpecialStartupMode(SpecialStartupMode.SetShake);
			}
			if (Debugger.logPriority >= 1)
			{
				Debug.LogWarning("DOShakeScale: duration can't be 0, returning NULL without creating a tween");
			}
			return null;
		}

		public static int DOKill(this Component target, bool complete = false)
		{
			return DOTween.Kill(target, complete);
		}
	}
}
