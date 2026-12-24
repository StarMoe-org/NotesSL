namespace Fwk.Sound
{
	public interface ISoundPlaySe
	{
		void PlayOneShot(long masterSoundId, bool loop = false);

		void StopSeByMasterSoundId(long masterSoundId);

		bool IsSePlayingByMasterSoundId(long masterSoundId);
	}
}
