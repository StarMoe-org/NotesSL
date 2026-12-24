using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CriWare.Assets;
using Cysharp.Threading.Tasks;
using Fwk.Crypt;
using UnityEngine;
using UnityEngine.ResourceManagement;
using UnityEngine.ResourceManagement.ResourceLocations;
using UnityEngine.ResourceManagement.ResourceProviders;

namespace ReNotes
{
	/// <summary>
	/// Stands in front of the three providers the game's catalog names (Unity's bundles, the game's encrypted bundles, CRI
	/// files) and takes the locations of the CDN and of the APK; everything else, this build's own bundles, goes on to the
	/// provider it stands for. The game's encrypted provider would hand Unity the Android bundle as it is; here the converted
	/// copy is loaded (<see cref="ReNotesBundlePatcher"/>).
	/// </summary>
	public sealed class ReNotesBundleProvider : ResourceProviderBase
	{
		private readonly IResourceProvider game;
		private readonly bool cri;

		private ReNotesBundleProvider(IResourceProvider game)
		{
			this.game = game;
			cri = game is CriResourceProvider;
			m_ProviderId = game.ProviderId;
			m_BehaviourFlags = game.BehaviourFlags;
		}

		public static void Install(ResourceManager manager)
		{
			if (manager.ResourceProviders.Any(p => p is ReNotesBundleProvider)) return;
			foreach (IResourceProvider fresh in new IResourceProvider[] { new AssetBundleProvider(), new AssetBundleCryptProvider(), new CriResourceProvider() })
			{
				IResourceProvider game = manager.ResourceProviders.FirstOrDefault(p => p.ProviderId == fresh.ProviderId) ?? fresh;
				// The first provider of an id is the one that is used.
				manager.ResourceProviders.Insert(0, new ReNotesBundleProvider(game));
			}
		}

		private static bool IsOurs(IResourceLocation l) => ReNotesCdn.IsRemote(l.InternalId) || ReNotesCdn.IsShipped(l.InternalId);

		public override Type GetDefaultType(IResourceLocation location) => game.GetDefaultType(location);

		public override bool CanProvide(Type t, IResourceLocation location) => game.CanProvide(t, location);

		public override void Provide(ProvideHandle handle)
		{
			if (!IsOurs(handle.Location)) game.Provide(handle);
			else if (cri) ProvideCriAsync(handle).Forget();
			else ProvideBundleAsync(handle).Forget();
		}

		/// <summary>Fetches the file; the game's provider then finds it on disk (ReNotesCdn's address of it) and tells CRIWARE where it is.</summary>
		private async UniTaskVoid ProvideCriAsync(ProvideHandle handle)
		{
			try
			{
				await ReNotesCdn.FetchAsync(handle.Location.InternalId);
			}
			catch (Exception ex)
			{
				handle.Complete<object>(null, false, ex);
				return;
			}
			game.Provide(handle);
		}

		private static async UniTaskVoid ProvideBundleAsync(ProvideHandle handle)
		{
			var bundle = new ReNotesBundle();
			try
			{
				string id = handle.Location.InternalId;
				// Addressables' own "download only" asks for the file, not for the bundle.
				if (handle.Location.GetType().Name == "DownloadOnlyLocation")
				{
					await ReNotesCdn.FetchAsync(id);
					handle.Complete<ReNotesBundle>(null, true, null);
					return;
				}
				await bundle.LoadAsync(id);
			}
			catch (Exception ex)
			{
				Debug.LogWarning($"[ReNotesBundleProvider] {ReNotesCdn.RemoteName(handle.Location.InternalId)}: {ex.Message}");
				handle.Complete<ReNotesBundle>(null, false, ex);
				return;
			}
			handle.Complete(bundle, true, null);
		}

		public override void Release(IResourceLocation location, object asset)
		{
			if (asset is ReNotesBundle bundle) bundle.Unload();
			else game.Release(location, asset);
		}
	}

	/// <summary>One of the game's Android bundles, loaded.</summary>
	public sealed class ReNotesBundle : IAssetBundleResource
	{
		private static readonly Dictionary<string, UniTaskCompletionSource> unloading = new Dictionary<string, UniTaskCompletionSource>();

		private string id;
		private AssetBundle bundle;
		private Stream stream;

		public AssetBundle GetAssetBundle() => bundle;

		internal async UniTask LoadAsync(string id)
		{
			this.id = id;
			// Unity refuses a bundle whose last copy is still going away.
			while (unloading.TryGetValue(id, out UniTaskCompletionSource gone)) await gone.Task;
			string path = await ReNotesCdn.FetchAsync(id);
			string name = ReNotesCdn.LocalName(id), remote = ReNotesCdn.RemoteName(id);
			await UniTask.RunOnThreadPool(() =>
			{
				stream = ReNotesBundlePatcher.Open(name, new FileInfo(path).Length, () => ReNotesCdn.ReadPlain(path, remote)) ?? ReNotesCdn.OpenPlain(path, remote);
			});
			AssetBundleCreateRequest request;
			// The browser build reads the session's copy through the stream.
			if (!ReNotesWeb.Active && stream is FileStream file)
			{
				string from = file.Name;
				file.Dispose();
				stream = null;
				request = AssetBundle.LoadFromFileAsync(from);
			}
			else
			{
				request = AssetBundle.LoadFromStreamAsync(stream);
			}
			while (!request.isDone) await UniTask.Yield();
			bundle = request.assetBundle;
			if (bundle != null) return;
			stream?.Dispose();
			stream = null;
			throw new InvalidDataException("资源包打不开：" + remote);
		}

		internal void Unload()
		{
			if (bundle == null) return;
			AssetBundle old = bundle;
			bundle = null;
			var gone = unloading[id] = new UniTaskCompletionSource();
			old.UnloadAsync(true).completed += _ =>
			{
				stream?.Dispose();
				stream = null;
				unloading.Remove(id);
				gone.TrySetResult();
			};
		}
	}
}
