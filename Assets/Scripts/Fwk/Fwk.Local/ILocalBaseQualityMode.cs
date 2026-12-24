using Fwk.Config;

namespace Fwk.Local
{
	public interface ILocalBaseQualityMode
	{
		void SetBaseQualityMode(BaseQualityMode baseQualityMode);

		BaseQualityMode GetBaseQualityMode();
	}
}
