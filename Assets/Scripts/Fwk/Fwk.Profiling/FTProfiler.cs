using System;

namespace Fwk.Profiling
{
	public sealed class FTProfiler
	{
		private class Handler : IDisposable
		{
			public void Dispose()
			{
			}
		}

		private readonly Handler _handler;

		private string _name;

		public FTProfiler(string name)
		{
			_handler = new Handler();
			_name = name;
		}

		public IDisposable BeginSample()
		{
			return _handler;
		}
	}
}
