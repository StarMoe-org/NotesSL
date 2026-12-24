using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

namespace CriWare
{
	public static class CriDisposableObjectManager
	{
		public enum ModuleType
		{
			Atom,
			AtomMic,
			Fs,
			FsWeb,
			Mana,
			Lips,
			Vip,
			Rtc
		}

		public struct ObjectRef
		{
			public Guid guid;

			public ModuleType type;

			public CriDisposable disposable;

			public ObjectRef(Guid _guid, CriDisposable _disposable, ModuleType _type)
			{
				guid = _guid;
				type = _type;
				disposable = _disposable;
			}
		}

		private static List<ObjectRef> refList = new List<ObjectRef>();

		private static int SearchForDisposable(CriDisposable disposable)
		{
			List<ObjectRef> obj = refList;
			bool lockTaken = default;
			try
			{
				lockTaken = false;
				Monitor.Enter(obj, ref lockTaken);
				int num = refList.Count;
				while (true)
				{
					if (num + -1 < 0)
					{
						return -1;
					}
					ObjectRef objectRef = refList[num + -1];
					Guid guid = disposable.guid;
					if (objectRef.guid == guid)
					{
						break;
					}
					num += -1;
				}
				return num + -1;
			}
			finally
			{
				if (lockTaken)
				{
					Monitor.Exit(obj);
				}
			}
		}

		public static void Register(CriDisposable disposable, ModuleType type)
		{
			if ((uint)SearchForDisposable(disposable) >> 31 << 31 == 0)
			{
				Debug.LogWarning("[CRIWARE] Internal: Duplicated object GUID");
				return;
			}
			List<ObjectRef> obj = refList;
			bool lockTaken = default;
			try
			{
				lockTaken = false;
				Monitor.Enter(obj, ref lockTaken);
				Guid guid = disposable.guid;
				List<ObjectRef> list = refList;
				ObjectRef objectRef = default;
				list.Add(new ObjectRef(guid, disposable, type));
			}
			finally
			{
				if (lockTaken)
				{
					Monitor.Exit(obj);
				}
			}
		}

		public static bool Unregister(CriDisposable disposable)
		{
			List<ObjectRef> obj = refList;
			bool lockTaken = default;
			try
			{
				lockTaken = false;
				Monitor.Enter(obj, ref lockTaken);
				int num = SearchForDisposable(disposable);
				if ((uint)num >> 31 << 31 != 0)
				{
					return false;
				}
				refList.RemoveAt(num);
				return true;
			}
			finally
			{
				if (lockTaken)
				{
					Monitor.Exit(obj);
				}
			}
		}

		public static void CallOnModuleFinalization(ModuleType type)
		{
			DisposeAll(type);
		}

		private static int GetNextWithType(ModuleType type)
		{
			int num = refList.Count;
			while (num + -1 >= 0)
			{
				if (refList[num + -1].type != type)
				{
					num += -1;
					continue;
				}
				return num + -1;
			}
			return -1;
		}

		public static void DisposeAll(ModuleType type)
		{
			List<ObjectRef> obj = refList;
			bool lockTaken = default;
			try
			{
				lockTaken = false;
				Monitor.Enter(obj, ref lockTaken);
				while (true)
				{
					int nextWithType = GetNextWithType(type);
					if ((uint)nextWithType >> 31 << 31 != 0)
					{
						break;
					}
					ObjectRef objectRef = refList[nextWithType];
					if (objectRef.disposable != null)
					{
						objectRef.disposable.Dispose();
						continue;
					}
					Debug.LogWarning("[CRIWARE] Internal: Object disposal(Type:" + refList[nextWithType].type.ToString() + ") not handled by CriDisposableObjectManager; memory leak may have occured.");
					refList.RemoveAt(nextWithType);
				}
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
