using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using TMPro;

namespace Kyub.EmojiSearch.Utilities
{
	public static class TMP_EmojiSearchEngine
	{
		private static Dictionary<TMP_SpriteAsset, Dictionary<string, string>> s_lookupTableSequences = new Dictionary<TMP_SpriteAsset, Dictionary<string, string>>();

		private static Dictionary<TMP_SpriteAsset, HashSet<string>> s_fastLookupPath = new Dictionary<TMP_SpriteAsset, HashSet<string>>();

		public static bool ParseEmojiCharSequence(TMP_SpriteAsset spriteAsset, ref string text)
		{
			bool flag = TryUpdateSequenceLookupTable(spriteAsset);
			if (string.IsNullOrEmpty(text))
			{
				return false;
			}
			TMP_SpriteAsset tMP_SpriteAsset = ((spriteAsset == null) ? TMP_Settings.defaultSpriteAsset : spriteAsset);
			HashSet<string> hashSet = ((!(tMP_SpriteAsset != null)) ? new HashSet<string>() : (s_fastLookupPath.ContainsKey(tMP_SpriteAsset) ? s_fastLookupPath[tMP_SpriteAsset] : new HashSet<string>()));
			Dictionary<string, string> dictionary;
			if (tMP_SpriteAsset != null && s_lookupTableSequences.ContainsKey(tMP_SpriteAsset))
			{
				dictionary = s_lookupTableSequences[tMP_SpriteAsset];
				if (dictionary == null)
				{
					return false;
				}
			}
			else
			{
				dictionary = new Dictionary<string, string>();
				if (dictionary == null)
				{
					return false;
				}
			}
			int count = dictionary.Count;
			if (count == 0)
			{
				return (byte)(count & 0xFF) != 0;
			}
			StringBuilder stringBuilder = new StringBuilder();
			string text2 = text;
			int num = 0;
			bool flag2 = false;
			while (num < text2.Length)
			{
				StringBuilder stringBuilder2 = new StringBuilder();
				string text3 = text;
				int num2;
				for (num2 = num; text3.Length > num2 && (num2 == num || hashSet.Contains(stringBuilder2.ToString())); text3 = text, num2++)
				{
					int unicodeChar = GetUnicodeChar(ref text, num2, out var unicode);
					if ((uint)unicodeChar >> 31 << 31 == 0 && !string.IsNullOrEmpty(unicode))
					{
						if (0 < unicode.Length)
						{
							int num3 = 0;
							while (true)
							{
								StringBuilder stringBuilder3 = stringBuilder2.Append(unicode[num3]);
								if (!hashSet.Contains(stringBuilder2.ToString()))
								{
									break;
								}
								if (num3 + 1 < unicode.Length)
								{
									num3++;
									continue;
								}
								goto IL_0487;
							}
							continue;
						}
					}
					else
					{
						StringBuilder stringBuilder4 = stringBuilder2.Append(text[num2]);
						continue;
					}
					IL_0487:
					num2 = unicodeChar;
				}
				if (stringBuilder2.Length >= 1 && !hashSet.Contains(stringBuilder2.ToString()))
				{
					StringBuilder stringBuilder5 = stringBuilder2.Remove(stringBuilder2.Length + -1, 1);
					num2 += -1;
				}
				string text4;
				if (stringBuilder2.Length > 0)
				{
					text4 = stringBuilder2.ToString();
				}
				else
				{
					if (false)
					{
						throw new NullReferenceException();
					}
					text4 = "";
				}
				if (text4.Length >= 1 && dictionary.ContainsKey(text4))
				{
					StringBuilder stringBuilder6 = stringBuilder.Append($"<sprite name=\"{dictionary[text4]}\">");
					int num4 = ((num - num2 <= -2) ? (num2 + -1) : num);
					flag2 = true;
					num = num4;
				}
				else
				{
					StringBuilder stringBuilder7 = stringBuilder.Append(text[num]);
				}
				text2 = text;
				num++;
			}
			if (!flag2)
			{
				return false;
			}
			text = stringBuilder.ToString();
			return true;
		}

		public static int GetUnicodeChar(ref string text, int index, out string unicode)
		{
			string text2 = text;
			int result;
			if (text2 != null && (uint)index >> 31 << 31 == 0)
			{
				int length = text2.Length;
				if (length > index && text2[index] == '\\' && index + 1 < length)
				{
					char c = text[index + 1];
					if (c != 'U')
					{
						if (c != 'u' || index + 5 >= length)
						{
							goto IL_026b;
						}
						string text3 = ((char)(GetUTF16(text, index + 2) & 0xFFFF)).ToString();
						result = index + 5;
						unicode = text3;
					}
					else
					{
						if (index + 9 >= length)
						{
							goto IL_026b;
						}
						string text3 = UTF32ToString(GetUTF32(text, index + 2));
						result = index + 9;
						unicode = text3;
					}
					return result;
				}
			}
			IL_026b:
			unicode = null;
			result = -1;
			return result;
		}

