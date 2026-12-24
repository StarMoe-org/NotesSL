namespace App.Local
{
	public interface ILocalLiveSoundVolume
	{
		float LiveBgmSoundVolume { get; }

		float LiveSeSoundVolume { get; }

		float LiveVoiceSoundVolume { get; }

		float LiveNotesSeSoundVolume { get; }

		float BluetoothLiveBgmSoundVolume { get; }

		float BluetoothLiveSeSoundVolume { get; }

		float BluetoothLiveVoiceSoundVolume { get; }

		float BluetoothLiveNotesSeSoundVolume { get; }

		void SetBluetoothLiveBgmSoundVolume(float volume);

		void SetBluetoothLiveSeSoundVolume(float volume);

		void SetBluetoothLiveVoiceSoundVolume(float volume);

		void SetBluetoothLiveNotesSeSoundVolume(float volume);
	}
}
