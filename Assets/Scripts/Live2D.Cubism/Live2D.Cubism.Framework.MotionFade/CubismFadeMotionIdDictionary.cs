using System;
using System.Collections.Generic;

namespace Live2D.Cubism.Framework.MotionFade
{
	public sealed class CubismFadeMotionIdDictionary
	{
		private readonly Dictionary<string, int> _cacheIndexDictionary;

		public CubismFadeMotionIdDictionary(CubismFadeMotionData data)
		{
			_cacheIndexDictionary = new Dictionary<string, int>(data.ParameterIds.Length);
			Span<string> span = data.ParameterIds.AsSpan();
			if (span.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				Dictionary<string, int> cacheIndexDictionary = _cacheIndexDictionary;
				if (cacheIndexDictionary == null)
				{
					throw new NullReferenceException();
				}
				cacheIndexDictionary.Add(span[(int)num], num2);
				if ((uint)span.Length == num + 1L)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		public int GetIndexOfParameterId(string parameterId)
		{
			return _cacheIndexDictionary.GetValueOrDefault(parameterId, -1);
		}
	}
}
