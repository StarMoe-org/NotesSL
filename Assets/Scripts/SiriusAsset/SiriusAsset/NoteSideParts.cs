using System;
using UnityEngine;

namespace SiriusAsset
{
	[Serializable]
	public class NoteSideParts
	{
		[Tooltip("傾き値（0, 2, 4, 6）")]
		public int TiltValue;

		[Tooltip("右端用スプライト（+系の傾き）")]
		public Sprite RightSprite;

		[Tooltip("左端用スプライト（-系の傾き）")]
		public Sprite LeftSprite;

		[Tooltip("右端のはみ出し量")]
		public float RightOverhang;

		[Tooltip("左端のはみ出し量")]
		public float LeftOverhang;
	}
}
