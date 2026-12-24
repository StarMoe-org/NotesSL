using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using App.LiveBase;
using App.Options;
using Newtonsoft.Json.Linq;
using ReNotes;
using UnityEngine;
using UnityEngine.EventSystems;

namespace NotesSL
{
	/// <summary>NotesSL's tools for the remote control (ReNotesRemote): the same steps the start screen offers, nothing past them.</summary>
	public sealed class NSRemoteTools : ReNotesRemote.Part
	{
		private const int DefaultWidth = 1280;

		public override string AgentName => "NotesSL（Our Notes 演奏）";

		public override string McpInstructions => "控制正在运行的 NotesSL：查歌、开始演奏或自动演奏、改演奏设置和卡组、看成绩和统计、截图。先调用 help 读说明，再用 status 看状态。";

		private static NSBootDashboard Panel => NSBootDashboard.Instance != null ? NSBootDashboard.Instance : throw new InvalidOperationException("程序还在启动");

		/// <summary>The options a remote may read and change, by the names the manual uses.</summary>
		private static readonly Dictionary<string, OptionItemType> Floats = new Dictionary<string, OptionItemType> { ["note_speed"] = OptionItemType.NoteSpeed, ["timing"] = OptionItemType.NoteTiming };
		private static readonly Dictionary<string, OptionItemType> Bools = new Dictionary<string, OptionItemType> { ["mirror"] = OptionItemType.MirrorChart, ["fast_slow"] = OptionItemType.FastSlowDisplay, ["judge_detail"] = OptionItemType.JudgeDetailDisplay };
		private static readonly Dictionary<string, OptionItemType> Percents = new Dictionary<string, OptionItemType>
		{
			["background_brightness"] = OptionItemType.BackgroundBrightness, ["lane_opacity"] = OptionItemType.LaneOpacity, ["music_volume"] = OptionItemType.LiveMusicVolume,
			["note_volume"] = OptionItemType.LiveNoteSeVolume, ["se_volume"] = OptionItemType.LiveSeVolume, ["voice_volume"] = OptionItemType.LiveVoiceVolume
		};