		private static string UTF32ToString(int intValue)
		{
			if ((uint)(intValue + -1114111) >= 4293853186u && (((uint)intValue >> 11) & 0x3FF) << 11 != 55296)
			{
				return char.ConvertFromUtf32(intValue);
			}
			return null;
		}

		public static bool TryUpdateSequenceLookupTable(TMP_SpriteAsset spriteAsset, bool forceUpdate = false)
		{
			TMP_SpriteAsset tMP_SpriteAsset = ((spriteAsset == null) ? TMP_Settings.defaultSpriteAsset : spriteAsset);
			if (tMP_SpriteAsset != null)
			{
				if ((((!s_lookupTableSequences.ContainsKey(tMP_SpriteAsset)) ? 1 : (((s_lookupTableSequences[tMP_SpriteAsset] == null) ? 1 : 0) & 1)) | (forceUpdate ? 1 : 0)) == 0)
				{
					return false;
				}
				if (tMP_SpriteAsset != null)
				{
					if (s_fastLookupPath.ContainsKey(tMP_SpriteAsset))
					{
						if (s_fastLookupPath[tMP_SpriteAsset] == null)
						{
							s_fastLookupPath[tMP_SpriteAsset] = new HashSet<string>();
						}
					}
					else
					{
						s_fastLookupPath[tMP_SpriteAsset] = new HashSet<string>();
					}
				}
				HashSet<string> hashSet = ((!(tMP_SpriteAsset != null)) ? new HashSet<string>() : (s_fastLookupPath.ContainsKey(tMP_SpriteAsset) ? s_fastLookupPath[tMP_SpriteAsset] : new HashSet<string>()));
				hashSet.Clear();
				if (tMP_SpriteAsset != null)
				{
					if (s_lookupTableSequences.ContainsKey(tMP_SpriteAsset))
					{
						if (s_lookupTableSequences[tMP_SpriteAsset] == null)
						{
							s_lookupTableSequences[tMP_SpriteAsset] = new Dictionary<string, string>();
						}
					}
					else
					{
						s_lookupTableSequences[tMP_SpriteAsset] = new Dictionary<string, string>();
					}
				}
				Dictionary<string, string> dictionary = ((!(tMP_SpriteAsset != null)) ? new Dictionary<string, string>() : (s_lookupTableSequences.ContainsKey(tMP_SpriteAsset) ? s_lookupTableSequences[tMP_SpriteAsset] : new Dictionary<string, string>()));
				dictionary.Clear();
				List<TMP_SpriteAsset> list = new List<TMP_SpriteAsset>();
				list.Add(tMP_SpriteAsset);
				if (TMP_Settings.defaultSpriteAsset != null && !list.Contains(TMP_Settings.defaultSpriteAsset))
				{
					list.Add(TMP_Settings.defaultSpriteAsset);
				}
				if (list.Count >= 1)
				{
					int num = 0;
					while (true)
					{
						TMP_SpriteAsset tMP_SpriteAsset2 = list[num];
						if (tMP_SpriteAsset2 != null)
						{
							List<TMP_Sprite> spriteInfoList = tMP_SpriteAsset2.spriteInfoList;
							int num2 = 0;
							int num3 = num;
							while (num2 < spriteInfoList.Count)
							{
								TMP_Sprite tMP_Sprite = spriteInfoList[num2];
								if (tMP_Sprite != null && !string.IsNullOrEmpty(tMP_Sprite.name) && tMP_Sprite.name.Contains("-"))
								{
									string text = BuildNameInEmojiSurrogateFormat(tMP_Sprite.name);
									string b = tMP_Sprite.unicode.ToString("X8");
									if (!string.IsNullOrEmpty(text) && !string.Equals(text, b, StringComparison.InvariantCultureIgnoreCase))
									{
										StringBuilder stringBuilder = new StringBuilder();
										int length = text.Length;
										if (length >= 1)
										{
											int num4 = 0;
											while (true)
											{
												string text2 = text.Substring(num4, (length - num4 >= 8) ? 8 : (length - num4));
												int num5 = TMP_TextUtilities.StringHexToInt(text2);
												if ((uint)(num5 + -1114111) >= 4293853186u && (((uint)num5 >> 11) & 0x3FF) << 11 != 55296)
												{
													string text3 = char.ConvertFromUtf32(num5);
													if (!string.IsNullOrEmpty(text3) && text3.Length >= 1)
													{
														int num6 = 0;
														while (true)
														{
															StringBuilder stringBuilder2 = stringBuilder.Append(text3[num6]);
															bool flag = hashSet.Add(stringBuilder.ToString());
															if (num6 + 1 >= text3.Length)
															{
																break;
															}
															num6++;
														}
													}
												}
												else
												{
													int length2 = text2.Length;
													if (length2 >= 1)
													{
														int num7 = 0;
														int num8 = 0;
														while (true)
														{
															StringBuilder stringBuilder3 = stringBuilder.Append((char)(TMP_TextUtilities.StringHexToInt(text2.Substring(num7, (length2 + num8 >= 4) ? 4 : (length2 + num8))) & 0xFFFF));
															bool flag2 = hashSet.Add(stringBuilder.ToString());
															length2 = text2.Length;
															if (num7 + 4 >= length2)
															{
																break;
															}
															num7 += 4;
															num8 += -4;
														}
													}
												}
												length = text.Length;
												if (num4 + 8 >= length)
												{
													break;
												}
												num4 += 8;
											}
										}
										string text4 = stringBuilder.ToString();
										if (string.IsNullOrEmpty(text4))
										{
											num3 = num;
										}
										else if (dictionary.ContainsKey(text4))
										{
											num3 = num;
										}
										else
										{
											dictionary[text4] = tMP_Sprite.name;
											num3 = num;
										}
									}
								}
								spriteInfoList = tMP_SpriteAsset2.spriteInfoList;
								num2++;
							}
							int num9 = tMP_SpriteAsset2.fallbackSpriteAssets.Count;
							if (num9 + -1 < 0)
							{
								num = num3;
							}
							else
							{
								while (true)
								{
									TMP_SpriteAsset tMP_SpriteAsset3 = tMP_SpriteAsset2.fallbackSpriteAssets[num9 + -1];
									if (tMP_SpriteAsset3 != null && !list.Contains(tMP_SpriteAsset3))
									{
										list.Insert(num3 + 1, tMP_SpriteAsset3);
									}
									if (num9 + -1 <= 0)
									{
										break;
									}
									num9 += -1;
								}
								num = num3;
							}
						}
						if (num + 1 >= list.Count)
						{
							break;
						}
						num++;
					}
					return true;
				}
				return true;
			}
			return false;
		}

