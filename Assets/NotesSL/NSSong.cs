using System;
using System.Collections.Generic;
using System.Linq;
using App.Live;
using App.LiveBase;
using App.Master;
using Fwk.Config;
using Fwk.Generic;
using Fwk.Localization;
using Fwk.Master;
using ReNotes;
using UnityEngine;

namespace NotesSL
{
	/// <summary>A song of the master data with its texts looked up once, for the list.</summary>
	public sealed class NSSong
	{
		public static readonly LiveDifficulty[] Difficulties = { LiveDifficulty.Easy, LiveDifficulty.Normal, LiveDifficulty.Hard, LiveDifficulty.Expert };

		private static readonly Color[] Colors = { ReNotesGui.Hex(0x3FA9F5), ReNotesGui.Hex(0x4FC46A), ReNotesGui.Hex(0xFFB019), ReNotesGui.Hex(0xFF4C5B) };

		/// <summary><c>Other</c>: the title in another of the game's languages; <c>Search</c>: every name of it, in small letters.</summary>
		public readonly long Id;
		public readonly MasterLiveMusic Master;
		public readonly string Title, Other, Band, Credits, Search;
		public readonly DateTime Start;

		public NSSong(MasterLiveMusic master)
		{
			Master = master;
			Id = master.MasterId;
			Title = Clean(master.MusicName) ?? "#" + Id;
			Band = Clean(master.BandNameText) ?? string.Empty;
			Start = master.HasStartAt ? master.StartAtUtc : DateTime.MinValue;
			var credits = new List<string>();
			void Add(string role, string name)
			{
				if (Clean(name) is string n && n != "-") credits.Add(role + " " + n);
			}
			Add("作词", master.LyricistText);
			Add("作曲", master.ComposerText);
			Add("编曲", master.ArrangerText);
			Credits = string.Join(" · ", credits);
			var names = new List<string> { Id.ToString(), Title, Band, Credits };
			IMasterLocalizationLoader texts = SingletonBase<Common.Master.MasterLoader>.Instance;
			foreach (LanguageMode language in Enum.GetValues(typeof(LanguageMode))) names.Add(texts.GetLocalizedText(master.TitleTextID, language));
			Other = names.Skip(4).Select(Clean).FirstOrDefault(n => n != null && n != Title);
			Search = string.Join("\n", names).ToLowerInvariant();
		}

		private static string Clean(string text)
		{
			text = text?.Replace("\n", " ").Trim();
			return string.IsNullOrEmpty(text) ? null : text;
		}

		public bool Has(LiveDifficulty d) => Master.ExistsDifficulty(d);

		public int Level(LiveDifficulty d) => Has(d) ? Master.GetMusicScoreDisplayLevelInt(d) : 0;

		/// <summary>The address of the chart, or null when there is none of that difficulty.</summary>
		public string Chart(LiveDifficulty d) => Has(d) ? LiveAddressablePath.GetMusicScorePath(SingletonBase<MasterLoader>.Instance.GetLiveMusicScore(Master.GetMusicScoreIdFromDifficulty(d))?.MusicScoreTextFileName) : null;

		public int Notes(LiveDifficulty d) => Has(d) ? SingletonBase<MasterLoader>.Instance.GetLiveMusicScore(Master.GetMusicScoreIdFromDifficulty(d))?.FullComboCount ?? 0 : 0;

		public static string Label(LiveDifficulty d) => d.ToString().ToUpperInvariant();

		public static Color ColorOf(LiveDifficulty d) => Colors[Mathf.Clamp((int)d, 0, Colors.Length - 1)];

		public string Rank(int score) => RankOf(score) is LiveScoreRank rank && rank != LiveScoreRank.None ? rank.ToString() : string.Empty;

		public LiveScoreRank RankOf(int score)
		{
			LiveScoreRank rank = LiveScoreRank.None;
			foreach (MasterLiveScoreRank r in Master.GetMasterLiveScoreRanks())
			{
				if (score >= r.RequiredScore && r.LiveScoreRank > rank) rank = r.LiveScoreRank;
			}
			return rank;
		}
	}
}
