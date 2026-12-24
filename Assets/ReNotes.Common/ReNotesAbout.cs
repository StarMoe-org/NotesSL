using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using G = ReNotes.ReNotesGui;

namespace ReNotes
{
	/// <summary>
	/// The start screen's 关于 page: what the apps are made of and whom they owe, one list. the game's owner comes first and
	/// ReNotes second on every app; <see cref="All"/> says which of the others an app has.
	/// </summary>
	public sealed class ReNotesAbout
	{
		private sealed class Entry
		{
			public string Section;
			public string Name;
			/// <summary>What it is to the app, in a few words.</summary>
			public string What;
			public string Home;
			public string GitHub;
			/// <summary>One of <see cref="Texts"/>, or null.</summary>
			public string License;
			public string Copyright;
			/// <summary>Codes of the apps that have it; null = all.</summary>
			public string Apps;
		}

		private const string Legal = "非官方的爱好者作品，与 Bushiroad 等权利方无关。";

		/// <summary>The legal note for a width: one line, or two broken at its comma (never 「关。」 alone on the second).</summary>
		private static string LegalFor(float width) => G.Measure(Legal, 12) <= width - 2f ? Legal : Legal.Replace("，", "，\n");
		private const string Data = "数据与格式", Middleware = "中间件", Open = "开源项目";

		/// <summary>The licence the apps and ReNotes themselves are under.</summary>
		private const string Own = "AGPL-3.0";

		/// <summary>For an app that is not published (<see cref="ReNotesApp.Info.Open"/>).</summary>
		private const string Reserved = "保留所有权利";

		private static readonly Entry[] All =
		{
			new Entry { Name = "BanG Dream! Our Notes", What = "游戏内容版权归 Bushiroad 等权利方所有", Home = "https://bang-dream-on.jp/" },
			new Entry { Name = "ReNotes", What = "本系列程序的基础工程", License = Own },
			new Entry { Name = "ReSekai / SekaiSL", What = "界面框架、资源包转换和演奏流程的来源", GitHub = "StarMoe-org/SekaiSL" },

			new Entry { Section = Data, Name = "moenotes-masterdata", What = "主数据", GitHub = "StarMoe-org/moenotes-masterdata" },

			new Entry { Section = Middleware, Name = "CRIWARE", What = "音频播放", Home = "https://www.criware.com/" },

			new Entry { Section = Open, Name = "UniTask", What = "异步任务", GitHub = "Cysharp/UniTask", License = "MIT", Copyright = "Copyright (c) 2019 Yoshifumi Kawai / Cysharp, Inc." },
			new Entry { Section = Open, Name = "ZString", What = "文字处理", GitHub = "Cysharp/ZString", License = "MIT", Copyright = "Copyright (c) 2020 Cysharp, Inc." },
			new Entry { Section = Open, Name = "ZLinq", What = "数据查询", GitHub = "Cysharp/ZLinq", License = "MIT", Copyright = "Copyright (c) 2024 Cysharp, Inc." },
			new Entry { Section = Open, Name = "MessagePack", What = "数据读写", GitHub = "MessagePack-CSharp/MessagePack-CSharp", License = "MIT", Copyright = "Copyright (c) 2017 Yoshifumi Kawai and contributors" },
			new Entry { Section = Open, Name = "Json.NET", What = "数据读写", Home = "https://www.newtonsoft.com/json", GitHub = "JamesNK/Newtonsoft.Json", License = "MIT", Copyright = "Copyright (c) 2007 James Newton-King" },
			new Entry { Section = Open, Name = "DOTween", What = "界面动画", Home = "https://dotween.demigiant.com/", GitHub = "Demigiant/dotween", Copyright = "Copyright (c) 2015 Daniele Giardini, Demigiant. https://dotween.demigiant.com/license.php" },
			new Entry { Section = Open, Name = "ParticleEffectForUGUI", What = "界面粒子", GitHub = "mob-sakai/ParticleEffectForUGUI", License = "MIT", Copyright = "Copyright 2018-2024 mob-sakai" },
			new Entry { Section = Open, Name = "NOVA Shader", What = "特效着色器", GitHub = "CyberAgentGameEntertainment/NovaShader", License = "MIT", Copyright = "Copyright 2021 CyberAgent, Inc." },
			new Entry { Section = Open, Name = "NaughtyAttributes", What = "编辑器标注", GitHub = "dbrizov/NaughtyAttributes", License = "MIT", Copyright = "Copyright (c) 2017 Denis Rizov" },
			new Entry { Section = Open, Name = "Soft Mask", What = "界面遮罩", GitHub = "olegknyazev/SoftMask", Copyright = "Copyright (c) Oleg Knyazev. MIT License with Commons Clause (not for sale)" },
			new Entry { Section = Open, Name = "astc-encoder", What = "贴图解码（电脑版）", GitHub = "ARM-software/astc-encoder", License = "Apache-2.0", Copyright = "Copyright Arm Limited" },
			new Entry { Section = Open, Name = "bc7enc", What = "贴图压缩（电脑版）", GitHub = "richgel999/bc7enc", License = "MIT", Copyright = "Copyright (c) 2020 Richard Geldreich, Jr." },
			new Entry { Section = Open, Name = "思源黑体", What = "界面字体", GitHub = "adobe-fonts/source-han-sans", License = "OFL-1.1", Copyright = "Copyright 2014-2025 Adobe, with Reserved Font Name 'Source'" },
			new Entry { Section = Open, Name = "JetBrains Mono", What = "界面字体", Home = "https://www.jetbrains.com/lp/mono/", GitHub = "JetBrains/JetBrainsMono", License = "OFL-1.1", Copyright = "Copyright 2020 The JetBrains Mono Project Authors" },
			new Entry { Section = Open, Name = "Space Grotesk", What = "界面字体", Home = "https://floriankarsten.github.io/space-grotesk", GitHub = "floriankarsten/space-grotesk", License = "OFL-1.1", Copyright = "Copyright 2020 The Space Grotesk Project Authors" }
		};

