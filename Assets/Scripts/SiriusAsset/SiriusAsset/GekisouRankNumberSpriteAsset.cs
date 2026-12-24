using System;
using UnityEngine;

namespace SiriusAsset
{
	[CreateAssetMenu(fileName = "GekisouRankNumberSpriteAsset", menuName = "Sirius/Live/Gekisou Rank Number Sprite Asset")]
	public class GekisouRankNumberSpriteAsset : ScriptableObject
	{
		[Serializable]
		public class RankNumberSpriteGroup
		{
			[Header("数字（0〜9）")]
			public Sprite[] DigitSprites;

			[Header("パーセント")]
			public Sprite PercentSprite;

			[Header("乗算記号")]
			public Sprite CrossSprite;
		}

		[Header("1位")]
		public RankNumberSpriteGroup Rank1;

		[Header("2位")]
		public RankNumberSpriteGroup Rank2;

		[Header("3位")]
		public RankNumberSpriteGroup Rank3;

		[Header("4位以下")]
		public RankNumberSpriteGroup RankOther;

		public RankNumberSpriteGroup GetGroup(int rank)
		{
			return rank switch
			{
				3 => Rank3, 
				2 => Rank2, 
				1 => Rank1, 
				_ => RankOther, 
			};
		}
	}
}
