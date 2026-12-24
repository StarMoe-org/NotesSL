using System;
using System.Threading;
using Live2D.Cubism.Core.Unmanaged;
using UnityEngine;

namespace Live2D.Cubism.Core
{
	internal sealed class CubismTaskableModel : ICubismTask
	{
		private enum TaskState
		{
			Idle,
			Enqueued,
			Executing,
			Executed
		}

		private CubismDynamicDrawableData[] _dynamicDrawableData;

		public CubismUnmanagedModel UnmanagedModel { get; private set; }

		public CubismMoc Moc { get; private set; }

		public CubismDynamicDrawableData[] DynamicDrawableData
		{
			get
			{
				CubismDynamicDrawableData[] result;
				if (!Monitor.TryEnter(Lock))
				{
					result = null;
				}
				else
				{
					object obj = Lock;
					result = _dynamicDrawableData;
					Monitor.Exit(obj);
				}
				return result;
			}
			private set
			{
				_dynamicDrawableData = value;
			}
		}

		public bool IsExecuting
		{
			get
			{
				if (Monitor.TryEnter(Lock))
				{
					TaskState taskState = State;
					Monitor.Exit(Lock);
					return (uint)(taskState + -1) < 2u;
				}
				return false;
			}
		}

		public bool DidExecute
		{
			get
			{
				if (Monitor.TryEnter(Lock))
				{
					TaskState taskState = State;
					Monitor.Exit(Lock);
					return taskState == TaskState.Executed;
				}
				return false;
			}
		}

		private bool ShouldReleaseUnmanaged { get; set; }

		private object Lock { get; set; }

		private TaskState State { get; set; }

		public CubismTaskableModel(CubismMoc moc)
		{
			Moc = moc;
			UnmanagedModel = CubismUnmanagedModel.FromMoc(moc.AcquireUnmanagedMoc());
			if (UnmanagedModel != null)
			{
				Lock = new object();
				CubismUnmanagedModel unmanagedModel = UnmanagedModel;
				State = TaskState.Idle;
				_dynamicDrawableData = CubismDynamicDrawableData.CreateData(unmanagedModel);
				ShouldReleaseUnmanaged = false;
			}
			else
			{
				Debug.LogError("This .moc3 file version is \"Unknown\"!!\nIt may be broken or you are trying to use a higher version of Moc than Cubism Core.\nCheck the supported versions at CubismMoc.LatestVersion.\nThe \"CoreDll\" constants indicate which Moc version the numbers are assigned to.");
			}
		}

		public bool TryReadParameters(CubismParameter[] parameters)
		{
			if (Monitor.TryEnter(Lock))
			{
				bool result;
				if (State == TaskState.Executed)
				{
					CubismUnmanagedModel unmanagedModel = UnmanagedModel;
					try
					{
						parameters.ReadFrom(unmanagedModel);
						result = true;
					}
					finally
					{
						Monitor.Exit(Lock);
					}
				}
				else
				{
					Exception ex = null;
					result = false;
					Monitor.Exit(Lock);
					if (ex != null)
					{
						throw ex;
					}
				}
				return result;
			}
			return false;
		}

		public bool TryWriteParametersAndParts(CubismParameter[] parameters, CubismPart[] parts)
		{
			if (Monitor.TryEnter(Lock))
			{
				bool result;
				if (State == TaskState.Executing)
				{
					Exception ex = null;
					result = false;
					Monitor.Exit(Lock);
					if (ex != null)
					{
						throw ex;
					}
				}
				else
				{
					CubismUnmanagedModel unmanagedModel = UnmanagedModel;
					try
					{
						parameters.WriteTo(unmanagedModel);
						parts.WriteTo(UnmanagedModel);
						result = true;
					}
					finally
					{
						Monitor.Exit(Lock);
					}
				}
				return result;
			}
			return false;
		}

		public void Update()
		{
			object obj = Lock;
			bool lockTaken = default;
			try
			{
				lockTaken = false;
				Monitor.Enter(obj, ref lockTaken);
				if ((uint)(State + -1) < 2u)
				{
					return;
				}
				State = TaskState.Enqueued;
			}
			finally
			{
				if (lockTaken)
				{
					Monitor.Exit(obj);
				}
			}
			CubismTaskQueue.Enqueue(this);
		}

		public bool UpdateNow()
		{
			object obj = Lock;
			bool lockTaken = default;
			int num;
			try
			{
				lockTaken = false;
				Monitor.Enter(obj, ref lockTaken);
				if ((uint)(State + -1) < 2u)
				{
					num = 4;
				}
				else
				{
					State = TaskState.Enqueued;
					num = 5;
				}
			}
			finally
			{
				if (lockTaken)
				{
					Monitor.Exit(obj);
				}
			}
			if (num != 5 && num != 0)
			{
				return false;
			}
			Execute();
			return true;
		}

		public void ReleaseUnmanaged()
		{
			object obj = Lock;
			ShouldReleaseUnmanaged = true;
			bool lockTaken = default;
			int num;
			try
			{
				lockTaken = false;
				Monitor.Enter(obj, ref lockTaken);
				TaskState taskState = State;
				num = ((taskState == TaskState.Enqueued) ? 4 : ((taskState != TaskState.Executing) ? 5 : 4));
			}
			finally
			{
				if (lockTaken)
				{
					Monitor.Exit(obj);
				}
			}
			if (num == 5 || num == 0)
			{
				OnReleaseUnmanaged();
				ShouldReleaseUnmanaged = false;
			}
		}

		private void Execute()
		{
			object obj = Lock;
			bool lockTaken = default;
			try
			{
				lockTaken = false;
				Monitor.Enter(obj, ref lockTaken);
				State = TaskState.Executing;
			}
			finally
			{
				if (lockTaken)
				{
					Monitor.Exit(obj);
				}
			}
			IntPtr ptr = UnmanagedModel.Ptr;
			if ((ulong)(nuint)(nint)ptr != 0u)
			{
				CubismCoreDll.UpdateModel(ptr);
			}
			DynamicDrawableData.ReadFrom(UnmanagedModel);
			object obj2 = Lock;
			bool lockTaken2 = default;
			try
			{
				lockTaken2 = false;
				Monitor.Enter(obj2, ref lockTaken2);
				bool flag = ShouldReleaseUnmanaged;
				State = TaskState.Executed;
				if (flag)
				{
					OnReleaseUnmanaged();
				}
			}
			finally
			{
				if (lockTaken2)
				{
					Monitor.Exit(obj2);
				}
			}
		}

		private void OnReleaseUnmanaged()
		{
			UnmanagedModel.Release();
			Moc.ReleaseUnmanagedMoc();
			UnmanagedModel = null;
		}

		void ICubismTask.Execute()
		{
			Execute();
		}
	}
}
