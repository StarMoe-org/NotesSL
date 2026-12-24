using System;
using System.Collections.Generic;
using System.Threading;
using Live2D.Cubism.Core;
using UnityEngine;

namespace Live2D.Cubism.Framework.Tasking
{
	public static class CubismBuiltinAsyncTaskHandler
	{
		private static bool _callItADay;

		private static Queue<ICubismTask> Tasks { get; set; }

		private static Thread Worker { get; set; }

		private static object Lock { get; set; }

		private static ManualResetEvent Signal { get; set; }

		private static bool CallItADay
		{
			get
			{
				object obj = Lock;
				bool lockTaken = default;
				Exception ex2;
				bool result;
				try
				{
					lockTaken = false;
					Monitor.Enter(obj, ref lockTaken);
				}
				catch (Exception ex)
				{
					ex2 = ex;
					result = false;
					goto IL_0066;
				}
				bool callItADay = _callItADay;
				result = callItADay;
				ex2 = null;
				IL_0066:
				if (lockTaken)
				{
					Monitor.Exit(obj);
				}
				if (ex2 == null)
				{
					return result;
				}
				throw ex2;
			}
			set
			{
				object obj = Lock;
				bool lockTaken = default;
				Exception ex2;
				try
				{
					lockTaken = false;
					Monitor.Enter(obj, ref lockTaken);
				}
				catch (Exception ex)
				{
					ex2 = ex;
					goto IL_0049;
				}
				_callItADay = value;
				ex2 = null;
				IL_0049:
				if (lockTaken)
				{
					Monitor.Exit(obj);
				}
				if (ex2 == null)
				{
					return;
				}
				throw ex2;
			}
		}

		public static void Deactivate()
		{
			if (!(CubismTaskQueue.OnTask != new CubismTaskQueue.CubismTaskHandler(EnqueueTask)))
			{
				CubismTaskQueue.OnTask = null;
				CallItADay = true;
				if (Worker != null)
				{
					bool flag = Signal.Set();
					Worker.Join();
				}
				Tasks = null;
				Worker = null;
				Lock = null;
				Signal = null;
			}
		}

		private static void EnqueueTask(ICubismTask task)
		{
			object obj = Lock;
			bool lockTaken = default;
			try
			{
				lockTaken = false;
				Monitor.Enter(obj, ref lockTaken);
				Tasks.Enqueue(task);
				bool flag = Signal.Set();
			}
			finally
			{
				if (lockTaken)
				{
					Monitor.Exit(obj);
				}
			}
		}
	}
}
