using System;
using System.Linq;
using App.LiveBase;
using App.Options;
using ReNotes;
using UnityEngine;
using G = ReNotes.ReNotesGui;

namespace NotesSL
{
	/// <summary>The picked song: its header, difficulties, the last result, the options changed most, and the play buttons.</summary>
	public sealed partial class NSBootDashboard
	{
		private Vector2 detailScroll;
		/// <summary>Scroll to the result of the live that just ended when it is drawn next.</summary>
		private bool showLast;
		private float detailHeight;

		private void DrawDetail(Rect rect)
		{
			G.Panel(rect);
			NSSong song = current;
			if (song == null)
			{
				Message(rect, ready ? "选择左边的歌曲" : "同步完成后在这里选难度", 14);
				if (launcher.Busy) launcher.DrawBusy(new Rect(rect.x + 24f, rect.yMax - 116f, rect.width - 48f, 92f));
				return;
			}
			bool compact = launcher.Compact || rect.height < 500f;
			float pad = compact ? 14f : 32f;
			float heroHeight = compact ? 72f : 132f;
			DrawHero(new Rect(rect.x, rect.y, rect.width, heroHeight), song, compact, pad);

			float barHeight = compact ? 68f : 100f;
			Rect bar = new Rect(rect.x + pad, rect.yMax - barHeight, rect.width - pad * 2f, barHeight);
			G.RoundCorners(new Rect(rect.x, bar.y, rect.width, barHeight), new Vector4(0f, 0f, 20f, 20f), G.FootColor);
			G.Fill(new Rect(rect.x, bar.y, rect.width, 1.5f), G.Hairline);
			Rect actions = compact ? new Rect(bar.x, bar.y + 10f, bar.width, 48f) : new Rect(bar.x, bar.y + 10f, bar.width, 80f);
			if (!launcher.DrawBusy(actions)) DrawPlay(actions, song, compact);

			bool was = GUI.enabled;
			GUI.enabled = was && ready && !launcher.Busy;
			float top = rect.y + heroHeight + 1f;
			Rect view = new Rect(rect.x + pad, top, rect.xMax - rect.x - pad - 8f, bar.y - top);
			float width = Mathf.Min(G.BeginScroll(20, view, ref detailScroll, detailHeight), rect.width - pad * 2f);
			float topPad = compact ? 12f : 22f;
			if (width >= 640f)
			{
				float leftWidth = Mathf.Round((width - 28f) * 0.5f);
				float a = DrawChart(new G.Column(0f, topPad, leftWidth), song);
				var side = new G.Column(leftWidth + 28f, topPad, width - leftWidth - 28f);
				DrawSide(ref side, song);
				detailHeight = Mathf.Max(a, side.Y) + 16f;
			}
			else
			{
				var rest = new G.Column(0f, DrawChart(new G.Column(0f, topPad, width), song) + 16f, width);
				DrawSide(ref rest, song);
				detailHeight = rest.Y + 16f;
			}
			G.EndScroll();
			GUI.enabled = was;
		}

		private void DrawSide(ref G.Column col, NSSong song)
		{
			if (!ready) return;
			DrawQuickSettings(ref col);
			DrawDeckSummary(ref col, song);
		}

