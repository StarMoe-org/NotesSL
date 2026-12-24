using System;
using System.Collections.Generic;
using Fwk.Profiling;

namespace App.Live
{
	public class LivePlayingProfiler
	{
		public enum Type
		{
			LiveBefore,
			LiveFever,
			LiveExecutor,
			SkillExecutor,
			SkillApply,
			LiveAfter,
			UpdateView,
			LateUpdateView,
			UpdateSE
		}

		private readonly Dictionary<Type, FTProfiler> _dictionary;

		public LivePlayingProfiler()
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
				_dictionary[type] = new FTProfiler($"LivePlaying_{type}");
			}
		}

		public IDisposable BeginSample(Type type)
		{
			return _dictionary[type].BeginSample();
		}
	}
}
