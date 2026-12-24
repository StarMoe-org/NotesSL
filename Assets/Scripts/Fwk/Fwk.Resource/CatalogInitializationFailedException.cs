using System;

namespace Fwk.Resource
{
	public class CatalogInitializationFailedException : ApplicationException
	{
		public CatalogInitializationFailedException(string message, Exception innerException = null)
			: base(message, innerException)
		{
		}
	}
}
