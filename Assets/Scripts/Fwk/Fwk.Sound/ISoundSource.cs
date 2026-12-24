using CriWare;

namespace Fwk.Sound
{
	public interface ISoundSource
	{
		CriAtomExPlayback Playback { get; }

		void Kill();

		void Play(float startTimeSec = 0f, float playbackSpeed = -1f);

		void Stop();

		void Pause();

		void Resume();

		bool IsPlaying();

		bool IsPaused();

		bool IsPlayFinished();

		long GetSourceLength();

		void SetVolume(float volume);

		void SetPitch(float pitch);
	}
}
