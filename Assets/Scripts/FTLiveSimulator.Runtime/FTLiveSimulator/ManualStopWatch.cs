namespace FTLiveSimulator
{
	public class ManualStopWatch
	{
		private float _elapsedTime;

		private bool _isStop = true;

		public long ElapsedMilliseconds
		{
			get
			{
				float elapsedTime = _elapsedTime;
				long result;
				if (elapsedTime * 1000f == float.PositiveInfinity)
				{
					result = long.MinValue;
				}
				else
				{
					float num = elapsedTime * 1000f;
					result = ((num != num) ? 0L : ((!(num < 9.223372E+18f)) ? long.MaxValue : ((num > -9.223372E+18f) ? ((long)num) : long.MinValue)));
				}
				return result;
			}
		}

		public void Start()
		{
			_isStop = false;
		}

		public void Stop()
		{
			_isStop = true;
		}

		public void Restart()
		{
			_elapsedTime = 0f;
			_isStop = false;
		}

		public void ManualUpdate(float deltaTime)
		{
			if (!_isStop)
			{
				_elapsedTime += deltaTime;
			}
		}
	}
}
