using System;
using System.Linq;
using App.LiveBase;
using App.Options;
using ReNotes;
using UnityEngine;
using G = ReNotes.ReNotesGui;

namespace NotesSL
{
	/// <summary>演奏设置: the options changed from song to song on the song's page, the rest on a page of their own, and 卡组 on the page after it.</summary>
	public sealed partial class NSBootDashboard
	{
		private static readonly string[] ScreenNames = NSSettings.Screens.Select(m => ScreenText(m).name).ToArray();
		private static readonly string[] ScreenTips = NSSettings.Screens.Select(m => ScreenText(m).tip).ToArray();

		private static (string name, string tip) ScreenText(LiveScreenMode mode)
		{
			switch (mode)
			{
			case LiveScreenMode.MV: return ("MV", "歌曲的 MV；没有 MV 的歌用舞台影像");
			case LiveScreenMode.SimpleLive2D: return ("简易", "简易 Live2D 演出");
			case LiveScreenMode.RichLive2D: return ("完整", "完整 Live2D 演出，下载最多");
			default: return ("轻量", "一张背景图，下载最少");
			}
		}

		private static readonly float[] FineSteps = { 1f, 0.1f, 0.01f };

		private const int PageLive = 0, PageDeck = 1;
		private static readonly string[] SettingPages = { "演奏", "卡组" };

		private bool settingsOpen;
		private int settingsPage;
		private Vector2 settingsScroll;
		private float settingsHeight;

		private void OpenSettings(int page)
		{
			settingsOpen = true;
			settingsPage = page;
			settingsScroll = Vector2.zero;
		}

		private void DrawQuickSettings(ref G.Column col)
		{
			Rect head = col.Take(30f, 10f);
			float all = G.ButtonWidth("全部设置", ReNotesIcon.None, 13, head.height, null, ReNotesIcon.ChevronRight);
			Heading(new Rect(head.x, head.y, head.width - all - 8f, head.height), "演奏设置", null);
			if (G.Button(new Rect(head.xMax - all, head.y, all, head.height), "全部设置", ReNotesIcon.None, G.Look.Outline, false, "判定显示、画面、音量", null, 13, ReNotesIcon.ChevronRight)) OpenSettings(PageLive);
			Fine(ref col, "音符速度", OptionItemType.NoteSpeed, 1f, 12f, "F2");
			Fine(ref col, "判定时机", OptionItemType.NoteTiming, -10f, 10f, "+0.00;-0.00;0.00");
			SwitchRow(ref col, "镜像谱面", OptionItemType.MirrorChart);
			DrawScreen(ref col);
			if (NSKeys.Available) G.Line(col.Take(18f, 4f), "键盘：A S D F V · N J K L ; 按键，上一排 Q–P 是滑键", 12, G.TextFaint);
		}

		private void DrawScreen(ref G.Column col)
		{
			if (NSSettings.Screens.Length < 2) return;
			Rect r = col.Take(44f, 6f);
			float label = Mathf.Min(84f, r.width * 0.3f);
			FitLabel(new Rect(r.x, r.y, label - 6f, r.height), "背景", 14, G.TextColor);
			int picked = G.Segmented(new Rect(r.x + label, r.y + 2f, r.width - label, r.height - 4f), ScreenNames, Array.IndexOf(NSSettings.Screens, NSSettings.Screen), 13, -1, ScreenTips);
			if (picked >= 0) NSSettings.Screen = NSSettings.Screens[picked];
		}

