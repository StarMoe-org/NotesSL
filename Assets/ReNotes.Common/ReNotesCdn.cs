using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using CriWare.Assets;
using Cysharp.Threading.Tasks;
using Fwk.Crypt;
using Fwk.Resource;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.AddressableAssets.ResourceLocators;
using UnityEngine.Networking;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceLocations;

namespace ReNotes
{
	/// <summary>
	/// The game's own assets, straight from its CDN and only as they are asked for. The CDN's catalog lists everything; a file
	/// is downloaded the first time something needs it (<see cref="ReNotesBundleProvider"/>), or ahead of time for a list of
	/// addresses (<see cref="PrepareAsync"/>: what a song needs). Files are kept as the CDN sends them (encrypted).
	/// </summary>
	public static class ReNotesCdn
	{
		/// <summary>One downloadable file of the catalog.</summary>
		public sealed class RemoteFile
		{
			/// <summary>The catalog's address of it, a placeholder host in front of "/asset/…".</summary>
			public string Id;
			public long Size;
			/// <summary>A CRI sound or movie, which CRIWARE reads itself; not a Unity bundle.</summary>
			public bool Cri;
			public string Path => LocalPath(Id);
		}

		private const string AssetPart = "/asset/";
		/// <summary>The few bundles only the APK has (scripts and TextMeshPro shaders), shipped with this app as they are.</summary>
		private const string ShippedPart = "/aa/Android/";
		/// <summary>Their names. On Android this build's own bundles are at the same address, so the folder alone does not tell.</summary>
		private const string ShippedShaders = "embthirdparty_assets_embthirdparty_textmeshpro_shaders_", ShippedScripts = "shared_monoscripts.bundle";
		private const string ShippedFolder = "ApkBundles";
		private const string Locale = "zh-Hant";
		private const int Parallel = 12;
		/// <summary>Longest file name kept as it is: Windows stops at 260 characters for the whole path.</summary>
		private const int MaxName = 120;

		private static readonly string CriProvider = typeof(CriResourceProvider).FullName;

		private static string[] roots = new string[0];

		/// <summary>Other hosts than the version's own: the game's CDN answers no browser, a page needs a copy or a relay of it.</summary>
		public static string[] AssetRoots { get; set; }

		private static AsyncOperationHandle<IResourceLocator> catalog;
		private static string catalogPath;
		private static string shippedRoot;

		public static bool IsReady => catalog.IsValid() && catalog.Status == AsyncOperationStatus.Succeeded;

		/// <summary>Once, after Addressables is initialized and before anything is loaded with it.</summary>
		public static void Install()
		{
#if (UNITY_ANDROID || UNITY_WEBGL) && !UNITY_EDITOR
			// Files inside the APK, or next to the page, cannot be opened as files, and these are encrypted: each is copied out when first needed.
			string copies = Path.Combine(ReNotesWeb.Active ? ReNotesWeb.SessionFolder : ReNotesPaths.AppData, "shipped");
			shippedRoot = Path.Combine(copies, Application.buildGUID) + "/";
			if (Directory.Exists(copies))
			{
				foreach (string old in Directory.GetDirectories(copies).Where(d => Path.GetFileName(d) != Application.buildGUID)) Directory.Delete(old, true);
			}
#else
			shippedRoot = Application.streamingAssetsPath + "/" + ShippedFolder + "/";
#endif
			Addressables.ResourceManager.InternalIdTransformFunc = Transform;
			ReNotesBundleProvider.Install(Addressables.ResourceManager);
		}

		// ------------------------------------------------------------------ the catalog

		private static string CatalogPath(ReNotesMaster.Version version) => Path.Combine(ReNotesPaths.Manifest, $"catalog_{version.Asset}_{Locale}.bin");

		public static async UniTask LoadCatalogAsync(ReNotesMaster.Version version, bool download, Action<long> onBytes, CancellationToken ct)
		{
			roots = AssetRoots ?? version.Cdn;
			string path = CatalogPath(version);
			if (!File.Exists(path))
			{
				if (!download) throw new FileNotFoundException("没有下载过资源目录", path);
				await ReNotesHttp.DownloadAsync(new ReNotesHttp.Item
				{
					Urls = roots.Select(r => $"{r}{AssetPart}Android/{Path.GetFileName(path)}").ToArray(),
					Path = path
				}, onBytes, ct);
			}
			if (catalogPath == path && IsReady) return;
			Unload();
			catalog = Addressables.LoadContentCatalogAsync(path, false);
			await catalog.ToUniTask();
			if (!IsReady)
			{
				Exception why = catalog.OperationException;
				Unload();
				ReNotesCache.TryDelete(path);
				throw new InvalidDataException("资源目录读不出来：" + why?.Message, why);
			}
			catalogPath = path;
			ReNotesCache.KeepNewest(ReNotesPaths.Manifest, 2, path);
			ReNotesCache.SweepOldVersions(AllFiles().Select(f => LocalName(f.Id)));
		}