		public override List<ReNotesRemote.Tool> Tools()
		{
			const string difficulty = "\"difficulty\":{\"type\":\"string\",\"enum\":[\"easy\",\"normal\",\"hard\",\"expert\"]}";
			ReNotesRemote.Tool Make(string name, string description, string properties, Func<ReNotesRemote, ReNotesRemote.Call, IEnumerator> run, params string[] required) =>
				new ReNotesRemote.Tool { Name = name, Description = description, Schema = ReNotesRemote.Schema(properties, required), Run = run };
			return new List<ReNotesRemote.Tool>
			{
				Make("help", "完整使用说明（同 GET /help）。第一次使用先读。", "{}", (r, c) => r.Help(c)),
				Make("status", "当前状态：开始面板（list）还是演奏（live）、是否就绪、进度、帧率。", "{}", (r, c) => Now(() => c.Json(Status()))),
				Make("list_songs", "查找歌曲，返回编号、歌名、乐队、各难度等级和本机最高分。", "{\"query\":{\"type\":\"string\"},\"limit\":{\"type\":\"integer\",\"default\":30}}", (r, c) => Now(() => ListSongs(c))),
				Make("play", "从开始面板开始演奏，缺的文件先下载。立刻返回，用 status 看进度。", "{\"id\":{\"type\":\"integer\"}," + difficulty + ",\"auto\":{\"type\":\"boolean\",\"default\":false,\"description\":\"由游戏自己演奏，不计成绩\"}}", (r, c) => Now(() => Play(c)), "id"),
				Make("settings", "读或改演奏设置；不带参数只读。", "{\"screen\":{\"type\":\"string\",\"enum\":[\"light\"]},\"preview\":{\"type\":\"boolean\",\"description\":\"选歌时试听\"},"
					+ string.Join(",", Floats.Keys.Concat(Percents.Keys).Select(k => $"\"{k}\":{{\"type\":\"number\"}}").Concat(Bools.Keys.Select(k => $"\"{k}\":{{\"type\":\"boolean\"}}"))) + "}", (r, c) => Now(() => Settings(c))),
				Make("keys", "手动演奏时按键：keys 里每一项是 [几秒后按下, 键名, 按住几秒]（song_time 为 true 时，第一个数是歌曲的第几秒），键名是 A S D F V N J K L Semicolon（点按、长按）和 Q W E R T Y U I O P（滑键）。立刻返回。", "{\"keys\":{\"type\":\"array\",\"items\":{\"type\":\"array\"}},\"song_time\":{\"type\":\"boolean\",\"default\":false}}", (r, c) => Now(() => Keys(c)), "keys"),
				Make("tap", "演奏时点一下画面上的按钮（暂停、继续、重来、中断、确认）。x、y 是在截图里的位置，左上角 0,0，右下角 1,1。返回点到了什么。", "{\"x\":{\"type\":\"number\",\"minimum\":0,\"maximum\":1},\"y\":{\"type\":\"number\",\"minimum\":0,\"maximum\":1}}", (r, c) => Tap(c), "x", "y"),
				Make("deck", "读或改卡组：综合力、五个成员的技能和技能等级；不带参数只读，还会列出能选的技能。", "{\"power\":{\"type\":\"integer\",\"description\":\"0 = 自动\"},\"skills\":{\"type\":\"array\",\"items\":{\"type\":\"integer\"},\"description\":\"五个技能编号，0 = 卡片自己的\"},\"levels\":{\"type\":\"array\",\"items\":{\"type\":\"integer\"},\"description\":\"五个技能等级，0 = 最高\"}}", (r, c) => Now(() => Deck(c))),
				Make("results", "上一局的成绩。", "{}", (r, c) => Now(() => c.Json(Result(Panel.LastOutcome)))),
				Make("stats", "本机的演奏统计，给分析用：哪些歌打了几次、每局成绩，以及每个音符按早或按晚了多少毫秒（正 = 早，负 = 晚）。",
					"{\"action\":{\"type\":\"string\",\"enum\":[\"entries\",\"plays\",\"notes\",\"show\",\"share\"],\"default\":\"entries\",\"description\":\"entries 每首歌每个难度的次数和概况；plays 演奏记录；notes 再加上每个音符的时间、偏差、判定和种类；show 在面板上打开统计页（key、scroll、from/to 歌曲时间窗口，秒；id 只看这一局，pooled true = 最近几局叠加）；share 生成一局的成绩图（id，不给 = 最近一局）\"},"
					+ "\"key\":{\"type\":\"string\",\"description\":\"只看一首歌的一个难度（entries 的 key，如 100001:expert）；不给 = 全部\"},\"id\":{\"type\":\"integer\",\"description\":\"只要这一局（plays 的 id）\"},\"limit\":{\"type\":\"integer\",\"default\":20,\"description\":\"最近几局（0 = 全部）\"},"
					+ "\"scroll\":{\"type\":\"number\"},\"from\":{\"type\":\"number\"},\"to\":{\"type\":\"number\"},\"pooled\":{\"type\":\"boolean\"},\"layout\":{\"type\":\"string\",\"enum\":[\"landscape\",\"portrait\"]},\"theme\":{\"type\":\"string\",\"enum\":[\"light\",\"dark\"]},\"close\":{\"type\":\"boolean\",\"default\":true,\"description\":\"share 之后关掉对话框\"}}", (r, c) => Stats(c)),
				Make("screenshot", "截取程序画面（JPG）。", "{\"width\":{\"type\":\"integer\",\"default\":1280,\"minimum\":160,\"maximum\":2560},\"cameras\":{\"type\":\"boolean\",\"default\":false,\"description\":\"直接用游戏的相机画，窗口最小化或用户会话断开时也有画面，但没有程序自己的界面\"}}", (r, c) => Screenshot(c))
			};
		}

