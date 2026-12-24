using System;
using DG.Tweening.Core;
using DG.Tweening.Core.Enums;

namespace DG.Tweening
{
	public abstract class Tween : ABSSequentiable
	{
		public float timeScale;

		public bool isBackwards;

		internal bool isInverted;

		public object id;

		public string stringId;

		public int intId = -999;

		public object target;

		internal UpdateType updateType;

		internal bool isIndependentUpdate;

		public TweenCallback onPlay;

		public TweenCallback onPause;

		public TweenCallback onRewind;

		public TweenCallback onUpdate;

		public TweenCallback onStepComplete;

		public TweenCallback onComplete;

		public TweenCallback onKill;

		public TweenCallback<int> onWaypointChange;

		internal bool isFrom;

		internal bool isBlendable;

		internal bool isRecyclable;

		internal bool isSpeedBased;

		internal bool autoKill;

		internal float duration;

		internal int loops;

		internal LoopType loopType;

		internal float delay;

		internal Ease easeType;

		internal EaseFunction customEase;

		public float easeOvershootOrAmplitude;

		public float easePeriod;

		public string debugTargetId;

		internal Type typeofT1;

		internal Type typeofT2;

		internal Type typeofTPlugOptions;

		internal bool isSequenced;

		internal Sequence sequenceParent;

		internal int activeId = -1;

		internal SpecialStartupMode specialStartupMode;

		internal bool creationLocked;

		internal bool startupDone;

		internal float fullDuration;

		internal int completedLoops;

		internal bool isPlaying;

		internal bool isComplete;

		internal float elapsedDelay;

		internal bool delayComplete = true;

		internal int miscInt = -1;

		public bool isRelative { get; internal set; }

		public bool active { get; internal set; }

		public bool playedOnce { get; private set; }

		public float position { get; internal set; }

		internal virtual void Reset()
		{
			timeScale = 1f;
			isBackwards = false;
			id = null;
			stringId = null;
			isIndependentUpdate = false;
			intId = -999;
			onKill = null;
			onStepComplete = null;
			onComplete = null;
			onUpdate = null;
			onRewind = null;
			onPlay = null;
			onStart = null;
			onWaypointChange = null;
			debugTargetId = null;
			target = null;
			isFrom = false;
			isBlendable = false;
			isSpeedBased = false;
			duration = 0f;
			loops = 1;
			delay = 0f;
			isRelative = false;
			customEase = null;
			sequenceParent = null;
			isSequenced = false;
			elapsedDelay = 0f;
			delayComplete = true;
			specialStartupMode = SpecialStartupMode.None;
			creationLocked = false;
			startupDone = false;
			playedOnce = false;
			position = 0f;
			fullDuration = 0f;
			completedLoops = 0;
			isPlaying = false;
			isComplete = false;
			miscInt = -1;
		}

		internal virtual float UpdateDelay(float elapsed)
		{
			return 0f;
		}

		internal abstract bool Startup();

		internal abstract bool ApplyTween(float prevPosition, int prevCompletedLoops, int newCompletedSteps, bool useInversePosition, UpdateMode updateMode, UpdateNotice updateNotice);

