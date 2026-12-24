using System;
using CriWare;

namespace Fwk.Sound
{
	public interface ISoundInfo
	{
		ISoundSource Source { get; }

		CriAtomExPlayback Playback => Source.Playback;

		void Pause();

		void Resume();

		bool IsPlaying();

		bool IsPlayFinished();
	}
}