		/// <summary>Taps the game's own UI. The start screen is IMGUI and has its own tools.</summary>
		private static IEnumerator Tap(ReNotesRemote.Call c)
		{
			EventSystem events = EventSystem.current;
			if (events == null) throw new InvalidOperationException("现在没有能点的按钮");
			var at = new Vector2((float)c.Args["x"] * Screen.width, (1f - (float)c.Args["y"]) * Screen.height);
			var pointer = new PointerEventData(events) { position = at, pressPosition = at, button = PointerEventData.InputButton.Left, eligibleForClick = true };
			var hits = new List<RaycastResult>();
			events.RaycastAll(pointer, hits);
			GameObject target = hits.Count == 0 ? null : ExecuteEvents.GetEventHandler<IPointerClickHandler>(hits[0].gameObject) ?? ExecuteEvents.GetEventHandler<IPointerDownHandler>(hits[0].gameObject);
			if (target == null) throw new InvalidOperationException(hits.Count == 0 ? "这里没有按钮" : $"这里不是按钮：{hits[0].gameObject.name}");
			string name = target.name;
			pointer.pointerCurrentRaycast = pointer.pointerPressRaycast = hits[0];
			pointer.pointerPress = target;
			ExecuteEvents.Execute(target, pointer, ExecuteEvents.pointerDownHandler);
			yield return new WaitForSecondsRealtime(0.08f);
			if (target != null) ExecuteEvents.Execute(target, pointer, ExecuteEvents.pointerUpHandler);
			if (target != null) ExecuteEvents.Execute(target, pointer, ExecuteEvents.pointerClickHandler);
			c.Json(new JObject { ["tapped"] = name });
		}

		private static IEnumerator Now(Action run)
		{
			run();
			yield break;
		}

		private static JObject Status()
		{
			NSBootDashboard p = Panel;
			var o = new JObject
			{
				["screen"] = p.IsOpen ? "list" : "live",
				["ready"] = p.IsReady,
				["busy"] = p.Launcher.Busy,
				["message"] = p.Launcher.Status,
				["progress"] = Mathf.Round(p.Launcher.Progress * 1000f) / 1000f,
				["net"] = p.Launcher.Net.ToString().ToLowerInvariant(),
#if UNITY_STANDALONE
				["window"] = $"{Screen.width}x{Screen.height} @ {Screen.mainWindowDisplayInfo.name} {Screen.mainWindowPosition}",
#else
				["window"] = $"{Screen.width}x{Screen.height}",
#endif
				["longest_frame_ms"] = Mathf.Round(ReNotesRemote.TakeLongestFrame() * 1000f)
			};
			if (p.IsReady)
			{
				o["songs"] = p.Songs.Count;
				o["master"] = NSGame.Version.Master;
				o["asset"] = NSGame.Version.Asset;
			}
			if (p.Current != null) o["song"] = new JObject { ["id"] = p.Current.Id, ["title"] = p.Current.Title, ["difficulty"] = p.Difficulty.ToString().ToLowerInvariant() };
			if (p.Previewing != null) o["preview"] = p.Previewing.Id;
			if (!p.IsOpen)
			{
				o["auto"] = NSLaunch.IsAuto;
				if (App.Live.ScreenTouchInputProvider.Active != null) o["song_time_ms"] = App.Live.ScreenTouchInputProvider.Active.MusicTimeMs;
			}
			return o;
		}

