using System.Linq;
using App.Master;
using Fwk.Generic;
using ReNotes;
using UnityEngine;
using EventType = UnityEngine.EventType;
using G = ReNotes.ReNotesGui;

namespace NotesSL
{
	/// <summary>
	/// 卡组 (NSDeck): on the song's page what the unit is — its power, members and their skills — and in the settings the
	/// power and the skills themselves.
	/// </summary>
	public sealed partial class NSBootDashboard
	{
		/// <summary>The member whose skill picker (a dialog over the page) is open, or −1.</summary>
		private int deckPick = -1;

		private Vector2 deckPickScroll;

		private string powerText;

		internal static MasterLiveSkill LiveSkill(long id) => id > 0L ? SingletonBase<MasterLoader>.Instance.GetLiveSkill(id) : null;

		/// <summary>The remote control changed the unit: the settings show it.</summary>
		internal void DeckChanged() => powerText = null;

		/// <summary>The unit in short on the song's page, with the way to its settings.</summary>
		private void DrawDeckSummary(ref G.Column col, NSSong song)
		{
			col.Space(10f);
			Rect head = col.Take(30f, 8f);
			float change = G.ButtonWidth("调整", ReNotesIcon.None, 13, head.height, null, ReNotesIcon.ChevronRight);
			Heading(new Rect(head.x, head.y, head.width - change - 8f, head.height), "卡组", null);
			if (G.Button(new Rect(head.xMax - change, head.y, change, head.height), "调整", ReNotesIcon.None, G.Look.Outline, false, "综合力、技能和技能等级", null, 13, ReNotesIcon.ChevronRight)) OpenSettings(PageDeck);
			Rect r = col.Take(30f, 4f);
			G.Line(new Rect(r.x, r.y, r.width * 0.5f, r.height), "综合力", 14, G.TextDim);
			G.Text(new Rect(r.x, r.y, r.width, r.height), NSDeck.Power(song).ToString("N0"), 18, G.TextColor, true, TextAnchor.MiddleRight, false, ReNotesFont.Display);
			MasterMemberCard[] cards = NSDeck.Cards(song);
			float name = Mathf.Min(col.W * 0.4f, cards.Max(c => G.Measure(NSDeck.MemberName(c), 13)) + 12f);
			for (int i = 0; i < cards.Length; i++)
			{
				MasterLiveSkill skill = LiveSkill(NSDeck.SkillOf(song, i));
				int level = NSDeck.LevelOf(song, i);
				Rect row = col.Take(22f, 0f);
				FitLabel(new Rect(row.x, row.y, name - 8f, row.height), NSDeck.MemberName(cards[i]), 13, G.TextColor);
				G.Line(new Rect(row.x + name, row.y, row.width - name, row.height), NSDeck.Name(skill) + " Lv " + level, 13, G.TextDim, false, TextAnchor.MiddleRight);
				string effect = NSDeck.Describe(skill, level);
				G.Paragraph(col.Take(G.ParagraphHeight(effect, 12, col.W), 6f), effect, 12, G.TextFaint);
			}
			string leader = NSDeck.DescribeLeader(song);
			if (leader != null)
			{
				string text = "队长 " + NSDeck.MemberName(cards[NSDeck.Leader]) + "：" + leader;
				G.Paragraph(col.Take(G.ParagraphHeight(text, 12, col.W), 6f), text, 12, G.TextFaint);
			}
		}

		private void DrawDeckSettings(ref G.Column col, NSSong song)
		{
			NSDeck.Settings set = NSDeck.Current;
			Heading(col.Take(24f, 8f), "卡组", "综合力和技能直接设，不用选卡");

			Rect r = col.Take(44f, 2f);
			float labelWidth = Mathf.Min(120f, r.width * 0.4f);
			FitLabel(new Rect(r.x, r.y, labelWidth - 6f, r.height), "综合力", 14, G.TextColor);
			if (powerText == null) powerText = set.Power > 0 ? set.Power.ToString() : string.Empty;
			string typed = G.TextField(new Rect(r.x + labelWidth, r.y + 2f, r.width - labelWidth, r.height - 4f), "sl-deck-power", powerText, 7,
				"自动 " + NSDeck.OwnPower(song).ToString("N0"), ReNotesIcon.None, ReNotesFont.Mono);
			if (typed != powerText)
			{
				powerText = new string(typed.Where(char.IsDigit).ToArray());
				int.TryParse(powerText, out int power);
				set.Power = power;
				NSDeck.Save();
			}
			G.Line(col.Take(18f, 10f), set.Power > 0
				? $"分数按综合力 {NSDeck.Power(song):N0} 计算（{NSDeck.MinPower:N0}–{NSDeck.MaxPower:N0}）"
				: "留空 = 自动：歌曲所属乐队的五张满养成卡，不带支援卡", 12, G.TextFaint);

			for (int i = 0; i < NSDeck.Members; i++) DrawDeckMember(ref col, set, song, i);
			string note = "技能跟着位置走，换歌时乐队成员会变，选好的技能不变。没选的用卡片自己的技能。";
			G.Paragraph(col.Take(G.ParagraphHeight(note, 12, col.W), 8f), note, 12, G.TextFaint);
			if (set.IsDefault) return;
			Rect reset = col.Take(G.ControlHeight, 6f);
			if (G.Button(new Rect(reset.x, reset.y, Mathf.Min(180f, reset.width), reset.height), "恢复默认卡组", ReNotesIcon.None, G.Look.Outline))
			{
				NSDeck.Restore();
				powerText = string.Empty;
			}
		}

