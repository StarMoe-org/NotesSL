using System;
using System.Collections.Generic;
using System.Linq;
using App.LiveBase;
using ReNotes;
using UnityEngine;
using G = ReNotes.ReNotesGui;

namespace NotesSL
{
	/// <summary>The song list: search, bands, 筛选 (what is listed and in what order), 随机.</summary>
	public sealed partial class NSBootDashboard
	{
		private const float RowHeight = 54f;
		private const string PrefBand = "SL_LIST_BAND", PrefSort = "SL_LIST_SORT", PrefClear = "SL_LIST_CLEAR", PrefKind = "SL_LIST_KIND", PrefType = "SL_LIST_TYPE";
		private const int AllBands = 0, Favorites = -1;

		// The game's orders (LiveMusicSelectSortType) without 获得时间, and 最近演奏 / 编号 / 歌名. The saved number is the place in SortLabels.
		private static readonly string[] SortLabels = { "新歌在前", "等级", "最近演奏", "歌名", "最高分", "编号" };
		private static readonly int[] SortShown = { 0, 3, 1, 4, 2, 5 };
		private const int SortLevel = 1, SortRecent = 2, SortTitle = 3, SortScore = 4, SortId = 5;

		// The game's filters (LiveMusicSortFilterSettings): how it was played, the song's type; and originals and covers.
		private static readonly string[] ClearLabels = { "全部", "玩过", "没玩过", "没 FC", "没 AP", "没到 S", "没到 SS" };
		private static readonly string[] KindLabels = { "全部", "原创", "翻唱" };
		private static readonly string[] TypeLabels = { "绯红", "绀碧", "翡翠", "琉金", "紫苑" };

		private bool filterOpen;
		private Vector2 filterScroll;
		private float filterHeight = 420f;

		private List<(long id, string name)> bands = new List<(long, string)>();
		private readonly List<NSSong> shown = new List<NSSong>();
		private string search = string.Empty;
		private string shownFor;
		private Vector2 listScroll;
		/// <summary>Scroll to the picked song when the list is drawn next.</summary>
		private bool locate;

		private static int ListBand
		{
			get => PlayerPrefs.GetInt(PrefBand, AllBands);
			set => PlayerPrefs.SetInt(PrefBand, value);
		}

		private static int ListSort
		{
			get => Mathf.Clamp(PlayerPrefs.GetInt(PrefSort, 0), 0, SortLabels.Length - 1);
			set => PlayerPrefs.SetInt(PrefSort, value);
		}

		private static int ListClear
		{
			get => Mathf.Clamp(PlayerPrefs.GetInt(PrefClear, 0), 0, ClearLabels.Length - 1);
			set => PlayerPrefs.SetInt(PrefClear, value);
		}

		private static int ListKind
		{
			get => Mathf.Clamp(PlayerPrefs.GetInt(PrefKind, 0), 0, KindLabels.Length - 1);
			set => PlayerPrefs.SetInt(PrefKind, value);
		}

		/// <summary>The song types that are listed, one bit each in the order of TypeLabels; 0 for all.</summary>
		private static int ListType
		{
			get => PlayerPrefs.GetInt(PrefType, 0);
			set => PlayerPrefs.SetInt(PrefType, value);
		}

		private static bool ListFiltered => ListClear != 0 || ListKind != 0 || ListType != 0;

		/// <summary>The song tab under the tabs, down to <paramref name="bottom"/>; the list's scroll bar may go to <paramref name="right"/>.</summary>
		private void DrawList(ref G.Column col, float right, float bottom)
		{
			bool compact = launcher.Compact;
			float gap = compact ? 8f : 10f;
			var tools = new G.Row(col.Take(compact ? G.ControlHeight : G.LargeControlHeight, gap), 8f);
			Rect random = tools.FromRight(Mathf.Max(56f, G.ButtonWidth("随机", ReNotesIcon.None, 14, tools.H, null, ReNotesIcon.None, null, false, 14f)));
			ReNotesIcon filterIcon = compact ? ReNotesIcon.None : ReNotesIcon.List;
			Rect filter = tools.FromRight(Mathf.Max(56f, G.ButtonWidth("筛选", filterIcon, 14, tools.H)));
			Rect field = tools.Rest();
			search = G.TextField(field, "sl-search", search, 40, SearchHint(field.width), ReNotesIcon.Search);
			if (G.Button(filter, "筛选", filterIcon, ListFiltered || ListSort != 0 ? G.Look.Tinted : G.Look.Panel, false, "筛选和排序", null, 14))
			{
				filterOpen = true;
				filterScroll = Vector2.zero;
			}
			if (G.Button(random, "随机", ReNotesIcon.None, G.Look.Panel, false, "从下面的列表里随机选一首", null, 14) && !launcher.Busy) PickRandom();
			// On a phone the bands would leave room for one song; there they are the top of the list and scroll away with it.
			if (!compact) DrawBands(ref col, gap);
			Refresh();

			Rect view = new Rect(col.X, col.Y, right - col.X, bottom - col.Y);
			if (shown.Count == 0)
			{
				if (compact)
				{
					DrawBands(ref col, gap);
					view.yMin = Mathf.Min(col.Y, view.yMax - 24f);
				}
				Message(view, ready ? ListFiltered ? "没有符合的歌曲，看看筛选条件" : ListBand == Favorites && search.Length == 0 ? "还没有收藏的歌" : "没有符合的歌曲" : launcher.Busy || !booted ? "正在同步…" : "还没有歌曲数据");
				return;
			}
			DrawSongs(view, col.W, compact ? gap : -1f);
		}

