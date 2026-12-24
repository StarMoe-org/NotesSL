using Fwk.Config;

namespace Fwk.Local
{
	public interface ILocalConfig : ILocalLanguageMode, ILocalBaseQualityMode, ILocalFrameRateMode, ILocalSoundVolume, ILocalVideoVolume
	{
		void ApplyAllGameConfigData(IGameConfigDataModel data);

		bool HasInitialSetupFinishedOfConfig();

		void SetInitialSetupFinishedOfConfig();
	}
}
