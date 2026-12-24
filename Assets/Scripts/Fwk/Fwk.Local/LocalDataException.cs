using System;

namespace Fwk.Local
{
	public class LocalDataException : ApplicationException
	{
		public LocalDataException(string message, Exception innerException = null)
			: base(message, innerException)
		{
		}
	}
}
