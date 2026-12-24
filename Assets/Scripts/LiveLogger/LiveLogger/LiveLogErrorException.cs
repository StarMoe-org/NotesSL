using System;

namespace LiveLogger
{
	public class LiveLogErrorException : Exception
	{
		public override string Message { get; }

		public LiveCategory Category { get; }

		public LiveLogErrorException(string message, LiveCategory category)
		{
			Message = message;
			Category = category;
		}
	}
}
