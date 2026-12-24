using System;

namespace App.Video
{
	public interface IAwaitableVideoHandler : IDisposable
	{
		bool IsDone();

		void Complete();
	}
}
