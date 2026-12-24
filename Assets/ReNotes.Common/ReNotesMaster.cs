using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace ReNotes
{
	/// <summary>
	/// The game's master data, as plain JSON from the public repository StarMoe-org/moenotes-masterdata: one folder per region,
	/// one file per table, and current_version.json, which also says which asset version and which CDN belong to it.
	/// A table whose hash in the game's own manifest did not change is taken over from the last version on disk.
	/// </summary>
	public static class ReNotesMaster
	{
		public sealed class Version
		{
			public string Region;
			/// <summary>Version of the master data (a hash).</summary>
			public string Master;
			/// <summary>Version of the assets, part of the catalog's file name.</summary>
			public string Asset;
			public string Client;
			/// <summary>The CDN's hosts; each has everything.</summary>
			public string[] Cdn;
			public string Folder => Path.Combine(ReNotesPaths.Master, Region, Master);
		}

#if UNITY_WEBGL && !UNITY_EDITOR
		public static readonly string[] SourceNames = { "MoeNotes", "GitHub", "jsDelivr" };
#else
		public static readonly string[] SourceNames = { "GitHub", "jsDelivr" };
#endif

		/// <summary>MoeNotes' own copy of the same files, compressed on the way; it has the region's tables in another folder.</summary>
		private const string Site = "https://metadata.bdon.moe/";

		private static string TablesOf(string source) => source + (source == Site ? "tw/master/" : Region + "/");

		public static readonly string[] SourceUrls =
		{
#if UNITY_WEBGL && !UNITY_EDITOR
			Site,
#endif
			"https://raw.githubusercontent.com/StarMoe-org/moenotes-masterdata/main/",
			"https://cdn.jsdelivr.net/gh/StarMoe-org/moenotes-masterdata@main/"
		};

		/// <summary>Hong Kong, Taiwan and Macau: the region the client was taken from (its texts are in Traditional Chinese).</summary>
		public const string Region = "hk-tw-mo";

		private const string PrefUrl = "MASTER_URL";
		private const string ManifestName = "MasterManifest.json";
		private const string Complete = "complete.json";
		private const int Parallel = 16;

		/// <summary>Where the JSON comes from, ending in "/".</summary>
		public static string Url
		{
			get => ReNotesShared.MasterAddress ?? PlayerPrefs.GetString(PrefUrl, SourceUrls[0]);
			set
			{
				string url = string.IsNullOrWhiteSpace(value) ? SourceUrls[0] : value.Trim();
				if (!url.EndsWith("/")) url += "/";
				PlayerPrefs.SetString(PrefUrl, url);
				PlayerPrefs.Save();
				ReNotesShared.Follow(ReNotesShared.MasterUrl, url);
			}
		}

		/// <summary>The tables this program reads (without ".json"); only these are downloaded. Null = all of them.</summary>
		public static HashSet<string> Wanted;

		private static bool IsWanted(string file) => Wanted == null || Wanted.Contains(Path.GetFileNameWithoutExtension(file));

		/// <summary>
		/// A finished download that asked for every wanted table. Its mark has the names it asked for, or just a number when that
		/// was all of them; a name the server did not have counts too, or it would be asked for at every start.
		/// </summary>
		private static bool IsWhole(string folder)
		{
			string done = Path.Combine(folder, Complete);
			if (!File.Exists(done)) return false;
			string mark = File.ReadAllText(done, Encoding.UTF8).Trim();
			return int.TryParse(mark, out _) || (Wanted != null && Wanted.IsSubsetOf(mark.Split('\n')));
		}

		/// <summary>The version whose tables <see cref="Table"/> reads.</summary>
		public static Version Current { get; private set; }

		private static string RegionFolder => Path.Combine(ReNotesPaths.Master, Region);

		/// <summary>The chosen source first; the other public ones stand in when it does not answer. An address typed in stands alone.</summary>
		private static List<string> Sources()
		{
			string chosen = Url;
			var all = new List<string> { chosen };
			if (Array.IndexOf(SourceUrls, chosen) >= 0) all.AddRange(SourceUrls.Where(u => u != chosen));
			return all;
		}

		/// <summary>The source that answered last; the tables come from it.</summary>
		private static string answered;

		/// <summary>The newest version, given up after <paramref name="within"/> seconds; 0 = as long as the tries take.</summary>
		public static async UniTask<Version> FetchVersionAsync(float within, CancellationToken ct)
		{
			List<string> sources = Sources();
			using CancellationTokenSource limit = CancellationTokenSource.CreateLinkedTokenSource(ct);
			if (within > 0f) limit.CancelAfter(TimeSpan.FromSeconds(within));
			int from;
			byte[] data;
			try
			{
				(from, data) = await ReNotesHttp.GetFirstAsync(sources.Select(u => u + "current_version.json").ToArray(), limit.Token);
			}
			catch (OperationCanceledException) when (!ct.IsCancellationRequested)
			{
				throw new ReNotesHttpException(sources[0], 0, "Request timeout");
			}
			answered = sources[from];
			return Parse(Encoding.UTF8.GetString(data));
		}

		private static Version Parse(string json)
		{
			JToken r = JObject.Parse(json)["regions"]?[Region] ?? throw new InvalidDataException("current_version.json 里没有 " + Region);
			var version = new Version
			{
				Region = Region,
				Master = (string)r["version"],
				Asset = (string)r["resource_version"],
				Client = (string)r["client_version"],
				Cdn = ((string)r["server"]?["cdnRoot"] ?? string.Empty).Split('|').Select(u => u.Trim().TrimEnd('/')).Where(u => u.StartsWith("http")).ToArray()
			};
			if (string.IsNullOrEmpty(version.Master) || version.Master.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0
				|| string.IsNullOrEmpty(version.Asset) || version.Asset.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 || version.Cdn.Length == 0)
			{
				throw new InvalidDataException("current_version.json 不完整");
			}
			return version;
		}

		/// <summary>Brings the version's tables to the disk and makes it the current one.</summary>
		public static async UniTask SyncAsync(Version version, Action<int, int> onProgress, CancellationToken ct)
		{
			string folder = version.Folder;
			string done = Path.Combine(folder, Complete);
			if (!IsWhole(folder))
			{
				List<string> sources = Sources().OrderByDescending(u => u == answered).Select(TablesOf).ToList();
				(int first, byte[] manifest) = await ReNotesHttp.GetFirstAsync(sources.Select(u => u + ManifestName).ToArray(), ct);
				string[] from = await SameData(sources, first, manifest, ct);
				Dictionary<string, string> tables = Tables(manifest);
				foreach (string name in tables.Keys.Where(n => !IsWanted(n)).ToList()) tables.Remove(name);
				if (tables.Count == 0) throw new InvalidDataException("主数据清单是空的");
				Version old = LoadLast();
				await UniTask.RunOnThreadPool(() => TakeOver(old, tables, folder), cancellationToken: ct);
				List<ReNotesHttp.Item> missing = tables.Keys.Select(name => new ReNotesHttp.Item { Urls = from.Select(u => u + name).ToArray(), Path = Path.Combine(folder, name) })
					.Where(i => !File.Exists(i.Path)).ToList();
				await ReNotesHttp.DownloadAllAsync(missing, Parallel, (n, _) => onProgress?.Invoke(n, missing.Count), ct);
				ReNotesCache.WriteAllBytes(Path.Combine(folder, ManifestName), manifest, replace: true);
				ReNotesCache.WriteAllBytes(done, Encoding.UTF8.GetBytes(Wanted == null ? tables.Count.ToString() : string.Join("\n", Wanted)), replace: true);
			}
			ReNotesCache.WriteAllBytes(Path.Combine(RegionFolder, "last.json"), Encoding.UTF8.GetBytes(new JObject
			{
				["master"] = version.Master, ["asset"] = version.Asset, ["client"] = version.Client, ["cdn"] = new JArray(version.Cdn)
			}.ToString()), replace: true);
			Current = version;
			ReNotesCache.KeepNewest(RegionFolder, 2, folder, folders: true);
		}

		/// <summary>
		/// The sources that have the very same manifest, the first one first. A mirror may be hours behind, and tables of two
		/// versions must not mix.
		/// </summary>
		private static async UniTask<string[]> SameData(List<string> sources, int first, byte[] manifest, CancellationToken ct)
		{
			async UniTask<bool> Same(string source)
			{
				try
				{
					return (await ReNotesHttp.GetOnceAsync(source + ManifestName, 6f, ct)).AsSpan().SequenceEqual(manifest);
				}
				catch (ReNotesHttpException)
				{
					return false;
				}
			}
			bool[] same = await UniTask.WhenAll(sources.Select((u, i) => i == first ? UniTask.FromResult(true) : Same(u)));
			return sources.Where((_, i) => same[i]).OrderByDescending(u => u == sources[first]).ToArray();
		}

		/// <summary>The version the last sync left, whole on disk; null when there is none.</summary>
		public static Version LoadLast()
		{
			try
			{
				string file = Path.Combine(RegionFolder, "last.json");
				if (!File.Exists(file)) return null;
				JObject o = JObject.Parse(File.ReadAllText(file));
				var version = new Version { Region = Region, Master = (string)o["master"], Asset = (string)o["asset"], Client = (string)o["client"], Cdn = o["cdn"].ToObject<string[]>() };
				return IsWhole(version.Folder) ? version : null;
			}
			catch (Exception ex)
			{
				Debug.LogWarning("[ReNotesMaster] last.json: " + ex.Message);
				return null;
			}
		}

		public static void Use(Version version) => Current = version;

		/// <summary>
		/// A table's JSON for the game's loader (MasterDataManager.TableText), or null when the current version lacks it.
		/// The loader names tables without an extension, or with the ".bin" of the game's own files. Any thread.
		/// </summary>
		public static string Table(string name)
		{
			Version version = Current;
			if (version == null) return null;
			string file = Path.Combine(version.Folder, Path.GetFileNameWithoutExtension(name) + ".json");
			return File.Exists(file) ? File.ReadAllText(file, Encoding.UTF8) : null;
		}

		/// <summary>Table file → hash of the game's own file of it.</summary>
		private static Dictionary<string, string> Tables(byte[] manifest)
		{
			var tables = new Dictionary<string, string>();
			foreach (JToken f in (JArray)JObject.Parse(Encoding.UTF8.GetString(manifest))["files"])
			{
				string name = Path.GetFileNameWithoutExtension((string)f["name"]);
				if (name.Length > 0 && name.All(c => char.IsLetterOrDigit(c) || c == '_')) tables[name + ".json"] = (string)f["hash"];
			}
			return tables;
		}

		private static void TakeOver(Version old, Dictionary<string, string> tables, string folder)
		{
			Directory.CreateDirectory(folder);
			if (old == null || old.Folder == folder) return;
			string manifest = Path.Combine(old.Folder, ManifestName);
			if (!File.Exists(manifest)) return;
			foreach (KeyValuePair<string, string> had in Tables(File.ReadAllBytes(manifest)))
			{
				if (!tables.TryGetValue(had.Key, out string hash) || hash != had.Value) continue;
				string from = Path.Combine(old.Folder, had.Key), to = Path.Combine(folder, had.Key);
				if (File.Exists(from) && !File.Exists(to)) ReNotesCache.WriteAllBytes(to, File.ReadAllBytes(from));
			}
		}
	}
}
