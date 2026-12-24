using Fwk.Generic;
using Fwk.Localization;

namespace App.Master
{
	public static class CardTypeExtensions
	{
		public static string Name(this CardType cardType)
		{
			LocalizeManager instance;
			string textId;
			switch (cardType)
			{
			case CardType.Purple:
				instance = SingletonBehaviour<LocalizeManager>.Instance;
				textId = "CardType_Purple_Name";
				break;
			case CardType.Yellow:
				instance = SingletonBehaviour<LocalizeManager>.Instance;
				textId = "CardType_Yellow_Name";
				break;
			case CardType.Green:
				instance = SingletonBehaviour<LocalizeManager>.Instance;
				textId = "CardType_Green_Name";
				break;
			case CardType.Blue:
				instance = SingletonBehaviour<LocalizeManager>.Instance;
				textId = "CardType_Blue_Name";
				break;
			default:
				return "";
			case CardType.Red:
				instance = SingletonBehaviour<LocalizeManager>.Instance;
				textId = "CardType_Red_Name";
				break;
			}
			return instance.GetLocalizedText(textId);
		}
	}
}
