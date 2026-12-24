using System;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using Fwk.Resource;
using ReNotes;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace NotesSL
{
	/// <summary>
	/// The songs' jackets for the start screen. A jacket is downloaded the first time its song shows (the small one for the
	/// list, the full one for the picked song). Only copies of the size that is drawn stay in memory.
	/// </summary>
	public sealed class NSJackets
	{
		private const int SmallSize = 128, BigSize = 320;
		/// <summary>How long a song has to show before its jacket is fetched, so flying through the list fetches nothing.</summary>
		private const float Delay = 0.2f;
		private const int Batch = 4, KeepSmall = 160, KeepBig = 3;

		private sealed class Jacket
		{
			public string Address;
			public int Size;
			public RenderTexture Picture;
			public bool Failed, Loading;
			public float Since;
			public int Frame = -10;
		}

		private readonly Dictionary<string, Jacket> jackets = new Dictionary<string, Jacket>();

		/// <summary>The song's jacket, or null while it is not there yet. Call every frame it shows.</summary>
		public Texture Get(NSSong song, bool big)
		{
			if (song == null) return null;
			string address = big ? song.Master.GetJacketAssetAddress() : song.Master.GetSmallJacketAssetAddress();
			if (string.IsNullOrEmpty(address)) return null;
			if (!jackets.TryGetValue(address, out Jacket j)) jackets[address] = j = new Jacket { Address = address, Size = big ? BigSize : SmallSize };
			int frame = Time.frameCount;
			if (frame - j.Frame > 2) j.Since = Time.unscaledTime;
			j.Frame = frame;
			// The big one is not here yet: the small one, larger.
			return Alive(j.Picture) ? j.Picture : big ? Get(song, false) : null;
		}

		/// <summary>Every frame: fetches what shows and is missing.</summary>
		public void Tick()
		{
			int frame = Time.frameCount, busy = jackets.Values.Count(j => j.Loading);
			if (busy >= Batch) return;
			foreach (Jacket j in jackets.Values.Where(j => !j.Failed && !j.Loading && frame - j.Frame <= 2 && Time.unscaledTime - j.Since >= Delay && !Alive(j.Picture)).OrderByDescending(j => j.Size).Take(Batch - busy).ToList())
			{
				LoadAsync(j).Forget();
			}
		}

		/// <summary>The network is back: what could not be fetched is tried again.</summary>
		public void Retry()
		{
			foreach (Jacket j in jackets.Values) j.Failed = false;
		}

		private async UniTaskVoid LoadAsync(Jacket j)
		{
			// Offline only what is on the disk, or the missing ones would hold up those that are.
			if (ReNotesHttp.Offline && ReNotesCdn.Missing(ReNotesCdn.FilesFor(new[] { j.Address })).Count > 0)
			{
				j.Failed = true;
				return;
			}
			j.Loading = true;
			AsyncOperationHandle<Texture2D> handle = default;
			try
			{
				if (!AddressableConsts.TryResolveAddress(j.Address, out string key)) throw new InvalidOperationException("目录里没有 " + j.Address);
				handle = Addressables.LoadAssetAsync<Texture2D>(key);
				while (!handle.IsDone) await UniTask.Yield();
				if (handle.Status != AsyncOperationStatus.Succeeded || handle.Result == null) throw handle.OperationException ?? new InvalidOperationException(key);
				j.Picture = Shrink(handle.Result, j.Size);
				Trim();
			}
			catch (Exception ex)
			{
				j.Failed = true;
				Debug.LogWarning($"[NotesSL] jacket {j.Address}: {ex.Message}");
			}
			finally
			{
				if (handle.IsValid()) Addressables.Release(handle);
				j.Loading = false;
			}
		}

		/// <summary>A copy of that size, halved step by step so it does not shimmer.</summary>
		private static RenderTexture Shrink(Texture full, int size)
		{
			RenderTexture before = RenderTexture.active;
			Texture at = full;
			RenderTexture step = null;
			while (at.width > size * 2)
			{
				RenderTexture half = RenderTexture.GetTemporary(at.width / 2, at.height / 2, 0, RenderTextureFormat.ARGB32);
				half.filterMode = FilterMode.Bilinear;
				Graphics.Blit(at, half);
				if (step != null) RenderTexture.ReleaseTemporary(step);
				at = step = half;
			}
			var result = new RenderTexture(size, size, 0, RenderTextureFormat.ARGB32) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.DontSave };
			Graphics.Blit(at, result);
			if (step != null) RenderTexture.ReleaseTemporary(step);
			RenderTexture.active = before;
			return result;
		}

		/// <summary>Frees the copies that have not shown for the longest time.</summary>
		private void Trim()
		{
			int frame = Time.frameCount;
			foreach ((int size, int keep) in new[] { (SmallSize, KeepSmall), (BigSize, KeepBig) })
			{
				foreach (Jacket j in jackets.Values.Where(j => j.Size == size && j.Picture != null).OrderByDescending(j => j.Frame).Skip(keep).ToList())
				{
					if (frame - j.Frame <= 2) continue;
					j.Picture.Release();
					UnityEngine.Object.Destroy(j.Picture);
					j.Picture = null;
				}
			}
		}

		/// <summary>A render texture loses its picture when the graphics device is lost.</summary>
		private static bool Alive(RenderTexture t) => t != null && t.IsCreated();
	}
}
