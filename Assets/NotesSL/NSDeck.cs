using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using App.Live;
using App.LiveBase;
using App.LiveLogic;
using App.LiveLogic.Skill;
using App.Local;
using App.Master;
using App.SkillDescription;
using Fwk.Config;
using Fwk.Generic;
using Fwk.Localization;
using Fwk.Master;
using Newtonsoft.Json;
using UnityEngine;

namespace NotesSL
{
	/// <summary>
	/// The unit a song is played with: the song's own band, each member's best card, fully grown, and no support cards. The
	/// 卡组 settings change what the score is counted with, without picking cards: the total power, and each member's live
	/// skill and its level (the card is given that skill; MasterMemberCard.SetOfflineLiveSkill).
	/// </summary>
	public static class NSDeck
	{
		public sealed class Settings
		{
			/// <summary>Total power; 0 = the unit's own.</summary>
			public int Power;

			/// <summary>Live skill of each member; 0 = the card's own.</summary>
			public long[] Skills = new long[Members];

			/// <summary>Skill level of each member; 0 = the highest.</summary>
			public int[] Levels = new int[Members];

			[JsonIgnore]
			public bool IsDefault => Power == 0 && Skills.All(s => s == 0L) && Levels.All(l => l == 0);
		}

		public const int Members = 5;

		/// <summary>The member in the middle leads (LiveDataCreator: the leader skill is member 2's).</summary>
		public const int Leader = 2;

		public const int MinPower = 1000, MaxPower = 2000000;

		private const string Pref = "SL_DECK";

		private static Settings current;

		private static MasterLoader M => SingletonBase<MasterLoader>.Instance;

		public static Settings Current
		{
			get
			{
				if (current != null) return current;
				try
				{
					current = JsonConvert.DeserializeObject<Settings>(PlayerPrefs.GetString(Pref, string.Empty));
				}
				catch (JsonException ex)
				{
					Debug.LogException(ex);
				}
				current = current ?? new Settings();
				if (current.Skills?.Length != Members) current.Skills = new long[Members];
				if (current.Levels?.Length != Members) current.Levels = new int[Members];
				return current;
			}
		}

		public static void Save()
		{
			Settings s = Current;
			if (s.Power < 0) s.Power = 0;
			PlayerPrefs.SetString(Pref, JsonConvert.SerializeObject(s));
			PlayerPrefs.Save();
		}

		public static void Restore()
		{
			current = new Settings();
			Save();
		}

		/// <summary>The power the score is counted with: the one typed in, within what the game can count, or 0 for the unit's own.</summary>
		private static int ChosenPower => Current.Power > 0 ? Mathf.Clamp(Current.Power, MinPower, MaxPower) : 0;

		// ------------------------------------------------------------------ the unit

		private static readonly Dictionary<long, MasterMemberCard[]> cards = new Dictionary<long, MasterMemberCard[]>();
		private static readonly Dictionary<long, int> powers = new Dictionary<long, int>();

		/// <summary>The skills the master data gives the cards that were given another.</summary>
		private static readonly Dictionary<long, long> ownSkills = new Dictionary<long, long>();

		/// <summary>The master data was loaded again.</summary>
		public static void Reset()
		{
			cards.Clear();
			powers.Clear();
			ownSkills.Clear();
			choices = null;
		}

		/// <summary>The five cards for a song, by the band's members.</summary>
		public static MasterMemberCard[] Cards(NSSong song)
		{
			if (cards.TryGetValue(song.Id, out MasterMemberCard[] five)) return five;
			long band = song.Master.BandIDs.Count > 0 ? song.Master.BandIDs[0] : 0L;
			return cards[song.Id] = M.Get<MasterMemberCardBox>()
				.GroupBy(c => c.CharacterID)
				.Select(g => g.OrderByDescending(c => c.Rarity).ThenByDescending(c => c.PerformancePowerMax + c.TechnicPowerMax + c.VisualPowerMax).ThenByDescending(c => c.ID).First())
				.OrderByDescending(c => c.BandID == band).ThenBy(c => c.CharacterID)
				.Take(Members).ToArray();
		}

		private static long OwnSkill(MasterMemberCard card) => ownSkills.TryGetValue(card.ID, out long own) ? own : card.LiveSkillID;

		/// <summary>The skill member <paramref name="i"/> plays the song with.</summary>
		public static long SkillOf(NSSong song, int i) => Current.Skills[i] != 0L ? Current.Skills[i] : OwnSkill(Cards(song)[i]);

