using UnityEngine;

namespace SiriusAsset
{
	[CreateAssetMenu(fileName = "GekisouJudgeSpriteAsset", menuName = "Sirius/Live/Gekisou Judge Sprite Asset")]
	public class GekisouJudgeSpriteAsset : ScriptableObject
	{
		[Header("Perfect数字（0〜9）")]
		public Sprite[] PerfectDigitSprites;

		[Header("Great数字（0〜9）")]
		public Sprite[] GreatDigitSprites;

		[Header("Good数字（0〜9）")]
		public Sprite[] GoodDigitSprites;

		[Header("Bad数字（0〜9）")]
		public Sprite[] BadDigitSprites;

		[Header("Perfectパーセント")]
		public Sprite PerfectPercentSprite;

		[Header("Greatパーセント")]
		public Sprite GreatPercentSprite;

		[Header("Goodパーセント")]
		public Sprite GoodPercentSprite;

		[Header("Badパーセント")]
		public Sprite BadPercentSprite;
	}
}
