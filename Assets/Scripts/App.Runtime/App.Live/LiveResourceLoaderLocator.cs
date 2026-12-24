using UnityEngine;

namespace App.Live
{
	public static class LiveResourceLoaderLocator
	{
		private static LiveResourceLoader _loader;

		public static void DisposeResourceLoaderIfExists()
		{
			_loader?.Dispose();
			_loader = null;
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		public static void ClearLoader()
		{
			_loader = null;
		}
	}
}