		private void DrawHero(Rect hero, NSSong song, bool compact, float pad)
		{
			G.HeaderBand(hero, 20f);
			float size = compact ? 52f : 96f, frame = compact ? 2f : 3f, radius = compact ? 9f : 14f;
			Rect jacket = new Rect(hero.x + pad, hero.center.y - size / 2f, size, size);
			G.Round(new Rect(jacket.x - frame, jacket.y - frame, size + frame * 2f, size + frame * 2f), radius + frame, G.FrameColor);
			DrawJacket(jacket, song, true, radius);
			float left = jacket.xMax + (compact ? 12f : 22f), width = hero.xMax - pad - left;
			using (G.Slate())
			{
				string number = "No. " + song.Id;
				float tag = G.TagWidth(number, 12), buttonHeight = compact ? 30f : 34f, y = hero.y + (compact ? 8f : 22f);
				bool fav = NSFavorites.Has(song.Id);
				float favWidth = Mathf.Max(92f, G.ButtonWidth("已收藏", ReNotesIcon.StarFilled, 13, buttonHeight, null, ReNotesIcon.None, null, true));
				if (G.Button(new Rect(hero.xMax - pad - favWidth, y, favWidth, buttonHeight), fav ? "已收藏" : "收藏", fav ? ReNotesIcon.StarFilled : ReNotesIcon.Star, fav ? G.Look.Tinted : G.Look.Accent, false, null, null, 13))
				{
					NSFavorites.Toggle(song.Id);
				}
				bool heard = NSPreview.On;
				float buttons = hero.xMax - pad - favWidth - 8f - buttonHeight;
				if (G.Button(new Rect(buttons, y, buttonHeight, buttonHeight), null, ReNotesIcon.Music, heard ? G.Look.Tinted : G.Look.Line, false, heard ? "试听：开（点一下关闭）" : "试听：关（点一下打开）")) NSPreview.On = !heard;
				G.Tag(new Rect(left, y + (buttonHeight - 22f) / 2f, tag, 22f), number, Color.white, G.Colors.Button, 12);
				float bandLeft = left + tag + 10f, bandWidth = buttons - 10f - bandLeft;
				if (bandWidth > 40f) G.Line(new Rect(bandLeft, y, bandWidth, buttonHeight), song.Band, 13, G.TextDim, true);
				float titleSize = compact ? 19f : 28f;
				Rect title = new Rect(left, hero.y + (compact ? 38f : 54f), width, compact ? 30f : 42f);
				float titleWidth = G.Measure(song.Title, (int)titleSize, true, ReNotesFont.Game);
				G.Line(title, song.Title, (int)titleSize, G.TextColor, true, TextAnchor.MiddleLeft, ReNotesFont.Game);
				if (song.Other != null && width - titleWidth > 120f) G.Line(new Rect(left + titleWidth + 14f, title.y + 3f, width - titleWidth - 14f, title.height), song.Other, compact ? 13 : 15, G.TextDim, false, TextAnchor.MiddleLeft, ReNotesFont.Game);
				if (!compact) G.Line(new Rect(left, hero.y + 97f, width, 22f), song.Credits, 13, G.TextDim);
			}
		}

