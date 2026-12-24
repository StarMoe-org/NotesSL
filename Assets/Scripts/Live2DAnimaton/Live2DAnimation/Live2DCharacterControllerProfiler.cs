using System;
using System.Collections.Generic;
using Fwk.Profiling;

namespace Live2DAnimation
{
	public class Live2DCharacterControllerProfiler
	{
		public enum Type
		{
			UpdateCheck,
			CharacterUpdate,
			HandlingLoopMotion,
			PlayNextMotion,
			PlayIdleMotion,
			PlayLoopMotion
		}

		private readonly Dictionary<Type, FTProfiler> _dictionary;

		public Live2DCharacterControllerProfiler()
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
				_dictionary[type] = new FTProfiler($"Live2DCharacterControllerProfiler{type}");
			}
		}

		public IDisposable BeginSample(Type type)
		{
			return _dictionary[type].BeginSample();
		}
	}
}
