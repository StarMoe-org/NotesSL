using System;
using App.AudioInterruption;
using Fwk.UI;

namespace App.Live
{
	public sealed class PauseInterruptionButtonLock : IDisposable
	{
		private readonly UIButton?[] _targets;

		private bool _disposed;

		public PauseInterruptionButtonLock(params UIButton?[] targets)
		{
			_targets = targets;
			AudioSessionInterruptionDetector.OnInterruption += OnInterruption;
			Apply(AudioSessionInterruptionDetector.IsInterrupting);
		}

		public void Dispose()
		{
			if (!_disposed)
			{
				_disposed = true;
				AudioSessionInterruptionDetector.OnInterruption -= OnInterruption;
			}
		}

		private void OnInterruption(bool began)
		{
			Apply(began);
		}

		private void Apply(bool locked)
		{
			UIButton[] targets = _targets;
			if (targets.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				UIButton uIButton = targets[(nint)num];
				if (!(uIButton == null))
				{
					if (locked)
					{
						uIButton.Lock();
					}
					else
					{
						uIButton.Unlock();
					}
				}
				if (num + 1L >= targets.Length)
				{
					break;
				}
				num++;
			}
		}
	}
}
