using System;
using System.IO;
using System.Runtime.InteropServices;
using UnityEngine;

namespace ReNotes
{
	/// <summary>
	/// The system's save file dialog (Windows: comdlg32). Elsewhere Supported is false. The dialog is modal: the game waits
	/// until it closes.
	/// </summary>
	public static class ReNotesFileDialog
	{
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
		private struct OpenFileName
		{
			public int lStructSize;
			public IntPtr hwndOwner;
			public IntPtr hInstance;
			public string lpstrFilter;
			public string lpstrCustomFilter;
			public int nMaxCustFilter;
			public int nFilterIndex;
			public IntPtr lpstrFile;
			public int nMaxFile;
			public string lpstrFileTitle;
			public int nMaxFileTitle;
			public string lpstrInitialDir;
			public string lpstrTitle;
			public int Flags;
			public short nFileOffset;
			public short nFileExtension;
			public string lpstrDefExt;
			public IntPtr lCustData;
			public IntPtr lpfnHook;
			public string lpTemplateName;
			public IntPtr pvReserved;
			public int dwReserved;
			public int FlagsEx;
		}

		[DllImport("comdlg32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		private static extern bool GetSaveFileNameW(ref OpenFileName ofn);

		[DllImport("user32.dll")]
		private static extern IntPtr GetActiveWindow();

		private const int OFN_OVERWRITEPROMPT = 0x2, OFN_NOCHANGEDIR = 0x8, OFN_PATHMUSTEXIST = 0x800, OFN_EXPLORER = 0x80000;

		public static bool Supported => true;

		private static string Show(string title, string filter, string initialDir, string fileName, string defExt)
		{
			const int max = 4096;
			IntPtr buffer = Marshal.AllocHGlobal(max * 2);
			try
			{
				char[] init = new char[max];
				(fileName ?? string.Empty).CopyTo(0, init, 0, Math.Min((fileName ?? string.Empty).Length, max - 1));
				Marshal.Copy(init, 0, buffer, max);
				var ofn = new OpenFileName
				{
					lStructSize = Marshal.SizeOf(typeof(OpenFileName)),
					hwndOwner = GetActiveWindow(),
					lpstrFilter = filter.Replace('|', '\0') + "\0",
					lpstrFile = buffer,
					nMaxFile = max,
					lpstrInitialDir = initialDir,
					lpstrTitle = title,
					lpstrDefExt = defExt,
					Flags = OFN_EXPLORER | OFN_NOCHANGEDIR | OFN_PATHMUSTEXIST | OFN_OVERWRITEPROMPT
				};
				return GetSaveFileNameW(ref ofn) ? Marshal.PtrToStringUni(buffer) : null;
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
				return null;
			}
			finally
			{
				Marshal.FreeHGlobal(buffer);
			}
		}
#else
		public static bool Supported => false;

		private static string Show(string title, string filter, string initialDir, string fileName, string defExt) => null;
#endif

		/// <summary>Where to save a picture (PNG), or null when cancelled.</summary>
		public static string SavePng(string fileName, string title) =>
			Show(title, "PNG 图片（*.png）|*.png|", Environment.GetFolderPath(Environment.SpecialFolder.MyPictures), fileName, "png");

		/// <summary>Where to save data (JSON), or null when cancelled.</summary>
		public static string SaveJson(string fileName, string title) =>
			Show(title, "JSON（*.json）|*.json|", Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), fileName, "json");

		/// <summary>Opens a folder in the system's file manager.</summary>
		public static void OpenFolder(string path)
		{
			Directory.CreateDirectory(path);
			Application.OpenURL("file:///" + path.Replace('\\', '/'));
		}
	}
}
