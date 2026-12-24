using System;

namespace Fwk.Local
{
	public interface ILocalVideoVolume
	{
		float MovieSoundVolume { get; }

		void SetMovieSoundVolume(float volume);
	}
}