		private float DrawChart(G.Column col, NSSong song)
		{
			Heading(col.Take(24f, 10f), "难度", null);
			LiveDifficulty[] have = NSSong.Difficulties.Where(song.Has).ToArray();
			const float gap = 6f, height = 58f;
			Rect cells = col.Take(height, 10f);
			float cell = (col.W - gap * (have.Length - 1)) / Mathf.Max(1, have.Length);
			for (int i = 0; i < have.Length; i++)
			{
				LiveDifficulty d = have[i];
				bool on = d == difficulty;
				Rect r = new Rect(cells.x + i * (cell + gap), cells.y, cell, height);
				if (G.Click(r, 0x5100 + (int)d, out bool hover, out bool down) && !on)
				{
					difficulty = d;
					SavePicks();
				}
				if (Event.current.type != EventType.Repaint) continue;
				Color deep = Legible(NSSong.ColorOf(d), 3f);
				if (on)
				{
					G.Round(r, 14f, deep);
				}
				else
				{
					G.Round(r, 14f, hover && !down ? G.Raised : G.PanelColor);
					G.RoundOutline(r, 14f, 2f, deep);
				}
				Color ink = on ? Color.white : Legible(NSSong.ColorOf(d), 4.5f);
				G.Text(new Rect(r.x, r.y + 6f, r.width, 20f), NSSong.Label(d), 11, ink, true, TextAnchor.MiddleCenter);
				G.Text(new Rect(r.x, r.y + 24f, r.width, 28f), song.Level(d).ToString(), 20, on ? Color.white : G.TextColor, true, TextAnchor.MiddleCenter, false, ReNotesFont.Display);
				int mark = NSRecords.Mark(song.Id, d);
				if (mark == 0 || r.width < 64f) continue;
				Rect badge = new Rect(r.xMax - 25f, r.yMax - 18f, 22f, 14f);
				if (mark == 1) ReNotesIcons.Draw(badge, ReNotesIcon.Check, ink, 12f);
				else G.Text(badge, mark == 3 ? "AP" : "FC", 10, ink, true, TextAnchor.MiddleCenter, false, ReNotesFont.Mono);
			}
			NSRecords.Record best = NSRecords.Get(song.Id, difficulty);
			string bestLine = best == null ? "还没有成绩" : $"{Dotted(song.Rank(best.Score))}最高 {best.Score:N0} · 最大连击 {best.MaxCombo}" + (best.AllPerfect ? " · ALL PERFECT" : best.FullCombo ? " · FULL COMBO" : string.Empty);
			int notes = song.Notes(difficulty);
			G.Line(col.Take(20f, 16f), (notes > 0 ? $"物量 {notes} · " : string.Empty) + bestLine, 12, G.TextDim);
			// The live that just ended when it was this song and difficulty, else this difficulty's newest play from the statistics.
			NSStats.Entry entry = NSStats.Find(song, difficulty);
			if (last != null && last.Song.Id == song.Id && last.Difficulty == difficulty) DrawLast(ref col);
			else if (entry != null) DrawRecent(ref col, song, entry.Plays[entry.Plays.Count - 1]);
			if (entry != null) DrawEntrySummary(ref col, entry);
			return col.Y;
		}

		private static string Dotted(string text) => string.IsNullOrEmpty(text) ? string.Empty : text + " · ";

		/// <summary>The result of the live that just ended.</summary>
		private void DrawLast(ref G.Column col)
		{
			NSLaunch.Outcome o = last;
			string combo = $"最大连击 {o.MaxCombo}  体力 {o.Life}", timing = lastPlay == null ? null : TimingText(lastPlay);
			bool twoLines = timing != null && !FitsLine(combo + "  " + timing, col.W - 32f);
			Rect box = col.Take(!o.Finished ? 64f : twoLines ? 162f : 142f, 18f);
			if (showLast && Event.current.type == EventType.Repaint)
			{
				// Back from the live: on a phone it would be below the edge.
				showLast = false;
				if (launcher.Compact) detailScroll.y = box.y - 8f;
			}
			G.Round(box, 14f, G.Raised);
			G.RoundOutline(box, 14f, 2f, G.AccentLight);
			Rect Line(float y, float h) => new Rect(box.x + 16f, box.y + y, box.width - 32f, h);
			G.Line(Line(10f, 20f), $"上一局 · {NSSong.Label(o.Difficulty)} {o.Song.Level(o.Difficulty)}" + (o.Auto ? " · 自动演奏（不计成绩）" : lastIsBest ? " · 新纪录" : string.Empty), 12, G.TextDim);
			if (!o.Finished)
			{
				G.Line(Line(32f, 24f), "没有完成（中途退出）", 15, G.TextColor, true);
				return;
			}
			string score = o.Score.ToString("N0");
			G.Text(new Rect(box.x + 16f, box.y + 30f, box.width * 0.6f, 34f), score, 26, G.TextColor, true, TextAnchor.MiddleLeft, false, ReNotesFont.Display);
			float after = ScoreRight(box, score), end = box.xMax - 16f;
			if (lastPlay != null)
			{
				end -= ShareWidth;
				if (G.Button(new Rect(end, box.y + 32f, ShareWidth, 30f), "分享", ReNotesIcon.Image, G.Look.Outline, false, "生成这一局的成绩图", null, 13)) OpenShare(lastPlay);
				end -= 8f;
			}
			FitLabel(new Rect(after, box.y + 30f, end - after, 34f), Dotted(o.Song.Rank(o.Score)) + (o.AllPerfect ? "ALL PERFECT" : o.FullCombo ? "FULL COMBO" : o.Life > 0 ? "CLEAR" : "体力耗尽"), 14, G.AccentInk, true, TextAnchor.MiddleRight);
			(string name, int count)[] judged = new[] { ("JUST", o.Just), ("PERFECT", o.Perfect), ("GREAT", o.Great), ("GOOD", o.Good), ("BAD", o.Bad), ("MISS", o.Miss) }.Where(x => x.Item1 != "JUST" || x.Item2 > 0).ToArray();
			float cell = (box.width - 32f) / judged.Length;
			for (int i = 0; i < judged.Length; i++)
			{
				float x = box.x + 16f + i * cell;
				G.Line(new Rect(x, box.y + 70f, cell - 4f, 16f), judged[i].name, 11, G.TextDim);
				G.Line(new Rect(x, box.y + 86f, cell - 4f, 22f), judged[i].count.ToString(), 15, G.TextColor, true, TextAnchor.MiddleLeft, ReNotesFont.Mono);
			}
			G.Line(Line(112f, 20f), timing == null || twoLines ? combo : combo + "  " + timing, 12, G.TextDim, false, TextAnchor.MiddleLeft, ReNotesFont.Mono);
			if (twoLines) G.Line(Line(132f, 20f), timing, 12, G.TextDim, false, TextAnchor.MiddleLeft, ReNotesFont.Mono);
		}

