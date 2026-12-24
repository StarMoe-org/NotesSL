using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using App.BlurGenerator;
using App.LiveLogic;
using App.Master;
using Cpp2CS.Layouts;
using Cysharp.Threading.Tasks;
using Fwk.Generic;
using Fwk.Resource;
using LiveLogger;
using UnityEngine;
using ZLinq;
using ZLinq.Linq;

namespace App.Live
{
	public class MemberSpriteLoadStep : ILiveResourceLoadStep
	{
		private static readonly long[] TutorialRankIconCharacterIds = new long[5] { 1L, 6L, 11L, 16L, 21L };

		private List<ResourceHandle> _handles;

		private ResourceHandle _blurSettingsHandle;

		private List<RenderTexture> _generatedBgRenderTextures;

		private List<long> _rankIconAssetIds;

		private ILiveResourceLoadParameter _rankIconCachedParam;

		public int GetTaskCount(ILiveResourceLoadParameter param)
		{
			int count = param.MemberDataContainer.SelfMemberList.Count;
			return param.MemberDataContainer.SelfSupportList.Count + ((count & 0x3FFFFFFF) << 2) + GetRankIconAssetIds(param).Count + 1;
		}

		private static bool IsTutorialRankIcon(ILiveResourceLoadParameter param)
		{
			if (param.IsTutorial)
			{
				return param.IsGekisouEnabled;
			}
			return false;
		}

		private List<long> GetRankIconAssetIds(ILiveResourceLoadParameter param)
		{
			List<long> list = _rankIconAssetIds;
			while (true)
			{
				if (list != null)
				{
					if (_rankIconCachedParam != param)
					{
						list = null;
						continue;
					}
					break;
				}
				list = (_rankIconAssetIds = BuildRankIconAssetIds(param));
				_rankIconCachedParam = param;
				break;
			}
			return list;
		}

		private static List<long> BuildRankIconAssetIds(ILiveResourceLoadParameter param)
		{
			List<long> list;
			if (IsTutorialRankIcon(param))
			{
				MasterMemberCardBox masterMemberCardBox = SingletonBase<MasterLoader>.Instance.Get<MasterMemberCardBox>();
				list = new List<long>(TutorialRankIconCharacterIds.Length);
				long[] tutorialRankIconCharacterIds = TutorialRankIconCharacterIds;
				int num = tutorialRankIconCharacterIds.Length;
				if (num >= 1)
				{
					long num2 = 0L;
					uint num3 = (uint)num;
					while (true)
					{
						if ((uint)num2 >= num3)
						{
							throw new IndexOutOfRangeException();
						}
						if (masterMemberCardBox == null)
						{
							throw new NullReferenceException();
						}
						long num4 = tutorialRankIconCharacterIds[(nint)num2];
						MasterMemberCard firstCardByCharacterIdAndRarity = masterMemberCardBox.GetFirstCardByCharacterIdAndRarity(num4, CardRarity.R);
						if (firstCardByCharacterIdAndRarity != null)
						{
							list.Add(firstCardByCharacterIdAndRarity.AssetID);
						}
						else
						{
							LiveLog.LogError(string.Format("[{0}] 順位アイコン用の R カードがありません (characterId={1})", "MemberSpriteLoadStep", num4), LiveCategory.View, throwException: false);
							list.Add(0L);
						}
						int num5 = tutorialRankIconCharacterIds.Length;
						if (num2 + 1L >= num5)
						{
							break;
						}
						num2++;
						num3 = (uint)num5;
					}
				}
				return list;
			}
			IReadOnlyList<IMemberData>[] playerMembersArray = param.MemberDataContainer.PlayerMembersArray;
			list = new List<long>(playerMembersArray.Length);
			if (playerMembersArray.Length < 1)
			{
				return list;
			}
			long num6 = 0L;
			int num7 = 0;
			while (true)
			{
				list.Add(playerMembersArray[(nint)num6][2].AssetID);
				if (num7 + 1 >= playerMembersArray.Length)
				{
					break;
				}
				num6++;
				num7++;
			}
			return list;
		}

