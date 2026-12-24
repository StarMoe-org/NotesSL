using System.Threading;

namespace Fwk.Generic
{
	public class ReferenceCounter
	{
		internal int _count;

		public int Count => _count;

		public void Increment()
		{
			Interlocked.Increment(ref _count);
		}

		public bool Decrement()
		{
			return Interlocked.Decrement(ref _count) == 0;
		}
	}
}
