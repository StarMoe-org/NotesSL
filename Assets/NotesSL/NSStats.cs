using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using App.LiveBase;
using App.Options;
using Newtonsoft.Json;
using ReNotes;
using UnityEngine;

namespace NotesSL
{
	/// <summary>
	/// Every finished play on this device (user/history.json), for the 统计 tab: what was played, how often, how well.
	/// Auto plays are not counted (as in NSRecords).
	/// </summary>
	public static class NSStats
	{
		public sealed class Play
		{
			public long At;
			public string Key;
			public long Song;
			public string Difficulty;
			public int Score;

			/// <summary>With the JUSTs, which only some skills give in a solo live.</summary>
			public int Perfect;
			public int Great;
			public int Good;
			public int Bad;
			public int Miss;
			public int MaxCombo;
			public int Life;

			/// <summary>Notes pressed early and late enough to be no PERFECT.</summary>
			public int Fast;
			public int Late;

			/// <summary>Deck power the score was counted with, and each member's skill and skill level, in the unit's order.</summary>
			public int Power;
			public long[] Skills;
			public int[] Levels;

			/// <summary>The live settings: note speed, judgment timing adjustment, mirrored chart.</summary>
			public float NoteSpeed;
			public float TimingAdjust;
			public bool Mirror;

			/// <summary>Where it was played: the platform (Android, Windows…) and the app version.</summary>
			public string Platform;
			public string App;

			/// <summary>Pauses by the player, and how often the app was left (NSTiming events).</summary>
			public int Pauses;
			public int Interrupts;

			/// <summary>Notes with a press offset (NSTiming), and their mean, spread, mean FAST and mean LATE offset (ms, + = early).</summary>
			public int Timed;
			public float Mean;
			public float Sd;
			public float FastMean;
			public float LateMean;

			[JsonIgnore]
			public NSTiming.Summary TimingSummary => new NSTiming.Summary { N = Timed, Mean = Mean, Sd = Sd, FastMean = FastMean, LateMean = LateMean };

			[JsonIgnore]
			public int Judged => Perfect + Great + Good + Bad + Miss;

			/// <summary>PERFECT / all judged notes, 0..1.</summary>
			[JsonIgnore]
			public float PerfectRate => Judged > 0 ? (float)Perfect / Judged : 0f;

			[JsonIgnore]
			public bool FullCombo => FcLoss == 0 && Judged > 0;

			[JsonIgnore]
			public bool AllPerfect => ApLoss == 0 && Judged > 0;

			/// <summary>Notes that were no PERFECT: how far from an ALL PERFECT.</summary>
			[JsonIgnore]
			public int ApLoss => Great + Good + Bad + Miss;

			/// <summary>Notes that broke the combo (BAD and MISS; a GOOD keeps it): how far from a FULL COMBO.</summary>
			[JsonIgnore]
			public int FcLoss => Bad + Miss;
		}

		/// <summary>One song and difficulty with its plays.</summary>
		public sealed class Entry
		{
			public string Key;
			public long Song;
			public string Difficulty;
			public List<Play> Plays = new List<Play>();

			public int Best => Plays.Max(p => p.Score);

			public bool FullCombo => Plays.Any(p => p.FullCombo);

			public bool AllPerfect => Plays.Any(p => p.AllPerfect);

			public long LastAt => Plays.Max(p => p.At);
		}

		/// <summary>Plays kept; the oldest go beyond it.</summary>
		private const int Limit = 5000;

		/// <summary>Plays whose notes are kept.</summary>
		private const int TimingLimit = 1000;

		private static List<Play> plays;

		private static List<Entry> entries;

		private static string FilePath => Path.Combine(ReNotesPaths.User, "history.json");

		/// <summary>Each play's notes (NSTiming.Data) in a file of its own, user/timing/{At}.json, for the newest plays.</summary>
		private static string TimingDir => Path.Combine(ReNotesPaths.User, "timing");

		private static readonly Dictionary<long, NSTiming.Data> timingCache = new Dictionary<long, NSTiming.Data>();

