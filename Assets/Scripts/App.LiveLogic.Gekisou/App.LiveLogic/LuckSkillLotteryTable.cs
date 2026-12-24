using System;
using System.Collections.Generic;
using ZLinq;

namespace App.LiveLogic
{
	public class LuckSkillLotteryTable<T> : LotteryTable<T> where T : ILotteryItem, IComparable<T>
	{
		private readonly T[] _items;

		public float Buff { private get; set; }

		public int TotalWeight { get; }

		public LuckSkillLotteryTable(IReadOnlyList<T> items)
			: base(items)
		{
			_items = (from x in items.AsValueEnumerable()
				orderby x descending
				select x).ToArray();
			TotalWeight = GetTotalWeight();
		}

		public void SetWeightBuff(float mulFactor)
		{
			Buff = mulFactor;
		}

		private int GetTotalWeight()
		{
			Span<T> span = _items.AsSpan();
			int num3;
			if (span.Length >= 1)
			{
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
				num3 = weight + num2;
			}
			else
			{
				num3 = 0;
			}
			if (_items.Length != 0 && num3 <= 0)
			{
				throw new InvalidOperationException("Total weight must be greater than zero.");
			}
			return num3;
		}

		public new T? Lottery(int randomValue)
		{
			Span<T> span = _items.AsSpan();
			T result;
			if (_items.Length != 0)
			{
				if (span.Length < 1)
				{
					result = default;
				}
				else
				{
					int num = TotalWeight;
					long num2 = 0L;
					int num3 = 0;
					while (true)
					{
						result = span[(int)num2];
						int weight = result.Weight;
						float num4 = (float)Math.Floor((Buff + 1f) * (float)weight);
						int num5;
						if (num4 == float.PositiveInfinity)
						{
							num5 = int.MinValue;
						}
						else
						{
							float num6 = num4;
							num5 = ((num6 == num6) ? ((!(num6 < 2.1474836E+09f)) ? int.MaxValue : ((num6 > -2.1474836E+09f) ? ((int)num6) : int.MinValue)) : 0);
						}
						int num7 = num5 + num3;
						int num8 = ((randomValue < 0) ? (-randomValue) : randomValue);
						int num9 = ((randomValue < 0) ? (-randomValue) : randomValue);
						int num10 = num;
						int num11 = num9;
						if (num8 - num10 switch
						{
							0 => 0, 
							-1 => -num11, 
							_ => num11 / num10, 
						} * num < num7)
						{
							break;
						}
						if (num2 + 1L != (uint)span.Length)
						{
							num2++;
							num3 = num7;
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

		public T? LotteryWithMinimum(int randomValue, Func<T, bool> shouldInclude)
		{
			Span<T> span = _items.AsSpan();
			T val;
			if (span.Length != 0)
			{
				if (span.Length < 1)
				{
					val = default;
				}
				else
				{
					long num = 0L;
					int num2 = 0;
					int num3 = 0;
					int num4 = 0;
					int weight;
					float num5;
					bool flag;
					while (true)
					{
						T arg = span[(int)num];
						weight = arg.Weight;
						num5 = Buff;
						float num6 = (float)Math.Floor((num5 + 1f) * (float)weight);
						int num7;
						if (num6 == float.PositiveInfinity)
						{
							num7 = int.MinValue;
						}
						else
						{
							float num8 = num6;
							num7 = ((num8 == num8) ? ((!(num8 < 2.1474836E+09f)) ? int.MaxValue : ((num8 > -2.1474836E+09f) ? ((int)num8) : int.MinValue)) : 0);
						}
						int num9 = num7;
						flag = shouldInclude(arg);
						if (num + 1L == (uint)span.Length)
						{
							break;
						}
						long num10 = num + 1L;
						int num11 = num2 + (flag ? 1 : 0);
						int num12 = (flag ? num9 : 0) + num3;
						num4 = ((!flag) ? num9 : 0) + num4;
						num3 = num12;
						num2 = num11;
						num = num10;
					}
					if (num2 + (flag ? 1 : 0) == 0)
					{
						val = default;
					}
					else if (span.Length < 1)
					{
						val = default;
					}
					else
					{
						long num13 = 0L;
						int num14 = 0;
						while (true)
						{
							val = span[(int)num13];
							if (shouldInclude(val))
							{
								float num15 = (float)Math.Floor((num5 + 1f) * (float)weight);
								int num16;
								if (num15 == float.PositiveInfinity)
								{
									num16 = int.MinValue;
								}
								else
								{
									float num17 = num15;
									num16 = ((num17 == num17) ? ((!(num17 < 2.1474836E+09f)) ? int.MaxValue : ((num17 > -2.1474836E+09f) ? ((int)num17) : int.MinValue)) : 0);
								}
								int num18 = num16;
								int weight2 = val.Weight;
								float num19 = (float)Math.Floor((Buff + 1f) * (float)weight2);
								int num20;
								if (num19 == float.PositiveInfinity)
								{
									num20 = int.MinValue;
								}
								else
								{
									float num21 = num19;
									num20 = ((num21 == num21) ? ((!(num21 < 2.1474836E+09f)) ? int.MaxValue : ((num21 > -2.1474836E+09f) ? ((int)num21) : int.MinValue)) : 0);
								}
								int num22 = num20;
								int num23 = ((randomValue < 0) ? (-randomValue) : randomValue);
								int num24 = ((randomValue < 0) ? (-randomValue) : randomValue);
								int num25 = (flag ? num18 : 0) + num3;
								int num26 = ((!flag) ? num18 : 0) + num4;
								int num27 = num2 + (flag ? 1 : 0);
								int num28 = num26;
								int num29 = num25 + num27 switch
								{
									0 => 0, 
									-1 => -num28, 
									_ => num28 / num27, 
								} * (num2 + (flag ? 1 : 0));
								int num30 = num24;
								uint num31 = num29 switch
								{
									0 => 0u, 
									-1 => (uint)(-num30), 
									_ => (uint)(num30 / num29), 
								};
								int num32 = (flag ? num18 : 0) + num3;
								int num33 = ((!flag) ? num18 : 0) + num4;
								int num34 = num2 + (flag ? 1 : 0);
								int num35 = num33;
								int num36 = num23 - (int)num31 * (num32 + num34 switch
								{
									0 => 0, 
									-1 => -num35, 
									_ => num35 / num34, 
								} * (num2 + (flag ? 1 : 0)));
								int num37 = num14;
								int num38 = ((!flag) ? num18 : 0) + num4;
								int num39 = num2 + (flag ? 1 : 0);
								int num40 = num38;
								if (num36 < num37 + num39 switch
								{
									0 => 0, 
									-1 => -num40, 
									_ => num40 / num39, 
								} + num22)
								{
									break;
								}
								int num41 = num14;
								int num42 = ((!flag) ? num18 : 0) + num4;
								int num43 = num2 + (flag ? 1 : 0);
								int num44 = num42;
								num14 = num41 + num43 switch
								{
									0 => 0, 
									-1 => -num44, 
									_ => num44 / num43, 
								} + num22;
							}
							if (num13 + 1L != (uint)span.Length)
							{
								num13++;
								continue;
							}
							val = default;
							break;
						}
					}
				}
			}
			else
			{
				val = default;
			}
			return val;
		}
	}
}
