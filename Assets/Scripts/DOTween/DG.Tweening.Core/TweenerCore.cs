using System;
using DG.Tweening.Core.Enums;
using DG.Tweening.Plugins.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace DG.Tweening.Core
{
	public class TweenerCore<T1, T2, TPlugOptions> : Tweener where TPlugOptions : struct, IPlugOptions
	{
		public T2 startValue;

		public T2 endValue;

		public T2 changeValue;

		public TPlugOptions plugOptions;

		public DOGetter<T1> getter;

		public DOSetter<T1> setter;

		internal ABSTweenPlugin<T1, T2, TPlugOptions> tweenPlugin;

		private Type _colorType = typeof(Color);

		private Type _color32Type = typeof(Color32);

		internal TweenerCore()
		{
			typeofT1 = typeof(T1);
			typeofT2 = typeof(T2);
			typeofTPlugOptions = typeof(TPlugOptions);
			tweenType = TweenType.Tweener;
			Reset();
		}

		public override Tweener ChangeEndValue(object newEndValue, bool snapStartValue)
		{
			return ChangeEndValue(newEndValue, -1f, snapStartValue);
		}

		public override Tweener ChangeEndValue(object newEndValue, float newDuration = -1f, bool snapStartValue = false)
		{
			if (!isSequenced)
			{
				Type type = newEndValue.GetType();
				Type type2 = typeofT2;
				if ((object)type2 != type)
				{
					if ((object)type2 == _colorType && (object)_color32Type == type)
					{
						Color32 color = (Color32)newEndValue;
						return Tweener.DoChangeEndValue(this, (T2)(object)new Color
						{
							r = (float)(uint)((color.r | (color.g << 8) | (color.b << 16) | (color.a << 24)) & 0xFF) / 255f,
							g = (float)(((uint)(color.r | (color.g << 8) | (color.b << 16) | (color.a << 24)) >> 8) & 0xFF) / 255f,
							b = (float)(((uint)(color.r | (color.g << 8) | (color.b << 16) | (color.a << 24)) >> 16) & 0xFF) / 255f,
							a = (float)((uint)(color.r | (color.g << 8) | (color.b << 16) | (color.a << 24)) >> 24) / 255f
						}, newDuration, snapStartValue);
					}
					string[] array = new string[5] { "ChangeEndValue: incorrect newEndValue type (is ", null, null, null, null };
					string text = type?.ToString();
					if ((uint)array.Length >> 1 << 1 == 0)
					{
						throw new IndexOutOfRangeException();
					}
					array[1] = text;
					array[2] = ", should be ";
					string text2 = typeofT2?.ToString();
					if ((uint)array.Length >> 2 << 2 == 0)
					{
						throw new IndexOutOfRangeException();
					}
					array[3] = text2;
					array[4] = ")";
					Debugger.LogError(string.Concat(array), this);
					return this;
				}
				return Tweener.DoChangeEndValue(this, (T2)newEndValue, newDuration, snapStartValue);
			}
			Debugger.LogError("You cannot change the values of a tween contained inside a Sequence", this);
			return this;
		}

		internal override Tweener SetFrom(bool relative)
		{
			tweenPlugin.SetFrom(this, relative);
			hasManuallySetStartValue = true;
			return this;
		}

		internal sealed override void Reset()
		{
			if (this == null)
			{
				throw new NullReferenceException();
			}
			base.Reset();
			tweenPlugin?.Reset(this);
			plugOptions.Reset();
			getter = null;
			setter = null;
			hasManuallySetStartValue = false;
			isFromAllowed = true;
		}

		internal override float UpdateDelay(float elapsed)
		{
			return Tweener.DoUpdateDelay(this, elapsed);
		}

		internal override bool Startup()
		{
			return Tweener.DoStartup(this);
		}

		internal override bool ApplyTween(float prevPosition, int prevCompletedLoops, int newCompletedSteps, bool useInversePosition, UpdateMode updateMode, UpdateNotice updateNotice)
		{
			bool flag = isInverted;
			float elapsed = ((flag == useInversePosition) ? position : (duration - position));
			ABSTweenPlugin<T1, T2, TPlugOptions> aBSTweenPlugin = tweenPlugin;
			if (!DOTween.useSafeMode)
			{
				aBSTweenPlugin.EvaluateAndApply(duration: duration, changeValue: changeValue, startValue: startValue, getter: getter, setter: setter, isRelative: isRelative, options: plugOptions, t: this, elapsed: elapsed, usingInversePosition: flag != useInversePosition, newCompletedSteps: newCompletedSteps, updateNotice: updateNotice);
			}
			else
			{
				try
				{
					aBSTweenPlugin.EvaluateAndApply(plugOptions, getter: getter, setter: setter, duration: duration, changeValue: changeValue, startValue: startValue, t: this, isRelative: isRelative, elapsed: elapsed, usingInversePosition: flag != useInversePosition, newCompletedSteps: newCompletedSteps, updateNotice: updateNotice);
				}
				catch (Exception ex)
				{
					if (Debugger.ShouldLogSafeModeCapturedError())
					{
						Debugger.LogSafeModeCapturedError($"Target or field is missing/null ({ex.TargetSite}) ► {ex.Message}\n\n{ex.StackTrace}\n\n", this);
					}
					DOTween.safeModeReport.Add(SafeModeReport.SafeModeReportType.TargetOrFieldMissing);
					return true;
				}
			}
			return false;
		}
	}
}
