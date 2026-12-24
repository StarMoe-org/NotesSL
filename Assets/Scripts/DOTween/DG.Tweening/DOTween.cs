using System;
using System.Collections.Generic;
using DG.Tweening.Core;
using DG.Tweening.Core.Enums;
using DG.Tweening.Plugins.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace DG.Tweening
{
	public class DOTween
	{
		public static bool useSafeMode = true;

		public static SafeModeLogBehaviour safeModeLogBehaviour = SafeModeLogBehaviour.Warning;

		public static NestedTweenFailureBehaviour nestedTweenFailureBehaviour = NestedTweenFailureBehaviour.TryToPreserveSequence;

		public static bool showUnityEditorReport = false;

		public static float timeScale = 1f;

		public static float unscaledTimeScale = 1f;

		public static bool useSmoothDeltaTime;

		public static float maxSmoothUnscaledTime = 0.15f;

		internal static RewindCallbackMode rewindCallbackMode = RewindCallbackMode.FireIfPositionChanged;

		private static LogBehaviour _logBehaviour = LogBehaviour.ErrorsOnly;

		public static Func<LogType, object, bool> onWillLog;

		public static bool drawGizmos = true;

		public static bool debugMode = false;

		private static bool _fooDebugStoreTargetId = true;

		public static UpdateType defaultUpdateType = UpdateType.Normal;

		public static bool defaultTimeScaleIndependent = false;

		public static AutoPlay defaultAutoPlay = AutoPlay.All;

		public static bool defaultAutoKill = true;

		public static LoopType defaultLoopType = LoopType.Restart;

		public static bool defaultRecyclable;

		public static Ease defaultEaseType = Ease.OutQuad;

		public static float defaultEaseOvershootOrAmplitude = 1.70158f;

		public static float defaultEasePeriod = 0f;

		public static DOTweenComponent instance;

		private static bool _foo_isQuitting;

		internal static int maxActiveTweenersReached;

		internal static int maxActiveSequencesReached;

		internal static SafeModeReport safeModeReport;

		internal static readonly List<TweenCallback> GizmosDelegates = new List<TweenCallback>();

		internal static bool initialized;

		private static int _isQuittingFrame = -1;

		public static LogBehaviour logBehaviour
		{
			get
			{
				return _logBehaviour;
			}
			set
			{
				_logBehaviour = value;
				Debugger.SetLogPriority(value);
			}
		}

		public static bool debugStoreTargetId
		{
			get
			{
				if (debugMode)
				{
					if (!useSafeMode)
					{
						return false;
					}
					return _fooDebugStoreTargetId;
				}
				return false;
			}
			set
			{
				_fooDebugStoreTargetId = value;
			}
		}

		internal static bool isQuitting
		{
			get
			{
				if (_foo_isQuitting)
				{
					if ((uint)Time.frameCount >> 31 << 31 == 0)
					{
						if (_isQuittingFrame == Time.frameCount)
						{
							return true;
						}
						_foo_isQuitting = false;
						return false;
					}
					return true;
				}
				return false;
			}
			set
			{
				_foo_isQuitting = value;
				if (value)
				{
					_isQuittingFrame = Time.frameCount;
				}
			}
		}

		private static void AutoInit()
		{
			if (Application.isPlaying && !isQuitting)
			{
				UnityEngine.Object obj = Resources.Load("DOTweenSettings");
				Init((obj is null) ? null : (obj as DOTweenSettings), null, null, null);
			}
		}

		private static IDOTweenInit Init(DOTweenSettings settings, bool? recycleAllByDefault, bool? useSafeMode, LogBehaviour? logBehaviour)
		{
			initialized = true;
			bool? flag;
			bool? flag2;
			if (recycleAllByDefault.HasValue)
			{
				flag = recycleAllByDefault;
				defaultRecyclable = flag.Value;
				if (useSafeMode.HasValue)
				{
					flag2 = useSafeMode;
					DOTween.useSafeMode = flag2.Value;
					goto IL_00e4;
				}
				flag2 = useSafeMode;
			}
			else
			{
				if (useSafeMode.HasValue)
				{
					flag = recycleAllByDefault;
					flag2 = useSafeMode;
					DOTween.useSafeMode = flag2.Value;
					goto IL_00e4;
				}
				flag2 = useSafeMode;
				flag = recycleAllByDefault;
			}
			IL_00e4:
			LogBehaviour? logBehaviour2;
			if (!logBehaviour.HasValue)
			{
				logBehaviour2 = logBehaviour;
			}
			else
			{
				logBehaviour2 = logBehaviour;
				DOTween.logBehaviour = logBehaviour2.Value;
			}
			DOTweenComponent.Create();
			if (settings != null)
			{
				if (!flag2.HasValue)
				{
					DOTween.useSafeMode = settings.useSafeMode;
				}
				if (!logBehaviour2.HasValue)
				{
					DOTween.logBehaviour = settings.logBehaviour;
				}
				if (!flag.HasValue)
				{
					defaultRecyclable = settings.defaultRecyclable;
				}
				SafeModeLogBehaviour safeModeLogBehaviour = settings.safeModeOptions.logBehaviour;
				DOTweenSettings.SafeModeOptions safeModeOptions = settings.safeModeOptions;
				DOTween.safeModeLogBehaviour = safeModeLogBehaviour;
				float num = settings.timeScale;
				float num2 = settings.unscaledTimeScale;
				NestedTweenFailureBehaviour nestedTweenFailureBehaviour = safeModeOptions.nestedTweenFailureBehaviour;
				bool flag3 = settings.useSmoothDeltaTime;
				timeScale = num;
				unscaledTimeScale = num2;
				DOTween.nestedTweenFailureBehaviour = nestedTweenFailureBehaviour;
				float num3 = settings.maxSmoothUnscaledTime;
				RewindCallbackMode rewindCallbackMode = settings.rewindCallbackMode;
				useSmoothDeltaTime = flag3;
				maxSmoothUnscaledTime = num3;
				DOTween.rewindCallbackMode = rewindCallbackMode;
				bool flag4 = ((!flag.HasValue) ? settings.defaultRecyclable : flag.Value);
				bool flag5 = settings.showUnityEditorReport;
				bool flag6 = settings.drawGizmos;
				float num4 = settings.defaultEaseOvershootOrAmplitude;
				float num5 = settings.defaultEasePeriod;
				defaultRecyclable = flag4;
				AutoPlay autoPlay = settings.defaultAutoPlay;
				showUnityEditorReport = flag5;
				UpdateType updateType = settings.defaultUpdateType;
				defaultAutoPlay = autoPlay;
				bool flag7 = settings.defaultTimeScaleIndependent;
				defaultUpdateType = updateType;
				Ease ease = settings.defaultEaseType;
				defaultTimeScaleIndependent = flag7;
				bool flag8 = settings.defaultAutoKill;
				defaultEaseType = ease;
				LoopType loopType = settings.defaultLoopType;
				defaultAutoKill = flag8;
				bool flag9 = settings.debugMode;
				bool fooDebugStoreTargetId = settings.debugStoreTargetId;
				defaultLoopType = loopType;
				drawGizmos = flag6;
				debugMode = flag9;
				defaultEaseOvershootOrAmplitude = num4;
				defaultEasePeriod = num5;
				_fooDebugStoreTargetId = fooDebugStoreTargetId;
			}
			if (Debugger.logPriority >= 2)
			{
				string[] array = new string[7] { "DOTween initialization (useSafeMode: ", null, null, null, null, null, null };
				string text = DOTween.useSafeMode.ToString();
				if ((uint)array.Length >> 1 << 1 == 0)
				{
					throw new IndexOutOfRangeException();
				}
				array[1] = text;
				array[2] = ", recycling: ";
				if ((uint)array.Length >> 2 << 2 == 0)
				{
					throw new IndexOutOfRangeException();
				}
				array[3] = (defaultRecyclable ? "ON" : "OFF");
				array[4] = ", logBehaviour: ";
				array[5] = _logBehaviour.ToString();
				array[6] = ")";
				Debugger.Log(string.Concat(array));
			}
			return instance;
		}

		internal static void Clear(bool destroy, bool isApplicationQuitting)
		{
			TweenManager.PurgeAll(isApplicationQuitting);
			PluginsManager.PurgeAll();
			if (destroy)
			{
				initialized = false;
				useSafeMode = false;
				showUnityEditorReport = false;
				safeModeLogBehaviour = SafeModeLogBehaviour.Warning;
				nestedTweenFailureBehaviour = NestedTweenFailureBehaviour.TryToPreserveSequence;
				drawGizmos = true;
				timeScale = 1f;
				unscaledTimeScale = 1f;
				useSmoothDeltaTime = false;
				maxSmoothUnscaledTime = 0.15f;
				rewindCallbackMode = RewindCallbackMode.FireIfPositionChanged;
				logBehaviour = LogBehaviour.ErrorsOnly;
				onWillLog = null;
				defaultEaseType = Ease.OutQuad;
				defaultAutoPlay = AutoPlay.All;
				List<TweenCallback> gizmosDelegates = GizmosDelegates;
				defaultEaseOvershootOrAmplitude = 1.70158f;
				defaultEasePeriod = 0f;
				defaultUpdateType = UpdateType.Normal;
				defaultTimeScaleIndependent = false;
				defaultLoopType = LoopType.Restart;
				defaultAutoKill = true;
				defaultRecyclable = false;
				maxActiveTweenersReached = 0;
				maxActiveSequencesReached = 0;
				gizmosDelegates.Clear();
				DOTweenComponent.DestroyInstance();
			}
		}

		public static TweenerCore<float, float, FloatOptions> To(DOGetter<float> getter, DOSetter<float> setter, float endValue, float duration)
		{
			return ApplyTo<float, float, FloatOptions>(getter, setter, endValue, duration);
		}

		public static TweenerCore<int, int, NoOptions> To(DOGetter<int> getter, DOSetter<int> setter, int endValue, float duration)
		{
			return ApplyTo<int, int, NoOptions>(getter, setter, endValue, duration);
		}

		public static TweenerCore<string, string, StringOptions> To(DOGetter<string> getter, DOSetter<string> setter, string endValue, float duration)
		{
			return ApplyTo<string, string, StringOptions>(getter, setter, endValue, duration);
		}

		public static TweenerCore<Vector2, Vector2, VectorOptions> To(DOGetter<Vector2> getter, DOSetter<Vector2> setter, Vector2 endValue, float duration)
		{
			return ApplyTo<Vector2, Vector2, VectorOptions>(getter, setter, endValue, duration);
		}

		public static TweenerCore<Vector3, Vector3, VectorOptions> To(DOGetter<Vector3> getter, DOSetter<Vector3> setter, Vector3 endValue, float duration)
		{
			return ApplyTo<Vector3, Vector3, VectorOptions>(getter, setter, endValue, duration);
		}

		public static TweenerCore<Quaternion, Vector3, QuaternionOptions> To(DOGetter<Quaternion> getter, DOSetter<Quaternion> setter, Vector3 endValue, float duration)
		{
			return ApplyTo<Quaternion, Vector3, QuaternionOptions>(getter, setter, endValue, duration);
		}

		public static TweenerCore<Color, Color, ColorOptions> To(DOGetter<Color> getter, DOSetter<Color> setter, Color endValue, float duration)
		{
			return ApplyTo<Color, Color, ColorOptions>(getter, setter, endValue, duration);
		}

		public static TweenerCore<Rect, Rect, RectOptions> To(DOGetter<Rect> getter, DOSetter<Rect> setter, Rect endValue, float duration)
		{
			return ApplyTo<Rect, Rect, RectOptions>(getter, setter, endValue, duration);
		}

		public static TweenerCore<Color, Color, ColorOptions> ToAlpha(DOGetter<Color> getter, DOSetter<Color> setter, float endValue, float duration)
		{
			TweenerCore<Color, Color, ColorOptions> tweenerCore = ApplyTo<Color, Color, ColorOptions>(getter, setter, new Color
			{
				a = endValue
			}, duration);
			if (tweenerCore != null)
			{
				if (!tweenerCore.active)
				{
					return tweenerCore;
				}
				tweenerCore.plugOptions = new ColorOptions
				{
					alphaOnly = true
				};
			}
			return tweenerCore;
		}

		public static TweenerCore<Vector3, Vector3[], Vector3ArrayOptions> Punch(DOGetter<Vector3> getter, DOSetter<Vector3> setter, Vector3 direction, float duration, int vibrato = 10, float elasticity = 1f)
		{
			float num = ((!(elasticity > 1f)) ? ((elasticity < 0f) ? 0f : elasticity) : 1f);
			float num2 = (float)vibrato * duration;
			int num3;
			if (num2 == float.PositiveInfinity)
			{
				num3 = 2;
			}
			else
			{
				float num4 = num2;
				if (((num4 == num4) ? ((!(num4 < 2.1474836E+09f)) ? int.MaxValue : ((num4 > -2.1474836E+09f) ? ((int)num4) : int.MinValue)) : 0) > 2)
				{
					float num5 = num2;
					num3 = ((num5 == num5) ? ((!(num5 < 2.1474836E+09f)) ? int.MaxValue : ((num5 > -2.1474836E+09f) ? ((int)num5) : int.MinValue)) : 0);
				}
				else
				{
					num3 = 2;
				}
			}
			float[] array = new float[num3];
			int num6 = array.Length;
			long num7 = 0L;
			int num8 = 0;
			float num9 = 0f;
			while (true)
			{
				float num10 = (float)vibrato * duration;
				int num11;
				if (num10 == float.PositiveInfinity)
				{
					num11 = 2;
				}
				else
				{
					float num12 = num10;
					if (((num12 == num12) ? ((!(num12 < 2.1474836E+09f)) ? int.MaxValue : ((num12 > -2.1474836E+09f) ? ((int)num12) : int.MinValue)) : 0) > 2)
					{
						float num13 = num10;
						num11 = ((num13 == num13) ? ((!(num13 < 2.1474836E+09f)) ? int.MaxValue : ((num13 > -2.1474836E+09f) ? ((int)num13) : int.MinValue)) : 0);
					}
					else
					{
						num11 = 2;
					}
				}
				int num14 = num11;
				float num15 = (float)(num8 + 1) / (float)num14 * duration;
				float num16 = num9 + num15;
				if ((uint)num6 == num7)
				{
					throw new IndexOutOfRangeException();
				}
				array[(nint)num7] = num15;
				if ((uint)num14 == num7 + 1L)
				{
					break;
				}
				num7++;
				num8++;
				num9 = num16;
			}
			long num17 = 0L;
			int num22;
			while (true)
			{
				float num18 = (float)vibrato * duration;
				int num19;
				if (num18 == float.PositiveInfinity)
				{
					num19 = 2;
				}
				else
				{
					float num20 = num18;
					if (((num20 == num20) ? ((!(num20 < 2.1474836E+09f)) ? int.MaxValue : ((num20 > -2.1474836E+09f) ? ((int)num20) : int.MinValue)) : 0) > 2)
					{
						float num21 = num18;
						num19 = ((num21 == num21) ? ((!(num21 < 2.1474836E+09f)) ? int.MaxValue : ((num21 > -2.1474836E+09f) ? ((int)num21) : int.MinValue)) : 0);
					}
					else
					{
						num19 = 2;
					}
				}
				num22 = num19;
				float num23 = num9 + (float)(num8 + 1) / (float)num22 * duration;
				if ((ulong)(uint)num6 << 2 == (ulong)(num17 * 4L))
				{
					throw new IndexOutOfRangeException();
				}
				float num24 = array[(nint)num17];
				array[(nint)num17] = duration / num23 * num24;
				if ((ulong)(uint)num22 << 2 == (ulong)(num17 * 4L + 4L))
				{
					break;
				}
				num17++;
			}
			Vector3[] array2 = new Vector3[num22];
			float num25 = (float)Math.Sqrt(direction.z * direction.z + (direction.x * direction.x + direction.y * direction.y));
			bool flag = false;
			long num26 = 0L;
			while (true)
			{
				float num27 = (float)vibrato * duration;
				int num28;
				if (num27 == float.PositiveInfinity)
				{
					num28 = 2;
				}
				else
				{
					float num29 = num27;
					if (((num29 == num29) ? ((!(num29 < 2.1474836E+09f)) ? int.MaxValue : ((num29 > -2.1474836E+09f) ? ((int)num29) : int.MinValue)) : 0) > 2)
					{
						float num30 = num27;
						num28 = ((num30 == num30) ? ((!(num30 < 2.1474836E+09f)) ? int.MaxValue : ((num30 > -2.1474836E+09f) ? ((int)num30) : int.MinValue)) : 0);
					}
					else
					{
						num28 = 2;
					}
				}
				if ((ulong)num26 < (ulong)(uint)(num28 + -1))
				{
					if (num26 != 0L)
					{
						float z;
						float y2;
						float x2;
						if (!flag)
						{
							if (!(direction.z * direction.z + (direction.x * direction.x + direction.y * direction.y) > num25 * num25))
							{
								float x = direction.x;
								float y = direction.y;
								z = direction.z;
								y2 = y;
								x2 = x;
							}
							else
							{
								float num31 = direction.x / (float)Math.Sqrt(direction.z * direction.z + (direction.x * direction.x + direction.y * direction.y)) * num25;
								float num32 = direction.y / (float)Math.Sqrt(direction.z * direction.z + (direction.x * direction.x + direction.y * direction.y)) * num25;
								z = direction.z / (float)Math.Sqrt(direction.z * direction.z + (direction.x * direction.x + direction.y * direction.y)) * num25;
								y2 = num32;
								x2 = num31;
							}
							if ((ulong)num26 >= (ulong)(uint)array2.Length)
							{
								throw new IndexOutOfRangeException();
							}
						}
						else
						{
							float num33;
							float num34;
							float num35;
							if (!(direction.z * direction.z + (direction.x * direction.x + direction.y * direction.y) > num * num25 * (num * num25)))
							{
								float x3 = direction.x;
								float y3 = direction.y;
								num33 = direction.z;
								num34 = y3;
								num35 = x3;
							}
							else
							{
								float num36 = direction.x / (float)Math.Sqrt(direction.z * direction.z + (direction.x * direction.x + direction.y * direction.y)) * (num * num25);
								float num37 = direction.y / (float)Math.Sqrt(direction.z * direction.z + (direction.x * direction.x + direction.y * direction.y)) * (num * num25);
								num33 = direction.z / (float)Math.Sqrt(direction.z * direction.z + (direction.x * direction.x + direction.y * direction.y)) * (num * num25);
								num34 = num37;
								num35 = num36;
							}
							float num38 = -num35;
							float num39 = -num34;
							z = -num33;
							y2 = num39;
							x2 = num38;
						}
						array2[(nint)num26] = new Vector3
						{
							x = x2,
							y = y2,
							z = z
						};
					}
					else
					{
						array2[0] = direction;
					}
					float num40 = (float)vibrato * duration;
					int num41;
					if (num40 == float.PositiveInfinity)
					{
						num41 = 2;
					}
					else
					{
						float num42 = num40;
						if (((num42 == num42) ? ((!(num42 < 2.1474836E+09f)) ? int.MaxValue : ((num42 > -2.1474836E+09f) ? ((int)num42) : int.MinValue)) : 0) > 2)
						{
							float num43 = num40;
							num41 = ((num43 == num43) ? ((!(num43 < 2.1474836E+09f)) ? int.MaxValue : ((num43 > -2.1474836E+09f) ? ((int)num43) : int.MinValue)) : 0);
						}
						else
						{
							num41 = 2;
						}
					}
					num25 -= (float)Math.Sqrt(direction.z * direction.z + (direction.x * direction.x + direction.y * direction.y)) / (float)num41;
				}
				else
				{
					if ((uint)num26 >= (uint)array2.Length)
					{
						throw new IndexOutOfRangeException();
					}
					array2[(nint)num26] = Vector3.zero;
				}
				float num44 = (float)vibrato * duration;
				int num45;
				if (num44 == float.PositiveInfinity)
				{
					num45 = 2;
				}
				else
				{
					float num46 = num44;
					if (((num46 == num46) ? ((!(num46 < 2.1474836E+09f)) ? int.MaxValue : ((num46 > -2.1474836E+09f) ? ((int)num46) : int.MinValue)) : 0) > 2)
					{
						float num47 = num44;
						num45 = ((num47 == num47) ? ((!(num47 < 2.1474836E+09f)) ? int.MaxValue : ((num47 > -2.1474836E+09f) ? ((int)num47) : int.MinValue)) : 0);
					}
					else
					{
						num45 = 2;
					}
				}
				if ((uint)num45 == num26 + 1L)
				{
					break;
				}
				long num48 = num26 + 1L;
				flag = !flag;
				num26 = num48;
			}
			return ToArray(getter, setter, array2, array).NoFrom().SetSpecialStartupMode(SpecialStartupMode.SetPunch);
		}

		public static TweenerCore<Vector3, Vector3[], Vector3ArrayOptions> Shake(DOGetter<Vector3> getter, DOSetter<Vector3> setter, float duration, Vector3 strength, int vibrato = 10, float randomness = 90f, bool fadeOut = true, ShakeRandomnessMode randomnessMode = ShakeRandomnessMode.Full)
		{
			return Shake(getter, setter, duration, strength, vibrato, randomness, ignoreZAxis: false, vectorBased: true, fadeOut, randomnessMode);
		}

		private static TweenerCore<Vector3, Vector3[], Vector3ArrayOptions> Shake(DOGetter<Vector3> getter, DOSetter<Vector3> setter, float duration, Vector3 strength, int vibrato, float randomness, bool ignoreZAxis, bool vectorBased, bool fadeOut, ShakeRandomnessMode randomnessMode)
		{
			float num = (vectorBased ? ((float)Math.Sqrt(strength.z * strength.z + (strength.x * strength.x + strength.y * strength.y))) : strength.x);
			float num2 = (float)vibrato * duration;
			int num3;
			if (num2 == float.PositiveInfinity)
			{
				num3 = 2;
			}
			else
			{
				float num4 = num2;
				if (((num4 == num4) ? ((!(num4 < 2.1474836E+09f)) ? int.MaxValue : ((num4 > -2.1474836E+09f) ? ((int)num4) : int.MinValue)) : 0) > 2)
				{
					float num5 = num2;
					num3 = ((num5 == num5) ? ((!(num5 < 2.1474836E+09f)) ? int.MaxValue : ((num5 > -2.1474836E+09f) ? ((int)num5) : int.MinValue)) : 0);
				}
				else
				{
					num3 = 2;
				}
			}
			float[] array = new float[num3];
			long num6 = 0L;
			float num7 = 0f;
			int num8 = 0;
			float num14;
			int num20;
			while (true)
			{
				float num9 = (float)vibrato * duration;
				int num10;
				if (num9 == float.PositiveInfinity)
				{
					num10 = 2;
				}
				else
				{
					float num11 = num9;
					if (((num11 == num11) ? ((!(num11 < 2.1474836E+09f)) ? int.MaxValue : ((num11 > -2.1474836E+09f) ? ((int)num11) : int.MinValue)) : 0) > 2)
					{
						float num12 = num9;
						num10 = ((num12 == num12) ? ((!(num12 < 2.1474836E+09f)) ? int.MaxValue : ((num12 > -2.1474836E+09f) ? ((int)num12) : int.MinValue)) : 0);
					}
					else
					{
						num10 = 2;
					}
				}
				int num13 = num10;
				num14 = (fadeOut ? ((float)(num8 + 1) / (float)num13 * duration) : (duration / (float)num13));
				float num15 = (float)vibrato * duration;
				int num16;
				if (num15 == float.PositiveInfinity)
				{
					num16 = 2;
				}
				else
				{
					float num17 = num15;
					if (((num17 == num17) ? ((!(num17 < 2.1474836E+09f)) ? int.MaxValue : ((num17 > -2.1474836E+09f) ? ((int)num17) : int.MinValue)) : 0) > 2)
					{
						float num18 = num15;
						num16 = ((num18 == num18) ? ((!(num18 < 2.1474836E+09f)) ? int.MaxValue : ((num18 > -2.1474836E+09f) ? ((int)num18) : int.MinValue)) : 0);
					}
					else
					{
						num16 = 2;
					}
				}
				int num19 = num16;
				num20 = array.Length;
				array[(nint)num6] = num14;
				if ((uint)num19 == num6 + 1L)
				{
					break;
				}
				num6++;
				num7 += num14;
				num8++;
			}
			long num21 = 0L;
			int num26;
			while (true)
			{
				float num22 = (float)vibrato * duration;
				int num23;
				if (num22 == float.PositiveInfinity)
				{
					num23 = 2;
				}
				else
				{
					float num24 = num22;
					if (((num24 == num24) ? ((!(num24 < 2.1474836E+09f)) ? int.MaxValue : ((num24 > -2.1474836E+09f) ? ((int)num24) : int.MinValue)) : 0) > 2)
					{
						float num25 = num22;
						num23 = ((num25 == num25) ? ((!(num25 < 2.1474836E+09f)) ? int.MaxValue : ((num25 > -2.1474836E+09f) ? ((int)num25) : int.MinValue)) : 0);
					}
					else
					{
						num23 = 2;
					}
				}
				num26 = num23;
				if ((ulong)(uint)num20 << 2 == (ulong)(num21 * 4L))
				{
					throw new IndexOutOfRangeException();
				}
				float num27 = array[(nint)num21];
				array[(nint)num21] = duration / (num7 + num14) * num27;
				if ((ulong)(uint)num26 << 2 == (ulong)(num21 * 4L + 4L))
				{
					break;
				}
				num21++;
			}
			float num28 = UnityEngine.Random.Range(0f, 360f);
			Vector3[] array2 = new Vector3[num26];
			float x = strength.x;
			float y = strength.y;
			float num29 = strength.z;
			float num30 = y;
			float num31 = x;
			float num32 = num;
			long num33 = 0L;
			while (true)
			{
				float num34 = (float)vibrato * duration;
				int num35;
				if (num34 == float.PositiveInfinity)
				{
					num35 = 2;
				}
				else
				{
					float num36 = num34;
					if (((num36 == num36) ? ((!(num36 < 2.1474836E+09f)) ? int.MaxValue : ((num36 > -2.1474836E+09f) ? ((int)num36) : int.MinValue)) : 0) > 2)
					{
						float num37 = num34;
						num35 = ((num37 == num37) ? ((!(num37 < 2.1474836E+09f)) ? int.MaxValue : ((num37 > -2.1474836E+09f) ? ((int)num37) : int.MinValue)) : 0);
					}
					else
					{
						num35 = 2;
					}
				}
				float x2;
				float y2;
				float z;
				float w;
				float minInclusive;
				if ((ulong)num33 < (ulong)(uint)(num35 + -1))
				{
					x2 = Quaternion.identity.x;
					y2 = Quaternion.identity.y;
					z = Quaternion.identity.z;
					w = Quaternion.identity.w;
					if (randomnessMode == ShakeRandomnessMode.Harmonic)
					{
						if (num33 != 0L)
						{
							num28 = num28 + -180f + UnityEngine.Random.Range(0f, randomness);
						}
						if (!ignoreZAxis || vectorBased)
						{
							minInclusive = 0f;
							goto IL_097f;
						}
					}
					else
					{
						if (num33 != 0L)
						{
							num28 = num28 + -180f + UnityEngine.Random.Range(-randomness, randomness);
						}
						if (!ignoreZAxis || vectorBased)
						{
							minInclusive = -randomness;
							goto IL_097f;
						}
					}
				}
				else
				{
					if ((uint)num33 >= (uint)array2.Length)
					{
						throw new IndexOutOfRangeException();
					}
					array2[(nint)num33] = Vector3.zero;
					goto IL_1281;
				}
				IL_09dc:
				if (vectorBased)
				{
					Vector3 vector = DOTweenUtils.Vector3FromAngle(num28, num32);
					Vector3 vector2 = new Quaternion
					{
						x = x2,
						y = y2,
						z = z,
						w = w
					} * vector;
					float num38 = ((vector2.z * vector2.z + (vector2.x * vector2.x + vector2.y * vector2.y) > num31 * num31) ? (num31 * (vector2.x / (float)Math.Sqrt(vector2.z * vector2.z + (vector2.x * vector2.x + vector2.y * vector2.y)))) : vector2.x);
					float num39 = ((vector2.z * vector2.z + (vector2.y * vector2.y + num38 * num38) > num30 * num30) ? (num30 * (vector2.y / (float)Math.Sqrt(vector2.z * vector2.z + (vector2.y * vector2.y + num38 * num38)))) : vector2.y);
					float num40 = ((vector2.z * vector2.z + (num38 * num38 + num39 * num39) > num29 * num29) ? (num29 * (vector2.z / (float)Math.Sqrt(vector2.z * vector2.z + (num38 * num38 + num39 * num39)))) : vector2.z);
					float num41 = (float)Math.Sqrt(num38 * num38 + num39 * num39 + num40 * num40);
					float num42;
					float num43;
					float num44;
					if (num41 > 1E-05f)
					{
						num42 = num38 / num41;
						num43 = num39 / num41;
						num44 = num40 / num41;
					}
					else
					{
						num44 = Vector3.zero.z;
						num42 = Vector3.zero.x;
						num43 = Vector3.zero.y;
					}
					float num45 = (float)vibrato * duration;
					int num46;
					if (num45 == float.PositiveInfinity)
					{
						num46 = 2;
					}
					else
					{
						float num47 = num45;
						if (((num47 == num47) ? ((!(num47 < 2.1474836E+09f)) ? int.MaxValue : ((num47 > -2.1474836E+09f) ? ((int)num47) : int.MinValue)) : 0) > 2)
						{
							float num48 = num45;
							num46 = ((num48 == num48) ? ((!(num48 < 2.1474836E+09f)) ? int.MaxValue : ((num48 > -2.1474836E+09f) ? ((int)num48) : int.MinValue)) : 0);
						}
						else
						{
							num46 = 2;
						}
					}
					float num49 = num / (float)num46;
					float num50 = num29 * num29 + (num30 * num30 + num31 * num31);
					if ((uint)num33 >= (uint)array2.Length)
					{
						throw new IndexOutOfRangeException();
					}
					array2[(nint)num33] = new Vector3
					{
						x = num42 * num32,
						y = num43 * num32,
						z = num32 * num44
					};
					if (!(num50 > (num32 - ((!fadeOut) ? 0f : num49)) * (num32 - ((!fadeOut) ? 0f : num49))))
					{
						num32 -= ((!fadeOut) ? 0f : num49);
					}
					else
					{
						float num51 = (float)Math.Sqrt(num50);
						float num52 = num32 - ((!fadeOut) ? 0f : num49);
						float num53 = (num32 - ((!fadeOut) ? 0f : num49)) * (num31 / num51);
						float num54 = (num32 - ((!fadeOut) ? 0f : num49)) * (num30 / num51);
						num29 = (num32 - ((!fadeOut) ? 0f : num49)) * (num29 / num51);
						num30 = num54;
						num31 = num53;
						num32 = num52;
					}
				}
				else
				{
					Vector3 vector3;
					if (ignoreZAxis)
					{
						vector3 = DOTweenUtils.Vector3FromAngle(num28, num32);
						if (array2 == null)
						{
							throw new NullReferenceException();
						}
					}
					else
					{
						Vector3 vector4 = DOTweenUtils.Vector3FromAngle(num28, num32);
						vector3 = new Quaternion
						{
							x = x2,
							y = y2,
							z = z,
							w = w
						} * vector4;
					}
					float num55 = (float)vibrato * duration;
					int num56;
					if (num55 == float.PositiveInfinity)
					{
						num56 = 2;
					}
					else
					{
						float num57 = num55;
						if (((num57 == num57) ? ((!(num57 < 2.1474836E+09f)) ? int.MaxValue : ((num57 > -2.1474836E+09f) ? ((int)num57) : int.MinValue)) : 0) > 2)
						{
							float num58 = num55;
							num56 = ((num58 == num58) ? ((!(num58 < 2.1474836E+09f)) ? int.MaxValue : ((num58 > -2.1474836E+09f) ? ((int)num58) : int.MinValue)) : 0);
						}
						else
						{
							num56 = 2;
						}
					}
					float num59 = num / (float)num56;
					array2[(nint)num33] = vector3;
					num32 -= ((!fadeOut) ? 0f : num59);
				}
				goto IL_1281;
				IL_097f:
				Quaternion quaternion = Quaternion.AngleAxis(UnityEngine.Random.Range(minInclusive, randomness), Vector3.up);
				float x3 = quaternion.x;
				float y3 = quaternion.y;
				float z2 = quaternion.z;
				w = quaternion.w;
				z = z2;
				y2 = y3;
				x2 = x3;
				goto IL_09dc;
				IL_1281:
				float num60 = (float)vibrato * duration;
				int num61;
				if (num60 == float.PositiveInfinity)
				{
					num61 = 2;
				}
				else
				{
					float num62 = num60;
					if (((num62 == num62) ? ((!(num62 < 2.1474836E+09f)) ? int.MaxValue : ((num62 > -2.1474836E+09f) ? ((int)num62) : int.MinValue)) : 0) > 2)
					{
						float num63 = num60;
						num61 = ((num63 == num63) ? ((!(num63 < 2.1474836E+09f)) ? int.MaxValue : ((num63 > -2.1474836E+09f) ? ((int)num63) : int.MinValue)) : 0);
					}
					else
					{
						num61 = 2;
					}
				}
				if ((uint)num61 == num33 + 1L)
				{
					break;
				}
				num33++;
			}
			return ToArray(getter, setter, array2, array).NoFrom().SetSpecialStartupMode(SpecialStartupMode.SetShake);
		}

		public static TweenerCore<Vector3, Vector3[], Vector3ArrayOptions> ToArray(DOGetter<Vector3> getter, DOSetter<Vector3> setter, Vector3[] endValues, float[] durations)
		{
			int num = durations.Length;
			TweenerCore<Vector3, Vector3[], Vector3ArrayOptions> tweenerCore;
			if (num == endValues.Length)
			{
				Vector3[] array = new Vector3[num];
				float[] array2 = new float[num];
				if (num >= 1)
				{
					long num2 = 0L;
					while (true)
					{
						if ((uint)num2 >= (uint)endValues.Length)
						{
							throw new IndexOutOfRangeException();
						}
						if ((uint)num2 >= (uint)array.Length)
						{
							throw new IndexOutOfRangeException();
						}
						array[(nint)num2] = endValues[(nint)num2];
						if ((uint)num2 >= (uint)durations.Length)
						{
							throw new IndexOutOfRangeException();
						}
						if ((uint)num2 >= (uint)array2.Length)
						{
							throw new IndexOutOfRangeException();
						}
						array2[(nint)num2] = durations[(nint)num2];
						if (((((ulong)(uint)num << 1) + (uint)num) & 0x3FFFFFFFFFFFFFFFL) << 2 == (ulong)(num2 * 12L + 12L))
						{
							break;
						}
						num2++;
					}
					if (num < 1)
					{
						tweenerCore = ApplyTo<Vector3, Vector3[], Vector3ArrayOptions>(getter, setter, array, 0f).NoFrom();
						tweenerCore.plugOptions.durations = array2;
					}
					else
					{
						int num3 = array2.Length;
						long num4 = 0L;
						long num5 = (uint)num;
						float num6 = 0f;
						float num7;
						while (true)
						{
							if ((uint)(num + -1) >= (uint)num3)
							{
								throw new IndexOutOfRangeException();
							}
							num7 = array2[(nint)num4];
							if (num5 == 1L)
							{
								break;
							}
							num4++;
							num5 += -1L;
							num6 += num7;
						}
						tweenerCore = ApplyTo<Vector3, Vector3[], Vector3ArrayOptions>(getter, setter, array, num6 + num7).NoFrom();
						tweenerCore.plugOptions.durations = array2;
					}
				}
				else
				{
					tweenerCore = ApplyTo<Vector3, Vector3[], Vector3ArrayOptions>(getter, setter, array, 0f).NoFrom();
					tweenerCore.plugOptions.durations = array2;
				}
			}
			else
			{
				Debugger.LogError("To Vector3 array tween: endValues and durations arrays must have the same length");
				tweenerCore = null;
			}
			return tweenerCore;
		}

		public static Sequence Sequence()
		{
			InitCheck();
			Sequence sequence = TweenManager.GetSequence();
			DG.Tweening.Sequence.Setup(sequence);
			return sequence;
		}

		internal static int CompleteAndReturnKilledTot()
		{
			return TweenManager.FilteredOperation(OperationType.Complete, FilterType.All, null, optionalBool: true, 0f);
		}

		internal static int CompleteAndReturnKilledTot(object targetOrId)
		{
			if (targetOrId != null)
			{
				return TweenManager.FilteredOperation(OperationType.Complete, FilterType.TargetOrId, targetOrId, optionalBool: true, 0f);
			}
			return 0;
		}

		public static int KillAll(bool complete = false)
		{
			int num = (complete ? CompleteAndReturnKilledTot() : 0);
			return TweenManager.DespawnAll() + num;
		}

		public static int Kill(object targetOrId, bool complete = false)
		{
			if (targetOrId == null)
			{
				return 0;
			}
			int num = (complete ? CompleteAndReturnKilledTot(targetOrId) : 0);
			return TweenManager.FilteredOperation(OperationType.Despawn, FilterType.TargetOrId, targetOrId, optionalBool: false, 0f) + num;
		}

		public static int Restart(object targetOrId, bool includeDelay = true, float changeDelayTo = -1f)
		{
			if (targetOrId != null)
			{
				return TweenManager.FilteredOperation(OperationType.Restart, FilterType.TargetOrId, targetOrId, includeDelay, changeDelayTo);
			}
			return 0;
		}

		private static void InitCheck()
		{
			if (!initialized && Application.isPlaying && !isQuitting)
			{
				AutoInit();
			}
		}

		private static TweenerCore<T1, T2, TPlugOptions> ApplyTo<T1, T2, TPlugOptions>(DOGetter<T1> getter, DOSetter<T1> setter, T2 endValue, float duration, ABSTweenPlugin<T1, T2, TPlugOptions> plugin = null) where TPlugOptions : struct, IPlugOptions
		{
			InitCheck();
			TweenerCore<T1, T2, TPlugOptions> tweenerCore = TweenManager.GetTweener<T1, T2, TPlugOptions>();
			if (!Tweener.Setup(tweenerCore, getter, setter, endValue, duration, plugin))
			{
				TweenManager.Despawn(tweenerCore);
				tweenerCore = null;
			}
			return tweenerCore;
		}
	}
}
