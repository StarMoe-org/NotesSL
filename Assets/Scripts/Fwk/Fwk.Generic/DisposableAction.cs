using System;

namespace Fwk.Generic
{
	public class DisposableAction : IDisposable
	{
		private Action _onDispose;

		private bool _disposed;

		public DisposableAction(Action onDispose)
		{
			_onDispose = onDispose;
			_disposed = false;
		}

		public void Dispose()
		{
			if (!_disposed)
			{
				Action onDispose = _onDispose;
				_disposed = true;
				onDispose?.Invoke();
				_onDispose = null;
			}
		}
	}
}
