using SiriusAsset.Live;
using UnityEngine;

namespace App.Live.GameView
{
	public class LiveGameLaneEffectContainer : LiveViewElementContainerBase<LiveGameLaneEffectBase>
	{
		[SerializeField]
		[Header("種別")]
		private LiveLaneEffectViewType _effectType;

		[SerializeField]
		private Transform _prefabAssetRoot;

		private LiveLaneEffectAsset _assetInstance;

		public LiveLaneEffectViewType EffectType => _effectType;

		public void BeforeInitialize(LiveLaneEffectAsset asset)
		{
			if (_assetInstance != null)
			{
				_assetInstance.transform.SetParent(null, worldPositionStays: false);
				Object.Destroy(_assetInstance.gameObject);
			}
			_assetInstance = Object.Instantiate(asset, _prefabAssetRoot);
			_elementPrefab.SetAsset(_assetInstance);
		}

		protected override void OnInitializeElementView(LiveGameLaneEffectBase effectView)
		{
			effectView.Initialize(_effectType);
		}

		protected override void NotEnoughStacksLog(int currentStackCount, int addStackCount)
		{
			Debug.LogError($"{_effectType}：ノーツエフェクトキャパシティが不足しそうなので初期キャパシティを増やしてください {currentStackCount}->{addStackCount + currentStackCount}");
		}
	}
}
