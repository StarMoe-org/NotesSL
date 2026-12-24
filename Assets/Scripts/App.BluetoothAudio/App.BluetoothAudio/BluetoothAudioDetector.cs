using System;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;

namespace App.BluetoothAudio
{
	public static class BluetoothAudioDetector
	{
		private static bool _initialized;

		private static bool _isConnected;

		private static AndroidJavaObject _plugin;

		public static event Action<bool> OnChanged;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetStatics()
		{
			_initialized = false;
			_isConnected = false;
			BluetoothAudioDetector.OnChanged = null;
		}

		public static bool IsConnected()
		{
			return CheckAndroid();
		}

		private static bool CheckAndroid()
		{
			AndroidJavaObject plugin = _plugin;
			if (plugin != null)
			{
				object[] args = Array.Empty<object>();
				try
				{
					return plugin.Call<bool>("isBluetoothAudioConnected", args);
				}
				catch (Exception ex)
				{
					Debug.LogError("[BluetoothAudio] isBluetoothAudioConnected failed: " + ex.Message);
				}
			}
			return false;
		}
	}
}
