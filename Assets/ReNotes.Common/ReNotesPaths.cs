using System;
using System.IO;
using UnityEngine;

namespace ReNotes
{
	/// <summary>
	/// Where the ReNotes apps keep files. Internal storage is under the company folder "ReNotes"
	/// (Windows: %USERPROFILE%\AppData\LocalLow\ReNotes\&lt;product&gt;, settings in HKCU\Software\ReNotes\&lt;product&gt;);
	/// files made for the user go to the system folders under the product name (Videos\NotesSL).
	/// </summary>
	public static class ReNotesPaths
	{
		private static string appData;

		/// <summary>This app's own folder (Application.persistentDataPath). First read on the main thread (done at startup).</summary>
		public static string AppData => appData ?? (appData = Application.persistentDataPath);

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void Init()
		{
			appData = null;
			_ = AppData;
		}

		/// <summary>
		/// Folder shared by all ReNotes apps on this computer (LocalLow\ReNotes\Shared): settings.json, and by default
		/// the download cache. Android and the browser keep it inside the app, apps there cannot share files.
		/// </summary>
		public static string Shared
		{
			get
			{
#if (UNITY_ANDROID || UNITY_WEBGL) && !UNITY_EDITOR
				return Path.Combine(AppData, "Shared");
#else
				return Path.Combine(Path.GetDirectoryName(AppData.TrimEnd('/', '\\')), "Shared");
#endif
			}
		}

		/// <summary>Root of the shared download cache: Shared, or the folder chosen in the settings.</summary>
		public static string Cache => ReNotesCache.Root;

		/// <summary>Asset catalogs, one file per asset version and language.</summary>
		public static string Manifest => Path.Combine(Cache, "manifest");

		/// <summary>Master data JSON (plain, as downloaded), one folder per data version.</summary>
		public static string Master => Path.Combine(Cache, "master");

		/// <summary>
		/// Downloaded bundles, one file per bundle version: the game puts its content hash at the end of the file name.
		/// </summary>
		public static string Bundles => Path.Combine(ReNotesWeb.Active ? ReNotesWeb.SessionFolder : Cache, "bundles");

		/// <summary>Bundles converted for desktop GPUs.</summary>
		public static string Patched => Path.Combine(ReNotesWeb.Active ? ReNotesWeb.SessionFolder : Cache, "patched");

		/// <summary>The user's own app data (CP: profile cards).</summary>
		public static string User => Path.Combine(AppData, "user");

		/// <summary>Camera keyframes and other replay settings.</summary>
		public static string Replays => Path.Combine(AppData, "replays");

		/// <summary>Recordings when the system Videos folder is not available.</summary>
		public static string Renders => Path.Combine(AppData, "renders");

		public static string Videos => UserFolder(Environment.SpecialFolder.MyVideos) ?? Renders;

		public static string Documents => UserFolder(Environment.SpecialFolder.MyDocuments) ?? Path.Combine(AppData, "documents");

		public static string Pictures => UserFolder(Environment.SpecialFolder.MyPictures) ?? Path.Combine(AppData, "pictures");

		/// <summary>Pictures and data made for the user, where there is no system save dialog.</summary>
		public static string Exports => Path.Combine(User, "exports");

		/// <summary>Shared folder of exported files on Android (MediaStore relative path).</summary>
		public static string AndroidDownloads => "Download/" + ReNotesApp.Product;

		/// <summary>Gallery folder of recordings on Android (MediaStore relative path).</summary>
		public static string AndroidMovies => "Movies/" + ReNotesApp.Product;

		/// <summary>Gallery folder of screenshots on Android (MediaStore relative path).</summary>
		public static string AndroidPictures => "Pictures/" + ReNotesApp.Product;

		private static string UserFolder(Environment.SpecialFolder folder)
		{
#if UNITY_STANDALONE || UNITY_EDITOR
			string root = Environment.GetFolderPath(folder);
			if (!string.IsNullOrEmpty(root)) return Path.Combine(root, ReNotesApp.Product);
#endif
			return null;
		}
	}
}
