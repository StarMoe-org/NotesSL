using System;
using UnityEngine;

namespace SiriusAsset
{
	[Serializable]
	public class NoteRhythmSupportSprites
	{
		[SerializeField]
		[Tooltip("真ん中のスプライト")]
		private Sprite _mainSprite;

		[SerializeField]
		[Tooltip("傾きごとのスプライト")]
		private NoteSideParts[] _parts;

		[SerializeField]
		[Tooltip("中央のマーク用スプライト（未設定なら通常の中央マークのまま表示する）")]
		private Sprite _centerMarkSprite;

		public Sprite MainSprite => _mainSprite;

		public NoteSideParts[] Parts => _parts;

		public Sprite CenterMarkSprite => _centerMarkSprite;

		public bool HasSprites
		{
			get
			{
				if (!(_mainSprite == null))
				{
					NoteSideParts[] parts = _parts;
					if (parts == null)
					{
						return false;
					}
					int num = parts.Length;
					if (num < 1)
					{
						return false;
					}
					long num2 = 0L;
					long num3 = (uint)num;
					while (true)
					{
						NoteSideParts noteSideParts = parts[(nint)num2];
						if (noteSideParts != null && noteSideParts.TiltValue == 0)
						{
							return true;
						}
						if (num3 == 1L)
						{
							break;
						}
						num2++;
						num3 += -1L;
					}
					return false;
				}
				return false;
			}
		}
	}
}