		public static int LevelOf(NSSong song, int i)
		{
			int max = MaxLevel(SkillOf(song, i));
			return Current.Levels[i] > 0 ? Mathf.Min(Current.Levels[i], max) : max;
		}

		/// <summary>Makes this the player's unit for the next live.</summary>
		public static void Use(NSSong song)
		{
			MasterMemberCard[] five = Cards(song);
			foreach (KeyValuePair<long, long> own in ownSkills) M.GetMemberCard(own.Key)?.SetOfflineLiveSkill(own.Value);
			for (int i = 0; i < five.Length; i++)
			{
				if (!ownSkills.ContainsKey(five[i].ID)) ownSkills[five[i].ID] = five[i].LiveSkillID;
				five[i].SetOfflineLiveSkill(SkillOf(song, i));
			}
			NSGame.Player.SetOfflineDeck(five.Select(c => c.ID).ToList(), Enumerable.Range(0, five.Length).Select(i => LevelOf(song, i)).ToList());
			LiveDataCreator.DeckPowerOverride = ChosenPower;
		}

		/// <summary>The unit's own power for a song (its type and tags count), as the game's live works it out.</summary>
		public static int OwnPower(NSSong song)
		{
			if (powers.TryGetValue(song.Id, out int power)) return power;
			powers[song.Id] = 0;
			try
			{
				Use(song);
				LiveDataCreator.DeckPowerOverride = 0;
				LiveRandom.GenerateAndSetSeed();
				IReadOnlyDeck deck = NSGame.Player.GetCurrentDeckByLiveMode(LiveMode.Solo);
				powers[song.Id] = LiveDataCreator.CreateMemberDataContainer(song.Id, 0, deck, new IReadOnlyList<int>[] { deck.MemberCardIDs }).SelfDeckTotalPower;
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
			}
			return powers[song.Id];
		}

		public static int Power(NSSong song) => ChosenPower > 0 ? ChosenPower : OwnPower(song);

		// ------------------------------------------------------------------ skills

		private static List<MasterLiveSkill> choices;

		/// <summary>Every live skill a card has, the strongest first within its kind.</summary>
		public static List<MasterLiveSkill> Choices => choices ?? (choices = M.Get<MasterMemberCardBox>().Select(OwnSkill).Where(id => id > 0L).Distinct()
			.Select(id => M.GetLiveSkill(id)).Where(s => s != null).OrderBy(s => Name(s)).ThenByDescending(s => TopValue(s.Id)).ToList());

		private static int TopValue(long skill) => M.Get<MasterLiveSkillEffectBox>().GetByLiveSkillId(skill).Max(e => e.EffectValue);

		public static int MaxLevel(long skill) => skill > 0L ? M.Get<MasterLiveSkillEffectBox>().GetMaxLevelEffect(skill).Level : 1;

		private static string Text(string id) => ((IMasterLocalizationLoader)SingletonBase<Common.Master.MasterLoader>.Instance).GetLocalizedText(id, LanguageMode.SimplifiedChinese) ?? string.Empty;

		/// <summary>得分UP, 得分UP (PERFECT), 得分UP（LIFE加成）.</summary>
		public static string Name(MasterLiveSkill s) => s == null ? "没有技能" : OneLine(Text(s.NameTextID));

		/// <summary>The skill's description at a level, as the game's card screens write it, on one line.</summary>
		public static string Describe(MasterLiveSkill s, int level) => s == null ? string.Empty : Describe(s.DescriptionTextFormatID, s.GetSkillEffectsByLevel(level).ToArray());

		/// <summary>The leader's own skill at its highest level.</summary>
		public static string DescribeLeader(NSSong song)
		{
			MasterLeaderSkill s = Cards(song)[Leader].LeaderSkill;
			return s == null ? null : Describe(s.DescriptionTextFormatID, s.GetSkillEffectsByLevel(MasterLeaderSkill.MaxLevel));
		}

		private static readonly Dictionary<string, string> described = new Dictionary<string, string>();

		private static string Describe<T>(string format, IReadOnlyList<T> effects) where T : ISkillEffectData
		{
			string key = format + "|" + string.Join(",", effects.Select(e => e.EffectValue));
			if (described.TryGetValue(key, out string text)) return text;
			return described[key] = OneLine(SkillTextFormatter.RenderEffects(Text(format), effects));
		}

		private static string OneLine(string text) => Regex.Replace(Regex.Replace(text ?? string.Empty, "<[^>]*>", string.Empty), @"\s+", " ").Trim();

		public static string MemberName(MasterMemberCard card) => card.Character?.ShortName is string s && s.Length > 0 ? s : card.Character?.Name ?? "#" + card.CharacterID;
	}
}
