using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using App.LiveBase;
using Cysharp.Threading.Tasks;
using ReNotes;
using UnityEngine;
using G = ReNotes.ReNotesGui;

namespace NotesSL
{
	/// <summary>
	/// Start screen: syncs the master data and the asset catalog, picks a song and its difficulty, sets the game's own live
	/// options, then plays the song in the game's live. The frame, the sync state and the settings page are ReNotesLauncher's.
	/// </summary>
	public sealed partial class NSBootDashboard : MonoBehaviour
	{
		private const string PrefSong = "SL_LAST_SONG", PrefDifficulty = "SL_LAST_DIFFICULTY";

		public static NSBootDashboard Instance { get; private set; }

		private ReNotesLauncher launcher;
		private readonly NSJackets jackets = new NSJackets();
		private readonly NSPreview preview = new NSPreview();

		private enum Tab
		{
			Songs, Stats
		}

		private static readonly string[] TabNames = { "歌曲", "统计" };

		private Tab tab;

		/// <summary>The screen shows; false while the live runs.</summary>
		private bool open = true;
		private bool booted;
		private bool ready;

		private List<NSSong> songs = new List<NSSong>();
		private NSSong current;
		private LiveDifficulty difficulty = LiveDifficulty.Expert;
		private NSLaunch.Outcome last;
		private bool lastIsBest;
		/// <summary>The last live in the statistics; null for an auto play or one left before the end.</summary>
		private NSStats.Play lastPlay;

