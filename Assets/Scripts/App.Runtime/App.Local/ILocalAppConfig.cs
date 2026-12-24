using App.Config;

namespace App.Local
{
	public interface ILocalAppConfig : ILocalLiveSoundVolume
	{
		void ApplyAllAppConfigData(AppConfigDataModel data);
	}
}
