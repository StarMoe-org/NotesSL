using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using App.Live;
using App.LiveBase;
using App.LiveLogic;
using App.Local;
using App.Options;
using Cysharp.Threading.Tasks;
using FTLiveSimulator;
using Fwk.GameLoop;
using Fwk.Generic;
using ReNotes;
using UnityEngine;

namespace NotesSL
{
	/// <summary>
	/// From the start screen into the game's own solo live and back: sets what the game's live reads (song, difficulty, unit),
	/// downloads what this song needs, changes to the live's scene, and keeps the result for the start screen.
	/// </summary>
	public static class NSLaunch
	{
		/// <summary>How the last live ended.</summary>
		public sealed class Outcome
		{
			public NSSong Song;
			public LiveDifficulty Difficulty;
			public bool Auto;
			/// <summary>False when it was left before the end.</summary>
			public bool Finished;
			public int Score, MaxCombo, Life, Just, Perfect, Great, Good, Bad, Miss;
			/// <summary>Of the notes that were no PERFECT, how many were pressed early and late.</summary>
			public int Fast, Late;
			/// <summary>The power the score was counted with.</summary>
			public int Power;
			/// <summary>Every note with how early or late it was pressed; null for an auto play.</summary>
			public NSTiming.Data Notes;
			public bool FullCombo, AllPerfect;
		}

		private static Outcome playing;

		public static bool InLive => playing != null;

		public static bool IsAuto => playing != null && playing.Auto;

		/// <summary>Where the start screen's own download reports to; null while the live's loading screen shows it.</summary>
		private static Action<string, float> report;

		public static async UniTask PrepareAsync(NSSong song, LiveDifficulty difficulty, bool auto, Action<string, float> onProgress, CancellationToken ct)
		{
			LocalData local = SingletonBase<LocalData>.Instance;
			NSDeck.Use(song);
			local.PersistData.SetSelectedLiveMusicID(song.Id);
			local.PersistData.SetLiveDifficulty(difficulty);
			local.PersistData.SetLatestLiveScreenMode(LiveScreenModeUtility.GetUsableScreenMode(song.Id, NSSettings.Screen));
			local.Cache.SetPlayLiveMode(LiveMode.Solo);
			local.Cache.SetPlaySoloLiveMode(SoloLiveMode.FreeLive);
			local.Cache.SetIsAutoLive(auto);
			// JUST exists only in 激奏 and with some skills; a solo live's best is PERFECT.
			local.Cache.SetAutoJudgement(NoteSimulateJudgement.Perfect);
			report = onProgress;
			try
			{
				await DownloadSongAsync(song, ct);
			}
			finally
			{
				report = null;
			}
		}

		/// <summary>The live's own download step (LiveResourceLoadStateNodeBase), run ahead on the same data.</summary>
		private static async UniTask DownloadSongAsync(NSSong song, CancellationToken ct)
		{
			LiveRandom.GenerateAndSetSeed();
			IReadOnlyLiveBootData boot = LiveDataCreator.CreateBootData();
			var data = new LiveDataContainer();
			IMemberDataContainer members = SoloLiveDataSetupNode.CreateMemberDataContainerStatic(boot);
			LiveDataSetupNodeBase.PopulateLiveDataContainer(data, members, SoloLiveDataSetupNode.CreateSkillDataContainerStatic(members));
			LiveResourceLoadParameter need = LiveResourceLoadStateNodeBase.CreateCommonLoadParameter(boot.Music.UseMusic.MasterId, data.MusicScoreData, data.MemberDataContainer, data.SkillDataContainer,
				data.LiveCharacterDictionary, boot.Gameplay.LivePlaySettings.IsGekisouEnabled, boot.View.LiveGekisouViewSettings.GekisouEffectMode, boot.View.LiveViewSettings.IsShowLiveSkillEffect,
				boot.Gameplay.LivePlaySettings.LiveMode, boot.View.LiveViewSettings.NoteSkinId, boot.View.LiveViewSettings.NoteEffectSkinId, boot.View.LiveViewSettings.LiveSkinId,
				boot.View.LiveViewSettings.ScreenMode, boot.View.LiveViewSettings.MvQuality);
			need.CurrentQuality = boot.View.CurrentLiveQuality;
			// The page has its own copies of the sounds (NSWebAudio).
			List<string> sounds = ReNotesWeb.Active ? new List<string>() : LiveSoundCueSheetLoader.GetSeAndVoiceCueSheetAddresses(boot, data);
			long music = boot.Music.UseMusic.MusicMasterSoundId;
			if (music > 0 && !ReNotesWeb.Active) sounds.Add(LiveSoundCueSheetLoader.GetCueSheetAddressFromSoundId(music));
			// The other difficulties' charts are small, and with them the whole song can be played offline.
			sounds.AddRange(NSSong.Difficulties.Select(d => song.Chart(d)).Where(a => a != null));
			using var loader = new LiveResourceLoader();
			await loader.DownloadLiveAssets(need, ct, sounds);
		}

