using System;
using UnityEngine;

namespace Fwk.Local
{
	internal static class LocalStorageRoot
	{
		public static string GetPath()
		{
#if !UNITY_ANDROID || UNITY_EDITOR
			return Application.persistentDataPath;
#else
			try
			{
				return GetAndroidFilesDirectory();
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
				return Application.persistentDataPath;
			}
#endif
		}

		public static string? GetLegacyPath(string path)
		{
			string persistentDataPath = Application.persistentDataPath;
			return (!string.Equals(persistentDataPath, path, StringComparison.Ordinal)) ? persistentDataPath : null;
		}

		private static string GetAndroidFilesDirectory()
		{
			using AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
			AndroidJavaObject androidJavaObject = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
			string result = default;
			Exception ex3;
			try
			{
				result = null;
				object[] args = Array.Empty<object>();
				result = null;
				AndroidJavaObject androidJavaObject2 = androidJavaObject.Call<AndroidJavaObject>("getFilesDir", args);
				Exception ex2;
				try
				{
					result = androidJavaObject2.Call<string>("getAbsolutePath", Array.Empty<object>());
				}
				catch (Exception ex)
				{
					ex2 = ex;
					result = null;
					goto IL_009a;
				}
				ex2 = null;
				IL_009a:
				((IDisposable)androidJavaObject2)?.Dispose();
				if (ex2 != null)
				{
					throw ex2;
				}
				ex3 = null;
			}
			catch (Exception ex4)
			{
				ex3 = ex4;
			}
			((IDisposable)androidJavaObject)?.Dispose();
			if (ex3 != null)
			{
				throw ex3;
			}
			return result;
		}
	}
}
