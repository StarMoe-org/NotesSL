using Fwk.Config;

namespace Fwk.Local
{
	public interface ILocalLanguageMode
	{
		void SetLanguageMode(LanguageMode mode);

		LanguageMode GetLanguageMode();
	}
}
