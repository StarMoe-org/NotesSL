using UnityEngine;

namespace SiriusAsset.Live
{
	[CreateAssetMenu(fileName = "LiveLaneEffectAssetSettings", menuName = "Sirius/Live/Live Lane Effect Asset Settings")]
	public class LiveLaneEffectAssetSettings : ScriptableObject
	{
		public LiveLaneEffectAsset InVainEffect;

		public LiveLaneEffectAsset NormalEffect;

		public LiveLaneEffectAsset SlideEffect;

		public LiveLaneEffectAsset FlickEffect;

		public LiveLaneEffectAsset FlickLeftEffect;

		public LiveLaneEffectAsset FlickRightEffect;

		public LiveLaneEffectAsset GekisouEffect;
	}
}
