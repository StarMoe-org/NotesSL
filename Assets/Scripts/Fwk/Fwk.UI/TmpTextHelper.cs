using System;
using Fwk.Generic;
using Fwk.Localization;
using Kyub.EmojiSearch.Utilities;
using TMPro;

namespace Fwk.UI
{
	public static class TmpTextHelper
	{
		public static string CombineEmojiSequences(TMP_Text textComponent, string text)
		{
			string text2;
			if (textComponent == null)
			{
				text2 = text;
			}
			else
			{
				if (!textComponent.richText)
				{
					return text;
				}
				if (!HasSequenceCharacter(text))
				{
					return text;
				}
				TMP_SpriteAsset spriteAsset = textComponent.spriteAsset;
				if (spriteAsset == null)
				{
					if (!SingletonBehaviour<LocalizeManager>.ExistsInstance())
					{
						text2 = text;
						bool flag = TMP_EmojiSearchEngine.ParseEmojiCharSequence(spriteAsset, ref text2);
					}
					else
					{
						spriteAsset = SingletonBehaviour<LocalizeManager>.Instance.EmojiSpriteAsset;
						text2 = text;
						bool flag = TMP_EmojiSearchEngine.ParseEmojiCharSequence(spriteAsset, ref text2);
					}
				}
				else
				{
					text2 = text;
					bool flag = TMP_EmojiSearchEngine.ParseEmojiCharSequence(spriteAsset, ref text2);
				}
			}
			return text2;
		}

		private static bool HasSequenceCharacter(string text)
		{
			if (!string.IsNullOrEmpty(text))
			{
				if (text.Length < 1)
				{
					return false;
				}
				int num = 0;
				while (true)
				{
					char c = text[num];
					if ((uint)(c + -65038) < 2u)
					{
						return true;
					}
					if (c == '\u200d')
					{
						return true;
					}
					if (num + 1 >= text.Length)
					{
						break;
					}
					num++;
				}
				return false;
			}
			return false;
		}
	}
}
