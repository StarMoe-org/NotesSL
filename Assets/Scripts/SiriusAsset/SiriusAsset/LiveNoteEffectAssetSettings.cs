using UnityEngine;
using UnityEngine.Serialization;

namespace SiriusAsset
{
	public class LiveNoteEffectAssetSettings : ScriptableObject
	{
		public LiveNoteEffectAsset NormalEffect;

		public LiveNoteEffectAsset SlideEffect;

		public LiveNoteEffectAsset FlickEffect;

		public LiveNoteEffectAsset FlickLeftEffect;

		public LiveNoteEffectAsset FlickRightEffect;

		[FormerlySerializedAs("FlickExcellentEffect")]
		public LiveNoteEffectAsset FlickJustEffect;

		public LiveNoteEffectAsset SlideLoopEffect;

		public LiveNoteEffectAsset SlideLoopConnectEffect;
	}
}
