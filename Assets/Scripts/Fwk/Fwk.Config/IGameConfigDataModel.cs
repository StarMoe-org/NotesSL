namespace Fwk.Config
{
	public interface IGameConfigDataModel
	{
		FrameRateMode FrameRateMode { get; }

		float MasterSoundVolume { get; }

		float BgmSoundVolume { get; }

		float SeSoundVolume { get; }

		float VoiceSoundVolume { get; }

		float MovieSoundVolume { get; }
	}
}
