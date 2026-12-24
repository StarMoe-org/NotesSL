using System;

namespace Live2DAnimation
{
	public interface ILive2DUpdateScheduler : IDisposable
	{
		void SetDistributedUpdateRate(float newDistributedUpdateRate);

		void Register(Live2DCharacter c);

		void Unregister(Live2DCharacter c);

		void ResetDistributedUpdateRate();

		void Schedule();

		bool IsScheduled(Live2DCharacter c);
	}
}
