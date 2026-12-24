using System;
using System.Collections.Generic;
using ZLinq;
using ZLinq.Linq;

namespace App.Utility
{
	public static class IEnumerableExtensions
	{
		private static readonly Random _rand = new Random();

		public static T? RandomElement<T>(this IEnumerable<T>? ie)
		{
			if (ie != null)
			{
				ValueEnumerable<FromEnumerable<T>, T> source = ie.AsValueEnumerable();
				int num = source.Count();
				if (num < 1)
				{
					return default;
				}
				return source.ElementAt(_rand.Next(num));
			}
			return default;
		}
	}
}
