using System;
using DG.Tweening.Core;
using DG.Tweening.Core.Enums;
using DG.Tweening.Plugins.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace DG.Tweening
{
	public abstract class Tweener : Tween
	{
		internal bool hasManuallySetStartValue;

		internal bool isFromAllowed = true;

		internal Tweener()
		{
		}

		public abstract Tweener ChangeEndValue(object newEndValue, float newDuration = -1f, bool snapStartValue = false);

		public abstract Tweener ChangeEndValue(object newEndValue, bool snapStartValue);

		internal abstract Tweener SetFrom(bool relative);

		internal static bool Setup<T1, T2, TPlugOptions>(TweenerCore<T1, T2, TPlugOptions> t, DOGetter<T1> getter, DOSetter<T1> setter, T2 endValue, float duration, ABSTweenPlugin<T1, T2, TPlugOptions> plugin = null) where TPlugOptions : struct, IPlugOptions
		{
			if (plugin != null)
			{
				t.tweenPlugin = plugin;
			}
			else if (t.tweenPlugin == null)
			{
				t.tweenPlugin = PluginsManager.GetDefaultPlugin<T1, T2, TPlugOptions>();
				if (t.tweenPlugin == null)
				{
					Debugger.LogError("No suitable plugin found for this type");
					return false;
				}
			}
			t.getter = getter;
			t.setter = setter;
			t.endValue = endValue;
			t.duration = duration;
			bool defaultAutoKill = DOTween.defaultAutoKill;
			bool defaultRecyclable = DOTween.defaultRecyclable;
			Ease defaultEaseType = DOTween.defaultEaseType;
			float defaultEaseOvershootOrAmplitude = DOTween.defaultEaseOvershootOrAmplitude;
			float defaultEasePeriod = DOTween.defaultEasePeriod;
			t.autoKill = defaultAutoKill;
			AutoPlay defaultAutoPlay = DOTween.defaultAutoPlay;
			LoopType defaultLoopType = DOTween.defaultLoopType;
			t.isRecyclable = defaultRecyclable;
			t.easeType = defaultEaseType;
			t.easeOvershootOrAmplitude = defaultEaseOvershootOrAmplitude;
			t.easePeriod = defaultEasePeriod;
			t.loopType = defaultLoopType;
			t.isPlaying = defaultAutoPlay == AutoPlay.All || DOTween.defaultAutoPlay == AutoPlay.AutoPlayTweeners;
			return true;
		}

		internal static float DoUpdateDelay<T1, T2, TPlugOptions>(TweenerCore<T1, T2, TPlugOptions> t, float elapsed) where TPlugOptions : struct, IPlugOptions
		{
			float num = t.delay;
			float result;
			if (num < elapsed)
			{
				t.delayComplete = true;
				result = elapsed - num;
			}
			else
			{
				num = elapsed;
				result = 0f;
			}
			t.elapsedDelay = num;
			return result;
		}

		internal static bool DoStartup<T1, T2, TPlugOptions>(TweenerCore<T1, T2, TPlugOptions> t) where TPlugOptions : struct, IPlugOptions
		{
			SpecialStartupMode specialStartupMode = t.specialStartupMode;
			t.startupDone = true;
			if (specialStartupMode != SpecialStartupMode.None && !DOStartupSpecials(t))
			{
				return false;
			}
			if (!t.hasManuallySetStartValue)
			{
				bool useSafeMode = DOTween.useSafeMode;
				bool flag = t.isFrom;
				if (useSafeMode)
				{
					T2 startValue;
					try
					{
						if (flag)
						{
							Tweener tweener = t.SetFrom(t.isRelative && !t.isBlendable);
							goto IL_02d2;
						}
						DOGetter<T1> getter = t.getter;
						startValue = t.tweenPlugin.ConvertToStartValue(t, getter());
					}
					catch (Exception ex)
					{
						if (Debugger.ShouldLogSafeModeCapturedError())
						{
							Debugger.LogSafeModeCapturedError($"Tween startup failed (NULL target/property - {ex.TargetSite}): the tween will now be killed ► {ex.Message}", t);
						}
						DOTween.safeModeReport.Add(SafeModeReport.SafeModeReportType.StartupFailure);
						return false;
					}
					t.startValue = startValue;
				}
				else if (flag)
				{
					Tweener tweener2 = t.SetFrom(t.isRelative && !t.isBlendable);
					t.isRelative = false;
				}
				else
				{
					DOGetter<T1> getter2 = t.getter;
					t.startValue = t.tweenPlugin.ConvertToStartValue(t, getter2());
				}
			}
			goto IL_034e;
			IL_02d2:
			t.isRelative = false;
			IL_034e:
			if (t.isRelative)
			{
				t.tweenPlugin.SetRelativeEndValue(t);
			}
			t.tweenPlugin.SetChangeValue(t);
			DOStartupDurationBased(t);
			if (t.duration <= 0f)
			{
				t.easeType = Ease.INTERNAL_Zero;
			}
			return true;
		}

		internal static TweenerCore<T1, T2, TPlugOptions> DoChangeEndValue<T1, T2, TPlugOptions>(TweenerCore<T1, T2, TPlugOptions> t, T2 newEndValue, float newDuration, bool snapStartValue) where TPlugOptions : struct, IPlugOptions
		{
			bool flag = t.startupDone;
			t.endValue = newEndValue;
			t.isRelative = false;
			if (flag)
			{
				if (t.specialStartupMode != SpecialStartupMode.None && !DOStartupSpecials((TweenerCore<Color, Color, ColorOptions>)(object)t))
				{
					return null;
				}
				if (snapStartValue)
				{
					ABSTweenPlugin<T1, T2, TPlugOptions> tweenPlugin = t.tweenPlugin;
					bool useSafeMode = DOTween.useSafeMode;
					DOGetter<T1> getter = t.getter;
					T2 startValue;
					if (useSafeMode)
					{
						try
						{
							startValue = tweenPlugin.ConvertToStartValue(t, getter());
						}
						catch (Exception ex)
						{
							if (Debugger.ShouldLogSafeModeCapturedError())
							{
								Debugger.LogSafeModeCapturedError($"Target or field is missing/null ({ex.TargetSite}) ► {ex.Message}\n\n{ex.StackTrace}\n\n", t);
							}
							TweenManager.Despawn(t);
							DOTween.safeModeReport.Add(SafeModeReport.SafeModeReportType.TargetOrFieldMissing);
							return null;
						}
					}
					else
					{
						startValue = tweenPlugin.ConvertToStartValue(t, getter());
					}
					t.startValue = startValue;
				}
				t.tweenPlugin.SetChangeValue(t);
			}
			bool flag3;
			if (newDuration > 0f)
			{
				bool flag2 = t.startupDone;
				t.duration = newDuration;
				if (!flag2)
				{
					flag3 = Tween.DoGoto(t, 0f, 0, UpdateMode.IgnoreOnUpdate);
					return t;
				}
				DOStartupDurationBased((TweenerCore<Color, Color, ColorOptions>)(object)t);
				flag3 = Tween.DoGoto(t, 0f, 0, UpdateMode.IgnoreOnUpdate);
				return t;
			}
			flag3 = Tween.DoGoto(t, 0f, 0, UpdateMode.IgnoreOnUpdate);
			return t;
		}

		private static bool DOStartupSpecials<T1, T2, TPlugOptions>(TweenerCore<T1, T2, TPlugOptions> t) where TPlugOptions : struct, IPlugOptions
		{
			bool flag;
			try
			{
				switch (t.specialStartupMode)
				{
				case SpecialStartupMode.SetShake:
					flag = SpecialPluginsUtils.SetShake(t as TweenerCore<Vector3, Vector3[], Vector3ArrayOptions>);
					goto end_IL_0006;
				case SpecialStartupMode.SetLookAt:
					flag = SpecialPluginsUtils.SetLookAt(t as TweenerCore<Quaternion, Vector3, QuaternionOptions>);
					goto end_IL_0006;
				case SpecialStartupMode.SetCameraShakePosition:
					flag = SpecialPluginsUtils.SetCameraShakePosition(t as TweenerCore<Vector3, Vector3[], Vector3ArrayOptions>);
					goto end_IL_0006;
				case SpecialStartupMode.SetPunch:
					flag = SpecialPluginsUtils.SetPunch(t as TweenerCore<Vector3, Vector3[], Vector3ArrayOptions>);
					goto end_IL_0006;
				}
				return true;
				end_IL_0006:;
			}
			catch (Exception ex)
			{
				if (ex is object)
				{
					return false;
				}
				throw ex;
			}
			if (flag)
			{
				return true;
			}
			return false;
		}

		private static void DOStartupDurationBased<T1, T2, TPlugOptions>(TweenerCore<T1, T2, TPlugOptions> t) where TPlugOptions : struct, IPlugOptions
		{
			if (t.isSpeedBased)
			{
				t.duration = t.tweenPlugin.GetSpeedBasedDuration(options: t.plugOptions, unitsXSecond: t.duration, changeValue: t.changeValue);
			}
			int num = t.loops;
			t.fullDuration = (((uint)num >> 31 << 31 != 0) ? float.PositiveInfinity : (t.duration * (float)num));
		}
	}
}
