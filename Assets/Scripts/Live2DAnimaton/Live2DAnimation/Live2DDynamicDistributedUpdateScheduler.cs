using System;
using System.Collections.Generic;
using Fwk.Generic;

namespace Live2DAnimation
{
	public class Live2DDynamicDistributedUpdateScheduler : ILive2DUpdateScheduler, IDisposable
	{
		private class UpdateUnit
		{
			public int Id;

			public Live2DCharacter Character;

			public float Accumulator;

			public float PriorityFactor;

			public static readonly UpdateUnit Empty = new UpdateUnit
			{
				Id = -1,
				Character = null,
				Accumulator = 0f,
				PriorityFactor = 0f
			};
		}

		private class UpdateUnitComparer : IComparer<UpdateUnit>
		{
			public int Compare(UpdateUnit x, UpdateUnit y)
			{
				if (x != y)
				{
					if (y != null)
					{
						if (x != null)
						{
							float accumulator = y.Accumulator;
							int num = x.Accumulator.CompareTo(accumulator);
							if (num == 0)
							{
								float priorityFactor = y.PriorityFactor;
								num = x.PriorityFactor.CompareTo(priorityFactor);
							}
							return 0 - num;
						}
						return 1;
					}
					return -1;
				}
				return 0;
			}
		}

		public struct DynamicDistributeSetting
		{
			public int MinScheduledCount;

			public int MaxScheduledCount;
		}

		private readonly UpdateUnit[] _updateUnits;

		private readonly HashSet<Live2DCharacter> _scheduled;

		private readonly UpdateUnitComparer _updateUnitComparer;

		private DynamicDistributeSetting _setting;

		private int _currentIndex;

		private int _lastFrame;

		private float _lastTime;

		private int GameUpdateFps;

		public float CurrentDistributedUpdateRate { get; private set; } = 30f;

		public void Dispose()
		{
			Clear();
		}

