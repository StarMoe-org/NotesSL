using System;
using UnityEngine;

namespace Fwk.Utility
{
	public static class SystemInfoUtil
	{
		[NonSerialized]
		private static string? _deviceModel;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void InitializeOnLoad()
		{
			_deviceModel = null;
		}

		public static string GetDeviceModel()
		{
#if !UNITY_ANDROID || UNITY_EDITOR
			return SystemInfo.deviceModel;
#else
			string deviceModel = _deviceModel;
			if (deviceModel == null)
			{
				try
				{
					using AndroidJavaClass androidJavaClass = new AndroidJavaClass("android.os.Build");
					string text = androidJavaClass.GetStatic<string>("MANUFACTURER");
					string text2 = androidJavaClass.GetStatic<string>("MODEL");
					string text3 = androidJavaClass.GetStatic<string>("DEVICE");
					string[] array = new string[6] { text, null, null, null, null, null };
					if ((uint)array.Length >> 1 << 1 == 0)
					{
						throw new IndexOutOfRangeException();
					}
					array[1] = " ";
					array[2] = text2;
					if ((uint)array.Length >> 2 << 2 == 0)
					{
						throw new IndexOutOfRangeException();
					}
					array[3] = " (";
					array[4] = text3;
					array[5] = ")";
					_deviceModel = string.Concat(array);
				}
				catch (Exception ex)
				{
					Debug.LogError("[JNI Error] OSからの機種名取得に失敗: " + ex.Message);
					_deviceModel = "Unknown_Android";
				}
				deviceModel = _deviceModel;
			}
			return deviceModel;
#endif
		}
	}
}
