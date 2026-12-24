using UnityEngine;

namespace SiriusAsset
{
	[CreateAssetMenu(fileName = "LiveJudgementSpriteAsset", menuName = "Sirius/Live/Live Judgement Sprite Asset")]
	public class LiveJudgementSpriteAsset : ScriptableObject
	{
		[Header("Perfect")]
		public Sprite PerfectSprite;

		[Header("Great")]
		public Sprite GreatSprite;

		[Header("Good")]
		public Sprite GoodSprite;

		[Header("Bad")]
		public Sprite BadSprite;

		[Header("Miss")]
		public Sprite MissSprite;

		[Header("Just")]
		public Sprite JustSprite;

		[Header("Fast")]
		public Sprite FastSprite;

		[Header("Late")]
		public Sprite LateSprite;
	}
}