		/// <summary>The longest hint of the song search that fits a field this wide (with the search icon in it).</summary>
		private static string SearchHint(float fieldWidth)
		{
			const string longHint = "搜歌名、乐队、作者、编号", shortHint = "歌名、乐队、作者";
			float room = fieldWidth - 56f;
			return G.Measure(longHint, 14) <= room ? longHint : G.Measure(shortHint, 14) <= room ? shortHint : "搜索";
		}

		private const float BandHeight = 32f, BandGap = 6f;

		private static float BandWidth(float line, string text) => Mathf.Min(line, Mathf.Max(44f, G.ChipWidth(text, null, 12) + 2f));

		/// <summary>How high <see cref="DrawBands"/> will be.</summary>
		private float PicksHeight(float width, float gap)
		{
			int lines = 1;
			float x = 0f;
			foreach (string text in new[] { "全部", "★" }.Concat(bands.Select(b => b.name)))
			{
				float w = BandWidth(width, text);
				if (x > 0f && x + w > width)
				{
					x = 0f;
					lines++;
				}
				x += w + BandGap;
			}
			return lines * (BandHeight + BandGap) - BandGap + gap;
		}

		/// <summary>全部, ★ and the bands, as many to a line as fit.</summary>
		private void DrawBands(ref G.Column col, float gapAfter)
		{
			const float height = BandHeight, gap = BandGap;
			float x = 0f;
			Rect line = col.Take(height, gap);
			void Pill(ref G.Column c, int id, string text, string tip)
			{
				float w = BandWidth(c.W, text);
				if (x > 0f && x + w > c.W)
				{
					x = 0f;
					line = c.Take(height, gap);
				}
				if (G.Button(new Rect(line.x + x, line.y, w, height), text, ReNotesIcon.None, G.Look.Line, ListBand == id, tip, null, 12, ReNotesIcon.None, null, null, height / 2f)) ListBand = id;
				x += w + gap;
			}
			Pill(ref col, AllBands, "全部", null);
			Pill(ref col, Favorites, "★", "收藏的歌");
			foreach ((long id, string name) in bands) Pill(ref col, (int)id, name, null);
			col.Space(gapAfter - gap);
		}

		private void Refresh()
		{
			string picks = search + "|" + ListBand + "|" + ListSort + "|" + ListClear + "|" + ListKind + "|" + ListType + "|";
			string key = picks + (ListSort == SortLevel || ListSort == SortScore || ListClear >= 3 ? difficulty.ToString() : string.Empty) + "|" + NSFavorites.Version + "|" + NSRecords.Version + "|" + songs.Count;
			if (shownFor == key) return;
			bool same = shownFor != null && shownFor.StartsWith(picks, StringComparison.Ordinal);
			if (same || shownFor == null) locate = true;
			else listScroll = Vector2.zero;
			shownFor = key;
			IEnumerable<NSSong> list = Find(search);
			int band = ListBand;
			if (band == Favorites) list = list.Where(s => NSFavorites.Has(s.Id));
			else if (band != AllBands) list = list.Where(s => s.Master.BandIDs.Contains(band));
			if (ListKind != 0) list = list.Where(s => s.Master.IsOriginal == (ListKind == 1));
			if (ListType != 0) list = list.Where(s => (ListType & (1 << ((int)s.Master.MusicType - 1))) != 0);
			switch (ListClear)
			{
			case 1:
				list = list.Where(s => NSRecords.LastPlayed(s.Id) > 0L);
				break;
			case 2:
				list = list.Where(s => NSRecords.LastPlayed(s.Id) == 0L);
				break;
			case 3:
				list = list.Where(s => s.Has(difficulty) && NSRecords.Mark(s.Id, difficulty) < 2);
				break;
			case 4:
				list = list.Where(s => s.Has(difficulty) && NSRecords.Mark(s.Id, difficulty) < 3);
				break;
			case 5:
				list = list.Where(s => s.Has(difficulty) && !ReachedRank(s, LiveScoreRank.S));
				break;
			case 6:
				list = list.Where(s => s.Has(difficulty) && !ReachedRank(s, LiveScoreRank.SS));
				break;
			}
			switch (ListSort)
			{
			case SortLevel:
				list = list.OrderByDescending(s => s.Level(difficulty));
				break;
			case SortRecent:
				list = list.OrderByDescending(s => NSRecords.LastPlayed(s.Id));
				break;
			case SortTitle:
				list = list.OrderBy(s => s.Title, StringComparer.CurrentCulture);
				break;
			case SortScore:
				list = list.OrderByDescending(s => NSRecords.Get(s.Id, difficulty)?.Score ?? -1);
				break;
			case SortId:
				list = list.OrderBy(s => s.Id);
				break;
			}
			shown.Clear();
			shown.AddRange(list);
		}