		private static void ListSongs(ReNotesRemote.Call c)
		{
			if (!Panel.IsReady) throw new InvalidOperationException("歌曲还没准备好，等 status 的 ready 变成 true");
			List<NSSong> found = Panel.Find((string)c.Args["query"]);
			int limit = Mathf.Clamp((int?)c.Args["limit"] ?? 30, 1, 500);
			var songs = new JArray();
			foreach (NSSong s in found.Take(limit))
			{
				var difficulties = new JObject();
				foreach (LiveDifficulty d in NSSong.Difficulties.Where(s.Has))
				{
					difficulties[d.ToString().ToLowerInvariant()] = new JObject { ["level"] = s.Level(d), ["notes"] = s.Notes(d), ["best"] = NSRecords.Get(s.Id, d)?.Score };
				}
				songs.Add(new JObject { ["id"] = s.Id, ["title"] = s.Title, ["other_title"] = s.Other, ["band"] = s.Band, ["difficulties"] = difficulties });
			}
			c.Json(new JObject { ["total"] = found.Count, ["songs"] = songs });
		}

		private static void Play(ReNotesRemote.Call c)
		{
			LiveDifficulty? difficulty = null;
			if ((string)c.Args["difficulty"] is string name)
			{
				if (!Enum.TryParse(name, true, out LiveDifficulty d) || !NSSong.Difficulties.Contains(d)) throw new ArgumentException("没有这个难度：" + name);
				difficulty = d;
			}
			string error = Panel.RemotePlay((long)c.Args["id"], difficulty, (bool?)c.Args["auto"] ?? false);
			if (error != null) throw new InvalidOperationException(error);
			c.Text("开始准备：" + Panel.Current.Title + "。用 status 看进度，screen 变成 live 即进入演奏。");
		}

		private static readonly string[] ScreenKeys = { "light", "mv", "simple", "rich" };
		private static readonly LiveScreenMode[] ScreenModes = { LiveScreenMode.LightWeight, LiveScreenMode.MV, LiveScreenMode.SimpleLive2D, LiveScreenMode.RichLive2D };

		private static void Settings(ReNotesRemote.Call c)
		{
			if (!Panel.IsReady) throw new InvalidOperationException("还没准备好，等 status 的 ready 变成 true");
			if ((string)c.Args["screen"] is string screen)
			{
				int at = Array.IndexOf(ScreenKeys, screen);
				if (at < 0 || !NSSettings.Screens.Contains(ScreenModes[at])) throw new ArgumentException("screen 只能是 " + string.Join("、", ScreenKeys.Where((_, i) => NSSettings.Screens.Contains(ScreenModes[i]))));
				NSSettings.Screen = ScreenModes[at];
			}
			foreach (var p in Floats.Where(p => c.Args[p.Key] != null)) NSSettings.Set(p.Value, p.Key == "note_speed" ? Mathf.Clamp((float)c.Args[p.Key], 1f, 12f) : Mathf.Clamp((float)c.Args[p.Key], -10f, 10f));
			foreach (var p in Percents.Where(p => c.Args[p.Key] != null)) NSSettings.Set(p.Value, Mathf.Clamp((int)c.Args[p.Key], 0, 100));
			foreach (var p in Bools.Where(p => c.Args[p.Key] != null)) NSSettings.Set(p.Value, (bool)c.Args[p.Key]);
			if (c.Args["preview"] != null) NSPreview.On = (bool)c.Args["preview"];
			var o = new JObject { ["screen"] = ScreenKeys[Mathf.Max(0, Array.IndexOf(ScreenModes, NSSettings.Screen))], ["preview"] = NSPreview.On };
			foreach (var p in Floats) o[p.Key] = NSSettings.Get(p.Value);
			foreach (var p in Percents) o[p.Key] = NSSettings.GetInt(p.Value);
			foreach (var p in Bools) o[p.Key] = NSSettings.GetBool(p.Value);
			c.Json(o);
		}

