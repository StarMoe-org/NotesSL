using System;
using System.Collections.Generic;
using System.Threading;
using App.LiveLogic;
using App.Video;
using CriWare.Assets;
using Cysharp.Threading.Tasks;
using Fwk.Generic;
using Fwk.Resource;
using SiriusAsset;
using UnityEngine;
using ZLinq;
using ZLinq.Linq;

namespace App.Live
{
	public class SkillCutInMovieLoadStep : ILiveResourceLoadStep
	{
		private static readonly MemberCardVideoPart[] UseParts = new MemberCardVideoPart[3]
		{
			MemberCardVideoPart.AnimePart2,
			MemberCardVideoPart.Live2DIn,
			MemberCardVideoPart.Live2DLoop
		};

		private List<ResourceHandle> _handles;

		private List<long> _targetAssetIds;

		private ILiveResourceLoadParameter _targetCachedParam;

		public int GetTaskCount(ILiveResourceLoadParameter param)
		{
			int count = GetTargetAssetIds(param).Count;
			return count + count * UseParts.Length;
		}

		public void CollectDownloadAddresses(ILiveResourceLoadParameter param, ICollection<string> addresses)
		{
			foreach (long targetAssetId in GetTargetAssetIds(param))
			{
				MemberCardVideoPart[] useParts = UseParts;
				if (useParts.Length >= 1)
				{
					long num = 0L;
					while (true)
					{
						addresses.Add(LiveAddressablePath.GetMemberCardMoviePartPath(targetAssetId, useParts[(nint)num]));
						if (num + 1L >= useParts.Length)
						{
							break;
						}
						num++;
					}
				}
				string memberCharacterSpriteMetaDataPath = LiveAddressablePath.GetMemberCharacterSpriteMetaDataPath(targetAssetId);
				if (SingletonBehaviour<ResourceManager>.Instance.ExistsAsset(memberCharacterSpriteMetaDataPath))
				{
					addresses.Add(memberCharacterSpriteMetaDataPath);
				}
			}
		}

		public async UniTask LoadAsync(ILiveResourceLoadParameter param, LiveResourceContainer container, Action onTaskCompleted, CancellationToken ct)
		{
			List<long> targetAssetIds = GetTargetAssetIds(param);
			List<long> assetIds = new List<long>(targetAssetIds.Count);
			Dictionary<long, Vector2> faceCenterPivots = new Dictionary<long, Vector2>(targetAssetIds.Count);
			_handles = new List<ResourceHandle>(targetAssetIds.Count * UseParts.Length);
			List<UniTask> list = new List<UniTask>((targetAssetIds.Count & 0x7FFFFFFF) << 1);
			foreach (long item in targetAssetIds)
			{
				list.Add(LoadMovieParts(item, assetIds, onTaskCompleted, ct));
				list.Add(LoadFaceCenterPivot(item, faceCenterPivots, onTaskCompleted, ct));
			}
			await UniTask.WhenAll(list);
			container.SkillCutInMovieAssetIds = assetIds;
			container.SkillCutInFaceCenterPivotDictionary = faceCenterPivots;
		}

		private List<long> GetTargetAssetIds(ILiveResourceLoadParameter param)
		{
			List<long> list = _targetAssetIds;
			if (list == null || _targetCachedParam != param)
			{
				list = new List<long>();
#if UNITY_WEBGL && !UNITY_EDITOR
				// NotesSL: the page cannot play these videos. With none listed the cut-in shows the member's picture, as it does for cards without a video.
				bool isShown = false;
#else
				bool isShown = param.IsShowLiveSkillEffect;
#endif
				if (isShown)
				{
					ValueEnumerable<FromEnumerable<IMemberData>, IMemberData> valueEnumerable = param.MemberDataContainer.SelfMemberList.AsValueEnumerable();
					ValueEnumerator<FromEnumerable<IMemberData>, IMemberData> enumerator = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable);
					using (FromEnumerable<IMemberData> fromEnumerable = valueEnumerable.Enumerator)
					{
						IMemberData current;
						while (fromEnumerable.TryGetNext(out current))
						{
							if (current.Rarity == MemberRarity.SSR && ExistsAllParts(current.AssetID))
							{
								list.Add(current.AssetID);
							}
						}
					}
					_targetAssetIds = list;
					_targetCachedParam = param;
				}
				else
				{
					_targetAssetIds = list;
					_targetCachedParam = param;
				}
			}
			return list;
		}

