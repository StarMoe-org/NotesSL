using System.IO;
using UnityEngine;

namespace ReNotes
{
	/// <summary>
	/// Files made for the user on Android (Plugins/Android/ReNotesAndroidFiles.java): from Android 10 they go to the shared
	/// Pictures or Download folder, on Android 9 and older they stay in the app's folder. Elsewhere <see cref="Active"/> is false.
	/// </summary>
	public static class ReNotesAndroidFiles
	{
#if UNITY_ANDROID && !UNITY_EDITOR
		private static AndroidJavaClass java;
		private static int sdk;

		public static bool Active => true;

		/// <summary>Files can go to the shared folders (Android 10+).</summary>
		public static bool Shared
		{
			get
			{
				if (sdk == 0)
				{
					using (var version = new AndroidJavaClass("android.os.Build$VERSION")) sdk = version.GetStatic<int>("SDK_INT");
				}
				return sdk >= 29;
			}
		}

		private static AndroidJavaClass Java => java ?? (java = new AndroidJavaClass("com.renotes.common.ReNotesAndroidFiles"));

		private static AndroidJavaObject Activity()
		{
			using (var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer")) return player.GetStatic<AndroidJavaObject>("currentActivity");
		}

		/// <summary>Moves a file written in the app's folder into a shared folder; returns where it is now.</summary>
		public static string Publish(string path, string folder, string mime)
		{
			string shown;
			using (AndroidJavaObject activity = Activity()) shown = Java.CallStatic<string>("publish", activity, path, folder, mime);
			if (shown == null) return path;
			File.Delete(path);
			return shown;
		}

		/// <summary>Like <see cref="Publish"/>, then opens the system share sheet with the published file.</summary>
		public static string Share(string path, string folder, string mime, string title)
		{
			string shown;
			using (AndroidJavaObject activity = Activity()) shown = Java.CallStatic<string>("share", activity, path, folder, mime, title);
			if (shown == null) return path;
			File.Delete(path);
			return shown;
		}
#else
		public static bool Active => false;

		public static bool Shared => false;

		public static string Publish(string path, string folder, string mime) => path;

		public static string Share(string path, string folder, string mime, string title) => path;
#endif
	}
}