		/// <summary>The notes of a play, or null when they were not kept.</summary>
		public static NSTiming.Data Timing(Play p)
		{
			if (p == null) return null;
			if (timingCache.TryGetValue(p.At, out NSTiming.Data d)) return d;
			d = NSSafeFile.Read<NSTiming.Data>(Path.Combine(TimingDir, p.At + ".json"));
			if (timingCache.Count > 60) timingCache.Clear();
			timingCache[p.At] = d;
			return d;
		}

		/// <summary>All plays, oldest first.</summary>
		public static List<Play> All => plays ?? (plays = NSSafeFile.Read<List<Play>>(FilePath) ?? new List<Play>());

		/// <summary>The plays by song and difficulty, the last played first.</summary>
		public static List<Entry> Entries => entries ?? (entries = All.GroupBy(p => p.Key).Select(g => new Entry
		{
			Key = g.Key, Song = g.First().Song, Difficulty = g.First().Difficulty, Plays = g.ToList()
		}).OrderByDescending(e => e.LastAt).ToList());

		public static Entry Find(string key) => key == null ? null : Entries.FirstOrDefault(e => e.Key == key);

		public static Entry Find(NSSong song, LiveDifficulty d) => song == null ? null : Find(NSRecords.Key(song.Id, d));

		/// <summary>Adds a finished play and its notes.</summary>
		public static Play Add(NSLaunch.Outcome o)
		{
			var play = new Play
			{
				At = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(), Key = NSRecords.Key(o.Song.Id, o.Difficulty), Song = o.Song.Id, Difficulty = o.Difficulty.ToString().ToLowerInvariant(),
				Score = o.Score, Perfect = o.Perfect + o.Just, Great = o.Great, Good = o.Good, Bad = o.Bad, Miss = o.Miss, MaxCombo = o.MaxCombo, Life = o.Life, Fast = o.Fast, Late = o.Late,
				Power = o.Power, Skills = Enumerable.Range(0, NSDeck.Members).Select(i => NSDeck.SkillOf(o.Song, i)).ToArray(), Levels = Enumerable.Range(0, NSDeck.Members).Select(i => NSDeck.LevelOf(o.Song, i)).ToArray(),
				NoteSpeed = NSSettings.Get(OptionItemType.NoteSpeed), TimingAdjust = NSSettings.Get(OptionItemType.NoteTiming), Mirror = NSSettings.GetBool(OptionItemType.MirrorChart),
				Platform = Application.platform.ToString(), App = Application.version
			};
			NSTiming.Data timing = o.Notes;
			if (timing != null)
			{
				play.Pauses = timing.E.Count(e => e[1] == NSTiming.Pause);
				play.Interrupts = timing.E.Count - play.Pauses;
				NSTiming.Summary sum = NSTiming.Summarize(timing.O);
				play.Timed = sum.N;
				play.Mean = sum.Mean;
				play.Sd = sum.Sd;
				play.FastMean = sum.FastMean;
				play.LateMean = sum.LateMean;
			}
			All.Add(play);
			if (All.Count > Limit) All.RemoveRange(0, All.Count - Limit);
			entries = null;
			// The note file first: a play listed in the history always has its notes.
			if (timing != null)
			{
				NSSafeFile.Write(Path.Combine(TimingDir, play.At + ".json"), JsonConvert.SerializeObject(timing));
				timingCache[play.At] = timing;
				PruneTiming();
			}
			NSSafeFile.Write(FilePath, JsonConvert.SerializeObject(All));
			return play;
		}

		/// <summary>Deletes the note files of plays older than the newest <see cref="TimingLimit"/>.</summary>
		private static void PruneTiming()
		{
			if (All.Count <= TimingLimit) return;
			try
			{
				var keep = new HashSet<string>(All.Skip(All.Count - TimingLimit).Select(p => p.At + ".json"));
				foreach (string f in Directory.GetFiles(TimingDir, "*.json"))
				{
					if (!keep.Contains(Path.GetFileName(f))) File.Delete(f);
				}
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
			}
		}
	}
}