		private static void Unload()
		{
			if (catalogPath != null) CatalogLocatorUtility.RemoveAll(catalogPath);
			if (catalog.IsValid()) Addressables.Release(catalog);
			catalog = default;
			catalogPath = null;
		}

		private static IEnumerable<RemoteFile> AllFiles()
		{
			var seen = new HashSet<string>();
			foreach (object key in catalog.Result.Keys)
			{
				if (!catalog.Result.Locate(key, typeof(object), out IList<IResourceLocation> found)) continue;
				foreach (IResourceLocation l in found)
				{
					if (IsRemote(l.InternalId) && seen.Add(l.InternalId)) yield return FileOf(l);
				}
			}
		}

		// ------------------------------------------------------------------ names

		public static bool IsRemote(string id) => id != null && id.StartsWith("http", StringComparison.OrdinalIgnoreCase) && id.IndexOf(AssetPart, StringComparison.Ordinal) > 0;

		public static bool IsShipped(string id)
		{
			if (id == null || id.Replace('\\', '/').IndexOf(ShippedPart, StringComparison.Ordinal) < 0) return false;
			string name = RemoteName(id);
			return name == ShippedScripts || name.StartsWith(ShippedShaders, StringComparison.Ordinal);
		}

		public static bool IsCri(IResourceLocation l) => l.ProviderId == CriProvider;

		/// <summary>The file's own name on the CDN; the decryption goes by it.</summary>
		public static string RemoteName(string id) => id.Substring(id.Replace('\\', '/').LastIndexOf('/') + 1);

		/// <summary>The name on this disk: the CDN's, with the middle of a long one replaced by a hash (its end is the content hash).</summary>
		public static string LocalName(string id)
		{
			string name = RemoteName(id);
			return name.Length <= MaxName ? name : name.Substring(0, 48) + "~" + ReNotesBundlePatcher.PatchedPrefix(name) + name.Substring(name.Length - 48);
		}

		public static string LocalPath(string id) => IsShipped(id) ? shippedRoot + RemoteName(id) : Path.Combine(ReNotesPaths.Bundles, LocalName(id));

		private static string[] Urls(string id)
		{
			string path = string.Join("/", id.Substring(id.IndexOf(AssetPart, StringComparison.Ordinal) + 1).Split('/').Select(Uri.EscapeDataString));
			return roots.Select(r => r + "/" + path).ToArray();
		}

		/// <summary>What Addressables is told for a location: a CRI file that is here by its path, anything else remote by its real address.</summary>
		private static string Transform(IResourceLocation l)
		{
			string id = l.InternalId;
			if (IsShipped(id)) return LocalPath(id);
			if (!IsRemote(id)) return id;
			if (IsCri(l))
			{
				string path = LocalPath(id);
				if (File.Exists(path)) return path;
			}
			return roots.Length > 0 ? Urls(id)[0] : id;
		}

		// ------------------------------------------------------------------ downloads

		private static RemoteFile FileOf(IResourceLocation l) => new RemoteFile
		{
			Id = l.InternalId, Cri = IsCri(l), Size = (l.Data as UnityEngine.ResourceManagement.ResourceProviders.AssetBundleRequestOptions)?.BundleSize ?? 0L
		};

		/// <summary>The files these addresses need, with what they depend on; an address the catalog does not have is passed to <paramref name="unknown"/>.</summary>
		public static List<RemoteFile> FilesFor(IEnumerable<string> addresses, List<string> unknown = null)
		{
			var files = new List<RemoteFile>();
			var seen = new HashSet<string>();
			void Visit(IResourceLocation l)
			{
				if (!seen.Add(l.ProviderId + "|" + l.InternalId)) return;
				if (IsRemote(l.InternalId)) files.Add(FileOf(l));
				if (!l.HasDependencies) return;
				foreach (IResourceLocation d in l.Dependencies) Visit(d);
			}
			foreach (string address in addresses.Where(a => !string.IsNullOrEmpty(a)).Distinct())
			{
				bool any = false;
				if (AddressableConsts.TryResolveAddress(address, out string key))
				{
					foreach (IResourceLocator locator in Addressables.ResourceLocators)
					{
						if (!locator.Locate(key, typeof(object), out IList<IResourceLocation> found) || found == null) continue;
						foreach (IResourceLocation l in found) Visit(l);
						any = found.Count > 0;
						if (any) break;
					}
				}
				if (!any) unknown?.Add(address);
			}
			return files;
		}

		public static List<RemoteFile> Missing(IEnumerable<RemoteFile> files) => files.Where(f => !File.Exists(f.Path)).ToList();