		internal static bool DoGoto(Tween t, float toPosition, int toCompletedLoops, UpdateMode updateMode)
		{
			float num;
			int num2;
			int num3;
			bool flag3;
			int num6;
			float num8;
			bool flag5;
			sbyte useInversePosition;
			UpdateNotice updateNotice;
			if (t.startupDone || t.Startup())
			{
				if (updateMode == UpdateMode.Update && !t.playedOnce)
				{
					TweenCallback tweenCallback = t.onStart;
					t.playedOnce = true;
					if (tweenCallback != null)
					{
						bool flag = OnTweenCallback(tweenCallback, t);
						if (!t.active)
						{
							return true;
						}
					}
					TweenCallback tweenCallback2 = t.onPlay;
					if (tweenCallback2 != null)
					{
						bool flag2 = OnTweenCallback(tweenCallback2, t);
						if (!t.active)
						{
							return true;
						}
					}
				}
				num = t.position;
				num2 = t.completedLoops;
				num3 = t.loops;
				flag3 = t.isComplete;
				t.completedLoops = toCompletedLoops;
				int num4;
				bool flag4;
				if (num3 == -1)
				{
					num4 = (flag3 ? 1 : 0);
					flag4 = flag3;
				}
				else
				{
					t.isComplete = num3 == toCompletedLoops;
					uint num5 = ((num3 == toCompletedLoops) ? 1u : 0u) & 1u;
					flag4 = num3 == toCompletedLoops;
					num4 = (int)num5;
				}
				num6 = ((updateMode != UpdateMode.Update) ? ((t.tweenType == TweenType.Sequence) ? ((num2 - toCompletedLoops < 0) ? (-(num2 - toCompletedLoops)) : (num2 - toCompletedLoops)) : 0) : ((!t.isBackwards) ? ((toCompletedLoops > num2) ? (toCompletedLoops - num2) : 0) : (((num2 <= toCompletedLoops) ? ((toPosition <= 0f) ? (((!(num <= 0f) || num2 > 0) ? 1 : 0) & 1) : 0) : (num2 - toCompletedLoops)) - ((flag3 ? 1 : 0) & 1))));
				float num7 = t.duration;
				t.position = toPosition;
				num8 = ((!(num7 < toPosition)) ? ((toPosition <= 0f) ? (t.position = ((num4 != 0 || toCompletedLoops >= 1) ? num7 : 0f)) : toPosition) : (t.position = num7));
				flag5 = t.isPlaying;
				if (flag5)
				{
					t.isPlaying = ((!t.isBackwards) ? ((byte)(sbyte)((flag4 ? 1u : 0u) ^ 1u) != 0) : (!(num8 <= 0f) || toCompletedLoops != 0));
				}
				if ((num3 == -1 || num3 >= 2) && t.loopType == LoopType.Yoyo)
				{
					useInversePosition = ((!(num8 < num7)) ? ((sbyte)((byte)(toCompletedLoops & 1) ^ (byte)1)) : ((sbyte)(byte)(toCompletedLoops & 1)));
					if (!(num <= 0f) || num2 > 0)
					{
						goto IL_06cf;
					}
					updateNotice = UpdateNotice.None;
				}
				else
				{
					if (!(num <= 0f) || num2 > 0)
					{
						useInversePosition = 0;
						goto IL_06cf;
					}
					useInversePosition = 0;
					updateNotice = UpdateNotice.None;
				}
			}
			else
			{
				return true;
			}
			IL_07ca:
			if (t.ApplyTween(num, num2, num6, (byte)useInversePosition != 0, updateMode, updateNotice))
			{
				return true;
			}
			if (updateMode != UpdateMode.IgnoreOnUpdate)
			{
				TweenCallback tweenCallback3 = t.onUpdate;
				if (tweenCallback3 != null)
				{
					bool flag6 = OnTweenCallback(tweenCallback3, t);
				}
			}
			if (t.position <= 0f && ((t.completedLoops < 1) ? (((!(num <= 0f) || num2 > 0) ? 1 : 0) & 1) : 0) == 1)
			{
				TweenCallback tweenCallback4 = t.onRewind;
				if (tweenCallback4 != null)
				{
					bool flag7 = OnTweenCallback(tweenCallback4, t);
				}
			}
			if (updateMode == UpdateMode.Update && num6 >= 1 && t.onStepComplete != null)
			{
				int num9 = num6 + -1;
				while (true)
				{
					bool flag8 = OnTweenCallback(t.onStepComplete, t);
					if (!t.active || num9 == 0)
					{
						break;
					}
					num9 += -1;
				}
			}
			if (!flag3 && updateMode != UpdateMode.IgnoreOnComplete && t.isComplete)
			{
				TweenCallback tweenCallback5 = t.onComplete;
				if (tweenCallback5 != null)
				{
					bool flag9 = OnTweenCallback(tweenCallback5, t);
				}
			}
			if (((flag5 ? 1 : 0) & ((t.isPlaying ? 1 : 0) ^ 0xFF)) != 0 && (!t.isComplete || !t.autoKill))
			{
				TweenCallback tweenCallback6 = t.onPause;
				if (tweenCallback6 != null)
				{
					bool flag10 = OnTweenCallback(tweenCallback6, t);
				}
			}
			if (t.autoKill)
			{
				return t.isComplete;
			}
			return false;
			IL_06cf:
			if ((num3 > toCompletedLoops || num3 == -1) && t.loopType == LoopType.Restart && num2 != toCompletedLoops)
			{
				updateNotice = UpdateNotice.RewindStep;
				goto IL_07ca;
			}
			if (toCompletedLoops > 0)
			{
				updateNotice = UpdateNotice.None;
			}
			else
			{
				if (num8 <= 0f)
				{
					updateNotice = UpdateNotice.RewindStep;
					goto IL_07ca;
				}
				updateNotice = UpdateNotice.None;
			}
			goto IL_07ca;
		}

		internal static bool OnTweenCallback(TweenCallback callback, Tween t)
		{
			if (DOTween.useSafeMode)
			{
				try
				{
					callback();
				}
				catch (Exception ex)
				{
					if (Debugger.ShouldLogSafeModeCapturedError())
					{
						Debugger.LogSafeModeCapturedError($"An error inside a tween callback was taken care of ({ex.TargetSite}) ► {ex.Message}\n\n{ex.StackTrace}\n\n", t);
					}
					DOTween.safeModeReport.Add(SafeModeReport.SafeModeReportType.Callback);
					return false;
				}
			}
			else
			{
				callback();
			}
			return true;
		}
	}
}