		/// <summary>The licences: name, title, text in Resources/renotes, and where in it the text starts (null = all of it).</summary>
		private static readonly (string id, string title, string file, string from)[] Texts =
		{
			(Own, "GNU Affero General Public License v3.0", "license-agpl3", null),
			("MIT", "MIT License", "license-mit", null),
			("Apache-2.0", "Apache License 2.0", "license-apache2", null),
			("OFL-1.1", "SIL Open Font License 1.1", "JetBrainsMono-OFL", "SIL OPEN FONT LICENSE Version")
		};

		private struct Paragraph
		{
			public string Text;
			public int Size;
			public bool Bold;
			public float Y, Height;
		}

		private Entry[] entries;
		private Vector2 scroll;
		private bool licences;
		/// <summary>The licences this app has, the own one first, and the one that shows.</summary>
		private string[] tabs;
		private int tab;
		private List<Paragraph> paragraphs;
		private float paragraphsWidth;
		private float paragraphsHeight;

		/// <summary>Leaves the licences for the list; false when the list is what shows.</summary>
		public bool Back()
		{
			if (!licences) return false;
			Show(false);
			return true;
		}

		private void Show(bool texts)
		{
			licences = texts;
			scroll = Vector2.zero;
			tab = 0;
			paragraphs = null;
		}

		/// <summary>Under a licence that is none of <see cref="Texts"/>.</summary>
		private static bool Other(Entry e) => e.License == null && e.Copyright != null;

