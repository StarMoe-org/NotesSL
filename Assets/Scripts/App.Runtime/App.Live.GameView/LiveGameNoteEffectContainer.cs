using SiriusAsset;
using UnityEngine;

namespace App.Live.GameView
{
	public class LiveGameNoteEffectContainer : LiveViewElementContainerBase<LiveGameNoteEffectBase>
	{
		[SerializeField]
		[Header("種別")]
		private LiveNoteEffectViewType _effectType;

		[SerializeField]
		private Transform _prefabAssetRoot;

		private LiveNoteEffectAsset _assetInstance;

		private float _baseLaneWidth;

		public LiveNoteEffectViewType EffectType => _effectType;

		public void BeforeInitialize(float baseLaneWidth, LiveNoteEffectAsset asset)
		{
			LiveNoteEffectAsset assetInstance = _assetInstance;
			_baseLaneWidth = baseLaneWidth;
			if (assetInstance != null)
			{
				_assetInstance.transform.SetParent(null, worldPositionStays: false);
				Object.Destroy(_assetInstance.gameObject);
			}
			_assetInstance = Object.Instantiate(asset, _prefabAssetRoot);
			_elementPrefab.SetAsset(_assetInstance);
		}

		protected override void OnInitializeElementView(LiveGameNoteEffectBase view)
		{
			view.Initialize(_effectType, _baseLaneWidth);
		}

		protected override void NotEnoughStacksLog(int currentStackCount, int addStackCount)
		{
			Debug.LogWarning($"{_effectType}：ノーツエフェクトキャパシティが不足しそうなので初期キャパシティを増やしてください {currentStackCount}->{addStackCount + currentStackCount}");
		}
	}
}
