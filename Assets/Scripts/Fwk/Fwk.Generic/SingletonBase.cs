using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Fwk.Utility;

namespace Fwk.Generic
{
	public abstract class SingletonBase<T> : ISingleton, IDisposable where T : SingletonBase<T>, new()
	{
		private static T s_instance;

		public static T Instance
		{
			get
			{
				T val = s_instance;
				if (val == null)
				{
					val = (s_instance = new T());
				}
				return val;
			}
		}

		protected SingletonBase()
		{
			if (s_instance == null)
			{
				s_instance = this as T;
				T val = this as T;
				SingletonList.Register(this);
				return;
			}
			throw new Exception("Singleton instance already exists.");
		}

		public static bool ExistsInstance()
		{
			return s_instance != null;
		}

		public void RemoveInstance()
		{
			OnDispose();
			SingletonList.Unregister(this);
			if (s_instance == this)
			{
				s_instance = null;
			}
			this.ClearReferenceFields();
		}

		protected virtual void OnDispose()
		{
		}

		public void Dispose()
		{
			RemoveInstance();
		}
	}
}
