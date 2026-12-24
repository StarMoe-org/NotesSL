using UnityEngine;

namespace App.Live
{
	public static class LiveDebugServiceLocator
	{
		private static ILiveDebugService _service;

		private static ILiveDebugConfig _config;

		private static ILiveDebugStateProvider _stateProvider;

		public static ILiveDebugService Service
		{
			get
			{
				ILiveDebugService liveDebugService = _service;
				if (liveDebugService == null)
				{
					liveDebugService = NullLiveDebugService.Instance;
				}
				return liveDebugService;
			}
		}

		public static ILiveDebugConfig Config
		{
			get
			{
				ILiveDebugConfig liveDebugConfig = _config;
				if (liveDebugConfig == null)
				{
					liveDebugConfig = NullLiveDebugConfig.Instance;
				}
				return liveDebugConfig;
			}
		}

		public static ILiveDebugStateProvider StateProvider => _stateProvider;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetStatics()
		{
			_service = null;
			_config = null;
			_stateProvider = null;
		}
	}
}
