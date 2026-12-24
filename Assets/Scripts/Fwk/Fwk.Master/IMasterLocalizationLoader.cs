using Fwk.Config;

namespace Fwk.Master
{
	public interface IMasterLocalizationLoader
	{
		string GetLocalizedText(string textId, LanguageMode languageMode);
	}
}
