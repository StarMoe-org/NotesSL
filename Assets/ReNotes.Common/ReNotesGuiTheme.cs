using System;
using System.Runtime.InteropServices;
using UnityEngine;

namespace ReNotes
{
	/// <summary>
	/// 界面颜色 (settings page, 显示): 浅色, 深色 (the 深紫灰 page palette) or 跟随系统 (deep while the system is in dark
	/// mode). One value for all ReNotes apps on a computer (Shared/settings.json), the app's own as a fallback. Applies
	/// from the next frame, to the pages and to what the player draws on them (drawers, menus); the play bar and what
	/// floats on the stage are slate either way.
	/// </summary>
	public static partial class ReNotesGui
	{
		/// <summary>The choices offered on the settings page.</summary>
		public static readonly string[] ThemeNames = { "浅色", "深色", "跟随系统" };
		public const int ThemeLight = 0, ThemeDark = 1, ThemeSystem = 2;
		private const string ThemePref = "RENOTES_UI_THEME";
		private static int themeIndex = -1;

		/// <summary>Index into <see cref="ThemeNames"/>; applies from the next frame.</summary>
		public static int ThemeIndex
		{
			get
			{
				if (themeIndex < 0)
				{
					int saved = ReNotesShared.Int(ReNotesShared.UiTheme, PlayerPrefs.GetInt(ThemePref, ThemeLight));
					themeIndex = Mathf.Clamp(saved, 0, ThemeNames.Length - 1);
				}
				return themeIndex;
			}
			set
			{
				themeIndex = Mathf.Clamp(value, 0, ThemeNames.Length - 1);
				PlayerPrefs.SetInt(ThemePref, themeIndex);
				PlayerPrefs.Save();
				ReNotesShared.Put(ReNotesShared.UiTheme, themeIndex);
				systemDarkAt = -10f;
			}
		}

		/// <summary>RENOTES_UI_THEME=light|dark|system in the environment wins over the setting (screenshots, tests).</summary>
		private static int ForcedTheme()
		{
			string forced = Environment.GetEnvironmentVariable("RENOTES_UI_THEME");
			if (string.IsNullOrEmpty(forced)) return -1;
			forced = forced.Trim().ToLowerInvariant();
			return forced == "light" ? ThemeLight : forced == "dark" ? ThemeDark : forced == "system" ? ThemeSystem : -1;
		}

		private static int forcedTheme = -2;

		private static bool ThemeIsNight()
		{
			if (forcedTheme == -2) forcedTheme = ForcedTheme();
			int theme = forcedTheme >= 0 ? forcedTheme : ThemeIndex;
			return theme == ThemeDark || (theme == ThemeSystem && SystemDark());
		}

		private static bool systemDark;
		private static float systemDarkAt = -10f;
		private static bool systemDarkFailed, systemDarkLogged;

		/// <summary>The system is in dark mode: asked again every 2 seconds while 跟随系统 is chosen. False where it cannot be told.</summary>
		public static bool SystemDark()
		{
			if (Time.unscaledTime - systemDarkAt < 2f && systemDarkAt >= 0f) return systemDark;
			systemDarkAt = Time.unscaledTime;
			try
			{
				bool dark = AskSystemDark();
				// Once, and at every change: what 跟随系统 read (a test can tell "light" from "could not tell").
				if (!systemDarkLogged || dark != systemDark) Debug.Log("[ReNotesGui] system dark mode: " + (dark ? "on" : "off"));
				systemDarkLogged = true;
				systemDark = dark;
			}
			catch (Exception ex)
			{
				systemDark = false;
				if (!systemDarkFailed) Debug.LogWarning("[ReNotesGui] system dark mode: " + ex.Message);
				systemDarkFailed = true;
			}
			return systemDark;
		}

		private static bool AskSystemDark()
		{
#if UNITY_ANDROID && !UNITY_EDITOR
			// Configuration.uiMode & UI_MODE_NIGHT_MASK == UI_MODE_NIGHT_YES. The activity handles uiMode changes itself
			// (Unity's manifest), so its resources follow the system while the app runs.
			using (var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
			using (var activity = player.GetStatic<AndroidJavaObject>("currentActivity"))
			using (var resources = activity.Call<AndroidJavaObject>("getResources"))
			using (var configuration = resources.Call<AndroidJavaObject>("getConfiguration"))
			{
				return (configuration.Get<int>("uiMode") & 0x30) == 0x20;
			}
#elif UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
			// Settings → Personalization → Colors → "Choose your app mode": AppsUseLightTheme is 0 for dark. HKEY_CURRENT_USER
			// is (HKEY)(LONG)0x80000001, sign-extended on 64-bit.
			uint size = 4;
			int status = RegGetValueW(new IntPtr(unchecked((int)0x80000001)), @"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize",
				"AppsUseLightTheme", 0x10 /* RRF_RT_REG_DWORD */, out _, out uint light, ref size);
			if (status != 0) throw new Exception("RegGetValue AppsUseLightTheme: " + status);
			return light == 0;
#else
			return false;
#endif
		}

#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
		[DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
		private static extern int RegGetValueW(IntPtr key, string subKey, string value, uint flags, out uint type, out uint data, ref uint size);
#endif
	}
}
