using App.Config;
using App.LiveBase;
using App.Options;
using UnityEngine;

namespace NotesSL
{
	/// <summary>The game's own live options (its current preset): what the live reads, saved the way the game saves them.</summary>
	public static class NSSettings
	{
		private static OptionPresetData Preset => NSGame.Player.GetOptionData().GetCurrentPreset();

		public static float Get(OptionItemType item) => Preset.GetFloat(item);

		public static int GetInt(OptionItemType item) => Preset.GetInt(item);

		public static bool GetBool(OptionItemType item) => Preset.GetBool(item);

		public static void Set(OptionItemType item, float value)
		{
			Preset.SetFloat(item, value);
			Save();
		}

		public static void Set(OptionItemType item, int value)
		{
			Preset.SetInt(item, value);
			Save();
		}

		public static void Set(OptionItemType item, bool value)
		{
			Preset.SetBool(item, value);
			Save();
		}

		public static void Save()
		{
			NSGame.Player.SaveOptionData(NSGame.Player.GetOptionData());
		}

		private const string PrefScreen = "SL_SCREEN";

		/// <summary>
		/// What can be behind the notes here. Only the plain picture for now: MV, SimpleLive2D and RichLive2D are switched off
		/// (add them here to offer them again; CRI's Windows library cannot decode the songs' movies, which are VP9).
		/// </summary>
		public static readonly LiveScreenMode[] Screens = { LiveScreenMode.LightWeight };

		/// <summary>What is behind the notes; the plain picture unless chosen otherwise (a movie or Live2D is a larger download).</summary>
		public static LiveScreenMode Screen
		{
			get
			{
				var chosen = (LiveScreenMode)PlayerPrefs.GetInt(PrefScreen, (int)LiveScreenMode.LightWeight);
				return System.Array.IndexOf(Screens, chosen) >= 0 ? chosen : LiveScreenMode.LightWeight;
			}
			set
			{
				PlayerPrefs.SetInt(PrefScreen, (int)value);
				PlayerPrefs.Save();
			}
		}
	}
}