		public void Draw(Rect body, bool compact)
		{
			if (entries == null)
			{
				string code = ReNotesApp.Current.Code;
				entries = All.Where(e => e.Apps == null || e.Apps.Split(' ').Contains(code)).ToArray();
				tabs = Texts.Select(t => t.id).Where(id => entries.Any(e => e.License == id)).ToArray();
				if (entries.Any(Other)) tabs = tabs.Append("其他").ToArray();
				// An app that is not published has terms of its own before those of what it uses.
				if (!ReNotesApp.Current.Open) tabs = tabs.Prepend(ReNotesApp.Product).ToArray();
			}
			bool side = !compact && body.width >= 860f && body.height >= 420f;
			if (side)
			{
				DrawApp(new Rect(body.x, body.y, 328f, 0f));
				body.xMin += 328f + 20f;
			}
			if (licences) DrawLicences(body, compact);
			else DrawList(body, compact, side);
		}

		/// <summary>The card of the app itself, left of the list.</summary>
		private void DrawApp(Rect r)
		{
			const float pad = 22f;
			ReNotesApp.Info app = ReNotesApp.Current;
			float w = r.width - pad * 2f;
			string legalText = LegalFor(w);
			float legal = G.ParagraphHeight(legalText, 12, w);
			r.height = pad + 60f + 14f + 30f + 6f + 20f + 18f + 40f + 18f + 16f + legal + pad;
			G.Panel(r);
			float x = r.x + pad, y = r.y + pad;
			Rect mark = new Rect(x, y, 60f, 60f);
			G.Drop(mark, 16f, 4f, new Color(0f, 0f, 0f, 0.12f));
			G.AccentSurface(mark, 16f);
			G.Text(mark, app.Code, 21, G.OnAccent, false, TextAnchor.MiddleCenter, false, ReNotesFont.Display);
			y += 60f + 14f;
			G.Text(new Rect(x, y, w, 30f), app.Product, 24, G.TextColor, false, TextAnchor.MiddleLeft, false, ReNotesFont.Display);
			y += 30f + 6f;
			G.Line(new Rect(x, y, w, 20f), app.Tagline + " · " + Application.version + " · " + (app.Open ? Own : Reserved), 13, G.TextDim);
			y += 20f + 18f;
			var row = new G.Row(x, x + w, y, 40f, 8f);
			if (app.Open) LinkButton(row.Left(LinkWidth("GitHub", 40f)), "GitHub", ReNotesIcon.GitHub, "https://github.com/StarMoe-org/" + app.Product, G.Look.Panel);
			if (TextButton(row.Left(LinkWidth("许可全文", 40f)), "许可全文", ReNotesIcon.File, G.Look.Panel)) Show(true);
			y += 40f + 18f;
			G.Fill(new Rect(x, y, w, 1f), G.Hairline);
			G.Paragraph(new Rect(x, y + 16f, w, legal), legalText, 12, G.TextFaint);
		}

		private void DrawList(Rect r, bool compact, bool side)
		{
			G.Panel(r);
			Rect view = new Rect(r.x + 1f, r.y + 6f, r.width - 2f, r.height - 12f);
			float rowHeight = compact ? 52f : 58f, topHeight = compact ? 56f : 76f, sectionHeight = compact ? 40f : 48f, footHeight = side ? 0f : 64f;
			float height = footHeight;
			string section = null;
			foreach (Entry e in entries)
			{
				if (e.Section != section) height += sectionHeight;
				section = e.Section;
				height += section == null ? topHeight : rowHeight;
			}

			float width = G.BeginScroll(41, view, ref scroll, height);
			float pad = compact ? 16f : 22f, y = 0f;
			section = null;
			bool first = true;
			foreach (Entry e in entries)
			{
				bool top = e.Section == null;
				if (e.Section != section)
				{
					section = e.Section;
					G.Fill(new Rect(0f, y + (compact ? 4f : 8f), width, 1f), G.Hairline);
					G.Text(new Rect(pad, y + sectionHeight - 28f, width - pad * 2f, 22f), section, 13, G.TextDim);
					y += sectionHeight;
					first = true;
				}
				Rect row = new Rect(0f, y, width, top ? topHeight : rowHeight);
				y += row.height;
				if (!first) G.Fill(new Rect(pad, row.y, width - pad * 2f, 1f), G.Hairline);
				first = false;
				if (row.yMax >= scroll.y && row.y <= scroll.y + view.height) DrawEntry(row, e, top, compact, pad);
			}
			if (!side)
			{
				G.Fill(new Rect(0f, y + 4f, width, 1f), G.Hairline);
				var foot = new G.Row(pad, width - pad, y + 4f, 60f, 14f);
				if (TextButton(foot.Left(LinkWidth("许可全文", 40f), 40f), "许可全文", ReNotesIcon.File, G.Look.Line)) Show(true);
				Rect rest = foot.Rest();
				string legalText = LegalFor(rest.width);
				float h = G.ParagraphHeight(legalText, 12, rest.width);
				G.Paragraph(new Rect(rest.x, rest.center.y - h / 2f, rest.width, h), legalText, 12, G.TextFaint);
			}
			G.EndScroll();
		}