		private async UniTask LoadMovieParts(long assetId, List<long> assetIds, Action onTaskCompleted, CancellationToken ct)
		{
			ResourceHandle<CriManaUsmAsset>[] handles = new ResourceHandle<CriManaUsmAsset>[UseParts.Length];
			UniTask[] array = new UniTask[UseParts.Length];
			long num = 0L;
			int num2 = 0;
			while (num < UseParts.Length)
			{
				array[(nint)num] = LoadPartAsync(LiveAddressablePath.GetMemberCardMoviePartPath(assetId, UseParts[(nint)num]), num2, handles, ct);
				num++;
				num2++;
			}
			await UniTask.WhenAll(array);
			bool isCancellationRequested = ct.IsCancellationRequested;
			ResourceHandle<CriManaUsmAsset>[] array2 = handles;
			if (isCancellationRequested)
			{
				if (array2.Length < 1)
				{
					return;
				}
				long num3 = 0L;
				while (true)
				{
					array2[(nint)num3]?.Dispose();
					if (num3 + 1L >= array2.Length)
					{
						break;
					}
					num3++;
				}
				return;
			}
			bool flag3;
			if (array2.Length >= 1)
			{
				long num4 = 0L;
				bool flag = true;
				bool flag2;
				while (true)
				{
					flag2 = array2[(nint)num4]?.GetAsset() == null;
					if (num4 + 1L >= array2.Length)
					{
						break;
					}
					long num5 = num4 + 1L;
					flag = !flag2 && flag;
					num4 = num5;
				}
				flag3 = !flag2 && flag;
			}
			else
			{
				flag3 = true;
			}
			ResourceHandle<CriManaUsmAsset>[] array3 = handles;
			if (array3.Length >= 1)
			{
				long num6 = 0L;
				while (true)
				{
					ResourceHandle<CriManaUsmAsset> resourceHandle = array3[(nint)num6];
					if (flag3)
					{
						_handles.Add(resourceHandle);
					}
					else
					{
						resourceHandle?.Dispose();
					}
					onTaskCompleted();
					if (num6 + 1L >= array3.Length)
					{
						break;
					}
					num6++;
				}
			}
			if (flag3)
			{
				assetIds.Add(assetId);
			}
		}

		private static async UniTask LoadPartAsync(string address, int index, ResourceHandle<CriManaUsmAsset>[] handles, CancellationToken ct)
		{
			try
			{
				ResourceHandle<CriManaUsmAsset> resourceHandle = await ResourceManager.LoadAsync<CriManaUsmAsset>(address, ct);
				if (handles == null)
				{
					throw new NullReferenceException();
				}
				if (resourceHandle != null)
				{
					object obj = resourceHandle;
					if (((!handles.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
					{
						throw new ArrayTypeMismatchException();
					}
				}
				handles[index] = resourceHandle;
			}
			catch (Exception ex)
			{
				bool flag = ex is OperationCanceledException;
				if (!flag)
				{
				}
				if (!flag)
				{
					Debug.LogError($"[SkillCutInMovieLoadStep] 動画パートのロードに失敗しました ({address})\n{ex}");
				}
			}
		}

		private static async UniTask LoadFaceCenterPivot(long assetId, Dictionary<long, Vector2> results, Action onTaskCompleted, CancellationToken ct)
		{
			string address = LiveAddressablePath.GetMemberCharacterSpriteMetaDataPath(assetId);
			ResourceHandle<SpriteMetaDataAsset> handle = null;
			try
			{
				bool flag = SingletonBehaviour<ResourceManager>.Instance.ExistsAsset(address);
				string text = address;
				if (!flag)
				{
					Debug.LogWarning("[SkillCutInMovieLoadStep] スプライト定義アセットが無いため動画カットインの位置合わせを行いません (" + text + ")");
					return;
				}
				handle = await ResourceManager.LoadAsync<SpriteMetaDataAsset>(text, ct);
				SpriteMetaDataAsset spriteMetaDataAsset = handle?.GetAsset();
				if (spriteMetaDataAsset == null)
				{
					Debug.LogError("[SkillCutInMovieLoadStep] スプライト定義のロードに失敗しました (" + address + ")");
					return;
				}
				SpriteMetaDataAsset.Entry sprite = spriteMetaDataAsset.GetSprite("face_center");
				if (sprite != null)
				{
					results[assetId] = sprite.NormalizedPivot;
				}
				else
				{
					Debug.LogWarning("[SkillCutInMovieLoadStep] 顔中心スプライトの定義が無いため動画カットインの位置合わせを行いません (" + address + ")");
				}
			}
			catch (Exception ex)
			{
				bool flag2 = ex is OperationCanceledException;
				if (!flag2)
				{
				}
				if (!flag2)
				{
					Debug.LogError($"[SkillCutInMovieLoadStep] スプライト定義のロードに失敗しました ({address})\n{ex}");
				}
			}
			finally
			{
				ResourceHandle<SpriteMetaDataAsset> resourceHandle = handle;
				if (resourceHandle == null)
				{
					onTaskCompleted();
				}
				else
				{
					resourceHandle.Dispose();
					onTaskCompleted();
				}
			}
		}

		private static bool ExistsAllParts(long assetId)
		{
			MemberCardVideoPart[] useParts = UseParts;
			bool flag;
			if (useParts.Length >= 1)
			{
				long num = 0L;
				while (true)
				{
					string memberCardMoviePartPath = LiveAddressablePath.GetMemberCardMoviePartPath(assetId, useParts[(nint)num]);
					flag = SingletonBehaviour<ResourceManager>.Instance.ExistsAsset(memberCardMoviePartPath);
					if (!flag || num + 1L >= useParts.Length)
					{
						break;
					}
					num++;
				}
			}
			else
			{
				flag = true;
			}
			return flag;
		}

		public void Unload()
		{
			List<ResourceHandle> handles = _handles;
			if (handles == null)
			{
				return;
			}
			foreach (ResourceHandle item in handles)
			{
				item?.Dispose();
			}
			_handles = null;
		}
	}
}