		private void DrawDeckMember(ref G.Column col, NSDeck.Settings set, NSSong song, int i)
		{
			long id = NSDeck.SkillOf(song, i);
			MasterLiveSkill skill = LiveSkill(id);
			int max = NSDeck.MaxLevel(id), level = NSDeck.LevelOf(song, i);

			Rect r = col.Take(44f, 4f);
			float labelWidth = Mathf.Min(120f, r.width * 0.4f);
			FitLabel(new Rect(r.x, r.y, labelWidth - 6f, r.height), NSDeck.MemberName(NSDeck.Cards(song)[i]) + (i == NSDeck.Leader ? "（队长）" : string.Empty), 14, G.TextColor);
			string text = NSDeck.Name(skill) + (set.Skills[i] == 0L ? "（默认）" : string.Empty) + " · " + NSDeck.Describe(skill, level);
			// The kit's button cuts the text to its room itself and then shows the whole of it as the tip.
			if (G.Button(new Rect(r.x + labelWidth, r.y + 2f, r.width - labelWidth, r.height - 4f), text, ReNotesIcon.None, G.Look.Panel, false, null, null, 13, ReNotesIcon.ChevronRight))
			{
				deckPick = i;
				deckPickScroll = Vector2.zero;
			}
			if (max < 2) return;
			Rect lv = col.Take(36f, 6f);
			string[] labels = Enumerable.Range(1, max).Select(n => "Lv " + n).ToArray();
			int picked = G.Segmented(new Rect(lv.x + labelWidth, lv.y + 2f, lv.width - labelWidth, lv.height - 4f), labels, level - 1, 13);
			if (picked < 0 || picked == level - 1) return;
			set.Levels[i] = picked + 1 == max ? 0 : picked + 1;
			NSDeck.Save();
		}

		/// <summary>
		/// The skill picker of member <see cref="deckPick"/>, over the darkened page (the launcher's app dialog): picking a
		/// skill or tapping outside closes it.
		/// </summary>
		private void DrawSkillPicker()
		{
			NSDeck.Settings set = NSDeck.Current;
			int i = deckPick;
			const float head = 52f;
			var choices = NSDeck.Choices;
			int LevelFor(MasterLiveSkill c) => set.Levels[i] > 0 ? Mathf.Min(set.Levels[i], NSDeck.MaxLevel(c.Id)) : NSDeck.MaxLevel(c.Id);
			Rect full = G.Area;
			float w = Mathf.Min(620f, full.width - 32f);
			// The whole effect shows: a touch screen has no tip for what is cut.
			(long id, string name, string text, float height)[] rows = new[] { (0L, "默认", "用卡片自己的技能", 58f) }.Concat(choices.Select(c =>
			{
				string text = NSDeck.Describe(c, LevelFor(c));
				return (c.Id, NSDeck.Name(c) + " · Lv " + LevelFor(c), text, 40f + G.ParagraphHeight(text, 12, w - 64f));
			})).ToArray();
			float content = rows.Sum(x => x.height);
			float h = Mathf.Min(head + content + 16f, full.height - 32f);
			Rect panel = new Rect(full.center.x - w / 2f, full.center.y - h / 2f, w, h);
			Event e = Event.current;
			if (e.type == EventType.MouseDown && !panel.Contains(e.mousePosition))
			{
				deckPick = -1;
				e.Use();
				return;
			}
			G.FloatingPanel(panel, 20f);
			G.Text(new Rect(panel.x + 20f, panel.y, panel.width - 80f, head), "选择技能 · " + NSDeck.MemberName(NSDeck.Cards(current)[i]), 16, G.TextColor, true);
			if (G.Button(new Rect(panel.xMax - 48f, panel.y + 10f, 36f, 32f), null, ReNotesIcon.Close, G.Look.Ghost, false, "关闭"))
			{
				deckPick = -1;
				return;
			}
			Rect view = new Rect(panel.x + 10f, panel.y + head, panel.width - 20f, panel.height - head - 10f);
			float width = G.BeginScroll(31, view, ref deckPickScroll, content);
			long picked = -1L;
			float y = 0f;
			for (int k = 0; k < rows.Length; k++)
			{
				(long id, string name, string text, float height) = rows[k];
				if (SkillRow(new Rect(0f, y, width, height - 4f), name, text, set.Skills[i] == id, 0x5D00 + k)) picked = id;
				y += height;
			}
			G.EndScroll();
			if (picked < 0L) return;
			set.Skills[i] = picked;
			deckPick = -1;
			NSDeck.Save();
		}

		private static bool SkillRow(Rect r, string name, string text, bool on, int hint)
		{
			bool hit = G.ListRow(r, on, hint);
			G.Line(new Rect(r.x + 12f, r.y + 6f, r.width - 24f, 22f), name, 14, G.TextColor, on);
			G.Paragraph(new Rect(r.x + 12f, r.y + 29f, r.width - 24f, r.height - 29f), text, 12, G.TextDim);
			return hit;
		}
	}
}
