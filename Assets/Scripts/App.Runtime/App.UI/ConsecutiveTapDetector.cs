using System;

namespace App.UI
{
	public sealed class ConsecutiveTapDetector
	{
		private readonly int _requiredTapCount;

		private readonly float _maxIntervalSeconds;

		private readonly Func<float> _elapsedSecondsProvider;

		private int _tapCount;

		private float _lastTapTime;

		public int CurrentTapCount
		{
			get
			{
				if (!(_elapsedSecondsProvider() - _lastTapTime <= _maxIntervalSeconds))
				{
					return 0;
				}
				return _tapCount;
			}
		}

		public ConsecutiveTapDetector(int requiredTapCount, float maxIntervalSeconds, Func<float> elapsedSecondsProvider)
		{
			_elapsedSecondsProvider = elapsedSecondsProvider;
			_requiredTapCount = requiredTapCount;
			_maxIntervalSeconds = maxIntervalSeconds;
		}

		public bool AddTap()
		{
			float num = _elapsedSecondsProvider();
			int num2 = ((!(num - _lastTapTime <= _maxIntervalSeconds)) ? 1 : (_tapCount + 1));
			int requiredTapCount = _requiredTapCount;
			_tapCount = num2;
			_lastTapTime = num;
			if (num2 < requiredTapCount)
			{
				return false;
			}
			_tapCount = 0;
			return true;
		}

		public void Reset()
		{
			_tapCount = 0;
			_lastTapTime = 0f;
		}
	}
}
