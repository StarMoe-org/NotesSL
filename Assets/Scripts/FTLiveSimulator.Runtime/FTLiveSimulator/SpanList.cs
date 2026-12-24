using System;
using UnityEngine;

namespace FTLiveSimulator
{
	public class SpanList
	{
		private int _index;

		private int[] _array;

		public SpanList(int capacity)
		{
			_array = new int[capacity];
		}

		public void Add(int item)
		{
			int[] array = _array;
			int index = _index;
			long num;
			if (index == array.Length)
			{
				Array.Resize(ref _array, (index & 0x7FFFFFFF) << 1);
				Debug.Log("SpanList capacity exceeded.Resize to " + _array.Length);
				int index2 = _index;
				array = _array;
				_index = index2 + 1;
				num = (uint)index2;
			}
			else
			{
				_index = index + 1;
				num = (uint)index;
			}
			array[(nint)num] = item;
		}

		public bool Contains(int item)
		{
			int[] array = _array;
			int index = _index;
			if (array != null)
			{
				if ((uint)index > (uint)array.Length)
				{
					throw new global::System.ArgumentOutOfRangeException();
					throw null;
				}
				if (index >= 1)
				{
					if (array[0] == item)
					{
						return true;
					}
					int num = 0;
					long num2 = 0L;
					while (index + -1 != num)
					{
						if (array[(nint)(num2 + 1L)] != item)
						{
							num++;
							num2++;
							continue;
						}
						return num + 1 < index;
					}
					return num + 1 < index;
				}
			}
			else if (index != 0)
			{
				throw new global::System.ArgumentOutOfRangeException();
				throw null;
			}
			return false;
		}

		public void Clear()
		{
			int[] array = _array;
			int index = _index;
			if (array != null)
			{
				if ((uint)index > (uint)array.Length)
				{
					throw new global::System.ArgumentOutOfRangeException();
					return;
				}
				if (index >= 1)
				{
					long num = 0L;
					int num2 = 3;
					long num3 = 1L;
					long num4 = 2L;
					long num5 = 3L;
					long num6 = (long)((ulong)((uint)(index + 3) >> 2) << 2);
					while (true)
					{
						if (((((ulong)((uint)index + -1L) < (ulong)num) ? 0L : (-1L)) & 1L) != 0L)
						{
							array[(nint)(num2 + -3L)] = 0;
						}
						if (((((ulong)((uint)index + -1L) < (ulong)num3) ? 0L : (-1L)) & 1L) != 0L)
						{
							array[(nint)(num2 + -2L)] = 0;
						}
						if (((((ulong)((uint)index + -1L) < (ulong)num4) ? 0L : (-1L)) & 1L) != 0L)
						{
							array[(nint)(num2 + -1L)] = 0;
						}
						if (((((ulong)((uint)index + -1L) < (ulong)num5) ? 0L : (-1L)) & 1L) != 0L)
						{
							array[num2] = 0;
						}
						if (num6 == 4L)
						{
							break;
						}
						num += 4L;
						num2 += 4;
						num3 += 4L;
						num4 += 4L;
						num5 += 4L;
						num6 += -4L;
					}
				}
			}
			else if (index != 0)
			{
				throw new global::System.ArgumentOutOfRangeException();
				return;
			}
			_index = 0;
		}

		public ReadOnlySpan<int> AsSpan()
		{
			int[] array = _array;
			int index = _index;
			Span<int> span;
			if (array != null)
			{
				if ((uint)index > (uint)array.Length)
				{
					throw new global::System.ArgumentOutOfRangeException();
					throw null;
				}
				span = new Span<int>(array, 0, index);
			}
			else
			{
				if (index != 0)
				{
					throw new global::System.ArgumentOutOfRangeException();
					throw null;
				}
				span = default;
			}
			return span;
		}
	}
	public class SpanList<T> where T : IEquatable<T>
	{
		private int _index;

		private T[] _array;

		public SpanList(int capacity)
		{
			_array = new T[capacity];
		}

		public void Add(T item)
		{
			T[] array = _array;
			int index = _index;
			long num;
			if (index == array.Length)
			{
				Array.Resize(ref _array, (index & 0x7FFFFFFF) << 1);
				Debug.Log("SpanList capacity exceeded.Resize to " + _array.Length);
				int index2 = _index;
				array = _array;
				_index = index2 + 1;
				num = (uint)index2;
			}
			else
			{
				_index = index + 1;
				num = (uint)index;
			}
			array[(nint)num] = item;
		}

		public void Clear()
		{
			T[] array = _array;
			int index = _index;
			Span<T> span = default;
			span = new Span<T>(array, 0, index);
			if (span.Length >= 1)
			{
				long num = (uint)span.Length;
				int num2 = 0;
				while (true)
				{
					span[num2] = default;
					if (num == 1L)
					{
						break;
					}
					num2++;
					num += -1L;
				}
				_index = 0;
			}
			else
			{
				_index = 0;
			}
		}

		public ReadOnlySpan<T> AsSpan()
		{
			T[] array = _array;
			int index = _index;
			Span<T> span = default;
			return new Span<T>(array, 0, index);
		}
	}
}