		private static void DrawEntry(Rect r, Entry e, bool top, bool compact, float pad)
		{
			float button = compact ? 40f : 36f;
			var row = new G.Row(r.x + pad, r.xMax - pad, r.y, r.height, 8f);
			// Words on the buttons while there is room for the name too.
			bool words = r.width >= 520f;
			if (e.GitHub != null) LinkButton(row.FromRight(words ? LinkWidth("GitHub", button) : button, button), words ? "GitHub" : null, ReNotesIcon.GitHub, "https://github.com/" + e.GitHub, G.Look.Line);
			if (e.Home != null) LinkButton(row.FromRight(words ? LinkWidth("主页", button) : button, button), words ? "主页" : null, ReNotesIcon.Home, e.Home, G.Look.Line);
			Rect text = row.Rest();
			int size = top ? 17 : 14;
			float line = top ? 26f : 22f, y = text.center.y - (line + 18f) / 2f;
			float name = Mathf.Min(G.Measure(e.Name, size, true) + 2f, text.width);
			G.Line(new Rect(text.x, y, name, line), e.Name, size, G.TextColor, true);
			if (e.License != null && name + 10f < text.width)
			{
				G.Line(new Rect(text.x + name + 10f, y + 1f, text.width - name - 10f, line), e.License, 11, G.TextFaint, false, TextAnchor.MiddleLeft, ReNotesFont.Mono);
			}
			G.Line(new Rect(text.x, y + line, text.width, 18f), e.What, top ? 13 : 12, G.TextDim);
		}

		// ------------------------------------------------------------------ the licences

		private void DrawLicences(Rect r, bool compact)
		{
			G.Panel(r);
			float pad = compact ? 16f : 22f, headHeight = compact ? 52f : 64f;
			var head = new G.Row(r.x + pad - 8f, r.xMax - pad, r.y, headHeight, 8f);
			if (G.Button(head.Left(40f, 40f), null, ReNotesIcon.Back, G.Look.Ghost, false, "返回")) Show(false);
			G.Text(head.Rest(), "许可全文", 17, G.TextColor, true);
			G.Fill(new Rect(r.x + 1f, r.y + headHeight, r.width - 2f, 1f), G.Hairline);
			float bar = compact ? 40f : 44f;
			int picked = G.Segmented(new Rect(r.x + pad, r.y + headHeight + 12f, Mathf.Min(r.width - pad * 2f, 640f), bar), tabs, tab, 13);
			if (picked >= 0 && picked != tab)
			{
				tab = picked;
				scroll = Vector2.zero;
				paragraphs = null;
			}
			headHeight += 12f + bar + 4f;
			Rect view = new Rect(r.x + pad, r.y + headHeight, r.width - pad - 6f, r.height - headHeight - 6f);
			// The bar's room is taken off, whether it shows or not.
			LayOut(view.width - 12f - pad);
			G.BeginScroll(42, view, ref scroll, paragraphsHeight);
			foreach (Paragraph p in paragraphs)
			{
				if (p.Y + p.Height < scroll.y || p.Y > scroll.y + view.height) continue;
				G.Paragraph(new Rect(0f, p.Y, paragraphsWidth, p.Height), p.Text, p.Size, p.Bold ? G.TextColor : G.TextDim, p.Bold);
			}
			G.EndScroll();
		}

