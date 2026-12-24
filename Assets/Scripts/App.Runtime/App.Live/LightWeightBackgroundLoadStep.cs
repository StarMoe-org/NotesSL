using System;
using System.Collections.Generic;
using System.Threading;
using App.LiveBase;
using App.LiveLogic;
using App.Local;
using App.Master;
using App.Utility;
using Cysharp.Threading.Tasks;
using Fwk.Generic;
using Fwk.Resource;
using UnityEngine;
using ZLinq;
using ZLinq.Linq;

namespace App.Live
{
	public class LightWeightBackgroundLoadStep : ILiveResourceLoadStep
	{
		private ResourceHandle _backgroundHandle;

		public int GetTaskCount(ILiveResourceLoadParameter param)
		{
			return (((uint)param.ScreenMode >> 1 << 1 == 2) ? 1 : 0) & 1;
		}

		public void CollectDownloadAddresses(ILiveResourceLoadParameter param, ICollection<string> addresses)
		{
			if (param.ScreenMode != LiveScreenMode.LightWeight)
			{
				return;
			}
			LightWeightLiveScreenType lightWeightLiveScreenType = SingletonBase<LocalData>.Instance.Cache.Player.GetOptionData().GetCurrentPreset().ToLightWeightLiveScreenType();
			if ((uint)(lightWeightLiveScreenType + -1) > 1u)
			{
				return;
			}
			ISupportData supportData = ResolveSnapSupportData(lightWeightLiveScreenType, param.MemberDataContainer.SelfSupportList);
			if (supportData != null)
			{
				string mainSpriteAddressableKey = SingletonBase<MasterLoader>.Instance.GetSupportCard(supportData.MasterSupportCardId).MainSpriteAddressableKey;
				if (SingletonBehaviour<ResourceManager>.Instance.ExistsAsset(mainSpriteAddressableKey))
				{
					addresses.Add(mainSpriteAddressableKey);
				}
			}
		}

		public async UniTask LoadAsync(ILiveResourceLoadParameter param, LiveResourceContainer container, Action onTaskCompleted, CancellationToken ct)
		{
			IMemberData memberData = param.MemberDataContainer.SelfMemberList[2];
			switch (param.ScreenMode)
			{
			case LiveScreenMode.LightWeight:
				await LoadLightWeightBackground(param, memberData, container, ct);
				onTaskCompleted();
				break;
			case LiveScreenMode.MV:
				await LoadLightWeightLiveStageSprite(memberData.BandID, container, ct);
				onTaskCompleted();
				break;
			}
		}

		private async UniTask LoadLightWeightBackground(ILiveResourceLoadParameter param, IMemberData leaderMember, LiveResourceContainer container, CancellationToken ct)
		{
			LightWeightLiveScreenType lightWeightLiveScreenType = SingletonBase<LocalData>.Instance.Cache.Player.GetOptionData().GetCurrentPreset().ToLightWeightLiveScreenType();
			if ((uint)(lightWeightLiveScreenType + -1) < 2u)
			{
				await LoadLightWeightSnapOrFallback(ResolveSnapSupportData(lightWeightLiveScreenType, param.MemberDataContainer.SelfSupportList), leaderMember.BandID, container, ct);
			}
			else
			{
				await LoadLightWeightLiveStageSprite(leaderMember.BandID, container, ct);
			}
		}

		private async UniTask LoadLightWeightLiveStageSprite(long bandId, LiveResourceContainer container, CancellationToken ct)
		{
			string filepath = $"Band/{bandId}/live_stage/lightweight_background";
			_backgroundHandle?.Dispose();
			_backgroundHandle = await SingletonBehaviour<ResourceManager>.Instance.LoadAsync<Sprite>(filepath, ct, null, null, true);
			if (!ct.IsCancellationRequested)
			{
				container.LightWeightBackgroundStageSprite = _backgroundHandle.GetLoadedSprite();
			}
		}

		private async UniTask LoadLightWeightSnapOrFallback(ISupportData supportData, long bandId, LiveResourceContainer container, CancellationToken ct)
		{
			if (supportData != null && supportData.MasterSupportCardId >= 1L)
			{
				string mainSpriteAddressableKey = SingletonBase<MasterLoader>.Instance.GetSupportCard(supportData.MasterSupportCardId).MainSpriteAddressableKey;
				if (SingletonBehaviour<ResourceManager>.Instance.ExistsAsset(mainSpriteAddressableKey))
				{
					_backgroundHandle?.Dispose();
					_backgroundHandle = await SingletonBehaviour<ResourceManager>.Instance.LoadAsync<Sprite>(mainSpriteAddressableKey, ct, null, null, true);
					if (!ct.IsCancellationRequested)
					{
						container.LightWeightBackgroundSnapSprite = _backgroundHandle.GetLoadedSprite();
					}
					return;
				}
			}
			await LoadLightWeightLiveStageSprite(bandId, container, ct);
		}

		private static ISupportData ResolveSnapSupportData(LightWeightLiveScreenType bgSwitchType, IReadOnlyList<ISupportData> selfSupports)
		{
			switch (bgSwitchType)
			{
			case LightWeightLiveScreenType.Leader:
			{
				ISupportData supportData = selfSupports[2];
				if (supportData == null)
				{
					return null;
				}
				return (supportData.MasterSupportCardId <= 0L) ? null : supportData;
			}
			case LightWeightLiveScreenType.Random:
			{
				List<ISupportData> list = new List<ISupportData>(selfSupports.Count);
				ValueEnumerable<FromEnumerable<ISupportData>, ISupportData> valueEnumerable = selfSupports.AsValueEnumerable();
				ValueEnumerator<FromEnumerable<ISupportData>, ISupportData> enumerator = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable);
				using (FromEnumerable<ISupportData> fromEnumerable = valueEnumerable.Enumerator)
				{
					ISupportData current;
					while (fromEnumerable.TryGetNext(out current))
					{
						if (current != null && current.MasterSupportCardId >= 1L)
						{
							string mainSpriteAddressableKey = SingletonBase<MasterLoader>.Instance.GetSupportCard(current.MasterSupportCardId).MainSpriteAddressableKey;
							if (SingletonBehaviour<ResourceManager>.Instance.ExistsAsset(mainSpriteAddressableKey))
							{
								list.Add(current);
							}
						}
					}
				}
				if (list.Count <= 0)
				{
					break;
				}
				return list.RandomElement();
			}
			}
			return null;
		}

		public void Unload()
		{
			ResourceHandle backgroundHandle = _backgroundHandle;
			if (backgroundHandle != null)
			{
				backgroundHandle.Dispose();
				_backgroundHandle = null;
			}
		}
	}
}
