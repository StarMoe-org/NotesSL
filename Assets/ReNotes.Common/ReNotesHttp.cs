using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

namespace ReNotes
{
	/// <summary>Plain GET requests, to memory or to a file, and many files at once with one progress.</summary>
	public static class ReNotesHttp
	{
		/// <summary>One file to fetch: tried from each address in turn.</summary>
		public sealed class Item
		{
			public string[] Urls;
			public string Path;
			/// <summary>The expected size when the caller knows it, only for the progress; 0 = unknown.</summary>
			public long Size;
		}

		/// <summary>A request that gets no byte for this long is given up.</summary>
		private const float StallSeconds = 10f, OfflineStallSeconds = 4f;
		/// <summary>How long the next address waits for the one before it in <see cref="GetFirstAsync"/>.</summary>
		private const float HedgeSeconds = 2.5f;
		private const int Attempts = 3;

		/// <summary>
		/// The last sync got no answer. A file is then tried once and shortly, so what is missing is said soon; the first
		/// answer from anywhere ends it.
		/// </summary>
		public static bool Offline { get; set; }

		public static UniTask<byte[]> GetAsync(string url, CancellationToken ct) => GetAsync(new[] { url }, ct);

		public static async UniTask<byte[]> GetAsync(string[] urls, CancellationToken ct)
		{
			byte[] data = null;
			await TryEach(urls, async url =>
			{
				using UnityWebRequest request = UnityWebRequest.Get(url);
				await SendAsync(request, null, ct);
				data = request.downloadHandler.data;
			}, ct);
			return data;
		}

		/// <summary>One try, given up after <paramref name="stall"/> seconds without a byte.</summary>
		public static async UniTask<byte[]> GetOnceAsync(string url, float stall, CancellationToken ct)
		{
			using UnityWebRequest request = UnityWebRequest.Get(url);
			await SendAsync(request, null, ct, stall);
			return request.downloadHandler.data;
		}

		/// <summary>
		/// The first answer of several addresses of the same thing: each next one is asked when those before it have failed or
		/// are slow. Returns which one it was. Throws the first address' error when none answers.
		/// </summary>
		public static async UniTask<(int from, byte[] data)> GetFirstAsync(string[] urls, CancellationToken ct)
		{
			using CancellationTokenSource stop = CancellationTokenSource.CreateLinkedTokenSource(ct);
			int winner = -1, failed = 0;
			byte[] answer = null;
			var errors = new Exception[urls.Length];
			async UniTask Ask(int i)
			{
				float at = Time.realtimeSinceStartup + i * HedgeSeconds;
				while (failed < i && Time.realtimeSinceStartup < at && !stop.IsCancellationRequested) await UniTask.Yield();
				if (stop.IsCancellationRequested) return;
				try
				{
					byte[] data = await GetAsync(urls[i], stop.Token);
					if (winner >= 0) return;
					winner = i;
					answer = data;
					stop.Cancel();
				}
				catch (OperationCanceledException)
				{
				}
				catch (Exception ex)
				{
					errors[i] = ex;
					failed++;
				}
			}
			await UniTask.WhenAll(urls.Select((_, i) => Ask(i)));
			ct.ThrowIfCancellationRequested();
			if (winner < 0) System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(errors.First(e => e != null)).Throw();
			return (winner, answer);
		}

		/// <summary>Downloads to a temporary file next to the target and moves it there when it is whole.</summary>
		public static async UniTask DownloadAsync(Item item, Action<long> onBytes, CancellationToken ct)
		{
			await TryEach(item.Urls, async url =>
			{
				Directory.CreateDirectory(System.IO.Path.GetDirectoryName(item.Path));
				string temp = ReNotesCache.TempFor(item.Path);
				try
				{
					using (var request = new UnityWebRequest(url, UnityWebRequest.kHttpVerbGET))
					{
						// The browser's files are memory anyway.
						request.downloadHandler = ReNotesWeb.Active ? new DownloadHandlerBuffer() : (DownloadHandler)new DownloadHandlerFile(temp) { removeFileOnAbort = true };
						await SendAsync(request, onBytes, ct);
						if (ReNotesWeb.Active) File.WriteAllBytes(temp, request.downloadHandler.data);
					}
					ReNotesCache.Commit(temp, item.Path);
				}
				catch (Exception)
				{
					ReNotesCache.TryDelete(temp);
					throw;
				}
			}, ct);
		}

