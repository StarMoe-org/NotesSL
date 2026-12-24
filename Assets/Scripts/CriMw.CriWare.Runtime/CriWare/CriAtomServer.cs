using System;
using UnityEngine;

namespace CriWare
{
	public class CriAtomServer : CriMonoBehaviour
	{
		private static CriAtomServer _instance = null;

		private static CriWareProfilerReporter profilerReporterInstance = null;

		public Action<bool> onApplicationPausePreProcess;

		public Action<bool> onApplicationPausePostProcess;

		public static bool KeepPlayingSoundOnPause = true;

		public static bool EnableBackgroundPlayback_ANDROID = false;

		public static CriAtomServer instance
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
				CriAtomServer criAtomServer = Common.managerObject.AddComponent<CriAtomServer>();
			}
			if (profilerReporterInstance == null)
			{
				profilerReporterInstance = new CriWareProfilerReporter();
			}
		}

		public static void DestroyInstance()
		{
			if (_instance != null)
			{
				UnityEngine.Object.Destroy(_instance);
			}
			if (profilerReporterInstance != null)
			{
				profilerReporterInstance = null;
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

		protected override void OnEnable()
		{
			base.OnEnable();
		}

		protected override void OnDisable()
		{
			base.OnDisable();
			if (_instance == this)
			{
				_instance = null;
			}
		}

		public override void CriInternalUpdate()
		{
			CriAtomPlugin.ExecuteQueuedCueLinkCallbacks();
			CriAtomPlugin.ExecuteQueuedEventCallbacks();
			CriAtomPlugin.ExecuteQueuedBeatSyncCallbacks();
			if (profilerReporterInstance != null)
			{
				profilerReporterInstance.UpdateMeasure();
			}
		}

		public override void CriInternalLateUpdate()
		{
		}

		private void OnApplicationPause(bool appPause)
		{
			ProcessApplicationPause(appPause);
		}

		private void ProcessApplicationPause(bool appPause)
		{
			onApplicationPausePreProcess?.Invoke(appPause);
			if (!EnableBackgroundPlayback_ANDROID)
			{
				CriAtomPlugin.Pause(appPause);
			}
			onApplicationPausePostProcess?.Invoke(appPause);
		}
	}
}
