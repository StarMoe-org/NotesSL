using System;
using System.Diagnostics;
using UnityEngine;

public class Debug
{
	[Conditional("_APP_LOG_ENABLED_")]
	public static void Log(object message)
	{
	}

	public static void LogError(object message)
	{
		UnityEngine.Debug.LogError(message);
	}

	public static void LogError(object message, UnityEngine.Object context)
	{
		UnityEngine.Debug.LogError(message, context);
	}

	public static void LogException(Exception exception)
	{
		UnityEngine.Debug.LogException(exception);
	}

	public static void LogWarning(object message)
	{
		UnityEngine.Debug.LogWarning(message);
	}

	public static void LogWarning(object message, UnityEngine.Object context)
	{
		UnityEngine.Debug.LogWarning(message, context);
	}
}
