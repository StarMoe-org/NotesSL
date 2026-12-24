using System.Globalization;
using DG.Tweening.Core;
using DG.Tweening.Core.Enums;
using DG.Tweening.Plugins;
using DG.Tweening.Plugins.Options;
using UnityEngine;
using UnityEngine.UI;

namespace DG.Tweening
{
	public static class DOTweenModuleUI
	{
		public static class Utils
		{
			public static Vector2 SwitchToRectTransform(RectTransform from, RectTransform to)
			{
				Rect rect = from.rect;
				Rect rect2 = from.rect;
				Rect rect3 = from.rect;
				Rect rect4 = from.rect;
				Vector2 vector = RectTransformUtility.WorldToScreenPoint(null, from.position);
				bool flag = RectTransformUtility.ScreenPointToLocalPointInRectangle(to, new Vector2
				{
					x = rect.width * 0.5f + rect2.x + vector.x,
					y = rect3.height * 0.5f + rect4.y + vector.y
				}, null, out var localPoint);
				Rect rect5 = to.rect;
				Rect rect6 = to.rect;
				Rect rect7 = to.rect;
				Rect rect8 = to.rect;
				Vector2 anchoredPosition = to.anchoredPosition;
				return new Vector2
				{
					x = anchoredPosition.x + localPoint.x - (rect5.width * 0.5f + rect6.x),
					y = anchoredPosition.y + localPoint.y - (rect7.height * 0.5f + rect8.y)
				};
			}
		}

		public static TweenerCore<float, float, FloatOptions> DOFade(this CanvasGroup target, float endValue, float duration)
		{
			TweenerCore<float, float, FloatOptions> tweenerCore = DOTween.To(() => target.alpha, (float x) =>
			{
				target.alpha = x;
			}, endValue, duration);
			TweenerCore<float, float, FloatOptions> tweenerCore2 = tweenerCore.SetTarget(target);
			return tweenerCore;
		}

		public static TweenerCore<Color, Color, ColorOptions> DOColor(this Graphic target, Color endValue, float duration)
		{
			TweenerCore<Color, Color, ColorOptions> tweenerCore = DOTween.To(() => target.color, (Color x) =>
			{
				target.color = x;
			}, endValue, duration);
			TweenerCore<Color, Color, ColorOptions> tweenerCore2 = tweenerCore.SetTarget(target);
			return tweenerCore;
		}

		public static TweenerCore<Color, Color, ColorOptions> DOFade(this Graphic target, float endValue, float duration)
		{
			TweenerCore<Color, Color, ColorOptions> tweenerCore = DOTween.ToAlpha(() => target.color, (Color x) =>
			{
				target.color = x;
			}, endValue, duration);
			TweenerCore<Color, Color, ColorOptions> tweenerCore2 = tweenerCore.SetTarget(target);
			return tweenerCore;
		}

		public static TweenerCore<Vector2, Vector2, VectorOptions> DOAnchorPosX(this RectTransform target, float endValue, float duration, bool snapping = false)
		{
			TweenerCore<Vector2, Vector2, VectorOptions> tweenerCore = DOTween.To(() => target.anchoredPosition, (Vector2 x) =>
			{
				target.anchoredPosition = x;
			}, new Vector2
			{
				x = endValue
			}, duration);
			Tweener tweener = tweenerCore.SetOptions(AxisConstraint.X, snapping).SetTarget(target);
			return tweenerCore;
		}

		public static TweenerCore<Vector3, Vector3, VectorOptions> DOAnchorPos3D(this RectTransform target, Vector3 endValue, float duration, bool snapping = false)
		{
			TweenerCore<Vector3, Vector3, VectorOptions> tweenerCore = DOTween.To(() => target.anchoredPosition3D, (Vector3 x) =>
			{
				target.anchoredPosition3D = x;
			}, endValue, duration);
			Tweener tweener = tweenerCore.SetOptions(snapping).SetTarget(target);
			return tweenerCore;
		}

