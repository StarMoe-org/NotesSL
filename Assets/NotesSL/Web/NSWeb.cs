#if UNITY_WEBGL && !UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using App.Live;
using App.LiveBase;
using App.Local;
using App.Options;
using Cysharp.Threading.Tasks;
using Fwk.Config;
using Fwk.GameLoop;
using Fwk.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using ReNotes;
using UnityEngine;

namespace NotesSL
{
	/// <summary>
	/// The browser build's front: no start screen, the page around it says what to play and gets the result back. The messages
	/// are described in the page (WebGLTemplates/NotesSL/index.html), which passes them on.
	/// </summary>
	public sealed class NSWeb : MonoBehaviour
	{
		[DllImport("__Internal")] private static extern string NotesSLHost_Poll();
		[DllImport("__Internal")] private static extern void NotesSLHost_Post(string json);
		[DllImport("__Internal")] private static extern string NotesSLHost_Config(string name);

		private const string Prefix = "notes-sl:";
		private const string DefaultCharts = "https://assets.bdon.moe/chart-site/";

		public static NSWeb Instance { get; private set; }

		private static readonly Dictionary<string, OptionItemType> Percents = new Dictionary<string, OptionItemType>
		{
			["backgroundBrightness"] = OptionItemType.BackgroundBrightness, ["laneOpacity"] = OptionItemType.LaneOpacity, ["musicVolume"] = OptionItemType.LiveMusicVolume,
			["noteVolume"] = OptionItemType.LiveNoteSeVolume, ["seVolume"] = OptionItemType.LiveSeVolume
		};
		private static readonly Dictionary<string, OptionItemType> Switches = new Dictionary<string, OptionItemType>
		{
			["mirror"] = OptionItemType.MirrorChart, ["fastSlow"] = OptionItemType.FastSlowDisplay, ["judgeDetail"] = OptionItemType.JudgeDetailDisplay
		};

		private static readonly Dictionary<string, LanguageMode> Languages = new Dictionary<string, LanguageMode>
		{
			["ja"] = LanguageMode.Japanese, ["en"] = LanguageMode.English, ["zh-Hant"] = LanguageMode.TraditionalChinese, ["zh-Hans"] = LanguageMode.SimplifiedChinese, ["ko"] = LanguageMode.Korean
		};

		private sealed class Order
		{
			public long Music;
			public LiveDifficulty Difficulty;
			public bool Auto;
			public JObject Settings;
		}

		private readonly CancellationTokenSource gone = new CancellationTokenSource();
		private string phase = "booting", reported, line = string.Empty, error;
		private float progress;
		private bool booted;
		private Order waiting, current;
		private List<NSSong> songs = new List<NSSong>();
		private string charts;

		public static NSWeb Create()
		{
			if (Instance != null) return Instance;
			var go = new GameObject("NotesSL");
			DontDestroyOnLoad(go);
			go.AddComponent<NSKeys>();
			return Instance = go.AddComponent<NSWeb>();
		}

		private void Awake()
		{
			charts = Folder(NotesSLHost_Config("charts")) ?? DefaultCharts;
			string assets = NotesSLHost_Config("assets");
			if (!string.IsNullOrEmpty(assets)) ReNotesCdn.AssetRoots = new[] { assets.TrimEnd('/') };
		}

		private void OnDestroy()
		{
			gone.Cancel();
			if (Instance == this) Instance = null;
		}

		private static string Folder(string url) => string.IsNullOrEmpty(url) ? null : url.EndsWith("/") ? url : url + "/";

		// ------------------------------------------------------------------ what the game's side calls (as NSBootDashboard)

		/// <summary>The game's managers are up, or a live has ended.</summary>
		public void Open()
		{
			NSLaunch.Outcome outcome = NSLaunch.TakeOutcome();
			if (!booted)
			{
				booted = true;
				Boot().Forget();
				return;
			}
			if (outcome != null) Post("result", Result(outcome));
			current = null;
			At("ready", string.Empty, 0f);
		}

		public void Close() => At("playing", string.Empty, 0f);

		public void BootFailed(Exception ex) => Fail(ex);

