using System;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

namespace LiveLogger
{
	public class LiveLog
	{
		private static readonly Dictionary<LiveCategory, List<string>> _stackLogs = new Dictionary<LiveCategory, List<string>>(8);

		public static void ClearStackLogs()
		{
			_stackLogs.Clear();
		}

		public static void LogError(object message, LiveCategory category, bool throwException = true)
		{
			global::UnityEngine.Debug.LogError($"[{category}] {message}");
			if (!throwException)
			{
				return;
			}
			throw new LiveLogErrorException(message.ToString(), category);
		}

		public static void LogException(Exception exception)
		{
			global::UnityEngine.Debug.LogException(exception);
		}
	}
}
