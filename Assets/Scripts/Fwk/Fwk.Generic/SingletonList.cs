using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Fwk.Generic
{
	public static class SingletonList
	{
		private static List<ISingleton> s_singletons = new List<ISingleton>();

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ReloadDomain()
		{
			s_singletons.Clear();
		}

		public static void Register(ISingleton singleton)
		{
			s_singletons.Add(singleton);
		}

		public static void Unregister(ISingleton singleton)
		{
			s_singletons.Remove(singleton);
		}
	}
}
