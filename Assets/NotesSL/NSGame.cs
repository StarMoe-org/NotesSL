using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using App;
using App.Config;
using App.Local;
using App.Master;
using Cysharp.Threading.Tasks;
using Fwk.Generic;
using Fwk.Localization;
using Fwk.Master;
using Fwk.Sound;
using ReNotes;
using UnityEngine;

namespace NotesSL
{
	/// <summary>
	/// The game's data for the start screen and the live: the master data from GitHub, the asset catalog from the game's CDN
	/// (both ReNotes.Common), loaded into the game's own managers, and a local player who owns every song.
	/// </summary>
	public static class NSGame
	{
		public static IMasterLoader[] MasterLoaders => new IMasterLoader[]
		{
			SingletonBase<MasterLoader>.Instance, SingletonBase<Common.Master.MasterLoader>.Instance
		};

		public static readonly string[] Steps = { "版本", "主数据", "资源目录", "载入" };

		/// <summary>Everything is loaded: songs can be listed and played.</summary>
		public static bool Ready { get; private set; }

		public static ReNotesMaster.Version Version => ReNotesMaster.Current;

		public static Player Player => SingletonBase<LocalData>.Instance.Cache.Player;

		/// <summary>With an earlier sync to fall back on, the wait for the first answer is this long.</summary>
		private const float OfflineAfterSeconds = 12f;

		private static string loaded;

		/// <summary>
		/// Syncs with GitHub and the CDN and loads what came; without a network, what the last sync left. Null when online,
		/// otherwise why not.
		/// </summary>
		public static async UniTask<string> SyncAsync(ReNotesLauncher launcher, CancellationToken ct)
		{
			void At(int step, string text)
			{
				launcher.Step = step;
				launcher.Progress = 0f;
				launcher.Status = text;
			}
			string offline = null;
			ReNotesHttp.Offline = false;
			try
			{
				At(0, "查询数据版本");
				ReNotesMaster.Version version = await ReNotesMaster.FetchVersionAsync(ReNotesMaster.LoadLast() != null ? OfflineAfterSeconds : 0f, ct);
				At(1, "下载主数据");
				await ReNotesMaster.SyncAsync(version, (done, total) =>
				{
					launcher.Status = $"下载主数据 {done}/{total}";
					launcher.Progress = (float)done / Mathf.Max(1, total);
				}, ct);
				At(2, "下载资源目录");
				await ReNotesCdn.LoadCatalogAsync(version, true, bytes => launcher.Status = $"下载资源目录 {bytes / 1048576f:0.0} MB", ct);
			}
			catch (Exception ex) when (!(ex is OperationCanceledException))
			{
				Debug.LogWarning("[NotesSL] sync: " + ex);
				ReNotesMaster.Version last = ReNotesMaster.LoadLast();
				if (last == null) throw;
				offline = ReNotesErrors.Describe(ex);
				ReNotesHttp.Offline = true;
				ReNotesMaster.Use(last);
				await ReNotesCdn.LoadCatalogAsync(last, false, null, ct);
			}
			At(3, "载入游戏数据");
			await LoadAsync(ct);
			return offline;
		}

		private static async UniTask LoadAsync(CancellationToken ct)
		{
			if (loaded == Version.Master)
			{
				Ready = true;
				return;
			}
			Ready = false;
			var tasks = new List<UniTask>();
			foreach (IMasterLoader loader in MasterLoaders)
			{
				loader.Unload();
				foreach (MasterLoadPhase phase in new[] { MasterLoadPhase.First, MasterLoadPhase.Second, MasterLoadPhase.Third, MasterLoadPhase.Fourth }) tasks.AddRange(loader.GetLoadTasks(phase));
			}
			await UniTask.WhenAll(tasks);
			ct.ThrowIfCancellationRequested();
			SingletonCardParameterCalculator.Release();
			SingletonCardParameterCalculator.Initialize(SingletonBase<MasterLoader>.Instance);
			await SingletonBehaviour<LocalizeManager>.Instance.SetupAsync(SingletonBase<Common.Master.MasterLoader>.Instance, AppConfig.Instance.GetLanguageMode(), ct);
			await SingletonBehaviour<SoundManager>.Instance.SetupAsync(MasterSoundCueSheetConstants.InitialSystemIds, ct);
			Player.Setup(SingletonBase<LocalData>.Instance.Save);
			NSDeck.Reset();
			loaded = Version.Master;
			Ready = true;
		}

		// ------------------------------------------------------------------ songs

		/// <summary>Songs that are out and have a chart, newest first.</summary>
		public static List<NSSong> Songs()
		{
			DateTime now = DateTime.UtcNow;
			return SingletonBase<MasterLoader>.Instance.Get<MasterLiveMusicBox>()
				.Where(m => NSSong.Difficulties.Any(m.ExistsDifficulty) && (!m.HasStartAt || m.StartAtUtc <= now))
				.Select(m => new NSSong(m)).OrderByDescending(s => s.Start).ThenByDescending(s => s.Id).ToList();
		}

		public static List<(long id, string name)> Bands() =>
			SingletonBase<MasterLoader>.Instance.Get<MasterBandBox>().Select(b => (b.GetMasterID(), b.Name)).Where(b => !string.IsNullOrEmpty(b.Name)).ToList();
	}
}
