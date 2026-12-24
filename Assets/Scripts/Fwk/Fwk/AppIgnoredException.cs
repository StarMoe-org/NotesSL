using System;

namespace Fwk
{
	public class AppIgnoredException : Exception, IAppIgnoredException
	{
		public AppIgnoredException(string message, Exception innerException)
			: base(message, innerException)
		{
		}
	}
}
