using System;
using System.Collections.Generic;
using Fwk.Profiling;

namespace App.LiveLogic
{
	public class LiveExecutorProfiler
	{
		public enum Type
		{
			Simulator,
			OnUpdate,
			OnAfterUpdate
		}

		private readonly Dictionary<Type, FTProfiler> _dictionary;

		public LiveExecutorProfiler()
		{
			_dictionary = new Dictionary<Type, FTProfiler>();
			foreach (object value in Enum.GetValues(typeof(Type)))
			{
				if (value == null)
				{
					throw new NullReferenceException();
				}
				if (false)
				{
					throw new InvalidCastException();
				}
				Type type = (Type)value;
				_dictionary[type] = new FTProfiler($"LiveExecutorPlaying_{type}");
			}
		}

		public IDisposable BeginSample(Type type)
		{
			return _dictionary[type].BeginSample();
		}
	}
}
