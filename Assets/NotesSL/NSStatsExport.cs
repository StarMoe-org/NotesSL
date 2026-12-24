using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json.Linq;

namespace NotesSL
{
	/// <summary>
	/// The 统计 data as JSON, for the export button and the remote control's stats tool (so another program or an AI can
	/// analyse it): each play with its result, and the notes with how early or late each was pressed.
	/// </summary>
	public static class NSStatsExport
	{
		private static readonly string[] Results = { "miss", "bad", "good", "great", "perfect" };

		private static readonly string[] Kinds = { "tap", "flick", "slide_start", "slide_end", "trace" };

		public const string About = "offset_ms：正 = 按早了（FAST），负 = 按晚了（LATE）；null = 没有按下的时间（MISS、滑过的音符、长条结尾）。time_ms：音符在谱面里的时间。"
			+ "kind：tap 点按、flick 滑键、slide_start 长条开头、slide_end 长条结尾、trace 滑过。长条中间的连击和中继点不记录。lane_start/lane_end：音符占的轨道。"
			+ "ap_loss：不是 PERFECT 的音符数；fc_loss：断连的音符数（BAD 和 MISS）。fast/late：没有 PERFECT 的音符里按早和按晚的个数。"
			+ "events：演奏中的暂停（pause）和切出 App（left_app），time_ms 是歌曲时间。";

		public static string Title(long song) => NSBootDashboard.Instance?.SongOf(song)?.Title ?? "#" + song;

		public static JObject Play(NSStats.Play p, bool withNotes)
		{
			var o = new JObject
			{
				["id"] = p.At,
				["played_at"] = DateTimeOffset.FromUnixTimeMilliseconds(p.At).ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss zzz"),
				["key"] = p.Key, ["song_id"] = p.Song, ["title"] = Title(p.Song), ["difficulty"] = p.Difficulty,
				["score"] = p.Score, ["perfect"] = p.Perfect, ["great"] = p.Great, ["good"] = p.Good, ["bad"] = p.Bad, ["miss"] = p.Miss,
				["max_combo"] = p.MaxCombo, ["life"] = p.Life, ["fast"] = p.Fast, ["late"] = p.Late, ["perfect_rate"] = Math.Round(p.PerfectRate, 4),
				["full_combo"] = p.FullCombo, ["all_perfect"] = p.AllPerfect, ["ap_loss"] = p.ApLoss, ["fc_loss"] = p.FcLoss,
				["deck"] = new JObject { ["power"] = p.Power, ["skills"] = p.Skills != null ? new JArray(p.Skills) : null, ["levels"] = p.Levels != null ? new JArray(p.Levels) : null },
				["settings"] = new JObject { ["note_speed"] = Math.Round(p.NoteSpeed, 2), ["timing_adjust"] = Math.Round(p.TimingAdjust, 2), ["mirror"] = p.Mirror },
				["platform"] = p.Platform, ["app"] = p.App, ["pauses"] = p.Pauses, ["interrupts"] = p.Interrupts
			};
			if (p.Timed > 0)
			{
				o["timing"] = new JObject
				{
					["notes"] = p.Timed, ["mean_ms"] = Math.Round(p.Mean, 2), ["sd_ms"] = Math.Round(p.Sd, 2),
					["ci95_ms"] = Math.Round(p.TimingSummary.Ci95, 2), ["fast_mean_ms"] = Math.Round(p.FastMean, 2), ["late_mean_ms"] = Math.Round(p.LateMean, 2)
				};
			}
			NSTiming.Data d = withNotes ? NSStats.Timing(p) : null;
			if (d == null) return o;
			o["notes"] = new JObject
			{
				["time_ms"] = new JArray(d.T),
				["offset_ms"] = new JArray(d.O.Select(x => x == NSTiming.None ? null : (int?)x)),
				["result"] = new JArray(d.R.Select(r => r < Results.Length ? Results[r] : r.ToString())),
				["kind"] = new JArray(d.K.Select(k => k < Kinds.Length ? Kinds[k] : k.ToString())),
				["lane_start"] = new JArray(d.Ls.Select(x => (int)x)),
				["lane_end"] = new JArray(d.Le.Select(x => (int)x))
			};
			if (d.E.Count > 0) o["events"] = new JArray(d.E.Select(x => new JObject { ["time_ms"] = x[0], ["kind"] = x[1] == NSTiming.Pause ? "pause" : "left_app" }));
			return o;
		}

		/// <summary>The plays of an entry (key), or all of them; with their notes when asked.</summary>
		public static JObject Export(string key, bool withNotes, int limit = 0)
		{
			List<NSStats.Play> plays = key == null ? NSStats.All : NSStats.Find(key)?.Plays ?? new List<NSStats.Play>();
			if (limit > 0) plays = plays.Skip(Math.Max(0, plays.Count - limit)).ToList();
			return new JObject
			{
				["app"] = "NotesSL", ["exported_at"] = DateTimeOffset.Now.ToString("yyyy-MM-dd HH:mm:ss zzz"),
				["scope"] = key ?? "全部", ["about"] = About, ["plays"] = new JArray(plays.Select(p => Play(p, withNotes)))
			};
		}

		/// <summary>Every song and difficulty with its play count and figures (the 统计 list).</summary>
		public static JArray Entries()
		{
			return new JArray(NSStats.Entries.Select(e => new JObject
			{
				["key"] = e.Key, ["song_id"] = e.Song, ["title"] = Title(e.Song), ["difficulty"] = e.Difficulty,
				["plays"] = e.Plays.Count, ["best"] = e.Best, ["full_combo"] = e.FullCombo, ["all_perfect"] = e.AllPerfect,
				["perfect_rate"] = Math.Round(e.Plays.Average(p => p.PerfectRate), 4),
				["last_played"] = DateTimeOffset.FromUnixTimeMilliseconds(e.LastAt).ToLocalTime().ToString("yyyy-MM-dd HH:mm")
			}));
		}

		/// <summary>Writes the export to a file; returns the path or throws.</summary>
		public static void Write(string path, string key)
		{
			Directory.CreateDirectory(Path.GetDirectoryName(path));
			File.WriteAllText(path, Export(key, true).ToString(Newtonsoft.Json.Formatting.Indented));
		}
	}
}
