using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

namespace CriWare
{
	public class CriMonoBehaviourManager : MonoBehaviour
	{
		private static CriMonoBehaviourManager _instance = null;

		private static List<CriMonoBehaviour> criMonoBehaviourList = new List<CriMonoBehaviour>();

		public static CriMonoBehaviourManager instance
		{
			get
			{
				CreateInstance();
				return _instance;
			}
		}

		public static void CreateInstance()
		{
			if (_instance == null)
			{
				Common.managerObject.AddComponent<CriMonoBehaviourManager>();
			}
		}

		private static int GetIndex(CriMonoBehaviour criMonoBehaviour)
		{
			int num = 0;
			while (true)
			{
				if (num < criMonoBehaviourList.Count)
				{
					CriMonoBehaviour criMonoBehaviour2 = criMonoBehaviourList[num];
					if (criMonoBehaviour is null)
					{
						throw new NullReferenceException();
					}
					if (criMonoBehaviour2.guid == criMonoBehaviour.guid)
					{
						break;
					}
					num++;
					continue;
				}
				num = -1;
				break;
			}
			return num;
		}

		public bool Register(CriMonoBehaviour criMonoBehaviour)
		{
			List<CriMonoBehaviour> obj = criMonoBehaviourList;
			bool lockTaken = default;
			try
			{
				lockTaken = false;
				Monitor.Enter(obj, ref lockTaken);
				if ((uint)GetIndex(criMonoBehaviour) >> 31 << 31 == 0)
				{
					Debug.LogWarning("[CRIWARE] Internal: Duplicated CriMonoBehaviour GUID");
					return false;
				}
				criMonoBehaviourList.Add(criMonoBehaviour);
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

		public static bool UnRegister(CriMonoBehaviour criMonoBehaviour)
		{
			List<CriMonoBehaviour> obj = criMonoBehaviourList;
			bool lockTaken = default;
			try
			{
				lockTaken = false;
				Monitor.Enter(obj, ref lockTaken);
				int index = GetIndex(criMonoBehaviour);
				if ((uint)index >> 31 << 31 != 0)
				{
					return false;
				}
				criMonoBehaviourList.RemoveAt(index);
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

		private void Awake()
		{
			if (_instance == null)
			{
				_instance = this;
			}
			else
			{
				UnityEngine.Object.Destroy(this);
			}
		}

		private void Update()
		{
			List<CriMonoBehaviour> obj = criMonoBehaviourList;
			bool lockTaken = default;
			try
			{
				lockTaken = false;
				Monitor.Enter(obj, ref lockTaken);
				for (int num = 0; num < criMonoBehaviourList.Count; num++)
				{
					criMonoBehaviourList[num].CriInternalUpdate();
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

		private void LateUpdate()
		{
			List<CriMonoBehaviour> obj = criMonoBehaviourList;
			bool lockTaken = default;
			try
			{
				lockTaken = false;
				Monitor.Enter(obj, ref lockTaken);
				for (int num = 0; num < criMonoBehaviourList.Count; num++)
				{
					criMonoBehaviourList[num].CriInternalLateUpdate();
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