		public void CollectDownloadAddresses(ILiveResourceLoadParameter param, ICollection<string> addresses)
		{
			addresses.Add("Live/Settings/MemberCardBackgroundBlurSettings");
			ValueEnumerable<FromEnumerable<IMemberData>, IMemberData> valueEnumerable = param.MemberDataContainer.SelfMemberList.AsValueEnumerable();
			ValueEnumerator<FromEnumerable<IMemberData>, IMemberData> enumerator = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable);
			using (FromEnumerable<IMemberData> fromEnumerable = valueEnumerable.Enumerator)
			{
				IMemberData current;
				while (fromEnumerable.TryGetNext(out current))
				{
					addresses.Add(LiveAddressablePath.GetMemberResultSpritePath(current.AssetID));
					addresses.Add(LiveAddressablePath.GetMemberThumbnailSpritePath(current.AssetID));
					addresses.Add(LiveAddressablePath.GetMemberSkillSpritePath(current.AssetID));
				}
			}
			if (!IsTutorialRankIcon(param))
			{
				return;
			}
			foreach (long rankIconAssetId in GetRankIconAssetIds(param))
			{
				if (rankIconAssetId != 0L)
				{
					addresses.Add(LiveAddressablePath.GetMemberThumbnailSpritePath(rankIconAssetId));
				}
			}
		}

		public async UniTask LoadAsync(ILiveResourceLoadParameter param, LiveResourceContainer container, Action onTaskCompleted, CancellationToken ct)
		{
			IReadOnlyList<IMemberData> selfMembers = param.MemberDataContainer.SelfMemberList;
			IReadOnlyList<ISupportData> selfSupports = param.MemberDataContainer.SelfSupportList;
			List<long> rankIconAssetIds = GetRankIconAssetIds(param);
			Dictionary<long, Sprite> memberResultDict = new Dictionary<long, Sprite>(selfMembers.Count);
			Dictionary<long, Texture> backgroundDict = new Dictionary<long, Texture>(selfMembers.Count);
			Dictionary<long, Sprite> thumbnailDict = new Dictionary<long, Sprite>(selfMembers.Count);
			Dictionary<long, Sprite> skillDict = new Dictionary<long, Sprite>(selfMembers.Count);
			Dictionary<long, Sprite> supportSkillDict = new Dictionary<long, Sprite>(selfSupports.Count);
			Sprite[] rankIconThumbnails = new Sprite[rankIconAssetIds.Count];
			int count = selfMembers.Count;
			_handles = new List<ResourceHandle>(selfSupports.Count + (count + ((count & 0x7FFFFFFF) << 1) + rankIconAssetIds.Count));
			_generatedBgRenderTextures = new List<RenderTexture>(selfMembers.Count);
			MemberCardBackgroundBlurSettings blurSettings = await LoadBlurSettingsAsync(onTaskCompleted, ct);
			if (ct.IsCancellationRequested)
			{
				return;
			}
			Shader blurShader = Shader.Find("Hidden/SimpleGaussianBlur");
			if (!(blurShader == null))
			{
				List<UniTask> list = new List<UniTask>();
				ValueEnumerable<FromEnumerable<IMemberData>, IMemberData> valueEnumerable = selfMembers.AsValueEnumerable();
				ValueEnumerableExtensions.GetEnumerator(in valueEnumerable);
				using (FromEnumerable<IMemberData> fromEnumerable = valueEnumerable.Enumerator)
				{
					IMemberData current;
					while (fromEnumerable.TryGetNext(out current))
					{
						list.Add(LoadSprite(LiveAddressablePath.GetMemberResultSpritePath(current.AssetID), current.ID, memberResultDict, onTaskCompleted, ct));
						list.Add(LoadSprite(LiveAddressablePath.GetMemberThumbnailSpritePath(current.AssetID), current.ID, thumbnailDict, onTaskCompleted, ct));
						list.Add(LoadSprite(LiveAddressablePath.GetMemberSkillSpritePath(current.AssetID), current.ID, skillDict, onTaskCompleted, ct));
					}
				}
				ValueEnumerable<FromEnumerable<ISupportData>, ISupportData> valueEnumerable2 = selfSupports.AsValueEnumerable();
				ValueEnumerableExtensions.GetEnumerator(in valueEnumerable2);
				using (FromEnumerable<ISupportData> fromEnumerable2 = valueEnumerable2.Enumerator)
				{
					ISupportData current2;
					while (fromEnumerable2.TryGetNext(out current2))
					{
						list.Add(LoadSupportSkillSprite(current2, supportSkillDict, onTaskCompleted, ct));
					}
				}
				List<long> list2 = rankIconAssetIds;
				for (int num = 0; num < list2.Count; num++)
				{
					list.Add(LoadRankIconThumbnail(num, list2[num], rankIconThumbnails, onTaskCompleted, ct));
					list2 = rankIconAssetIds;
				}
				await UniTask.WhenAll(list);
				ValueEnumerator<FromEnumerable<IMemberData>, IMemberData> source = selfMembers.AsValueEnumerable().GetEnumerator<FromEnumerable<IMemberData>, IMemberData>();
				try
				{
					while (Unsafe.As<ValueEnumerator<FromEnumerable<IMemberData>, IMemberData>, Cpp2CS.Layouts.ZLinq_ValueEnumerator_2<FromEnumerable<IMemberData>, IMemberData>>(ref source).enumerator.TryGetNext(out Unsafe.As<ValueEnumerator<FromEnumerable<IMemberData>, IMemberData>, Cpp2CS.Layouts.ZLinq_ValueEnumerator_2<FromEnumerable<IMemberData>, IMemberData>>(ref source).current))
					{
						await LoadAndBlurBackgroundAsync(((ValueEnumerator<FromEnumerable<IMemberData>, IMemberData>)source).Current, blurSettings, blurShader, backgroundDict, onTaskCompleted, ct);
						if (!ct.IsCancellationRequested)
						{
							continue;
						}
						return;
					}
					Unsafe.As<ValueEnumerator<FromEnumerable<IMemberData>, IMemberData>, Cpp2CS.Layouts.ZLinq_ValueEnumerator_2<FromEnumerable<IMemberData>, IMemberData>>(ref source).current = null;
				}
				finally
				{
					Unsafe.As<ValueEnumerator<FromEnumerable<IMemberData>, IMemberData>, Cpp2CS.Layouts.ZLinq_ValueEnumerator_2<FromEnumerable<IMemberData>, IMemberData>>(ref source).enumerator.Dispose();
				}
				container.MemberResultSpriteAssetDictionary = memberResultDict;
				container.MemberBackgroundSpriteCenterFaceAssetDictionary = backgroundDict;
				container.MemberThumbnailAssetDictionary = thumbnailDict;
				container.PlayerMemberSkillSpriteAssetDictionary = skillDict;
				container.PlayerSupportSkillSpriteAssetDictionary = supportSkillDict;
				container.PlayerLeaderMemberThumbnailSpriteAssetArray = rankIconThumbnails;
				return;
			}
			throw new InvalidOperationException("[MemberSpriteLoadStep] Shader \"Hidden/SimpleGaussianBlur\" not found.");
		}