		public static NSBootDashboard Create()
		{
			if (Instance != null) return Instance;
			var go = new GameObject("NotesSL");
			DontDestroyOnLoad(go);
			go.AddComponent<NSKeys>();
			return Instance = go.AddComponent<NSBootDashboard>();
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
		private static void RegisterRemote()
		{
			ReNotesRemote.App = new NSRemoteTools();
		}

		private void Awake()
		{
			launcher = new ReNotesLauncher(new ReNotesLauncher.Host
			{
				Page = "歌曲",
				MasterUrl = () => ReNotesMaster.Url,
				SetMasterUrl = url => ReNotesMaster.Url = url,
				SourceNames = ReNotesMaster.SourceNames,
				SourceUrls = ReNotesMaster.SourceUrls,
				Sync = _ => Sync(),
				CacheCleaned = jackets.Retry,
				RemoteCan = "选歌、开始演奏或自动演奏、改演奏设置和卡组、看成绩和统计、截图",
				CacheNote = "歌曲第一次演奏时才下载它要用的文件，之后离线也能玩。",
				AssetNote = "游戏资源从官方 CDN 下载"
			});
			difficulty = (LiveDifficulty)Mathf.Clamp(PlayerPrefs.GetInt(PrefDifficulty, (int)LiveDifficulty.Expert), 0, (int)LiveDifficulty.Expert);
			Screen.sleepTimeout = SleepTimeout.NeverSleep;
		}

		private void OnDestroy()
		{
			launcher.Dispose();
			if (Instance == this) Instance = null;
		}

		// ------------------------------------------------------------------ coming and going

		/// <summary>The game's managers are up, or a live has ended: the screen takes over.</summary>
		public void Open()
		{
			open = true;
			NSLaunch.Outcome outcome = NSLaunch.TakeOutcome();
			if (outcome != null)
			{
				last = outcome;
				showLast = true;
			}
			if (!booted)
			{
				booted = true;
				Sync();
				return;
			}
			launcher.Status = readyText;
			if (last == null) return;
			bool counts = outcome != null && last.Finished && !last.Auto;
			lastIsBest = counts && NSRecords.Add(last);
			lastPlay = counts ? NSStats.Add(last) : null;
			locate = true;
		}

		public void Close()
		{
			open = false;
			preview.Close();
			GUIUtility.keyboardControl = 0;
		}

		public void BootFailed(Exception ex)
		{
			launcher.Net = ReNotesLauncher.NetState.Failed;
			launcher.Say("启动失败：" + ReNotesErrors.Describe(ex), ReNotesToastKind.Error);
		}

		private void Sync()
		{
			if (!booted) return;
			launcher.Run("正在同步", true, SyncCore, NSGame.Steps).Forget();
		}

		private async UniTask SyncCore(CancellationToken ct)
		{
			ready = false;
			string offline = await NSGame.SyncAsync(launcher, ct);
			launcher.Net = offline == null ? ReNotesLauncher.NetState.Online : ReNotesLauncher.NetState.Offline;
			BuildSongs();
			jackets.Retry();
			ready = true;
			readyText = offline == null ? $"就绪  资源 {NSGame.Version.Asset}  {songs.Count} 首歌" : "离线：只能玩已下载的歌曲。" + offline;
			launcher.Status = readyText;
		}

		private string readyText = string.Empty;

		private void BuildSongs()
		{
			songs = NSGame.Songs();
			bands = NSGame.Bands();
			shownFor = null;
			long id = current?.Id ?? long.Parse(PlayerPrefs.GetString(PrefSong, "0"));
			current = songs.FirstOrDefault(s => s.Id == id) ?? songs.FirstOrDefault();
			locate = true;
		}

		// ------------------------------------------------------------------ picking and playing

		private void Select(NSSong song)
		{
			current = song;
			detailScroll = Vector2.zero;
			SavePicks();
		}

		private void SavePicks()
		{
			if (current != null) PlayerPrefs.SetString(PrefSong, current.Id.ToString());
			PlayerPrefs.SetInt(PrefDifficulty, (int)difficulty);
			PlayerPrefs.Save();
		}

		/// <summary>Downloads what the song needs, then starts it. Null when it is on its way, otherwise why not.</summary>
		private string Play(bool auto)
		{
			if (launcher.Busy) return "正在忙：" + launcher.Status;
			if (!ready || current == null) return "列表还没准备好";
			if (!current.Has(difficulty)) return "这首歌没有这个难度";
			SavePicks();
			NSSong song = current;
			LiveDifficulty d = difficulty;
			launcher.Run("准备演奏", false, async ct =>
			{
				await NSLaunch.PrepareAsync(song, d, auto, (text, p) =>
				{
					launcher.Status = text;
					launcher.Progress = p;
				}, ct);
				launcher.SetStatus("进入演奏", false);
				NSLaunch.Start(song, d, auto);
			}).Forget();
			return null;
		}

		// ------------------------------------------------------------------ for the remote control

		public ReNotesLauncher Launcher => launcher;
		public bool IsReady => ready;
		public bool IsOpen => open;
		public NSLaunch.Outcome LastOutcome => last;
		public NSStats.Play LastPlay => lastPlay;
		public NSSong Previewing => preview.Playing;
		public IReadOnlyList<NSSong> Songs => songs;
		public NSSong Current => current;
		public LiveDifficulty Difficulty => difficulty;

		public List<NSSong> Find(string query)
		{
			query = (query ?? string.Empty).Trim().ToLowerInvariant();
			return query.Length == 0 ? songs.ToList() : songs.Where(s => s.Search.Contains(query)).ToList();
		}

		/// <summary>The screen's own steps: pick, then play. Null when it starts.</summary>
		public string RemotePlay(long id, LiveDifficulty? d, bool auto)
		{
			if (!open) return "演奏正在进行";
			if (launcher.Busy) return "正在忙：" + launcher.Status;
			NSSong song = songs.FirstOrDefault(s => s.Id == id);
			if (song == null) return ready ? $"没有编号为 {id} 的歌（用 list_songs 查）" : "列表还没准备好（等同步完成）";
			launcher.Page = 0;
			settingsOpen = filterOpen = false;
			deckPick = -1;
			CloseShare();
			tab = Tab.Songs;
			if (current != song) Select(song);
			if (d.HasValue) difficulty = d.Value;
			locate = true;
			return Play(auto);
		}

		// ------------------------------------------------------------------ frame

		private void Update()
		{
			if (!open) return;
			if (ReNotesInput.KeyDown(KeyCode.Escape))
			{
				if (ReNotesInput.Typing || !CloseOnTop()) launcher.Back();
			}
			preview.Tick(Heard);
			if (ready && !launcher.Busy) jackets.Tick();
		}

		/// <summary>The song to be heard (试听): the picked one, while the songs are open and nothing is loading.</summary>
		private NSSong Heard => NSPreview.On && ready && focused && !launcher.Busy && launcher.Page == 0 && tab == Tab.Songs ? current : null;

		private bool focused = true;

		private void OnApplicationFocus(bool focus)
		{
			focused = focus;
			if (focus) return;
			if (open) preview.Tick(null); // Android stops calling Update here
			else NSTiming.Background(); // the game pauses for this too
		}

		private void OnApplicationPause(bool paused)
		{
			if (paused && !open) NSTiming.Background();
		}

		/// <summary>Escape: closes what is open over the song page; false when nothing is.</summary>
		private bool CloseOnTop()
		{
			if (launcher.Page != 0 || launcher.Asking) return false;
			if (shareFor != null) CloseShare();
			else if (deckPick >= 0) deckPick = -1;
			else if (filterOpen) filterOpen = false;
			else if (settingsOpen) settingsOpen = false;
			else return false;
			return true;
		}

		private void OnGUI()
		{
			if (!open) return;
			RenderShareIfNeeded();
			bool dialog = (deckPick >= 0 || shareFor != null || filterOpen) && launcher.Page == 0;
			Rect body = launcher.Begin(dialog);
			if (launcher.Page != 0)
			{
				launcher.DrawPage(body);
			}
			else if (settingsOpen && ready)
			{
				DrawSettingsPage(body);
			}
			else if (body.width < 720f)
			{
				float h = Mathf.Round(body.height * 0.48f);
				DrawLeft(new Rect(body.x, body.y, body.width, h - 5f));
				DrawRight(new Rect(body.x, body.y + h + 5f, body.width, body.height - h - 5f));
			}
			else
			{
				float gap = launcher.Compact ? 10f : 20f;
				float w = Mathf.Round(Mathf.Clamp(body.width * 0.36f, 280f, 560f));
				DrawLeft(new Rect(body.x, body.y, w, body.height));
				DrawRight(new Rect(body.x + w + gap, body.y, body.width - w - gap, body.height));
			}
			if (dialog)
			{
				launcher.BeginModal();
				if (shareFor != null) DrawShareDialog();
				else if (deckPick >= 0) DrawSkillPicker();
				else DrawFilterDialog();
			}
			launcher.End();
		}

		/// <summary>The tabs, and under them the songs or what was played.</summary>
		private void DrawLeft(Rect rect)
		{
			G.Panel(rect);
			bool compact = launcher.Compact;
			float pad = compact ? 12f : 20f;
			var col = new G.Column(rect.x + pad, rect.y + pad, rect.width - pad * 2f);
			bool was = GUI.enabled;
			GUI.enabled = was && ready;
			DrawTabs(col.Take(compact ? 34f : 36f, compact ? 8f : 12f));
			float bottom = rect.yMax - (compact ? 8f : 14f);
			if (tab == Tab.Songs) DrawList(ref col, rect.xMax - 6f, bottom);
			else DrawStatsList(new Rect(col.X, col.Y, rect.xMax - 6f - col.X, bottom - col.Y), col.W);
			GUI.enabled = was;
		}

		private void DrawRight(Rect rect)
		{
			if (tab == Tab.Songs) DrawDetail(rect);
			else DrawStatsDetail(rect);
		}

		private void DrawTabs(Rect r)
		{
			float x = r.x;
			for (int i = 0; i < TabNames.Length; i++)
			{
				int n = i == 0 ? songs.Count : NSStats.All.Count;
				string count = n > 0 ? n.ToString() : null;
				float w = G.ButtonWidth(TabNames[i], ReNotesIcon.None, 14, r.height, count, ReNotesIcon.None, null, tab == (Tab)i, 12f);
				if (G.Button(new Rect(x, r.y, w, r.height), TabNames[i], ReNotesIcon.None, G.Look.Ghost, tab == (Tab)i, null, count, 14)) tab = (Tab)i;
				x += w + 6f;
			}
		}

		// ------------------------------------------------------------------ small parts

		/// <summary>A section title with its stripe and a dim note after it; <paramref name="font"/> Game for a song's title.</summary>
		private static void Heading(Rect r, string title, string note, ReNotesFont font = ReNotesFont.Ui)
		{
			float w;
			if (font == ReNotesFont.Ui)
			{
				w = G.Title(r, title, 15);
			}
			else
			{
				// G.Title's stripe and text in another face (the kit's takes none).
				float type = G.TypeSize(15), stripe = Mathf.Round(type * 0.62f);
				G.Stripe(new Rect(r.x, r.center.y - type * 0.66f, stripe, type * 1.32f));
				G.Text(new Rect(r.x + stripe + 6f, r.y, r.width - stripe - 6f, r.height), title, 15, G.TextColor, true, TextAnchor.MiddleLeft, false, font);
				w = stripe + 6f + G.Measure(title, 15, true, font);
			}
			if (note != null) G.Line(new Rect(r.x + w + 12f, r.y + 1f, r.width - w - 12f, r.height), note, 12, G.TextDim);
		}

		/// <summary>One line of text that ends in "…" when its room is too small; the whole text is then the tip.</summary>
		private static void FitLabel(Rect r, string text, int size, Color color, bool bold = false, TextAnchor anchor = TextAnchor.MiddleLeft)
		{
			if (Event.current.type != EventType.Repaint || string.IsNullOrEmpty(text) || r.width < 1f) return;
			G.Line(r, text, size, color, bold, anchor);
			if (G.Measure(text, size, bold) > r.width && G.Hover(r)) G.SetTip(text);
		}

		private static void Message(Rect r, string text, int size = 13)
		{
			G.Paragraph(new Rect(r.x + 12f, r.y, Mathf.Max(0f, r.width - 24f), r.height), text, size, G.TextFaint, false, TextAnchor.MiddleCenter);
		}

		/// <summary>One of the app's bright colours made to stand <paramref name="ratio"/> : 1 against white (4.5 for text, 3 for a mark).</summary>
		private static Color Legible(Color c, float ratio) => G.OnSlate ? c : G.Readable(c, ratio);

		private void DrawJacket(Rect r, NSSong song, bool big, float radius)
		{
			if (Event.current.type != EventType.Repaint) return;
			Texture t = jackets.Get(song, big);
			if (t != null)
			{
				GUI.DrawTexture(r, t, ScaleMode.StretchToFill, true, 0f, G.Tint(Color.white), 0f, radius);
				return;
			}
			G.Round(r, radius, G.Raised);
			ReNotesIcons.Draw(r, ReNotesIcon.Music, G.Alpha(G.TextFaint, 0.6f), r.width * 0.42f);
		}
	}
}