		private static void Keys(ReNotesRemote.Call c)
		{
			if (!NSKeys.CanPlay) throw new InvalidOperationException("现在不是手动演奏");
			var keys = new List<(UnityEngine.InputSystem.Key key, float after, float seconds)>();
			foreach (JToken k in (JArray)c.Args["keys"])
			{
				if (!Enum.TryParse((string)k[1], true, out UnityEngine.InputSystem.Key key) || !NSKeys.IsPlayKey(key)) throw new ArgumentException("没有这个键：" + k[1]);
				keys.Add((key, (float)k[0], (float)k[2]));
			}
			bool song = (bool?)c.Args["song_time"] ?? false;
			foreach (var k in keys) NSKeys.Instance.Send(k.key, k.after, k.seconds, song);
			c.Text($"已排好 {keys.Count} 次按键");
		}

		private static void Deck(ReNotesRemote.Call c)
		{
			if (!Panel.IsReady || Panel.Current == null) throw new InvalidOperationException("还没准备好，等 status 的 ready 变成 true");
			if (!Panel.IsOpen) throw new InvalidOperationException("演奏正在进行");
			NSDeck.Settings set = NSDeck.Current;
			if (c.Args["power"] != null) set.Power = Mathf.Max(0, (int)c.Args["power"]);
			if (c.Args["skills"] is JArray skills)
			{
				long[] ids = skills.Select(x => (long)x).ToArray();
				if (ids.Length != NSDeck.Members || ids.Any(id => id != 0L && NSDeck.Choices.All(s => s.Id != id))) throw new ArgumentException("skills 要五个 choices 里的编号，0 = 卡片自己的");
				set.Skills = ids;
			}
			if (c.Args["levels"] is JArray levels)
			{
				if (levels.Count != NSDeck.Members) throw new ArgumentException("levels 要五个等级，0 = 最高");
				set.Levels = levels.Select(x => Mathf.Max(0, (int)x)).ToArray();
			}
			NSDeck.Save();
			Panel.DeckChanged();
			NSSong song = Panel.Current;
			var members = new JArray();
			for (int i = 0; i < NSDeck.Members; i++)
			{
				App.Master.MasterMemberCard card = NSDeck.Cards(song)[i];
				App.Master.MasterLiveSkill skill = NSBootDashboard.LiveSkill(NSDeck.SkillOf(song, i));
				members.Add(new JObject { ["member"] = NSDeck.MemberName(card), ["card"] = card.ID, ["leader"] = i == NSDeck.Leader, ["skill"] = skill?.Id, ["level"] = NSDeck.LevelOf(song, i), ["effect"] = NSDeck.Describe(skill, NSDeck.LevelOf(song, i)) });
			}
			c.Json(new JObject
			{
				["song"] = song.Id, ["power"] = NSDeck.Power(song), ["own_power"] = NSDeck.OwnPower(song), ["members"] = members, ["leader_skill"] = NSDeck.DescribeLeader(song),
				["choices"] = new JArray(NSDeck.Choices.Select(s => new JObject { ["id"] = s.Id, ["name"] = NSDeck.Name(s), ["effect"] = NSDeck.Describe(s, NSDeck.MaxLevel(s.Id)) }))
			});
		}

		private static IEnumerator Stats(ReNotesRemote.Call c)
		{
			string action = (string)c.Args["action"] ?? "entries", key = (string)c.Args["key"];
			long? id = (long?)c.Args["id"];
			NSStats.Play Picked()
			{
				List<NSStats.Play> plays = key == null ? NSStats.All : NSStats.Find(key)?.Plays;
				NSStats.Play p = id.HasValue ? NSStats.All.FirstOrDefault(x => x.At == id.Value) : plays?.LastOrDefault();
				return p ?? throw new ArgumentException(id.HasValue ? "没有这一局" : "还没有演奏记录");
			}
			switch (action)
			{
			case "entries":
				c.Json(NSStatsExport.Entries());
				break;
			case "plays":
			case "notes":
				c.Json(id.HasValue ? NSStatsExport.Play(Picked(), action == "notes") : NSStatsExport.Export(key, action == "notes", (int?)c.Args["limit"] ?? 20));
				break;
			case "show":
				if (!Panel.IsOpen) throw new InvalidOperationException("演奏正在进行");
				c.Text(Panel.ShowStats(key, (float?)c.Args["scroll"], (float?)c.Args["from"], (float?)c.Args["to"], id, (bool?)c.Args["pooled"]));
				break;
			case "share":
				if (!Panel.IsOpen) throw new InvalidOperationException("演奏正在进行");
				NSBootDashboard.ShareLook look = NSBootDashboard.SavedShareLook;
				if ((string)c.Args["layout"] is string layout) look.Portrait = layout == "portrait";
				if ((string)c.Args["theme"] is string theme) look.Dark = theme == "dark";
				string error = null;
				yield return Panel.RemoteShare(Picked(), look, (bool?)c.Args["close"] ?? true, (png, why) =>
				{
					error = why;
					if (png != null) c.Image(png, true);
				});
				if (error != null) throw new InvalidOperationException(error);
				break;
			default:
				throw new ArgumentException("没有这个 action：" + action);
			}
		}