		/// <summary>
		/// Downloads what is missing of the files these addresses need and converts it for this computer's graphics card.
		/// <paramref name="onProgress"/>: a line for the user, 0..1, bytes so far, bytes in all.
		/// </summary>
		public static async UniTask PrepareAsync(IEnumerable<string> addresses, Action<string, float, long, long> onProgress, CancellationToken ct)
		{
			var unknown = new List<string>();
			List<RemoteFile> files = FilesFor(addresses, unknown);
			if (unknown.Count > 0) Debug.LogWarning($"[ReNotesCdn] not in the catalog: {string.Join(", ", unknown)}");
			List<RemoteFile> missing = Missing(files);
			long total = missing.Sum(f => f.Size);
			if (missing.Count > 0) onProgress?.Invoke($"下载 0/{missing.Count}", 0f, 0L, total);
			try
			{
				await ReNotesHttp.DownloadAllAsync(missing.Select(f => new ReNotesHttp.Item { Urls = Urls(f.Id), Path = f.Path, Size = f.Size }).ToList(), Parallel, (done, bytes) =>
				{
					float p = total > 0 ? Mathf.Clamp01((float)bytes / total) : (float)done / missing.Count;
					onProgress?.Invoke($"下载 {done}/{missing.Count}  {bytes / 1048576f:0.0} MB", p, bytes, Math.Max(total, bytes));
				}, ct);
			}
			catch (ReNotesHttpException ex) when (ReNotesHttp.Offline)
			{
				Debug.LogWarning("[ReNotesCdn] " + ex.Message);
				throw new InvalidOperationException($"没有联网，还缺 {missing.Count} 个文件，联网后再试");
			}
			if (!ReNotesBundlePatcher.Active) return;
			RemoteFile[] bundles = files.Where(f => !f.Cri).ToArray();
			int converted = 0, next = 0;
			async UniTask Worker()
			{
				while (next < bundles.Length)
				{
					ct.ThrowIfCancellationRequested();
					string id = bundles[next++].Id;
					await ReNotesBundlePatcher.Prepare(LocalName(id), new FileInfo(LocalPath(id)).Length, () => ReadPlain(LocalPath(id), RemoteName(id)));
					converted++;
					onProgress?.Invoke($"转换 {converted}/{bundles.Length}（每个文件只做一次）", (float)converted / bundles.Length, total, total);
				}
			}
			await UniTask.WhenAll(Enumerable.Range(0, Mathf.Clamp(SystemInfo.processorCount / 2, 1, 6)).Select(_ => Worker()));
		}

		private static readonly Dictionary<string, UniTaskCompletionSource> running = new Dictionary<string, UniTaskCompletionSource>();

		/// <summary>The file on disk, downloaded now when it is not there yet; requests for one file share one download.</summary>
		public static async UniTask<string> FetchAsync(string id)
		{
			string path = LocalPath(id);
			if (File.Exists(path)) return path;
			if (running.TryGetValue(path, out UniTaskCompletionSource other))
			{
				await other.Task;
				return path;
			}
			var mine = running[path] = new UniTaskCompletionSource();
			try
			{
				if (IsShipped(id)) await CopyShippedAsync(RemoteName(id), path);
				else await ReNotesHttp.DownloadAsync(new ReNotesHttp.Item { Urls = Urls(id), Path = path }, null, CancellationToken.None);
				mine.TrySetResult();
			}
			catch (Exception ex)
			{
				mine.TrySetException(ex);
				_ = mine.Task.SuppressCancellationThrow().ContinueWith(_ => { });
				throw;
			}
			finally
			{
				running.Remove(path);
			}
			return path;
		}

		private static async UniTask CopyShippedAsync(string name, string path)
		{
			string source = Application.streamingAssetsPath + "/" + ShippedFolder + "/" + name;
			// Only Android and the browser keep them where a web request is needed; elsewhere the path itself is the file, and it is missing.
			if (source == path || source.IndexOf("://", StringComparison.Ordinal) < 0) throw new FileNotFoundException("程序自带的文件不见了", path);
			using UnityWebRequest request = UnityWebRequest.Get(source);
			UnityWebRequestAsyncOperation op = request.SendWebRequest();
			while (!op.isDone) await UniTask.Yield();
			if (request.result != UnityWebRequest.Result.Success) throw new IOException($"程序自带的文件读不出来：{name}（{request.error}）");
			ReNotesCache.WriteAllBytes(path, request.downloadHandler.data);
		}

		// ------------------------------------------------------------------ reading

		private static bool IsPlain(byte[] head) => head.Length >= 7 && Encoding.ASCII.GetString(head, 0, 7) == "UnityFS";

		/// <summary>The bundle as Unity reads it: the CDN's encryption (over the start of the file) taken off.</summary>
		public static Stream OpenPlain(string path, string remoteName)
		{
			FileStream file = File.OpenRead(path);
			var head = new byte[7];
			int n = file.Read(head, 0, head.Length);
			file.Position = 0;
			if (n < head.Length || IsPlain(head)) return file;
			return new AssetBundleCryptStream(file, AssetBundleCryptKey.Key, AssetBundleCryptKey.GetNonceFor(remoteName), AssetBundleCryptKey.EncryptedHeaderSize);
		}

		public static byte[] ReadPlain(string path, string remoteName)
		{
			using Stream s = OpenPlain(path, remoteName);
			var data = new byte[s.Length];
			int at = 0;
			while (at < data.Length)
			{
				int n = s.Read(data, at, data.Length - at);
				if (n <= 0) throw new EndOfStreamException(path);
				at += n;
			}
			return data;
		}
	}
}