		public void Clear()
		{
			HashSet<Live2DCharacter> scheduled = _scheduled;
			CurrentDistributedUpdateRate = 30f;
			scheduled.Clear();
			UpdateUnit[] updateUnits = _updateUnits;
			_lastTime = 0f;
			_currentIndex = 0;
			_lastFrame = 0;
			long num = 0L;
			while (true)
			{
				if (num >= updateUnits.Length)
				{
					return;
				}
				UpdateUnit empty = UpdateUnit.Empty;
				if (empty != null)
				{
					object obj = empty;
					if (((!updateUnits.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
					{
						break;
					}
				}
				updateUnits[(nint)num] = empty;
				updateUnits = _updateUnits;
				num++;
			}
			throw new ArrayTypeMismatchException();
		}

		public Live2DDynamicDistributedUpdateScheduler()
		{
			UpdateUnit[] array = new UpdateUnit[5]
			{
				UpdateUnit.Empty,
				null,
				null,
				null,
				null
			};
			UpdateUnit empty = UpdateUnit.Empty;
			if (empty != null && !(empty is UpdateUnit))
			{
				throw new ArrayTypeMismatchException();
			}
			if ((uint)array.Length >> 1 << 1 == 0)
			{
				throw new IndexOutOfRangeException();
			}
			array[1] = empty;
			array[2] = UpdateUnit.Empty;
			UpdateUnit empty2 = UpdateUnit.Empty;
			if (empty2 != null && !(empty2 is UpdateUnit))
			{
				throw new ArrayTypeMismatchException();
			}
			if ((uint)array.Length >> 2 << 2 == 0)
			{
				throw new IndexOutOfRangeException();
			}
			array[3] = empty2;
			array[4] = UpdateUnit.Empty;
			_updateUnits = array;
			_scheduled = new HashSet<Live2DCharacter>();
			_updateUnitComparer = new UpdateUnitComparer();
			GameUpdateFps = 60;
			_setting = new DynamicDistributeSetting
			{
				MinScheduledCount = 1,
				MaxScheduledCount = 2
			};
		}

		public void SetDistributedUpdateRate(float newDistributedUpdateRate)
		{
			CurrentDistributedUpdateRate = newDistributedUpdateRate;
		}

		public void SetFps(int gameFps, int live2DFps)
		{
			UpdateUnit[] updateUnits = _updateUnits;
			GameUpdateFps = gameFps;
			int num = updateUnits.Length;
			if (num >= 1)
			{
				int num2 = 0;
				long num3 = 0L;
				while (true)
				{
					if (num == num2)
					{
						throw new IndexOutOfRangeException();
					}
					UpdateUnit updateUnit = updateUnits[(nint)num3];
					if (updateUnit.Id != -1)
					{
						updateUnit.PriorityFactor = CurrentDistributedUpdateRate / (float)gameFps;
					}
					if ((num & ~((int)((uint)num >> 31 << 31) >> 31)) == num2 + 1)
					{
						break;
					}
					num3 = (uint)(num2 + 1);
					num2++;
				}
				ApplyScheduledCountSetting(live2DFps);
			}
			else
			{
				ApplyScheduledCountSetting(live2DFps);
			}
		}

		private void ApplyScheduledCountSetting(int live2DFps)
		{
			float num = (float)Math.Ceiling((float)live2DFps / (float)GameUpdateFps * 5f);
			long num2;
			if (num == float.PositiveInfinity)
			{
				num2 = -9223372036854775807L;
			}
			else
			{
				ulong num3 = 1uL;
				float num4 = num;
				num2 = (long)(num3 | ((ulong)(uint)((num4 == num4) ? ((!(num4 < 2.1474836E+09f)) ? int.MaxValue : ((num4 > -2.1474836E+09f) ? ((int)num4) : int.MinValue)) : 0) << 32));
			}
			long num5 = num2;
			_setting = new DynamicDistributeSetting
			{
				MinScheduledCount = (int)(num5 & 0xFFFFFFFFL),
				MaxScheduledCount = (int)((ulong)num5 >> 32)
			};
		}

		public void Register(Live2DCharacter c)
		{
			UpdateUnit[] updateUnits = _updateUnits;
			int currentIndex = _currentIndex;
			UpdateUnit updateUnit = new UpdateUnit();
			int currentIndex2 = _currentIndex;
			updateUnit.Character = c;
			updateUnit.Id = currentIndex2;
			int currentIndex3 = _currentIndex;
			updateUnit.PriorityFactor = 1f;
			updateUnit.Accumulator = 1f / (float)(currentIndex3 + 1);
			object obj = updateUnit;
			if (((!updateUnits.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) != null)
			{
				updateUnits[currentIndex] = updateUnit;
				_currentIndex++;
				return;
			}
			throw new ArrayTypeMismatchException();
		}

		public void Unregister(Live2DCharacter c)
		{
			UpdateUnit[] updateUnits = _updateUnits;
			int num = 0;
			long num2 = 0L;
			while (num < updateUnits.Length)
			{
				if (!(updateUnits[(nint)num2].Character == c))
				{
					updateUnits = _updateUnits;
					num2 = (uint)(num + 1);
					num++;
					continue;
				}
				UpdateUnit[] updateUnits2 = _updateUnits;
				if (updateUnits2 == null)
				{
					throw new NullReferenceException();
				}
				UpdateUnit empty = UpdateUnit.Empty;
				if (empty != null)
				{
					object obj = empty;
					if (((!updateUnits2.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) != null)
					{
						updateUnits2[(nint)num2] = empty;
						break;
					}
					throw new ArrayTypeMismatchException();
				}
				updateUnits2[(nint)num2] = empty;
				break;
			}
			_scheduled.Remove(c);
		}

		public void ResetDistributedUpdateRate()
		{
			CurrentDistributedUpdateRate = 30f;
		}

		public void SetUpdateRateForCharacter(int index, bool isInScreen)
		{
			Span<UpdateUnit> span = _updateUnits.AsSpan();
			if (span.Length < 1)
			{
				return;
			}
			int num = span.Length;
			int num2 = 0;
			UpdateUnit updateUnit;
			while (true)
			{
				updateUnit = span[num2];
				if (updateUnit.Id == index)
				{
					break;
				}
				if (num == 1)
				{
					return;
				}
				num2++;
				num += -1;
			}
			updateUnit.PriorityFactor = ((!isInScreen) ? 0f : 1f);
			if (!isInScreen)
			{
				_scheduled.Remove(updateUnit.Character);
			}
		}

		public void Schedule()
		{
			int frameCount = AppTimeManager.GetFrameCount();
			if (frameCount == _lastFrame)
			{
				return;
			}
			float num = CurrentDistributedUpdateRate;
			_lastFrame = frameCount;
			float time = AppTimeManager.GetTime();
			HashSet<Live2DCharacter> scheduled = _scheduled;
			float lastTime = _lastTime;
			_lastTime = time;
			scheduled.Clear();
			SortNoAlloc(_updateUnits, _updateUnitComparer);
			Span<UpdateUnit> span = _updateUnits.AsSpan();
			if (span.Length >= 1)
			{
				int num2 = span.Length;
				int num3 = 0;
				while (true)
				{
					UpdateUnit updateUnit = span[num3];
					if (updateUnit.Id != -1)
					{
						float priorityFactor = updateUnit.PriorityFactor;
						if (!(priorityFactor <= 0f))
						{
							float accumulator = updateUnit.Accumulator;
							HashSet<Live2DCharacter> scheduled2 = _scheduled;
							updateUnit.Accumulator = time - lastTime + accumulator;
							if (scheduled2.Count < _setting.MaxScheduledCount && priorityFactor * (time - lastTime + accumulator) > 1f / num)
							{
								Live2DCharacter character = updateUnit.Character;
								updateUnit.Accumulator = 0f;
								bool flag = scheduled2.Add(character);
							}
						}
					}
					if (num2 == 1)
					{
						break;
					}
					num3++;
					num2 += -1;
				}
			}
			if (_scheduled.Count >= _setting.MinScheduledCount || span.Length < 1)
			{
				return;
			}
			int num4 = span.Length;
			int num5 = 0;
			while (true)
			{
				HashSet<Live2DCharacter> scheduled3 = _scheduled;
				if (scheduled3.Count >= _setting.MinScheduledCount)
				{
					break;
				}
				UpdateUnit updateUnit2 = span[num5];
				if (updateUnit2.Id != -1 && !(updateUnit2.PriorityFactor <= 0f))
				{
					bool flag2 = scheduled3.Add(updateUnit2.Character);
				}
				if (num4 == 1)
				{
					break;
				}
				num5++;
				num4 += -1;
			}
		}

		public bool IsScheduled(Live2DCharacter c)
		{
			return _scheduled.Contains(c);
		}

		public static void SortNoAlloc<T>(T[] array, IComparer<T> comparer)
		{
			Span<T> span = array.AsSpan();
			if (span.Length < 2)
			{
				return;
			}
			long num = 1L;
			long num2 = 0L;
			int num3 = 1;
			while (true)
			{
				T val = span[(int)num];
				long num4 = num2;
				long num5 = num;
				int num6 = num3;
				while (true)
				{
					if (comparer == null)
					{
						throw new NullReferenceException();
					}
					if (comparer.Compare(span[(int)num4], val) <= 0)
					{
						break;
					}
					T val2 = span[(int)num4];
					span[(int)num5] = val2;
					if (num4 >= 1L)
					{
						num4 += -1L;
						num5 += -1L;
						num6 += -1;
						continue;
					}
					num6 = 0;
					num5 = 0L;
					break;
				}
				if ((uint)num6 >= (uint)span.Length)
				{
					throw new IndexOutOfRangeException();
				}
				span[(int)num5] = val;
				if (num2 + 1L == (uint)(span.Length + -1))
				{
					break;
				}
				num++;
				num2++;
				num3++;
			}
		}
	}
}
