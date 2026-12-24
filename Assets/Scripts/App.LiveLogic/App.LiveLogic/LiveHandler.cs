using System;

namespace App.LiveLogic
{
	public class LiveHandler : IDisposable
	{
		private Action _disposeAction;

		public LiveHandler(Action disposeAction)
		{
			_disposeAction = disposeAction;
		}

		public void Dispose()
		{
			_disposeAction?.Invoke();
			_disposeAction = null;
		}
	}
}