		private static bool FitsLine(string text, float width) => G.Measure(text, 12, false, ReNotesFont.Mono) <= width;

		private static string TimingText(NSStats.Play p) => $"FAST {p.Fast}  LATE {p.Late}" + (p.Timed > 0 ? $"  平均{NSTiming.Lean(p.Mean)}" : string.Empty);

		/// <summary>The 分享 button of a result box: what its label needs.</summary>
		private static float ShareWidth => Mathf.Max(76f, G.ButtonWidth("分享", ReNotesIcon.Image, 13, 30f));

		/// <summary>Where the text after a result box's score may start: the score's measured end and a gap.</summary>
		private static float ScoreRight(Rect box, string score) => box.x + 30f + G.Measure(score, 26, true, ReNotesFont.Display);

		/// <summary>The newest play of the shown song and difficulty (NSStats): when, the score, its judgments; share.</summary>
		private void DrawRecent(ref G.Column col, NSSong song, NSStats.Play p)
		{
			string judged = $"PERFECT {p.Perfect}  GREAT {p.Great}  GOOD {p.Good}  BAD {p.Bad}  MISS {p.Miss}", combo = "最大连击 " + p.MaxCombo, timing = TimingText(p);
			bool twoLines = !FitsLine(combo + "  " + timing, col.W - 32f);
			Rect box = col.Take(twoLines ? 144f : 124f, 12f);
			G.Round(box, 14f, G.Raised);
			G.Line(new Rect(box.x + 16f, box.y + 10f, box.width - 32f, 20f), "这个难度最近一次 · " + DateTimeOffset.FromUnixTimeMilliseconds(p.At).LocalDateTime.ToString("yyyy-MM-dd HH:mm"), 12, G.TextDim);
			string score = p.Score.ToString("N0");
			G.Text(new Rect(box.x + 16f, box.y + 30f, box.width * 0.6f, 34f), score, 26, G.TextColor, true, TextAnchor.MiddleLeft, false, ReNotesFont.Display);
			float x = box.xMax - 16f - ShareWidth, after = ScoreRight(box, score);
			if (G.Button(new Rect(x, box.y + 32f, ShareWidth, 30f), "分享", ReNotesIcon.Image, G.Look.Outline, false, "生成这一局的成绩图", null, 13)) OpenShare(p);
			FitLabel(new Rect(after, box.y + 30f, x - 8f - after, 34f), Dotted(song.Rank(p.Score)) + (p.AllPerfect ? "ALL PERFECT" : p.FullCombo ? "FULL COMBO" : "CLEAR"), 14, G.AccentInk, true, TextAnchor.MiddleRight);
			G.Line(new Rect(box.x + 16f, box.y + 70f, box.width - 32f, 20f), FitsLine(judged, box.width - 32f) ? judged : $"P {p.Perfect}  GR {p.Great}  GD {p.Good}  B {p.Bad}  M {p.Miss}", 12, G.TextColor, false, TextAnchor.MiddleLeft, ReNotesFont.Mono);
			G.Line(new Rect(box.x + 16f, box.y + 94f, box.width - 32f, 20f), twoLines ? combo : combo + "  " + timing, 12, G.TextDim, false, TextAnchor.MiddleLeft, ReNotesFont.Mono);
			if (twoLines) G.Line(new Rect(box.x + 16f, box.y + 114f, box.width - 32f, 20f), timing, 12, G.TextDim, false, TextAnchor.MiddleLeft, ReNotesFont.Mono);
		}

