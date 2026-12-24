using System;
using UnityEngine;

namespace ReNotes
{
	/// <summary>
	/// The ReNotes apps. This folder (ReNotes.Common) is the same on every app branch; which app is running comes
	/// from the product name in ProjectSettings (company "ReNotes", product = the app's product name).
	/// </summary>
	public static class ReNotesApp
	{
		public const string Company = "ReNotes";

		public sealed class Info
		{
			/// <summary>Short code, e.g. SL.</summary>
			public readonly string Code;

			/// <summary>Product name, e.g. NotesSL: exe, window title, folder names.</summary>
			public readonly string Product;

			/// <summary>The game's own name for the feature, e.g. SoloLive.</summary>
			public readonly string FullName;

			public readonly string AndroidId;

			/// <summary>Default port of the HTTP remote control.</summary>
			public readonly int RemotePort;

			/// <summary>The app's own colour in the interface: main buttons, selections, progress.</summary>
			public readonly Color32 Accent;

			/// <summary>What the app is, in a few words, under its name on the start screen.</summary>
			public readonly string Tagline;

			/// <summary>Published with its source, under the series' licence. Otherwise all rights are reserved and there is no public release to look for.</summary>
			public readonly bool Open;

			public Info(string code, string product, string fullName, int remotePort, uint accent, string tagline, bool open = true)
			{
				Open = open;
				Code = code;
				Product = product;
				FullName = fullName;
				RemotePort = remotePort;
				Accent = new Color32((byte)(accent >> 16), (byte)(accent >> 8), (byte)accent, 0xFF);
				Tagline = tagline;
				AndroidId = "com.metamiku.renotes." + fullName.ToLowerInvariant();
			}
		}

		public static readonly Info[] All =
		{
			new Info("SL", "NotesSL", "SoloLive", 8869, 0xFF5C8A, "演奏"),
		};

		public static Info Find(string product)
		{
			foreach (Info app in All)
			{
				if (app.Product == product) return app;
			}
			return null;
		}

		private static Info current;

		/// <summary>The running app. First read on the main thread (done at startup), cached after.</summary>
		public static Info Current => current ?? (current = Find(Application.productName)
			?? throw new InvalidOperationException($"ProjectSettings productName '{Application.productName}' is not a ReNotes app"));

		public static string Product => Current.Product;

		public static int RemotePort => Current.RemotePort;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void Init()
		{
			current = null;
			_ = Current;
		}
	}
}