		private void DrawSettingsPage(Rect body)
		{
			G.Panel(body);
			bool compact = launcher.Compact;
			float pad = compact ? 12f : 24f;
			Rect back = new Rect(body.x + pad, body.y + pad, 96f, G.ControlHeight);
			if (G.Button(back, "返回", ReNotesIcon.Back, G.Look.Line, false, null, null, 14)) settingsOpen = false;
			float pages = G.SegmentedWidth(SettingPages);
			G.Text(new Rect(back.xMax + 14f, back.y, body.xMax - pad - pages - back.xMax - 24f, back.height), "演奏设置", 17, G.TextColor, true, TextAnchor.MiddleLeft, true);
			int page = G.Segmented(new Rect(body.xMax - pad - pages, back.y, pages, back.height), SettingPages, settingsPage, 13);
			if (page >= 0) OpenSettings(page);
			float top = back.yMax + 12f;
			bool was = GUI.enabled;
			GUI.enabled = was && !launcher.Busy;
			Rect view = new Rect(body.x + pad, top, body.width - pad - 8f, body.yMax - top - 8f);
			float width = Mathf.Min(G.BeginScroll(22, view, ref settingsScroll, settingsHeight), body.width - pad - 20f);
			bool two = width >= 600f;
			float gap = compact ? 28f : 44f, columnWidth = two ? Mathf.Min((width - gap) / 2f, 560f) : Mathf.Min(width, 640f);
			var a = new G.Column(0f, 4f, columnWidth);
			var b = new G.Column(two ? columnWidth + gap : 0f, 4f, columnWidth);
			if (settingsPage == PageDeck)
			{
				var deck = new G.Column(0f, 4f, Mathf.Min(width, 760f));
				if (current != null) DrawDeckSettings(ref deck, current);
				if (Event.current.type == EventType.Repaint) settingsHeight = deck.Y + 16f;
				G.EndScroll();
				GUI.enabled = was;
				return;
			}

			Heading(a.Take(24f, 10f), "音符", null);
			Fine(ref a, "音符速度", OptionItemType.NoteSpeed, 1f, 12f, "F2");
			Fine(ref a, "判定时机", OptionItemType.NoteTiming, -10f, 10f, "+0.00;-0.00;0.00");
			SwitchRow(ref a, "镜像谱面", OptionItemType.MirrorChart);
			SwitchRow(ref a, "双押线", OptionItemType.SimultaneousLineDisplay);
			SwitchRow(ref a, "小节线", OptionItemType.MeasureLineDisplay);
			Percent(ref a, "长条不透明度", OptionItemType.SlideOpacity, 10f);
			Percent(ref a, "导引条不透明度", OptionItemType.GuideOpacity, 10f);
			a.Space(10f);
			Heading(a.Take(24f, 10f), "判定显示", null);
			SwitchRow(ref a, "FAST / SLOW", OptionItemType.FastSlowDisplay);
			SwitchRow(ref a, "PERFECT 也显示 FAST / SLOW", OptionItemType.PerfectFastSlowDisplay);
			SwitchRow(ref a, "偏差毫秒", OptionItemType.JudgeOffsetMsDisplay);
			SwitchRow(ref a, "判定明细", OptionItemType.JudgeDetailDisplay);
			if (!two) b.Y = a.Y + 18f;
			Heading(b.Take(24f, 10f), "画面", null);
			DrawScreen(ref b);
			Percent(ref b, "背景亮度", OptionItemType.BackgroundBrightness, 0f);
			if (NSSettings.Screens.Contains(LiveScreenMode.MV)) Percent(ref b, "MV 亮度", OptionItemType.MvModeBrightness, 0f);
			Percent(ref b, "轨道不透明度", OptionItemType.LaneOpacity, 0f);
			SwitchRow(ref b, "技能特效", OptionItemType.LiveSkillEffect);
			SwitchRow(ref b, "连击特效", OptionItemType.ComboEffect);
			bool fast = NSSettings.GetInt(OptionItemType.FrameRate) != 0;
			if (SwitchRow(b.Take(40f, 6f), "120 帧", fast) != fast) NSSettings.Set(OptionItemType.FrameRate, fast ? 0 : 1);
			b.Space(10f);
			Heading(b.Take(24f, 10f), "音量", null);
			Percent(ref b, "歌曲", OptionItemType.LiveMusicVolume, 0f);
			Percent(ref b, "打击音", OptionItemType.LiveNoteSeVolume, 0f);
			Percent(ref b, "音效", OptionItemType.LiveSeVolume, 0f);
			Percent(ref b, "语音", OptionItemType.LiveVoiceVolume, 0f);
			if (Event.current.type == EventType.Repaint) settingsHeight = Mathf.Max(a.Y, b.Y) + 16f;
			G.EndScroll();
			GUI.enabled = was;
		}

