using System;
using JetBrains.Annotations;

namespace Fwk.Utility
{
	public static class Disposables
	{
		internal sealed class EmptyDisposable : IDisposable
		{
			public static readonly EmptyDisposable Instance = new EmptyDisposable();

			private EmptyDisposable()
			{
			}

			public void Dispose()
			{
			}
		}

		public static IDisposable Empty => EmptyDisposable.Instance;
	}
}
