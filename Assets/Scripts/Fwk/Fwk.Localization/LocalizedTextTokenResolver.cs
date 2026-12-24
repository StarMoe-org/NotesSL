using System;
using System.Collections.Generic;
using Fwk.Config;

namespace Fwk.Localization
{
	public static class LocalizedTextTokenResolver
	{
		private static KeyValuePair<string, Func<LanguageMode, string>>[] _snapshot = Array.Empty<KeyValuePair<string, Func<LanguageMode, string>>>();

		private static readonly HashSet<string> ReportedTokens = new HashSet<string>();

		public static string Resolve(string text, LanguageMode mode)
		{
			KeyValuePair<string, Func<LanguageMode, string>>[] snapshot = _snapshot;
			if (string.IsNullOrEmpty(text))
			{
				return text;
			}
			if (snapshot.Length == 0)
			{
				return text;
			}
			if ((uint)text.IndexOf('{') >> 31 << 31 != 0)
			{
				return text;
			}
			int num = snapshot.Length;
			if (num < 1)
			{
				return text;
			}
			long num2 = 0L;
			uint num3 = (uint)num;
			string text2 = text;
			while (true)
			{
				if ((uint)num2 >= num3)
				{
					throw new IndexOutOfRangeException();
				}
				if (text2 == null)
				{
					throw new NullReferenceException();
				}
				string key = ((KeyValuePair<string, Func<LanguageMode, string>>)snapshot[(nint)num2]).Key;
				Func<LanguageMode, string> value = ((KeyValuePair<string, Func<LanguageMode, string>>)snapshot[(nint)num2]).Value;
				if (text2.Contains(key))
				{
					text2 = text2.Replace(key, (!TryResolveValue(key, value, mode, out var value2)) ? ToUnresolvedMark(key) : value2);
				}
				int num4 = snapshot.Length;
				if (num2 + 1L >= num4)
				{
					break;
				}
				num2++;
				num3 = (uint)num4;
			}
			return text2;
		}

		private static string ToUnresolvedMark(string token)
		{
			return "[" + token.Substring(1, token.Length + -2) + "]";
		}

		private static bool TryResolveValue(string token, Func<LanguageMode, string> valueResolver, LanguageMode mode, out string value)
		{
			try
			{
				value = valueResolver(mode);
			}
			catch (Exception exception)
			{
				value = null;
				if (ReportedTokens.Add(token))
				{
					Debug.LogError("[LocalizedTextTokenResolver] " + token + " の実値の解決で例外が発生しました。");
					Debug.LogException(exception);
				}
				return false;
			}
			if (string.IsNullOrEmpty(value))
			{
				if (ReportedTokens.Add(token))
				{
					Debug.LogWarning("[LocalizedTextTokenResolver] " + token + " の実値を解決できませんでした。文言に未解決の表記が残ります。");
				}
				return false;
			}
			return true;
		}
	}
}