		private async UniTask<MemberCardBackgroundBlurSettings> LoadBlurSettingsAsync(Action onTaskCompleted, CancellationToken ct)
		{
			ResourceHandle resourceHandle = await SingletonBehaviour<ResourceManager>.Instance.LoadAsync<MemberCardBackgroundBlurSettings>("Live/Settings/MemberCardBackgroundBlurSettings", ct, null, null, autoUnload: false);
			MemberCardBackgroundBlurSettings memberCardBackgroundBlurSettings;
			if (ct.IsCancellationRequested)
			{
				if (resourceHandle != null)
				{
					resourceHandle.Dispose();
					memberCardBackgroundBlurSettings = null;
				}
				else
				{
					memberCardBackgroundBlurSettings = null;
				}
			}
			else
			{
				_blurSettingsHandle = resourceHandle;
				UnityEngine.Object loadedAsset = resourceHandle.GetLoadedAsset();
				memberCardBackgroundBlurSettings = ((loadedAsset is null || !(loadedAsset is MemberCardBackgroundBlurSettings)) ? null : (loadedAsset as MemberCardBackgroundBlurSettings));
				if (memberCardBackgroundBlurSettings == null)
				{
					throw new InvalidOperationException("[MemberSpriteLoadStep] MemberCardBackgroundBlurSettings not found at \"Live/Settings/MemberCardBackgroundBlurSettings\".");
				}
				onTaskCompleted();
			}
			return memberCardBackgroundBlurSettings;
		}

