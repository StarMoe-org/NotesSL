using System;
using System.Collections.Generic;
using System.Threading;
using App.LiveLogic;
using App.Master;
using Cysharp.Threading.Tasks;
using Fwk.Generic;
using Live2DAnimation;
using ZLinq;
using ZLinq.Linq;

namespace App.Live
{
	public class Live2DCharacterLoadStep : ILiveResourceLoadStep
	{
		public int GetTaskCount(ILiveResourceLoadParameter param)
		{
			return param.UseCharacterAssetIdList.Count;
		}

		public void CollectDownloadAddresses(ILiveResourceLoadParameter param, ICollection<string> addresses)
		{
			ValueEnumerable<FromEnumerable<long>, long> valueEnumerable = param.UseCharacterAssetIdList.AsValueEnumerable();
			ValueEnumerator<FromEnumerable<long>, long> enumerator = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable);
			using FromEnumerable<long> fromEnumerable = valueEnumerable.Enumerator;
			long current;
			while (fromEnumerable.TryGetNext(out current))
			{
				addresses.Add(Live2DCharacterHelper.GetLive2DCharacterAssetAddress(SingletonBase<MasterLoader>.Instance.GetCharacterCostume(current).Live2dPath));
			}
		}

		public async UniTask LoadAsync(ILiveResourceLoadParameter param, LiveResourceContainer container, Action onTaskCompleted, CancellationToken ct)
		{
			Dictionary<long, LiveBackgroundCharacterResourceInfo> dict = new Dictionary<long, LiveBackgroundCharacterResourceInfo>(param.UseCharacterAssetIdList.Count);
			List<UniTask> list = new List<UniTask>();
			ValueEnumerable<FromEnumerable<long>, long> valueEnumerable = param.UseCharacterAssetIdList.AsValueEnumerable();
			ValueEnumerableExtensions.GetEnumerator(in valueEnumerable);
			using (FromEnumerable<long> fromEnumerable = valueEnumerable.Enumerator)
			{
				long current;
				while (fromEnumerable.TryGetNext(out current))
				{
					list.Add(LoadLive2DCharacter(current, param.MemberDataContainer.SelfMemberList, dict, onTaskCompleted, ct));
				}
			}
			await UniTask.WhenAll(list);
			container.LiveBackgroundCharacterDictionary = dict;
		}

		private static async UniTask LoadLive2DCharacter(long characterAssetId, IReadOnlyList<IMemberData> members, Dictionary<long, LiveBackgroundCharacterResourceInfo> dict, Action onTaskCompleted, CancellationToken ct)
		{
			MasterCharacterCostume masterAsset = SingletonBase<MasterLoader>.Instance.GetCharacterCostume(characterAssetId);
			string live2dPath = masterAsset.Live2dPath;
			Live2DCharacter character = await SingletonBehaviour<Live2DCharacterPool>.Instance.ReleaseLive2DCharacter(new Live2DCharacterLoadRequest(live2dPath, Live2DMaterialType.LiveUnlit), ct);
			Live2DCharacterController controller = new Live2DCharacterController();
			await controller.Init(character, ct);
			controller.SetLightingEnabled(flag: false);
			long characterId = masterAsset.CharacterID;
			MasterCharacter character2 = SingletonBase<MasterLoader>.Instance.GetCharacter(characterId);
			MasterLiveCharacterOption liveCharacterOption = SingletonBase<MasterLoader>.Instance.GetLiveCharacterOption(characterId);
			IMemberData memberData = members.AsValueEnumerable().FirstOrDefault((IMemberData x) => x.CharacterID == characterId);
			dict.Add(characterAssetId, new LiveBackgroundCharacterResourceInfo(isHighRarity: memberData != null && memberData.Rarity > MemberRarity.SR, controller: controller, instrumentTypes: character2.InstrumentTypes, option: liveCharacterOption));
			onTaskCompleted();
		}

		public void Unload()
		{
			if (SingletonBehaviour<Live2DCharacterPool>.ExistsInstance())
			{
				SingletonBehaviour<Live2DCharacterPool>.Instance.UnloadAll();
			}
		}
	}
}
