using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using App.LiveBase;
using Newtonsoft.Json;
using ReNotes;
using UnityEngine;

namespace NotesSL
{
	/// <summary>The user's files. A kill in the middle of a write leaves the old file, or its .bak.</summary>
	internal static class NSSafeFile
	{
		public static void Write(string path, string text)
		{
			try
			{
				Directory.CreateDirectory(Path.GetDirectoryName(path));
				string tmp = path + ".tmp";
				File.WriteAllText(tmp, text);
				if (File.Exists(path)) File.Replace(tmp, path, path + ".bak");
				else File.Move(tmp, path);
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
			}
		}

		public static T Read<T>(string path) where T : class
		{
			foreach (string p in new[] { path, path + ".bak" })
			{
				if (!File.Exists(p)) continue;
				try
				{
					T value = JsonConvert.DeserializeObject<T>(File.ReadAllText(p));
					if (value != null) return value;
				}
				catch (Exception ex)
				{
					Debug.LogWarning("[NotesSL] " + Path.GetFileName(p) + " unreadable: " + ex.Message);
				}
			}
			return null;
		}
	}

	/// <summary>Best result per song and difficulty, kept on this device (user/records.json). Auto plays are not recorded.</summary>
	public static class NSRecords
	{
		public sealed class Record
		{
			public int Score;
			public int MaxCombo;
			public bool FullCombo;
			public bool AllPerfect;
			public long PlayedAt;
		}

		private static Dictionary<string, Record> records;

		private static string FilePath => Path.Combine(ReNotesPaths.User, "records.json");

		private static Dictionary<string, Record> All => records ?? (records = NSSafeFile.Read<Dictionary<string, Record>>(FilePath) ?? new Dictionary<string, Record>());

		/// <summary>A song's difficulty, here and in the statistics.</summary>
		public static string Key(long song, LiveDifficulty d) => song + ":" + d.ToString().ToLowerInvariant();

		/// <summary>Grows with every play, for what is sorted by records.</summary>
		public static int Version { get; private set; }

		public static Record Get(long song, LiveDifficulty d) => All.TryGetValue(Key(song, d), out Record r) ? r : null;

		public static long LastPlayed(long song) => NSSong.Difficulties.Max(d => Get(song, d)?.PlayedAt ?? 0L);

		/// <summary>0 not played, 1 cleared, 2 full combo, 3 all perfect.</summary>
		public static int Mark(long song, LiveDifficulty d)
		{
			Record r = Get(song, d);
			return r == null ? 0 : r.AllPerfect ? 3 : r.FullCombo ? 2 : 1;
		}

		/// <summary>Keeps the better of the stored and the new result; true when the score is a new best.</summary>
		public static bool Add(NSLaunch.Outcome o)
		{
			Record old = Get(o.Song.Id, o.Difficulty);
			All[Key(o.Song.Id, o.Difficulty)] = new Record
			{
				Score = Math.Max(old?.Score ?? 0, o.Score),
				MaxCombo = Math.Max(old?.MaxCombo ?? 0, o.MaxCombo),
				FullCombo = (old?.FullCombo ?? false) || o.FullCombo,
				AllPerfect = (old?.AllPerfect ?? false) || o.AllPerfect,
				PlayedAt = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()
			};
			Version++;
			NSSafeFile.Write(FilePath, JsonConvert.SerializeObject(All, Formatting.Indented));
			return old == null || o.Score > old.Score;
		}
	}

	/// <summary>The songs marked 收藏 (user/favorites.json).</summary>
	public static class NSFavorites
	{
		private static HashSet<long> songs;

		private static string FilePath => Path.Combine(ReNotesPaths.User, "favorites.json");

		private static HashSet<long> Songs => songs ?? (songs = NSSafeFile.Read<HashSet<long>>(FilePath) ?? new HashSet<long>());

		public static int Version { get; private set; }

		public static bool Has(long id) => Songs.Contains(id);

		public static void Toggle(long id)
		{
			if (!Songs.Remove(id)) Songs.Add(id);
			Version++;
			NSSafeFile.Write(FilePath, JsonConvert.SerializeObject(Songs));
		}
	}
}
