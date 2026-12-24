using System;

namespace App.LiveLogic
{
	public static class LiveRandom
	{
		private static readonly Random[] _randoms = new Random[4];

		private static int _baseSeed;

		public static void SetSeed(int baseSeed)
		{
			_baseSeed = baseSeed;
			int num = 0;
			long num2 = 0L;
			while (true)
			{
				Random[] randoms = _randoms;
				Random random = new Random(num ^ baseSeed);
				if (randoms == null)
				{
					throw new NullReferenceException();
				}
				if (random != null)
				{
					object obj = random;
					if (((!randoms.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
					{
						throw new ArrayTypeMismatchException();
					}
				}
				randoms[(nint)num2] = random;
				if (num2 + 1L == 4L)
				{
					break;
				}
				num += -1640531527;
				num2++;
			}
		}

		public static int GenerateAndSetSeed()
		{
			int tickCount = Environment.TickCount;
			SetSeed(tickCount);
			return tickCount;
		}

		public static int Range(LiveRandomType type, int maxValue)
		{
			return _randoms[(int)type].Next(maxValue);
		}

		public static float Value(LiveRandomType type)
		{
			return (float)_randoms[(int)type].NextDouble();
		}

		public static int NextInt(LiveRandomType type)
		{
			return _randoms[(int)type].Next(int.MinValue, int.MaxValue);
		}
	}
}