		/// <summary>
		/// Fetches all of them, <paramref name="parallel"/> at a time. The first file that cannot be had stops the rest and
		/// its error is thrown; what is already on disk stays.
		/// </summary>
		public static async UniTask DownloadAllAsync(IReadOnlyList<Item> items, int parallel, Action<int, long> onProgress, CancellationToken ct)
		{
			if (items.Count == 0) return;
			using CancellationTokenSource stop = CancellationTokenSource.CreateLinkedTokenSource(ct);
			var got = new long[items.Count];
			int next = 0, done = 0;
			Exception error = null;
			void Report()
			{
				if (onProgress == null) return;
				long bytes = 0L;
				foreach (long b in got) bytes += b;
				onProgress(done, bytes);
			}
			async UniTask Worker()
			{
				while (!stop.IsCancellationRequested && next < items.Count)
				{
					int i = next++;
					try
					{
						await DownloadAsync(items[i], bytes =>
						{
							got[i] = bytes;
							Report();
						}, stop.Token);
						done++;
						Report();
					}
					catch (Exception ex)
					{
						if (error == null && !ct.IsCancellationRequested) error = ex;
						stop.Cancel();
						return;
					}
				}
			}
			var workers = new UniTask[Mathf.Min(parallel, items.Count)];
			for (int w = 0; w < workers.Length; w++) workers[w] = Worker();
			await UniTask.WhenAll(workers);
			ct.ThrowIfCancellationRequested();
			if (error != null) System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(error).Throw();
		}

		private static async UniTask TryEach(string[] urls, Func<string, UniTask> fetch, CancellationToken ct)
		{
			for (int attempt = 0; ; attempt++)
			{
				string url = urls[attempt % urls.Length];
				try
				{
					await fetch(url);
					return;
				}
				catch (ReNotesHttpException ex) when (!Offline && attempt + 1 < Mathf.Max(Attempts, urls.Length) && Worth(ex.Code, urls.Length))
				{
					Debug.LogWarning($"[ReNotesHttp] {ex.Message}, again: {url}");
					await UniTask.Delay(400 * (attempt + 1), DelayType.UnscaledDeltaTime, PlayerLoopTiming.Update, ct);
				}
			}
		}

		/// <summary>A file that is not there is not asked for again, unless another host may have it.</summary>
		private static bool Worth(long code, int hosts) => code == 0 || code == 408 || code == 429 || code >= 500 || hosts > 1;

		private static async UniTask SendAsync(UnityWebRequest request, Action<long> onBytes, CancellationToken ct, float stall = 0f)
		{
			if (stall <= 0f) stall = Offline ? OfflineStallSeconds : StallSeconds;
			// Loading stops the page's only thread for seconds at a time, and with it the count of what came in.
			if (ReNotesWeb.Active) stall *= 6f;
			UnityWebRequestAsyncOperation op = request.SendWebRequest();
			ulong last = 0;
			float at = Time.realtimeSinceStartup;
			while (!op.isDone)
			{
				if (ct.IsCancellationRequested)
				{
					request.Abort();
					ct.ThrowIfCancellationRequested();
				}
				ulong now = request.downloadedBytes;
				if (now != last)
				{
					last = now;
					at = Time.realtimeSinceStartup;
					onBytes?.Invoke((long)now);
				}
				else if (Time.realtimeSinceStartup - at > stall)
				{
					request.Abort();
					throw new ReNotesHttpException(request.url, 0, "Request timeout");
				}
				await UniTask.Yield();
			}
			ct.ThrowIfCancellationRequested();
			if (request.result != UnityWebRequest.Result.Success) throw new ReNotesHttpException(request.url, request.responseCode, request.error);
			Offline = false;
			onBytes?.Invoke((long)request.downloadedBytes);
		}
	}
}
