using System;
using DG.Tweening.Core;
using DG.Tweening.Core.Enums;
using DG.Tweening.Plugins.Core.PathCore;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace DG.Tweening
{
	public static class TweenExtensions
	{
		public static void Complete(this Tween t)
		{
			t.Complete(withCallbacks: false);
		}

		public static void Complete(this Tween t, bool withCallbacks)
		{
			if (t != null)
			{
				if (t.active)
				{
					if (t.isSequenced)
					{
						if (Debugger.logPriority >= 2)
						{
							Debugger.LogNestedTween(t);
						}
					}
					else
					{
						TweenManager.Complete(t, modifyActiveLists: true, (UpdateMode)(((!withCallbacks) ? 1 : 0) & 1));
					}
				}
				else if (Debugger.logPriority >= 2)
				{
					Debugger.LogInvalidTween(t);
				}
			}
			else if (Debugger.logPriority >= 2)
			{
				Debugger.LogNullTween(null);
			}
		}

		public static void Goto(this Tween t, float to, bool andPlay = false)
		{
			DoGoto(t, to, andPlay, withCallbacks: false);
		}

		private static void DoGoto(Tween t, float to, bool andPlay, bool withCallbacks)
		{
			if (t != null)
			{
				if (t.active)
				{
					if (t.isSequenced)
					{
						if (Debugger.logPriority >= 2)
						{
							Debugger.LogNestedTween(t);
						}
						return;
					}
					if (!t.startupDone)
					{
						TweenManager.ForceInit(t);
					}
					TweenManager.Goto(t, (!(to < 0f)) ? to : 0f, andPlay, (UpdateMode)(((!withCallbacks) ? 1 : 0) & 1));
				}
				else if (Debugger.logPriority >= 2)
				{
					Debugger.LogInvalidTween(t);
				}
			}
			else if (Debugger.logPriority >= 2)
			{
				Debugger.LogNullTween(null);
			}
		}

		public static void Kill(this Tween t, bool complete = false)
		{
			if (t == null || !DOTween.initialized || !t.active)
			{
				return;
			}
			if (t.isSequenced)
			{
				if (Debugger.logPriority >= 2)
				{
					Debugger.LogNestedTween(t);
				}
				return;
			}
			if (complete)
			{
				bool flag = TweenManager.Complete(t);
				if (t.autoKill && (uint)t.loops >> 31 << 31 == 0)
				{
					return;
				}
			}
			if (TweenManager.isUpdateLoop)
			{
				t.active = false;
			}
			else
			{
				TweenManager.Despawn(t);
			}
		}

		public static T Pause<T>(this T t) where T : Tween
		{
			if (t != null)
			{
				if (t.active)
				{
					if (t.isSequenced)
					{
						if (Debugger.logPriority >= 2)
						{
							Debugger.LogNestedTween(t);
						}
					}
					else
					{
						bool flag = TweenManager.Pause(t);
					}
				}
				else if (Debugger.logPriority >= 2)
				{
					Debugger.LogInvalidTween(t);
				}
			}
			else if (Debugger.logPriority >= 2)
			{
				Debugger.LogNullTween(null);
			}
			return t;
		}

		public static T Play<T>(this T t) where T : Tween
		{
			if (t != null)
			{
				if (t.active)
				{
					if (t.isSequenced)
					{
						if (Debugger.logPriority >= 2)
						{
							Debugger.LogNestedTween(t);
						}
					}
					else
					{
						bool flag = TweenManager.Play(t);
					}
				}
				else if (Debugger.logPriority >= 2)
				{
					Debugger.LogInvalidTween(t);
				}
			}
			else if (Debugger.logPriority >= 2)
			{
				Debugger.LogNullTween(null);
			}
			return t;
		}

		public static void PlayBackwards(this Tween t)
		{
			if (t != null)
			{
				if (t.active)
				{
					if (t.isSequenced)
					{
						if (Debugger.logPriority >= 2)
						{
							Debugger.LogNestedTween(t);
						}
					}
					else
					{
						TweenManager.PlayBackwards(t);
					}
				}
				else if (Debugger.logPriority >= 2)
				{
					Debugger.LogInvalidTween(t);
				}
			}
			else if (Debugger.logPriority >= 2)
			{
				Debugger.LogNullTween(null);
			}
		}

		public static void Restart(this Tween t, bool includeDelay = true, float changeDelayTo = -1f)
		{
			if (t != null)
			{
				if (t.active)
				{
					if (t.isSequenced)
					{
						if (Debugger.logPriority >= 2)
						{
							Debugger.LogNestedTween(t);
						}
					}
					else
					{
						TweenManager.Restart(t, includeDelay, changeDelayTo);
					}
				}
				else if (Debugger.logPriority >= 2)
				{
					Debugger.LogInvalidTween(t);
				}
			}
			else if (Debugger.logPriority >= 2)
			{
				Debugger.LogNullTween(null);
			}
		}

		public static void Rewind(this Tween t, bool includeDelay = true)
		{
			if (t != null)
			{
				if (t.active)
				{
					if (t.isSequenced)
					{
						if (Debugger.logPriority >= 2)
						{
							Debugger.LogNestedTween(t);
						}
					}
					else
					{
						TweenManager.Rewind(t, includeDelay);
					}
				}
				else if (Debugger.logPriority >= 2)
				{
					Debugger.LogInvalidTween(t);
				}
			}
			else if (Debugger.logPriority >= 2)
			{
				Debugger.LogNullTween(null);
			}
		}

		public static float ElapsedDirectionalPercentage(this Tween t)
		{
			if (t.active)
			{
				float position = t.position;
				float duration = t.duration;
				int completedLoops = t.completedLoops;
				if (completedLoops < 1)
				{
					return position / duration;
				}
				int loops = t.loops;
				if (loops != -1 && loops < 2)
				{
					return position / duration;
				}
				if (t.loopType != LoopType.Yoyo)
				{
					return position / duration;
				}
				if (t.isComplete)
				{
					if ((completedLoops & 1) != 0)
					{
						return position / duration;
					}
					return 1f - position / duration;
				}
				if ((completedLoops & 1) == 0)
				{
					return position / duration;
				}
				return 1f - position / duration;
			}
			if (Debugger.logPriority < 1)
			{
				return 0f;
			}
			Debugger.LogInvalidTween(t);
			return 0f;
		}

		public static bool IsActive(this Tween t)
		{
			if (t == null)
			{
				return false;
			}
			return t.active;
		}

		public static bool IsPlaying(this Tween t)
		{
			if (t.active)
			{
				return t.isPlaying;
			}
			if (Debugger.logPriority >= 1)
			{
				Debugger.LogInvalidTween(t);
			}
			return false;
		}
	}
}
