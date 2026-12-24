using System;
using System.Collections.Generic;
using Fwk.Profiling;

namespace App.Live
{
	public class LiveBackgroundProfiler
	{
		public enum Type
		{
			Timeline,
			Camera,
			Monitor,
			Character,
			Ambient,
			Penlight,
			Rendering
		}

		private readonly Dictionary<Type, FTProfiler> _dictionary;

		public LiveBackgroundProfiler()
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
				_dictionary[type] = new FTProfiler($"LiveBackgroundProfiler{type}");
			}
		}

		public IDisposable BeginSample(Type type)
		{
			return _dictionary[type].BeginSample();
		}
	}
}
