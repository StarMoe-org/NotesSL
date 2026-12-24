using System;
using System.Collections.Generic;
using System.Threading;
using App.LiveBase;
using App.Video;
using Common.Master;
using CriWare.Assets;
using CriWare.CriMana;
using Cysharp.Threading.Tasks;
using Fwk.Generic;
using Fwk.Video;
using ZLinq;
using ZLinq.Linq;

namespace App.Live
{
	public class VideoLoadStep : ILiveResourceLoadStep
	{
		private readonly VideoLoader _videoLoader;

		public VideoLoadStep(VideoLoader videoLoader)
		{
			_videoLoader = videoLoader;
		}

		public int GetTaskCount(ILiveResourceLoadParameter param)
		{
			int count = param.GekisouVideoIdOrderList.Count;
			int count2 = param.GekisouVideoIdOrderList.Count;
			return (param.LiveBackgroundMovieId > 0L) ? (((count2 > 0) ? (count + 1) : count) + 1) : ((count2 > 0) ? (count + 1) : count);
		}

		public void CollectDownloadAddresses(ILiveResourceLoadParameter param, ICollection<string> addresses)
		{
			ValueEnumerable<FromEnumerable<long>, long> valueEnumerable = param.GekisouVideoIdOrderList.AsValueEnumerable();
			ValueEnumerator<FromEnumerable<long>, long> enumerator = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable);
			using (FromEnumerable<long> fromEnumerable = valueEnumerable.Enumerator)
			{
				long current;
				while (fromEnumerable.TryGetNext(out current))
				{
					addresses.Add(GetVideoAssetAddress(current));
				}
			}
			if (param.LiveBackgroundMovieId > 0L)
			{
				addresses.Add(GetVideoAssetAddress(param.LiveBackgroundMovieId));
			}
		}

		public async UniTask LoadAsync(ILiveResourceLoadParameter param, LiveResourceContainer container, Action onTaskCompleted, CancellationToken ct)
		{
			List<UniTask> list = new List<UniTask>();
			CriManaUsmAsset[] gekisouVideoArray = new CriManaUsmAsset[param.GekisouVideoIdOrderList.Count];
			ValueEnumerable<Select2<FromEnumerable<long>, long, (long, int)>, (long, int)> valueEnumerable = param.GekisouVideoIdOrderList.AsValueEnumerable().Select((long v, int i) =>
			{
				(long, int) tuple = default;
				return (v: v, i: i);
			});
			ValueEnumerableExtensions.GetEnumerator(in valueEnumerable);
			using (Select2<FromEnumerable<long>, long, (long, int)> select = valueEnumerable.Enumerator)
			{
				(long, int) current;
				while (select.TryGetNext(out current))
				{
					list.Add(LoadPerformanceVideoAsset(current.Item1, current.Item2, gekisouVideoArray, onTaskCompleted, ct));
				}
			}
			VideoInfo gekisouVideoInfo = null;
			if (param.GekisouVideoIdOrderList.Count >= 1)
			{
				list.Add(LoadPrepareVideo(param.GekisouVideoIdOrderList[0], onTaskCompleted, ct, (VideoInfo info) =>
				{
					gekisouVideoInfo = info;
				}));
			}
			VideoInfo liveBackgroundMovieVideoInfo = null;
			if (param.LiveBackgroundMovieId >= 1L)
			{
				bool useLiveMusicVideo = param.UseLiveMusicVideo;
				LiveScreenMode screenMode = param.ScreenMode;
				list.Add(LoadBackgroundMovieVideoInfo(param.LiveBackgroundMovieId, onTaskCompleted: onTaskCompleted, ct: ct, setter: (VideoInfo info) =>
				{
					liveBackgroundMovieVideoInfo = info;
				}, isOverrideShader: (uint)screenMode < 2u, timerType: useLiveMusicVideo ? Player.TimerType.User : Player.TimerType.Audio));
			}
			await UniTask.WhenAll(list);
			container.GekisouVideoAssetList = gekisouVideoArray;
			container.GekisouVideoInfo = gekisouVideoInfo;
			container.LiveBackgroundMovieVideoInfo = liveBackgroundMovieVideoInfo;
		}

		private async UniTask LoadPerformanceVideoAsset(long videoId, int index, CriManaUsmAsset[] array, Action onTaskCompleted, CancellationToken ct)
		{
			CriManaUsmAsset criManaUsmAsset = await LoadVideo(videoId, ct);
			if (ct.IsCancellationRequested || _videoLoader.IsDisposed)
			{
				return;
			}
			if (array == null)
			{
				throw new NullReferenceException();
			}
			if (criManaUsmAsset is not null)
			{
				object obj = criManaUsmAsset;
				if (((!array.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
				{
					throw new ArrayTypeMismatchException();
				}
			}
			array[index] = criManaUsmAsset;
			onTaskCompleted();
		}

		private async UniTask LoadPrepareVideo(long videoId, Action onTaskCompleted, CancellationToken ct, Action<VideoInfo> setter)
		{
			setter(await PrepareVideo(videoId, ct));
			onTaskCompleted();
		}

		private async UniTask LoadBackgroundMovieVideoInfo(long videoId, bool isOverrideShader, Player.TimerType timerType, Action onTaskCompleted, CancellationToken ct, Action<VideoInfo> setter)
		{
			VideoInfo videoInfo = await PrepareVideo(videoId, ct, isOverrideShader, timerType);
			setter(videoInfo);
			videoInfo?.OnUpdate();
			onTaskCompleted();
		}

		private async UniTask<CriManaUsmAsset> LoadVideo(long videoId, CancellationToken ct)
		{
			CriManaUsmAsset criManaUsmAsset = await (await _videoLoader.Load(videoId, ct));
			return ct.IsCancellationRequested ? null : (_videoLoader.IsDisposed ? null : criManaUsmAsset);
		}

		private async UniTask<VideoInfo> PrepareVideo(long videoId, CancellationToken ct, bool isOverrideShader = true, Player.TimerType timerType = Player.TimerType.Audio)
		{
			VideoInfo videoInfo = await _videoLoader.LoadAndPrepare(videoId, 1f, ct, isOverrideShader, timerType);
			return ct.IsCancellationRequested ? null : (_videoLoader.IsDisposed ? null : videoInfo);
		}

		private static string GetVideoAssetAddress(long videoId)
		{
			return VideoAssetHelper.GetAssetAddress(SingletonBase<MasterLoader>.Instance.GetVideo(videoId).AssetName);
		}

		public void Unload()
		{
		}
	}
}
