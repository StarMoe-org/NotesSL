using System;
using System.Globalization;
using UnityEngine.Localization;

namespace Fwk.Config
{
	public static class LanguageModeExtension
	{
		public static CultureInfo ToCultureInfo(this LanguageMode mode)
		{
			return mode switch
			{
				LanguageMode.Korean => CultureInfo.GetCultureInfo("ko-KR"), 
				LanguageMode.SimplifiedChinese => CultureInfo.GetCultureInfo("zh-CN"), 
				LanguageMode.TraditionalChinese => CultureInfo.GetCultureInfo("zh-TW"), 
				LanguageMode.English => CultureInfo.GetCultureInfo("en-US"), 
				LanguageMode.Japanese => CultureInfo.GetCultureInfo("ja-JP"), 
				_ => throw new ArgumentOutOfRangeException("mode", mode, null), 
			};
		}

		public static LocaleIdentifier ToLocaleIdentifier(this LanguageMode mode)
		{
			string code = mode switch
			{
				LanguageMode.Korean => "ko", 
				LanguageMode.SimplifiedChinese => "zh-CN", 
				LanguageMode.TraditionalChinese => "zh-TW", 
				LanguageMode.English => "en", 
				LanguageMode.Japanese => "ja", 
				_ => throw new ArgumentOutOfRangeException("mode", mode, null), 
			};
			LocaleIdentifier localeIdentifier = default;
			return new LocaleIdentifier(code);
		}
	}
}
