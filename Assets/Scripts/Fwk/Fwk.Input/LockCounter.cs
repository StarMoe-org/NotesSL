namespace Fwk.Input
{
	public sealed class LockCounter
	{
		internal int _lockCount;

		public void Increment()
		{
			_lockCount++;
		}

		public void Decrement()
		{
			int lockCount = _lockCount;
			_lockCount = (lockCount + -1) & ~((int)((uint)(lockCount + -1) >> 31 << 31) >> 31);
		}

		public bool IsLocking()
		{
			return _lockCount > 0;
		}
	}
}
