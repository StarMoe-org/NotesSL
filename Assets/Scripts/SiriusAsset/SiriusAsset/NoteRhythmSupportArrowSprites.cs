using System;
using UnityEngine;

namespace SiriusAsset
{
	[Serializable]
	public class NoteRhythmSupportArrowSprites
	{
		[SerializeField]
		[Tooltip("矢印（ノーツ幅ごと。通常の矢印と同じ幅の区切りで設定する）")]
		private NoteArrowParts[] _arrowAssets;

		[SerializeField]
		[Tooltip("サブ矢印（左右フリックのみ。未設定なら通常のサブ矢印のまま表示する）")]
		private Sprite _subArrowSprite;

		public NoteArrowParts[] ArrowAssets => _arrowAssets;

		public Sprite SubArrowSprite => _subArrowSprite;

		public bool HasSprites
		{
			get
			{
				NoteArrowParts[] arrowAssets = _arrowAssets;
				if (arrowAssets != null)
				{
					int num = arrowAssets.Length;
					if (num == 0)
					{
						return false;
					}
					if (num >= 1)
					{
						long num2 = 0L;
						int num3 = 0;
						while (true)
						{
							NoteArrowParts noteArrowParts = arrowAssets[(nint)num2];
							if (noteArrowParts == null)
							{
								return false;
							}
							if (noteArrowParts.Sprite == null)
							{
								return false;
							}
							if (num3 + 1 >= arrowAssets.Length)
							{
								break;
							}
							num2++;
							num3++;
						}
						return true;
					}
					return true;
				}
				return false;
			}
		}
	}
}