		public static TweenerCore<Vector2, Vector2, VectorOptions> DOSizeDelta(this RectTransform target, Vector2 endValue, float duration, bool snapping = false)
		{
			TweenerCore<Vector2, Vector2, VectorOptions> tweenerCore = DOTween.To(() => target.sizeDelta, (Vector2 x) =>
			{
				target.sizeDelta = x;
			}, endValue, duration);
			Tweener tweener = tweenerCore.SetOptions(snapping).SetTarget(target);
			return tweenerCore;
		}

		public static Tweener DOPunchAnchorPos(this RectTransform target, Vector2 punch, float duration, int vibrato = 10, float elasticity = 1f, bool snapping = false)
		{
			return DOTween.Punch(() =>
			{
				Vector2 anchoredPosition = target.anchoredPosition;
				return new Vector3
				{
					x = anchoredPosition.x,
					y = anchoredPosition.y
				};
			}, (Vector3 x) =>
			{
				target.anchoredPosition = new Vector2
				{
					x = x.x,
					y = x.y
				};
			}, new Vector3
			{
				x = punch.x,
				y = punch.y
			}, duration, vibrato, elasticity).SetTarget(target).SetOptions(snapping);
		}

		public static Tweener DOShakeAnchorPos(this RectTransform target, float duration, Vector2 strength, int vibrato = 10, float randomness = 90f, bool snapping = false, bool fadeOut = true, ShakeRandomnessMode randomnessMode = ShakeRandomnessMode.Full)
		{
			return DOTween.Shake(() =>
			{
				Vector2 anchoredPosition = target.anchoredPosition;
				return new Vector3
				{
					x = anchoredPosition.x,
					y = anchoredPosition.y
				};
			}, (Vector3 x) =>
			{
				target.anchoredPosition = new Vector2
				{
					x = x.x,
					y = x.y
				};
			}, duration, new Vector3
			{
				x = strength.x,
				y = strength.y
			}, vibrato, randomness, fadeOut, randomnessMode).SetTarget(target).SetSpecialStartupMode(SpecialStartupMode.SetShake)
				.SetOptions(snapping);
		}

		public static TweenerCore<Color, Color, ColorOptions> DOColor(this Text target, Color endValue, float duration)
		{
			TweenerCore<Color, Color, ColorOptions> tweenerCore = DOTween.To(() => target.color, (Color x) =>
			{
				target.color = x;
			}, endValue, duration);
			TweenerCore<Color, Color, ColorOptions> tweenerCore2 = tweenerCore.SetTarget(target);
			return tweenerCore;
		}

		public static TweenerCore<Color, Color, ColorOptions> DOFade(this Text target, float endValue, float duration)
		{
			TweenerCore<Color, Color, ColorOptions> tweenerCore = DOTween.ToAlpha(() => target.color, (Color x) =>
			{
				target.color = x;
			}, endValue, duration);
			TweenerCore<Color, Color, ColorOptions> tweenerCore2 = tweenerCore.SetTarget(target);
			return tweenerCore;
		}

		public static TweenerCore<string, string, StringOptions> DOText(this Text target, string endValue, float duration, bool richTextEnabled = true, ScrambleMode scrambleMode = ScrambleMode.None, string scrambleChars = null)
		{
			string endValue2;
			if (endValue != null)
			{
				endValue2 = endValue;
			}
			else
			{
				if (Debugger.logPriority >= 1)
				{
					Debugger.LogWarning("You can't pass a NULL string to DOText: an empty string will be used instead to avoid errors");
				}
				endValue2 = "";
			}
			TweenerCore<string, string, StringOptions> tweenerCore = DOTween.To(() => target.text, (string x) =>
			{
				target.text = x;
			}, endValue2, duration);
			Tweener tweener = tweenerCore.SetOptions(richTextEnabled, scrambleMode, scrambleChars).SetTarget(target);
			return tweenerCore;
		}
	}
}
