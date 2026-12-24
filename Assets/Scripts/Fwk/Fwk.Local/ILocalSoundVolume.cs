namespace Fwk.Local
{
	public interface ILocalSoundVolume
	{
		float MasterSoundVolume { get; }

		float BgmSoundVolume { get; }

		float SeSoundVolume { get; }

		float VoiceSoundVolume { get; }

		float BluetoothBgmSoundVolume { get; }

		float BluetoothSeSoundVolume { get; }

		float BluetoothVoiceSoundVolume { get; }

		void SetMasterSoundVolume(float volume);

		void SetBluetoothBgmSoundVolume(float volume);

		void SetBluetoothSeSoundVolume(float volume);

		void SetBluetoothVoiceSoundVolume(float volume);
	}
}