		// ------------------------------------------------------------------ steps

		private async UniTaskVoid Boot()
		{
			try
			{
				// Without a word from the page it stays the browser's language, or the one of the last visit.
				if (Languages.TryGetValue(NotesSLHost_Config("lang") ?? string.Empty, out LanguageMode language)) SingletonBase<LocalData>.Instance.Cache.SetLanguageMode(language);
				await NSGame.SyncAsync((step, p, text) => At("booting", text, (step + p) / NSGame.Steps.Length), gone.Token);
				songs = NSGame.Songs();
				At("ready", string.Empty, 0f);
			}
			catch (OperationCanceledException)
			{
			}
			catch (Exception ex)
			{
				Fail(ex);
			}
		}

		private async UniTaskVoid Play(Order order)
		{
			current = order;
			At("loading", string.Empty, 0f);
			try
			{
				NSSong song = songs.FirstOrDefault(s => s.Id == order.Music);
				if (song == null || !song.Has(order.Difficulty))
				{
					current = null;
					At("ready", string.Empty, 0f);
					Reject("invalid_chart", song == null ? $"没有编号为 {order.Music} 的歌" : "这首歌没有这个难度");
					return;
				}
				Apply(order.Settings);
				float sounds = 0f, assets = 0f;
				string text = string.Empty;
				void Show() => At("loading", text, sounds * 0.3f + assets * 0.7f);
				await UniTask.WhenAll(
					NSWebAudio.LoadAsync(charts, song.Id, order.Difficulty.ToString().ToLowerInvariant(), p =>
					{
						sounds = p;
						Show();
					}, gone.Token),
					NSLaunch.PrepareAsync(song, order.Difficulty, order.Auto, (t, p) =>
					{
						text = t;
						assets = p;
						Show();
					}, gone.Token));
				NSLaunch.Start(song, order.Difficulty, order.Auto);
			}
			catch (OperationCanceledException)
			{
			}
			catch (Exception ex)
			{
				// The next order may still work.
				Debug.LogException(ex);
				current = null;
				At("ready", string.Empty, 0f);
				Reject("load_failed", ReNotesErrors.Describe(ex));
			}
		}

		private static void Apply(JObject settings)
		{
			if (settings == null) return;
			if (Number(settings["noteSpeed"], out float speed)) NSSettings.Set(OptionItemType.NoteSpeed, Mathf.Clamp(speed, 1f, 12f));
			if (Number(settings["timing"], out float timing)) NSSettings.Set(OptionItemType.NoteTiming, Mathf.Clamp(timing, -3f, 3f));
			foreach (KeyValuePair<string, OptionItemType> p in Percents)
			{
				if (Number(settings[p.Key], out float value)) NSSettings.Set(p.Value, Mathf.RoundToInt(Mathf.Clamp(value, 0f, 100f)));
			}
			foreach (KeyValuePair<string, OptionItemType> s in Switches)
			{
				if (settings[s.Key]?.Type == JTokenType.Boolean) NSSettings.Set(s.Value, (bool)settings[s.Key]);
			}
		}

		private static bool Number(JToken token, out float value)
		{
			bool is_ = token != null && (token.Type == JTokenType.Integer || token.Type == JTokenType.Float);
			value = is_ ? (float)token : 0f;
			return is_ && !float.IsNaN(value) && !float.IsInfinity(value);
		}

		/// <summary>As when a phone's app goes to the background: the game opens its own pause menu.</summary>
		private static void PauseLive()
		{
			LiveEntryPoint live = FindAnyObjectByType<LiveEntryPoint>();
			if (live != null) live.SendMessage("OnApplicationPause", true, SendMessageOptions.DontRequireReceiver);
			NSTiming.Background();
		}

		// ------------------------------------------------------------------ messages

		private void Update()
		{
			// While the page is hidden nothing runs here and its sounds are held. Back again, the game pauses first.
			if (NSWebAudio.TakeHidden())
			{
				if (phase == "playing") PauseLive();
				NSWebAudio.Hold(false);
			}
			for (string message = NotesSLHost_Poll(); message != null; message = NotesSLHost_Poll()) Handle(message);
			if (waiting != null && phase == "ready")
			{
				Order order = waiting;
				waiting = null;
				Play(order).Forget();
			}
			Report();
		}