		private void LayOut(float width)
		{
			if (paragraphs != null && Mathf.Approximately(width, paragraphsWidth)) return;
			paragraphsWidth = width;
			paragraphs = new List<Paragraph>();
			float y = 18f;
			void Add(string text, int size, bool bold, float gap)
			{
				float height = G.ParagraphHeight(text, size, width, bold);
				paragraphs.Add(new Paragraph { Text = text, Size = size, Bold = bold, Y = y, Height = height });
				y += height + gap;
			}

			string shown = tabs[Mathf.Clamp(tab, 0, tabs.Length - 1)];
			(string id, string title, string file, string from) = Texts.FirstOrDefault(t => t.id == shown);
			string product = ReNotesApp.Current.Product;
			bool open = ReNotesApp.Current.Open;
			if (!open && shown == product)
			{
				Add($"{product} {Reserved}", 17, true, 8f);
				Add("Copyright (c) 2026 ReNotes. All rights reserved.", 13, false, 4f);
				Add("本程序不公开发布，只供得到授权的人自己使用。未经允许，不得复制、转发、修改或公开本程序和授权。", 13, false, 4f);
				Add("游戏内容归 Bushiroad 等权利方；用到的其他项目按各自的许可，在上面的其他几栏。", 13, false, 18f);
			}
			else if (id == Own && open)
			{
				Add($"{product} 按 {title} 发布", 17, true, 8f);
				Add($"可以自由使用、修改和分发；分发，或者改过之后放到网站、服务器上给人用，都要按同样的许可提供源代码。源代码：github.com/StarMoe-org/{product}", 13, false, 4f);
				Add("游戏内容归 Bushiroad 等权利方；用到的其他项目按各自的许可，在上面的其他几栏。", 13, false, 18f);
			}
			else
			{
				Add(title ?? shown, 17, true, 8f);
				Add(id == null ? "用到的这些项目按各自的许可：" : "用到的这些项目按这份许可：", 13, false, 8f);
				foreach (Entry e in entries.Where(e => id == null ? Other(e) : e.License == id)) Add((e.Name + "　" + e.Copyright).Trim(), 13, false, 4f);
				y += 14f;
			}
			if (id != null)
			{
				foreach (string text in Read(file, from)) Add(text, 12, false, 9f);
			}
			paragraphsHeight = y + 14f;
		}

		/// <summary>The paragraphs of a licence, each as one line.</summary>
		private static IEnumerable<string> Read(string file, string from)
		{
			var asset = Resources.Load<TextAsset>("renotes/" + file);
			if (asset == null) yield break;
			string text = asset.text.Replace("\r", string.Empty);
			int start = from != null ? text.IndexOf(from, StringComparison.Ordinal) : 0;
			if (start > 0) text = text.Substring(start);
			foreach (string block in text.Split(new[] { "\n\n" }, StringSplitOptions.RemoveEmptyEntries))
			{
				string line = string.Join(" ", block.Split('\n').Select(l => l.Trim()).Where(l => l.Length > 0 && l.Trim('-').Length > 0));
				if (line.Length > 0) yield return line;
			}
		}

		// ------------------------------------------------------------------ buttons

		private static float LinkWidth(string text, float height) => G.ButtonWidth(text, ReNotesIcon.GitHub, 13, height, null, ReNotesIcon.None, null, false, 14f);

		private static bool TextButton(Rect r, string text, ReNotesIcon icon, G.Look look) => G.Button(r, text, icon, look, false, null, null, 13);

		private static void LinkButton(Rect r, string text, ReNotesIcon icon, string url, G.Look look)
		{
			if (TextButton(r, text, icon, look)) Application.OpenURL(url);
		}
	}
}