		public static string BuildNameInEmojiSurrogateFormat(string name)
		{
			string text = Path.GetFileNameWithoutExtension((name != null) ? name : "").ToLower();
			if (text.Contains("-"))
			{
				string[] array = text.Split(new char[1] { '-' }, StringSplitOptions.RemoveEmptyEntries);
				if (array.Length < 1)
				{
					return "";
				}
				int num = 0;
				text = "";
				long num2 = 0L;
				while (true)
				{
					string text2 = array[(nint)num2];
					while (text2.Length < 8)
					{
						text2 = "0" + text2;
					}
					text += text2;
					if (num + 1 >= array.Length)
					{
						break;
					}
					num2++;
					num++;
				}
				return text;
			}
			return text;
		}

		private static int GetUTF16(string text, int i)
		{
			int num = CharHexToInt(text[i]);
			int num2 = CharHexToInt(text[i + 1]);
			int num3 = CharHexToInt(text[i + 2]);
			return CharHexToInt(text[i + 3]) | (((num2 & 0xFFFFFF) << 8) | ((num & 0xFFFFF) << 12) | ((num3 & 0xFFFFFFF) << 4));
		}

		private static int GetUTF32(string text, int i)
		{
			int num = CharHexToInt(text[i]);
			return (((CharHexToInt(text[i + 1]) & 0xFF) << 24) | ((num & 0xF) << 28) | ((CharHexToInt(text[i + 2]) & 0xFFF) << 20) | ((CharHexToInt(text[i + 3]) & 0xFFFF) << 16) | ((CharHexToInt(text[i + 4]) & 0xFFFFF) << 12) | ((CharHexToInt(text[i + 5]) & 0xFFFFFF) << 8) | ((CharHexToInt(text[i + 6]) & 0xFFFFFFF) << 4)) + CharHexToInt(text[i + 7]);
		}

		private static int CharHexToInt(char hex)
		{
			switch (hex)
			{
			case '0':
				return 0;
			case '1':
				return 1;
			case '2':
				return 2;
			case '3':
				return 3;
			case '4':
				return 4;
			case '5':
				return 5;
			case '6':
				return 6;
			case '7':
				return 7;
			case '8':
				return 8;
			case '9':
				return 9;
			case 'A':
			case 'a':
				return 10;
			case 'B':
			case 'b':
				return 11;
			case 'C':
			case 'c':
				return 12;
			case 'D':
			case 'd':
				return 13;
			case 'E':
			case 'e':
				return 14;
			default:
				return 15;
			}
		}
	}
}
