using System;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;

namespace App.AudioInterruption
{
	public static class AudioSessionInterruptionDetector
	{
		private static bool _initialized;

		public static bool IsInterrupting { get; private set; }

		public static event Action<bool> OnInterruption;

		public static void Init()
		{
			if (!_initialized)
			{
				_initialized = true;
				GameObject gameObject = new GameObject("AudioSessionInterruptionProxy");
				UnityEngine.Object.DontDestroyOnLoad(gameObject);
				gameObject.AddComponent<AudioSessionInterruptionProxy>();
			}
		}

		internal static void NotifyApplicationResumed()
		{
			if (IsInterrupting)
			{
				Action<bool> onInterruption = AudioSessionInterruptionDetector.OnInterruption;
				IsInterrupting = false;
				onInterruption?.Invoke(obj: false);
			}
		}
	}
}
