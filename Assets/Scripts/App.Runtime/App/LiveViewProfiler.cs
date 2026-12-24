using System;
using System.Collections.Generic;
using Fwk.Profiling;

namespace App
{
	public class LiveViewProfiler
	{
		public enum Type
		{
			GameView,
			UIView,
			HapticFeedback,
			BackgroundView,
			BattleLiveView,
			SequencePlayer
		}

		private readonly Dictionary<Type, FTProfiler> _dictionary;

		public LiveViewProfiler()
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
				_dictionary[type] = new FTProfiler($"LiveViewPlaying_{type}");
			}
		}

		public IDisposable BeginSample(Type type)
		{
			return _dictionary[type].BeginSample();
		}
	}
}