		/// <summary>How often and how well this difficulty was played, with the way to its page in 统计.</summary>
		private void DrawEntrySummary(ref G.Column col, NSStats.Entry e)
		{
			Rect head = col.Take(30f, 10f);
			float w = G.ButtonWidth("查看统计", ReNotesIcon.None, 13, head.height, null, ReNotesIcon.ChevronRight);
			Heading(new Rect(head.x, head.y, head.width - w - 8f, head.height), "统计", "打过 " + e.Plays.Count + " 次");
			if (G.Button(new Rect(head.xMax - w, head.y, w, head.height), "查看统计", ReNotesIcon.None, G.Look.Outline, false, "偏差分布、每次的成绩", null, 13, ReNotesIcon.ChevronRight)) ShowStats(e.Key, 0f, null, null);
			int timed = e.Plays.Sum(p => p.Timed);
			Tiles(ref col,
				("平均 PERFECT 率", Pct(e.Plays.Average(p => p.PerfectRate)), null),
				("平均偏差", timed > 0 ? NSTiming.Lean(e.Plays.Sum(p => p.Mean * p.Timed) / timed) : "没有", null),
				("离 AP 最近", e.AllPerfect ? "AP" : "−" + e.Plays.Min(p => p.ApLoss), null));
		}

		private void DrawPlay(Rect r, NSSong song, bool compact)
		{
			const float h = 48f;
			bool was = GUI.enabled;
			GUI.enabled = was && ready && song.Has(difficulty);
			float playWidth = G.ButtonWidth("开始演奏", ReNotesIcon.Play, 15, h, null, ReNotesIcon.None, null, true, compact ? 18f : 28f);
			float autoWidth = G.ButtonWidth("自动演奏", ReNotesIcon.None, 14, h, null, ReNotesIcon.None, null, false, 18f);
			Rect play = new Rect(r.xMax - playWidth, r.center.y - h / 2f, playWidth, h);
			Rect auto = new Rect(play.x - 10f - autoWidth, play.y, autoWidth, h);
			string error = null;
			if (G.Button(play, "开始演奏", ReNotesIcon.Play, G.Look.Accent, false, null, null, 15)) error = Play(false);
			if (G.Button(auto, "自动演奏", ReNotesIcon.None, G.Look.Panel, false, "由游戏自己演奏，看谱面用（不计成绩）", null, 14)) error = Play(true);
			if (error != null) launcher.Status = error;
			GUI.enabled = was;
			float width = auto.x - r.x - 16f;
			if (Event.current.type != EventType.Repaint || width < 120f) return;
			G.Line(new Rect(r.x, r.center.y - 20f, width, 22f), NSSong.Label(difficulty) + " " + song.Level(difficulty), 14, G.TextColor, true);
			G.Line(new Rect(r.x, r.center.y + 1f, width, 18f), "缺的文件会先下载", 12, G.TextDim);
		}
	}
}
