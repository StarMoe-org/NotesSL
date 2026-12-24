using UnityEngine;

namespace SiriusAsset
{
	[CreateAssetMenu(fileName = "LiveRankSpriteAsset", menuName = "Sirius/Live/Live Rank Sprite Asset")]
	public class LiveRankSpriteAsset : ScriptableObject
	{
		[Header("順位数字（index 0 = 1位〜index 4 = 5位）")]
		public Sprite[] RankNumberSprites;

		[Header("順位数字エフェクト（index 0 = 1位〜index 4 = 5位）")]
		public Sprite[] RankNumberEffectSprites;
	}
}