		private static JToken Result(NSLaunch.Outcome o)
		{
			if (o == null) return new JObject { ["played"] = false };
			return new JObject
			{
				["played"] = true, ["id"] = o.Song.Id, ["title"] = o.Song.Title, ["difficulty"] = o.Difficulty.ToString().ToLowerInvariant(), ["auto"] = o.Auto, ["finished"] = o.Finished,
				["score"] = o.Score, ["rank"] = o.Song.Rank(o.Score), ["max_combo"] = o.MaxCombo, ["life"] = o.Life, ["full_combo"] = o.FullCombo, ["all_perfect"] = o.AllPerfect,
				["just"] = o.Just, ["perfect"] = o.Perfect, ["great"] = o.Great, ["good"] = o.Good, ["bad"] = o.Bad, ["miss"] = o.Miss, ["power"] = o.Power,
				["stats_id"] = Panel.LastPlay?.At
			};
		}

		/// <summary>The game's cameras drawn into a picture of the window's size, the way they stack on the screen.</summary>
		private static Texture FromCameras()
		{
			var picture = new RenderTexture(Mathf.Max(2, Screen.width), Mathf.Max(2, Screen.height), 24, RenderTextureFormat.ARGB32);
			foreach (Camera camera in Camera.allCameras.Where(x => x.targetTexture == null).OrderBy(x => x.depth))
			{
				camera.targetTexture = picture;
				try
				{
					camera.Render();
				}
				finally
				{
					camera.targetTexture = null;
				}
			}
			return picture;
		}

		private static IEnumerator Screenshot(ReNotesRemote.Call c)
		{
			int width = Mathf.Clamp((int?)c.Args["width"] ?? DefaultWidth, 160, 2560);
			yield return null;
			yield return new WaitForEndOfFrame();
			Texture screen = (bool?)c.Args["cameras"] ?? false ? FromCameras() : (Texture)ScreenCapture.CaptureScreenshotAsTexture();
			try
			{
				if (screen == null || screen.width < 2) throw new InvalidOperationException("截图失败（窗口最小化时画不出来）");
				int height = Mathf.Max(2, Mathf.RoundToInt((float)width * screen.height / screen.width));
				RenderTexture target = RenderTexture.GetTemporary(width, height, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
				var picture = new Texture2D(width, height, TextureFormat.RGB24, false);
				RenderTexture before = RenderTexture.active;
				try
				{
					Graphics.Blit(screen, target);
					RenderTexture.active = target;
					picture.ReadPixels(new Rect(0, 0, width, height), 0, 0, false);
					picture.Apply();
					c.Image(picture.EncodeToJPG(85));
				}
				finally
				{
					RenderTexture.active = before;
					RenderTexture.ReleaseTemporary(target);
					UnityEngine.Object.Destroy(picture);
				}
				c.Json(new JObject { ["width"] = width, ["height"] = height, ["screen"] = Panel.IsOpen ? "list" : "live" });
			}
			finally
			{
				UnityEngine.Object.Destroy(screen);
			}
		}
	}
}
