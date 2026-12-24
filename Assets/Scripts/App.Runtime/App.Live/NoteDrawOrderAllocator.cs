using System;
using System.Collections.Generic;

namespace App.Live
{
	public sealed class NoteDrawOrderAllocator<T> where T : class
	{
		private readonly Func<T, int> _getNoteTimeMs;

		private readonly Func<T, float> _getLaneCenter;

		private readonly Action<T, int> _applyRank;

		private readonly Comparison<T> _comparison;

		private readonly int _lastRank;

		private readonly List<T> _ordered;

		private readonly List<T> _pending;

		private int _nextBackRank;

		public NoteDrawOrderAllocator(Func<T, int> getNoteTimeMs, Func<T, float> getLaneCenter, Action<T, int> applyRank, int lastRank, int orderedCapacity = 128, int pendingCapacity = 16)
		{
			_getNoteTimeMs = getNoteTimeMs;
			_getLaneCenter = getLaneCenter;
			_applyRank = applyRank;
			_lastRank = lastRank;
			_ordered = new List<T>(orderedCapacity);
			_pending = new List<T>(pendingCapacity);
			_comparison = Compare;
		}

		public void Add(T item)
		{
			_pending.Add(item);
		}

		public void Flush()
		{
			List<T> pending = _pending;
			int count = pending.Count;
			if (count == 0)
			{
				return;
			}
			int num;
			if (count < 2)
			{
				if (count != 1)
				{
					goto IL_010c;
				}
				num = 0;
			}
			else
			{
				pending.Sort(_comparison);
				num = 0;
			}
			while (true)
			{
				Insert(_pending[num]);
				if (count == num + 1)
				{
					break;
				}
				num++;
			}
			IL_010c:
			_pending.Clear();
		}

		public void Remove(T item)
		{
			_ordered.Remove(item);
		}

		public void Clear()
		{
			_ordered.Clear();
			_pending.Clear();
			_nextBackRank = 0;
		}

		private void Insert(T item)
		{
			List<T> ordered = _ordered;
			int count = ordered.Count;
			if (count != 0)
			{
				int num = Compare(item, ordered[count + -1]);
				ordered = _ordered;
				if (num < 1)
				{
					ordered.Insert(FindIndex(item), item);
					Rebuild();
					return;
				}
			}
			if (_nextBackRank > _lastRank)
			{
				ordered.Insert(FindIndex(item), item);
				Rebuild();
			}
			else
			{
				ordered.Add(item);
				_applyRank(item, _nextBackRank);
				_nextBackRank++;
			}
		}

		private int FindIndex(T item)
		{
			int num = _ordered.Count;
			if (num >= 1)
			{
				int num2 = 0;
				int num6;
				while (true)
				{
					int num3 = (int)((uint)((num2 + num < 0) ? (num2 + num + 1) : (num2 + num)) >> 1 << 1) >> 1;
					int num4 = Compare(item, _ordered[num3]);
					int num5 = ((num4 < 0) ? num3 : num);
					num6 = ((num4 >= 0) ? (num3 + 1) : num2);
					if (num6 >= num5)
					{
						break;
					}
					num2 = num6;
					num = num5;
				}
				return num6;
			}
			return 0;
		}

		private void Rebuild()
		{
			int count = _ordered.Count;
			if (count >= 1)
			{
				int num = 0;
				while (true)
				{
					List<T> ordered = _ordered;
					_applyRank(ordered[num], num);
					if (count == num + 1)
					{
						break;
					}
					num++;
				}
				_nextBackRank = count;
			}
			else
			{
				_nextBackRank = count;
			}
		}

		private int Compare(T left, T right)
		{
			return LiveNoteViewUtility.CompareDrawOrder(_getNoteTimeMs(left), _getLaneCenter(left), _getNoteTimeMs(right), _getLaneCenter(right));
		}
	}
}
