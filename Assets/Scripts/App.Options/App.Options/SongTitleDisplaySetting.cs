using Fwk.Generic;
using Fwk.Localization;

namespace App.Options
{
	public static class SongTitleDisplaySetting
	{
		private static bool _useTranslation;

		public static bool UseTranslation
		{
			get
			{
				return _useTranslation;
			}
			set
			{
				if (_useTranslation != value)
				{
					_useTranslation = value;
					if (SingletonBehaviour<LocalizeManager>.ExistsInstance())
					{
						SingletonBehaviour<LocalizeManager>.Instance.RefreshAllText();
					}
				}
			}
		}

		static SongTitleDisplaySetting()
		{
			LocalizeText.SongTitleUseTranslationProvider = () => _useTranslation;
		}

		public static void SetInitialValue(bool useTranslation)
		{
			_useTranslation = useTranslation;
		}
	}
}
