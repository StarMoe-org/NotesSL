using System;
using System.Collections.Generic;
using SiriusAsset;
using UnityEngine;

namespace App.Live.GameView
{
	public class LiveAllNoteEffectViewContainer : MonoBehaviour
	{
		[Header("エフェクトコンテナ配列")]
		[SerializeField]
		private LiveGameNoteEffectContainer[] _containers;

		private Dictionary<LiveNoteEffectViewType, LiveGameNoteEffectContainer> _containerMap;

		public void Initialize(float baseLaneWidth, LiveNoteEffectAssetSettings assetSettings)
		{
			_containerMap = new Dictionary<LiveNoteEffectViewType, LiveGameNoteEffectContainer>(_containers.Length);
			LiveGameNoteEffectContainer[] containers = _containers;
			if (containers.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				LiveGameNoteEffectContainer liveGameNoteEffectContainer = containers[(nint)num];
				LiveNoteEffectViewType effectType = liveGameNoteEffectContainer.EffectType;
				liveGameNoteEffectContainer.BeforeInitialize(baseLaneWidth, GetEffectAsset(effectType, assetSettings));
				liveGameNoteEffectContainer.Initialize();
				_containerMap.Add(effectType, liveGameNoteEffectContainer);
				if (num2 + 1 >= containers.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		private LiveNoteEffectAsset GetEffectAsset(LiveNoteEffectViewType effectType, LiveNoteEffectAssetSettings assetSettings)
		{
			if (effectType > LiveNoteEffectViewType.SlideLoop)
			{
				switch (effectType)
				{
				case LiveNoteEffectViewType.FlickLeft:
					return assetSettings.FlickLeftEffect;
				case LiveNoteEffectViewType.Flick:
					return assetSettings.FlickEffect;
				case LiveNoteEffectViewType.Performance:
					return assetSettings.FlickJustEffect;
				case LiveNoteEffectViewType.FlickRight:
					return assetSettings.FlickRightEffect;
				}
			}
			else
			{
				switch (effectType)
				{
				case LiveNoteEffectViewType.Slide:
					return assetSettings.SlideEffect;
				case LiveNoteEffectViewType.Normal:
					return assetSettings.NormalEffect;
				case LiveNoteEffectViewType.SlideLoop:
					return assetSettings.SlideLoopEffect;
				case LiveNoteEffectViewType.SlideConnect:
					return assetSettings.SlideLoopConnectEffect;
				}
			}
			throw new ArgumentOutOfRangeException("effectType", effectType, null);
		}

		public void ReturnAll()
		{
			LiveGameNoteEffectContainer[] containers = _containers;
			if (containers.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				containers[(nint)num].ReturnAll();
				if (num2 + 1 >= containers.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		public LiveGameNoteEffectBase Rent(LiveNoteEffectViewType noteEffectViewType)
		{
			LiveGameNoteEffectContainer container = GetContainer(noteEffectViewType);
			if (container == null)
			{
				Debug.LogError($"ノーツエフェクトのViewが見つかりませんでした。type:{noteEffectViewType}");
				return null;
			}
			return container.Rent();
		}

		public void Return(LiveNoteEffectViewType effectViewType, LiveGameNoteEffectBase noteView)
		{
			GetContainer(effectViewType).Return(noteView);
		}

		private LiveGameNoteEffectContainer GetContainer(LiveNoteEffectViewType type)
		{
			return _containerMap[type];
		}
	}
}