		/// <summary>LiveResourceLoader.Downloader: the addresses the game collected, fetched from the CDN by ReNotesCdn.</summary>
		public static UniTask DownloadAsync(LiveResourceLoader loader, IReadOnlyList<string> addresses, CancellationToken ct)
		{
			Action<string, float> panel = report;
			return ReNotesCdn.PrepareAsync(addresses, (text, progress, bytes, total) =>
			{
				if (panel != null) panel(text, progress);
				else loader.OnProgress(progress, bytes, total);
			}, ct);
		}

		public static void Start(NSSong song, LiveDifficulty difficulty, bool auto)
		{
			playing = new Outcome { Song = song, Difficulty = difficulty, Auto = auto };
			NSTiming.Reset();
			SingletonBehaviour<GameSceneManager>.Instance.ChangeScene(NSScenes.Live);
		}

		/// <summary>LiveEntryPoint.SoloLiveCompleted: the live was played to its end.</summary>
		public static void OnCompleted(IReadOnlyLiveResult result)
		{
			if (playing == null) return;
			(int miss, int bad, int good, int great, int perfect, int just) = result.JudgementCountTuple;
			playing.Finished = true;
			playing.Score = result.SoloScore;
			playing.MaxCombo = result.MaxCombo;
			playing.Life = result.Life;
			playing.Miss = miss;
			playing.Bad = bad;
			playing.Good = good;
			playing.Great = great;
			playing.Perfect = perfect;
			playing.Just = just;
			playing.FullCombo = result.IsFullCombo;
			playing.AllPerfect = result.IsAllPerfect;
			playing.Power = result.DeckTotalPower;
			foreach (NoteSimulateJudgement j in new[] { NoteSimulateJudgement.Great, NoteSimulateJudgement.Good, NoteSimulateJudgement.Bad })
			{
				if (!result.JudgementTimingCountDictionary.TryGetValue(j, out IReadOnlyDictionary<NoteSimulateJudgementTiming, int> timings)) continue;
				playing.Fast += timings.GetValueOrDefault(NoteSimulateJudgementTiming.Fast);
				playing.Late += timings.GetValueOrDefault(NoteSimulateJudgementTiming.Late);
			}
			playing.Notes = playing.Auto ? null : NSTiming.Take();
			Debug.Log($"[NotesSL] finished {playing.Song.Id} {playing.Difficulty} auto={playing.Auto} score={playing.Score} combo={playing.MaxCombo} just={just} perfect={perfect} great={great} good={good} bad={bad} miss={miss} power={playing.Power} pressed={(playing.Notes == null ? 0 : NSTiming.Summarize(playing.Notes.O).N)}");
		}

		public static Outcome TakeOutcome()
		{
			Outcome o = playing;
			playing = null;
			return o;
		}
	}
}