		private async UniTask LoadAndBlurBackgroundAsync(IMemberData member, MemberCardBackgroundBlurSettings settings, Shader blurShader, Dictionary<long, Texture> dict, Action onTaskCompleted, CancellationToken ct)
		{
			string deckBackgroundSpriteAddressableKey = SingletonBase<MasterLoader>.Instance.GetMemberCard(member.ID).DeckBackgroundSpriteAddressableKey;
			ResourceHandle resourceHandle = await SingletonBehaviour<ResourceManager>.Instance.LoadAsync<Sprite>(deckBackgroundSpriteAddressableKey, ct, null, null, autoUnload: false);
			if (ct.IsCancellationRequested)
			{
				resourceHandle?.Dispose();
				return;
			}
			resourceHandle.SkipCacheOnUnload = true;
			Sprite loadedSprite = resourceHandle.GetLoadedSprite();
			RenderTexture renderTexture = ((!(loadedSprite != null) || !(loadedSprite.texture != null)) ? null : RuntimeBlurGenerator.CreateBlurredRenderTexture(loadedSprite.texture, blurShader, settings.Iterations, settings.BlurSize, settings.Scale));
			resourceHandle.Dispose();
			if (renderTexture == null)
			{
				onTaskCompleted();
				return;
			}
			_generatedBgRenderTextures.Add(renderTexture);
			dict.Add(member.ID, renderTexture);
			onTaskCompleted();
		}

		private async UniTask LoadSprite(string address, long key, Dictionary<long, Sprite> dict, Action onTaskCompleted, CancellationToken ct)
		{
			ResourceHandle resourceHandle = await SingletonBehaviour<ResourceManager>.Instance.LoadAsync<Sprite>(address, ct, null, null, autoUnload: false);
			if (ct.IsCancellationRequested)
			{
				resourceHandle?.Dispose();
				return;
			}
			_handles.Add(resourceHandle);
			dict.Add(key, resourceHandle.GetLoadedSprite());
			onTaskCompleted();
		}

		private async UniTask LoadSupportSkillSprite(ISupportData supportData, Dictionary<long, Sprite> dict, Action onTaskCompleted, CancellationToken ct)
		{
			if (supportData != null)
			{
				string memberSupportSkillSpritePath = LiveAddressablePath.GetMemberSupportSkillSpritePath(supportData.MasterSupportCardAssetId);
				ResourceHandle resourceHandle = await SingletonBehaviour<ResourceManager>.Instance.LoadAsync<Sprite>(memberSupportSkillSpritePath, ct, null, null, autoUnload: false);
				if (ct.IsCancellationRequested)
				{
					resourceHandle?.Dispose();
					return;
				}
				_handles.Add(resourceHandle);
				dict.Add(value: resourceHandle.GetLoadedSprite(), key: supportData.MasterSupportCardId);
				onTaskCompleted();
			}
			else
			{
				onTaskCompleted();
			}
		}

		private async UniTask LoadRankIconThumbnail(int iconIndex, long memberAssetId, Sprite[] array, Action onTaskCompleted, CancellationToken ct)
		{
			if (memberAssetId != 0L)
			{
				string memberThumbnailSpritePath = LiveAddressablePath.GetMemberThumbnailSpritePath(memberAssetId);
				ResourceHandle resourceHandle = await SingletonBehaviour<ResourceManager>.Instance.LoadAsync<Sprite>(memberThumbnailSpritePath, ct, null, null, autoUnload: false);
				if (ct.IsCancellationRequested)
				{
					resourceHandle?.Dispose();
					return;
				}
				_handles.Add(resourceHandle);
				array[iconIndex] = resourceHandle.GetLoadedSprite();
				onTaskCompleted();
			}
			else
			{
				onTaskCompleted();
			}
		}

		public void Unload()
		{
			List<ResourceHandle> handles = _handles;
			if (handles != null)
			{
				foreach (ResourceHandle item in handles)
				{
					item?.Dispose();
				}
				_handles = null;
			}
			ResourceHandle blurSettingsHandle = _blurSettingsHandle;
			if (blurSettingsHandle != null)
			{
				blurSettingsHandle.Dispose();
				_blurSettingsHandle = null;
			}
			List<RenderTexture> generatedBgRenderTextures = _generatedBgRenderTextures;
			if (generatedBgRenderTextures == null)
			{
				return;
			}
			foreach (RenderTexture item2 in generatedBgRenderTextures)
			{
				if (item2 != null)
				{
					item2.Release();
					UnityEngine.Object.Destroy(item2);
				}
			}
			_generatedBgRenderTextures = null;
		}
	}
}
