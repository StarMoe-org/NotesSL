using System;
using UnityEngine;

namespace SiriusAsset
{
	[CreateAssetMenu(fileName = "LiveComboSpriteAsset", menuName = "Sirius/Live/Live Combo Sprite Asset")]
	public class LiveComboSpriteAsset : ScriptableObject
	{
		[Serializable]
		public class TierSprites
		{
			[Header("タイトル")]
			public Sprite TitleSprite;

			[Header("数字ベース（0〜9）")]
			public Sprite[] BaseDigitSprites;

			[Header("数字塗り（0〜9）")]
			public Sprite[] FillDigitSprites;

			[Header("背面グロー（持たない段階は未設定）")]
			public Sprite GlowSprite;
		}

		[Header("通常")]
		public TierSprites NormalSprites;

		[Header("フルコンボ継続")]
		public TierSprites FullComboSprites;

		[Header("オールパーフェクト継続")]
		public TierSprites AllPerfectSprites;

		[Header("通常タイトル")]
		public Sprite NormalTitleSprite;

		[Header("オールパーフェクトタイトル")]
		public Sprite HighTitleSprite;

		[Header("通常数字（0〜9）")]
		public Sprite[] NormalDigitSprites;

		[Header("オールパーフェクト数字（0〜9）")]
		public Sprite[] HighDigitSprites;
	}
}