		private void Handle(string json)
		{
			JObject message;
			try
			{
				message = JObject.Parse(json);
			}
			catch (JsonException)
			{
				Reject("invalid_message", "消息不是 JSON 对象");
				return;
			}
			switch ((string)message["type"])
			{
				case Prefix + "play":
					if (phase == "loading" || phase == "playing") Reject("busy", "正在演奏");
					else if (phase == "error") Reject("failed", error);
					else if (Read(message, out Order order)) waiting = order;
					break;
				case Prefix + "pause":
					if (phase == "playing") PauseLive();
					break;
				case Prefix + "exit":
					waiting = null;
					if (phase == "playing") SingletonBehaviour<GameSceneManager>.Instance.ChangeScene(NSScenes.Panel);
					break;
				case Prefix + "mute":
					NSWebAudio.Mute(message["muted"]?.Type != JTokenType.Boolean || (bool)message["muted"]);
					break;
				default:
					Reject("invalid_message", "未知消息 " + message["type"]);
					break;
			}
		}

		private bool Read(JObject message, out Order order)
		{
			order = null;
			if (message["music"]?.Type != JTokenType.Integer)
			{
				Reject("invalid_message", "music 要歌曲编号");
				return false;
			}
			if (message["difficulty"]?.Type != JTokenType.String || !Enum.TryParse((string)message["difficulty"], true, out LiveDifficulty difficulty) || !NSSong.Difficulties.Contains(difficulty))
			{
				Reject("invalid_message", "difficulty 只能是 easy、normal、hard、expert");
				return false;
			}
			order = new Order { Music = (long)message["music"], Difficulty = difficulty, Auto = message["auto"]?.Type == JTokenType.Boolean && (bool)message["auto"], Settings = message["settings"] as JObject };
			return true;
		}

		private void At(string to, string text, float p)
		{
			if (phase == "error") return;
			phase = to;
			line = text;
			progress = p;
		}

		private void Fail(Exception ex)
		{
			Debug.LogException(ex);
			error = ReNotesErrors.Describe(ex);
			phase = "error";
			Report();
		}

		/// <summary>Tells the page once about every change.</summary>
		private void Report()
		{
			string key = $"{phase}|{line}|{Mathf.FloorToInt(progress * 100f)}|{current?.Music}";
			if (key == reported) return;
			reported = key;
			var state = new JObject { ["phase"] = phase, ["progress"] = Math.Round(progress, 2) };
			if (line.Length > 0) state["text"] = line;
			if (current != null)
			{
				state["music"] = current.Music;
				state["difficulty"] = current.Difficulty.ToString().ToLowerInvariant();
			}
			if (phase == "error") state["error"] = error;
			Post("state", state);
		}

		private static JObject Result(NSLaunch.Outcome o) => new JObject
		{
			["music"] = o.Song.Id, ["difficulty"] = o.Difficulty.ToString().ToLowerInvariant(), ["auto"] = o.Auto, ["finished"] = o.Finished,
			["score"] = o.Score, ["rank"] = o.Song.Rank(o.Score), ["maxCombo"] = o.MaxCombo, ["life"] = o.Life, ["power"] = o.Power,
			["judgements"] = new JObject { ["just"] = o.Just, ["perfect"] = o.Perfect, ["great"] = o.Great, ["good"] = o.Good, ["bad"] = o.Bad, ["miss"] = o.Miss },
			["fast"] = o.Fast, ["late"] = o.Late, ["fullCombo"] = o.FullCombo, ["allPerfect"] = o.AllPerfect
		};

		private static void Reject(string code, string message)
		{
			Debug.LogWarning($"[NSWeb] {code}: {message}");
			Post("error", new JObject { ["code"] = code, ["message"] = message });
		}

		private static void Post(string type, JObject body)
		{
			var message = new JObject { ["type"] = Prefix + type, ["v"] = 1 };
			message.Merge(body);
			NotesSLHost_Post(message.ToString(Formatting.None));
		}
	}
}
#endif
