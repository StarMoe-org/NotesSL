using System;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Threading;

namespace Fwk.Generic
{
	public static class ServerClock
	{
		private static TimeSpan s_offset = TimeSpan.Zero;

		public static DateTime UtcNow => DateTime.UtcNow + s_offset;
	}
}