		/// <param name="picksGap">On a phone, the space around the bands drawn above the first song; otherwise less than 0.</param>
		private void DrawSongs(Rect view, float width, float picksGap)
		{
			// The scroll bar's 12 units are kept free of them.
			float picksWidth = Mathf.Min(width, view.width - 12f), top = picksGap >= 0f ? PicksHeight(picksWidth, picksGap) : 0f, content = top + shown.Count * RowHeight;
			if (locate)
			{
				locate = false;
				int at = shown.IndexOf(current);
				if (at >= 0) listScroll.y = Mathf.Clamp(top + (at + 0.5f) * RowHeight - view.height / 2f, 0f, Mathf.Max(0f, content - view.height));
			}
			width = Mathf.Min(G.BeginScroll(10, view, ref listScroll, content), width);
			if (top > 0f)
			{
				var picks = new G.Column(0f, 0f, picksWidth);
				DrawBands(ref picks, picksGap);
			}
			int first = Mathf.Max(0, Mathf.FloorToInt((listScroll.y - top) / RowHeight));
			int lastRow = Mathf.Min(shown.Count - 1, Mathf.CeilToInt((listScroll.y - top + view.height) / RowHeight));
			for (int i = first; i <= lastRow; i++)
			{
				NSSong s = shown[i];
				bool on = s == current;
				Rect row = new Rect(0f, top + i * RowHeight, width, RowHeight - 4f);
				if (G.ListRow(row, on, 0x5000 + i) && !on && !launcher.Busy) Select(s);
				DrawSongRow(row, s, on);
			}
			G.EndScroll();
		}

		private void DrawSongRow(Rect row, NSSong s, bool on)
		{
			if (Event.current.type != EventType.Repaint) return;
			DrawJacket(new Rect(row.x + 6f, row.center.y - 21f, 42f, 42f), s, false, 9f);
			const float levelWidth = 66f;
			float right = row.xMax - 10f, levelX = right - levelWidth;
			int level = s.Level(difficulty);
			if (level > 0) G.Text(new Rect(levelX, row.y + 5f, levelWidth, 24f), level.ToString(), 17, Legible(NSSong.ColorOf(difficulty), 4.5f), true, TextAnchor.MiddleRight, false, ReNotesFont.Display);
			// One mark per difficulty: empty, cleared, FULL COMBO, ALL PERFECT.
			float x = right - 5f;
			for (int i = NSSong.Difficulties.Length - 1; i >= 0; i--)
			{
				LiveDifficulty d = NSSong.Difficulties[i];
				if (!s.Has(d)) continue;
				int mark = NSRecords.Mark(s.Id, d);
				Color c = mark == 0 ? G.Colors.Edge : Legible(NSSong.ColorOf(d), 3f);
				if (mark == 3) G.Dot(x, row.y + 37f, 5.5f, c);
				else G.Dot(x, row.y + 37f, mark == 2 ? 4.5f : 3.5f, c);
				x -= 13f;
			}
			float end = levelX - 8f;
			if (NSFavorites.Has(s.Id))
			{
				ReNotesIcons.Draw(new Rect(end - 16f, row.center.y - 8f, 16f, 16f), ReNotesIcon.StarFilled, G.KeyColor, 14f);
				end -= 20f;
			}
			float left = row.x + 58f;
			G.Line(new Rect(left, row.y + 5f, end - left, 22f), s.Title, 14, G.TextColor, on, TextAnchor.MiddleLeft, ReNotesFont.Game);
			G.Line(new Rect(left, row.y + 27f, end - left, 18f), s.Band, 12, G.TextFaint);
		}

		private bool ReachedRank(NSSong s, LiveScoreRank rank) => NSRecords.Get(s.Id, difficulty) is NSRecords.Record r && s.RankOf(r.Score) >= rank;

