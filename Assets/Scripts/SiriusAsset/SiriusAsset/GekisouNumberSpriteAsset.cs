using UnityEngine;

namespace SiriusAsset
{
	[CreateAssetMenu(fileName = "GekisouNumberSpriteAsset", menuName = "Sirius/Live/Gekisou Number Sprite Asset")]
	public class GekisouNumberSpriteAsset : ScriptableObject
	{
		[Header("カウント数字（0〜9）")]
		public Sprite[] DigitSprites;

		[Header("小数点")]
		public Sprite DecimalPointSprite;

		[Header("pt表記")]
		public Sprite PointUnitSprite;

		[Header("+表記")]
		public Sprite PlusSprite;

		[Header("SKILL表記")]
		public Sprite SkillTextSprite;
	}
}
