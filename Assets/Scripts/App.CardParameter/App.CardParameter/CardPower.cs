using System;
using App.LiveLogic;
using App.LiveLogic.Skill;

namespace App.CardParameter
{
	public struct CardPower : IEquatable<CardPower>, IComparable<CardPower>, ILiveMemberCardPower, ISkillMemberPower
	{
		public static readonly CardPower Empty = default;

		internal long _BPPerformance;

		internal long _BPTechnique;

		internal long _BPVisual;

		public long BPPerformance => _BPPerformance;

		public long BPTechnique => _BPTechnique;

		public long BPVisual => _BPVisual;

		public long BPTotal
		{
			get
			{
				long bPPerformance = _BPPerformance;
				return _BPTechnique + bPPerformance + _BPVisual;
			}
		}

		public int Performance
		{
			get
			{
				long bPPerformance = _BPPerformance;
				int result;
				if (Math.Floor((double)bPPerformance / 10000.0) == double.PositiveInfinity)
				{
					result = int.MinValue;
				}
				else
				{
					double num = Math.Floor((double)bPPerformance / 10000.0);
					result = ((num == num) ? ((!(num < 2147483648.0)) ? int.MaxValue : ((num > -2147483648.0) ? ((int)num) : int.MinValue)) : 0);
				}
				return result;
			}
		}

		public int Technique
		{
			get
			{
				long bPTechnique = _BPTechnique;
				int result;
				if (Math.Floor((double)bPTechnique / 10000.0) == double.PositiveInfinity)
				{
					result = int.MinValue;
				}
				else
				{
					double num = Math.Floor((double)bPTechnique / 10000.0);
					result = ((num == num) ? ((!(num < 2147483648.0)) ? int.MaxValue : ((num > -2147483648.0) ? ((int)num) : int.MinValue)) : 0);
				}
				return result;
			}
		}

		public int Visual
		{
			get
			{
				long bPVisual = _BPVisual;
				int result;
				if (Math.Floor((double)bPVisual / 10000.0) == double.PositiveInfinity)
				{
					result = int.MinValue;
				}
				else
				{
					double num = Math.Floor((double)bPVisual / 10000.0);
					result = ((num == num) ? ((!(num < 2147483648.0)) ? int.MaxValue : ((num > -2147483648.0) ? ((int)num) : int.MinValue)) : 0);
				}
				return result;
			}
		}

		public int Total
		{
			get
			{
				int performance = Performance;
				return Technique + performance + Visual;
			}
		}

		public CardPower ToFloor()
		{
			int num = FloorBPToInt(_BPPerformance);
			int num2 = FloorBPToInt(_BPTechnique);
			int num3 = FloorBPToInt(_BPVisual);
			return new CardPower
			{
				_BPPerformance = num * 10000L,
				_BPTechnique = num2 * 10000L,
				_BPVisual = num3 * 10000L
			};
		}

		private static int FloorBPToInt(long bp)
		{
			if (bp / 10000L + ((long)((ulong)(bp - bp / 10000L * 10000L) >> 63 << 63) >> 63) < 2147483648L)
			{
				return (int)((bp / 10000L) & 0xFFFFFFFFL) + (int)(((long)((ulong)(bp - bp / 10000L * 10000L) >> 63 << 63) >> 63) & 0xFFFFFFFFL);
			}
			throw new OverflowException();
		}

		internal CardPower(long bpPerformance, long bpTechnique, long bpVisual)
		{
			this._BPPerformance = bpPerformance;
			this._BPTechnique = bpTechnique;
			this._BPVisual = bpVisual;
		}

		public static CardPower CreateInt(int performance, int technique, int visual)
		{
			return new CardPower
			{
				_BPPerformance = performance * 10000L,
				_BPTechnique = technique * 10000L,
				_BPVisual = visual * 10000L
			};
		}

		public static CardPower CreateSingleValue(int v)
		{
			return new CardPower
			{
				_BPPerformance = v * 10000L,
				_BPTechnique = v * 10000L,
				_BPVisual = v * 10000L
			};
		}

		public static CardPower CreateBP(long bpPerformance, long bpTechnique, long bpVisual)
		{
			return new CardPower
			{
				_BPPerformance = bpPerformance,
				_BPTechnique = bpTechnique,
				_BPVisual = bpVisual
			};
		}

		public static CardPower operator +(CardPower a, CardPower b)
		{
			return new CardPower
			{
				_BPPerformance = b._BPPerformance + a._BPPerformance,
				_BPTechnique = b._BPTechnique + a._BPTechnique,
				_BPVisual = b._BPVisual + a._BPVisual
			};
		}

		public static CardPower operator -(CardPower a, CardPower b)
		{
			return new CardPower
			{
				_BPPerformance = a._BPPerformance - b._BPPerformance,
				_BPTechnique = a._BPTechnique - b._BPTechnique,
				_BPVisual = a._BPVisual - b._BPVisual
			};
		}

		public static CardPower operator *(CardPower a, CardPower b)
		{
			return new CardPower
			{
				_BPPerformance = b._BPPerformance * a._BPPerformance / 10000L,
				_BPTechnique = b._BPTechnique * a._BPTechnique / 10000L,
				_BPVisual = b._BPVisual * a._BPVisual / 10000L
			};
		}

		public bool Equals(CardPower other)
		{
			if (_BPPerformance == other._BPPerformance)
			{
				if (_BPTechnique != other._BPTechnique)
				{
					return false;
				}
				return _BPVisual == other._BPVisual;
			}
			return false;
		}

		public override bool Equals(object obj)
		{
			if (obj != null && obj is CardPower)
			{
				return Equals((CardPower)obj);
			}
			return false;
		}

		public override int GetHashCode()
		{
			return HashCode.Combine(_BPPerformance, _BPTechnique, _BPVisual);
		}

		public int CompareTo(CardPower other)
		{
			return BPTotal.CompareTo(((CardPower)other).BPTotal);
		}

		public override string ToString()
		{
			return $"P:{_BPPerformance}, T:{_BPTechnique}, V:{_BPVisual}";
		}
	}
}