		// ------------------------------------------------------------------ rows

		private static void SwitchRow(ref G.Column col, string label, OptionItemType item)
		{
			bool on = NSSettings.GetBool(item);
			if (SwitchRow(col.Take(40f, 6f), label, on) != on) NSSettings.Set(item, !on);
		}

		private static bool SwitchRow(Rect r, string label, bool on)
		{
			FitLabel(new Rect(r.x, r.y, r.width - 60f, r.height), label, 14, G.TextColor);
			return G.Switch(new Rect(r.xMax - 44f, r.center.y - 12f, 44f, 24f), on, label.GetHashCode());
		}

		private OptionItemType sliding;
		private float slidingTo;

		/// <summary>An option of 0–100 as a slider; saved when it is let go.</summary>
		private void Percent(ref G.Column col, string label, OptionItemType item, float min)
		{
			Rect r = col.Take(40f, 6f);
			float labelWidth = Mathf.Min(132f, r.width * 0.36f);
			FitLabel(new Rect(r.x, r.y, labelWidth - 6f, r.height), label, 14, G.TextColor);
			float before = sliding == item ? slidingTo : NSSettings.GetInt(item);
			float now = Mathf.Round(G.Slider(new Rect(r.x + labelWidth, r.center.y - 12f, r.width - labelWidth - 56f, 24f), before, min, 100f));
			G.Text(new Rect(r.xMax - 48f, r.y, 48f, r.height), now.ToString("0"), 15, G.TextColor, true, TextAnchor.MiddleRight, false, ReNotesFont.Mono);
			if (!Mathf.Approximately(now, before))
			{
				sliding = item;
				slidingTo = now;
			}
			if (sliding != item || GUIUtility.hotControl != 0) return;
			sliding = OptionItemType.None;
			NSSettings.Set(item, Mathf.RoundToInt(slidingTo));
		}

		/// <summary>A value with − and + for each step size: on the label's line when there is room, else on a line below.</summary>
		private static void Fine(ref G.Column col, string label, OptionItemType item, float min, float max, string format)
		{
			const float gap = 6f, h = G.ControlHeight, valueWidth = 78f;
			float value = NSSettings.Get(item);
			int k = FineSteps.Length, n = k * 2;
			float smallest = G.ButtonWidth("−0.01", ReNotesIcon.None, 13, h) + 2f;
			bool one = col.W >= G.Measure(label, 14) + 12f + valueWidth + n * (smallest + gap);
			Rect head = col.Take(one ? 44f : h, one ? 8f : 6f);
			FitLabel(new Rect(head.x, head.y, one ? head.width : head.width - valueWidth - 8f, head.height), label, 14, G.TextColor);
			Rect line = one ? new Rect(head.xMax - valueWidth - n * (smallest + gap), head.center.y - h / 2f, valueWidth + n * (smallest + gap), h) : col.Take(h, 10f);
			float width = one ? smallest : (line.width - gap * (n - 1)) / n;
			Rect text = one ? new Rect(line.x + k * (smallest + gap), line.y, valueWidth, h) : new Rect(head.xMax - valueWidth, head.y + 2f, valueWidth, h - 4f);
			G.Round(text, 10f, G.Raised);
			G.Text(text, value.ToString(format), 15, G.TextColor, true, TextAnchor.MiddleCenter, false, ReNotesFont.Mono);
			for (int i = 0; i < n; i++)
			{
				// Largest to smallest, then smallest to largest: −1 −0.1 −0.01 +0.01 +0.1 +1.
				bool minus = i < k;
				float step = FineSteps[minus ? i : n - 1 - i];
				float x = line.x + i * (width + gap) + (one && !minus ? valueWidth + gap : 0f);
				if (!G.Button(new Rect(x, line.y, width, h), (minus ? "−" : "+") + step.ToString("0.##"), ReNotesIcon.None, G.Look.Panel, false, null, null, 13)) continue;
				float now = Mathf.Clamp(Mathf.Round((value + (minus ? -step : step)) * 100f) / 100f, min, max);
				if (!Mathf.Approximately(now, value)) NSSettings.Set(item, now);
			}
		}
	}
}