		/// <summary>筛选和排序, over the darkened page; what is picked shows at once.</summary>
		private void DrawFilterDialog()
		{
			const float pad = 24f;
			bool compact = launcher.Compact;
			float head = compact ? 46f : 56f, foot = compact ? 52f : 64f;
			Rect full = G.Area;
			float w = Mathf.Min(580f, full.width - 32f);
			float h = Mathf.Min(head + filterHeight + foot, full.height - 16f);
			Rect panel = new Rect(full.center.x - w / 2f, full.center.y - h / 2f, w, h);
			Event e = Event.current;
			if (e.type == EventType.MouseDown && !panel.Contains(e.mousePosition))
			{
				filterOpen = false;
				e.Use();
				return;
			}
			G.FloatingPanel(panel, 20f);
			G.Text(new Rect(panel.x + pad, panel.y, panel.width - 100f, head), "筛选和排序", 17, G.TextColor, true);
			if (G.Button(new Rect(panel.xMax - 52f, panel.y + (head - 36f) / 2f, 36f, 36f), null, ReNotesIcon.Close, G.Look.Ghost, false, "关闭")) filterOpen = false;

			Rect view = new Rect(panel.x + pad, panel.y + head, panel.width - pad - 12f, panel.height - head - foot);
			float width = Mathf.Min(G.BeginScroll(32, view, ref filterScroll, filterHeight), panel.width - pad * 2f);
			var col = new G.Column(0f, 2f, width);
			string label = NSSong.Label(difficulty);
			int picked = Chips(ref col, compact, "排序", ListSort == SortLevel || ListSort == SortScore ? "按 " + label : null, SortShown.Select(i => SortLabels[i]).ToArray(), i => SortShown[i] == ListSort);
			if (picked >= 0) ListSort = SortShown[picked];
			picked = Chips(ref col, compact, "完成情况", "没 FC、没 AP、没到 S、没到 SS 看 " + label, ClearLabels, i => i == ListClear);
			if (picked >= 0) ListClear = picked;
			picked = Chips(ref col, compact, "乐曲属性", "可以多选", TypeLabels, i => (ListType & (1 << i)) != 0);
			if (picked >= 0) ListType ^= 1 << picked;
			picked = Chips(ref col, compact, "曲目", null, KindLabels, i => i == ListKind);
			if (picked >= 0) ListKind = picked;
			G.EndScroll();
			if (Event.current.type == EventType.Repaint) filterHeight = col.Y;

			Rect bar = new Rect(panel.x + pad, panel.yMax - foot, panel.width - pad * 2f, foot);
			G.Fill(new Rect(panel.x + 1f, bar.y, panel.width - 2f, 1f), G.Hairline);
			var row = new G.Row(bar, 10f);
			if (G.Button(row.FromRight(96f, 40f), "完成", ReNotesIcon.None, G.Look.Accent, false, null, null, 14)) filterOpen = false;
			bool was = GUI.enabled;
			GUI.enabled = was && (ListFiltered || ListSort != 0);
			if (G.Button(row.FromRight(80f, 40f), "重置", ReNotesIcon.None, G.Look.Line, false, null, null, 14)) ListClear = ListKind = ListType = ListSort = 0;
			GUI.enabled = was;
			G.Text(row.Rest(), "共 " + shown.Count + " 首", 13, G.TextDim);
		}

		/// <summary>A heading and its choices as pills, as many to a line as fit; the one clicked, or -1.</summary>
		private static int Chips(ref G.Column col, bool compact, string title, string note, string[] labels, Func<int, bool> on)
		{
			float height = compact ? 32f : 34f, gap = compact ? 6f : 8f;
			Heading(col.Take(compact ? 22f : 24f, gap), title, note);
			int result = -1;
			float x = 0f;
			Rect line = col.Take(height, gap);
			for (int i = 0; i < labels.Length; i++)
			{
				float w = Mathf.Max(56f, G.ChipWidth(labels[i], null) + 4f);
				if (x > 0f && x + w > col.W)
				{
					x = 0f;
					line = col.Take(height, gap);
				}
				if (G.Button(new Rect(line.x + x, line.y, w, height), labels[i], ReNotesIcon.None, G.Look.Line, on(i), null, null, 13, ReNotesIcon.None, null, null, height / 2f)) result = i;
				x += w + gap;
			}
			col.Space(compact ? 6f : 12f);
			return result;
		}

		private void PickRandom()
		{
			List<NSSong> from = shown.Where(s => s.Has(difficulty) && s != current).ToList();
			if (from.Count == 0)
			{
				launcher.Say("列表里没有别的歌");
				return;
			}
			Select(from[UnityEngine.Random.Range(0, from.Count)]);
			locate = true;
		}
	}
}
