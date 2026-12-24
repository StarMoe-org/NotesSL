using System;
using System.Collections.Generic;
using ZLinq;

namespace App.LiveLogic
{
	public class LotteryTable<T> where T : ILotteryItem
	{
		private readonly T[] _items;

		public LotteryTable(IReadOnlyList<T> items)
		{
			_items = items.AsValueEnumerable().ToArray();
		}

		public T? Lottery(int randomValue)
		{
			Span<T> span = _items.AsSpan();
			T result;
			if (_items.Length != 0)
			{
				if (span.Length < 1)
				{
					throw new InvalidOperationException("Total weight must be greater than zero.");
				}
				long num = 0L;
				int num2 = 0;
				int weight;
				while (true)
				{
					weight = ((T)span[(int)num]).Weight;
					if (num + 1L == (uint)span.Length)
					{
						break;
					}
					num++;
					num2 = weight + num2;
				}
				if (weight + num2 <= 0)
				{
					throw new InvalidOperationException("Total weight must be greater than zero.");
				}
				if (span.Length < 1)
				{
					result = default;
				}
				else
				{
					long num3 = 0L;
					int num4 = 0;
					while (true)
					{
						result = span[(int)num3];
						int weight2 = result.Weight;
						int num5 = ((randomValue < 0) ? (-randomValue) : randomValue);
						int num6 = ((randomValue < 0) ? (-randomValue) : randomValue);
						int num7 = weight + num2;
						int num8 = num6;
						if (num5 - num7 switch
						{
							0 => 0, 
							-1 => -num8, 
							_ => num8 / num7, 
						} * (weight + num2) < weight2 + num4)
						{
							break;
						}
						if (num3 + 1L != (uint)span.Length)
						{
							num3++;
							num4 = weight2 + num4;
							continue;
						}
						result = default;
						break;
					}
				}
			}
			else
			{
				result = default;
			}
			return result;
		}
	}
}
