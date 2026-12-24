using System;
using System.Collections.Generic;
using FTLiveSimulator;

namespace App.Live
{
	public class RhythmUpdater
	{
		private sealed class CallState
		{
			public float[] Time { get; private set; }

			public bool[] IsDone { get; private set; }

			public CallState(params float[] times)
			{
				Time = times;
				IsDone = new bool[times.Length];
			}

			public void ChangeCall(params float[] times)
			{
				Time = times;
				bool[] array = IsDone;
				int num = array.Length;
				int num2 = times.Length;
				if (num < num2)
				{
					IsDone = new bool[num2];
				}
				else
				{
					if (num < 1)
					{
						return;
					}
					long num3 = 0L;
					int num4 = 15;
					long num5 = 1L;
					long num6 = 2L;
					long num7 = 3L;
					long num8 = 4L;
					long num9 = 5L;
					long num10 = 6L;
					long num11 = 7L;
					long num12 = 8L;
					long num13 = 9L;
					long num14 = 10L;
					long num15 = 11L;
					long num16 = 12L;
					long num17 = 13L;
					long num18 = 14L;
					long num19 = 15L;
					long num20 = (long)((((ulong)((long)(uint)num + 15L) >> 4) & 0x1FFFFFFFL) << 4);
					while (true)
					{
						if (((((ulong)((uint)num + -1L) < (ulong)num3) ? 0L : (-1L)) & 1L) != 0L)
						{
							array[(nint)(num4 + -15L)] = false;
						}
						if (((((ulong)((uint)num + -1L) < (ulong)num5) ? 0L : (-1L)) & 1L) != 0L)
						{
							array[(nint)(num4 + -14L)] = false;
						}
						if (((((ulong)((uint)num + -1L) < (ulong)num6) ? 0L : (-1L)) & 1L) != 0L)
						{
							array[(nint)(num4 + -13L)] = false;
						}
						if (((((ulong)((uint)num + -1L) < (ulong)num7) ? 0L : (-1L)) & 1L) != 0L)
						{
							array[(nint)(num4 + -12L)] = false;
						}
						if (((((ulong)((uint)num + -1L) < (ulong)num8) ? 0L : (-1L)) & 1L) != 0L)
						{
							array[(nint)(num4 + -11L)] = false;
						}
						if (((((ulong)((uint)num + -1L) < (ulong)num9) ? 0L : (-1L)) & 1L) != 0L)
						{
							array[(nint)(num4 + -10L)] = false;
						}
						if (((((ulong)((uint)num + -1L) < (ulong)num10) ? 0L : (-1L)) & 1L) != 0L)
						{
							array[(nint)(num4 + -9L)] = false;
						}
						if (((((ulong)((uint)num + -1L) < (ulong)num11) ? 0L : (-1L)) & 1L) != 0L)
						{
							array[(nint)(num4 + -8L)] = false;
						}
						if (((((ulong)((uint)num + -1L) < (ulong)num12) ? 0L : (-1L)) & 1L) != 0L)
						{
							array[(nint)(num4 + -7L)] = false;
						}
						if (((((ulong)((uint)num + -1L) < (ulong)num13) ? 0L : (-1L)) & 1L) != 0L)
						{
							array[(nint)(num4 + -6L)] = false;
						}
						if (((((ulong)((uint)num + -1L) < (ulong)num14) ? 0L : (-1L)) & 1L) != 0L)
						{
							array[(nint)(num4 + -5L)] = false;
						}
						if (((((ulong)((uint)num + -1L) < (ulong)num15) ? 0L : (-1L)) & 1L) != 0L)
						{
							array[(nint)(num4 + -4L)] = false;
						}
						if (((((ulong)((uint)num + -1L) < (ulong)num16) ? 0L : (-1L)) & 1L) != 0L)
						{
							array[(nint)(num4 + -3L)] = false;
						}
						if (((((ulong)((uint)num + -1L) < (ulong)num17) ? 0L : (-1L)) & 1L) != 0L)
						{
							array[(nint)(num4 + -2L)] = false;
						}
						if (((((ulong)((uint)num + -1L) < (ulong)num18) ? 0L : (-1L)) & 1L) != 0L)
						{
							array[(nint)(num4 + -1L)] = false;
						}
						if (((((ulong)((uint)num + -1L) < (ulong)num19) ? 0L : (-1L)) & 1L) != 0L)
						{
							array[num4] = false;
						}
						if (num20 == 16L)
						{
							break;
						}
						num3 += 16L;
						num4 += 16;
						num5 += 16L;
						num6 += 16L;
						num7 += 16L;
						num8 += 16L;
						num9 += 16L;
						num10 += 16L;
						num11 += 16L;
						num12 += 16L;
						num13 += 16L;
						num14 += 16L;
						num15 += 16L;
						num16 += 16L;
						num17 += 16L;
						num18 += 16L;
						num19 += 16L;
						num20 += -16L;
					}
				}
			}

			public void Reset()
			{
				bool[] array = IsDone;
				int num = array.Length;
				if (num < 1)
				{
					return;
				}
				ulong num2 = (uint)num;
				long num3 = (uint)(num & ~((int)((uint)num >> 31 << 31) >> 31));
				int num4 = 0;
				long num5 = (long)num2;
				while (true)
				{
					if (num5 == 0L)
					{
						throw new IndexOutOfRangeException();
					}
					array[num4] = false;
					if (num3 + -1L == 0L)
					{
						break;
					}
					num5 += -1L;
					num4++;
					num3 += -1L;
				}
			}
		}

		private readonly IReadOnlyList<CallChangeEvent> _callInfoEvents;

		private int _barEventIndex;

		private int _bar;

		private int _rhythmIndex;

		private int _nextRhythmIndex;

		private bool _isAllDoneCallChangeEvent;

		private readonly CallState _callState;

		public RhythmUpdater(IRhythmSetting rhythmSetting)
		{
			_callInfoEvents = rhythmSetting.CallChangeEvents;
			IReadOnlyList<CallChangeEvent> callInfoEvents = _callInfoEvents;
			_rhythmIndex = 0;
			_callState = new CallState(callInfoEvents[0].Rhythms);
		}

		public void UpdateMusicPosition(int bar, float barProgress, out bool shouldPlay)
		{
			BarUpdate(bar);
			shouldPlay = ShouldPlay(barProgress);
		}

		private void BarUpdate(int bar)
		{
			if (_bar >= bar)
			{
				return;
			}
			CallState callState = _callState;
			_bar = bar;
			_rhythmIndex = 0;
			callState.Reset();
			if (_isAllDoneCallChangeEvent)
			{
				return;
			}
			IReadOnlyList<CallChangeEvent> callInfoEvents = _callInfoEvents;
			int barEventIndex = _barEventIndex;
			if (_bar > callInfoEvents[barEventIndex].Bar)
			{
				IReadOnlyList<CallChangeEvent> callInfoEvents2 = _callInfoEvents;
				if (_barEventIndex < callInfoEvents2.Count + -1)
				{
					int barEventIndex2 = _barEventIndex;
					IReadOnlyList<CallChangeEvent> callInfoEvents3 = _callInfoEvents;
					_barEventIndex = barEventIndex2 + 1;
					_callState.ChangeCall(callInfoEvents3[barEventIndex2 + 1].Rhythms);
				}
				else
				{
					_isAllDoneCallChangeEvent = true;
				}
			}
		}

		private bool ShouldPlay(float barProgress)
		{
			CallState callState = _callState;
			bool[] isDone = callState.IsDone;
			int num = isDone.Length;
			int rhythmIndex = _rhythmIndex;
			if (rhythmIndex <= num + -1)
			{
				if (isDone[rhythmIndex])
				{
					return false;
				}
				float[] time = callState.Time;
				int nextRhythmIndex = _nextRhythmIndex;
				int num2 = time.Length;
				if ((uint)nextRhythmIndex >= (uint)num2)
				{
					throw new IndexOutOfRangeException();
				}
				if ((uint)rhythmIndex >= (uint)num2)
				{
					throw new IndexOutOfRangeException();
				}
				float num3 = time[nextRhythmIndex];
				if (!(time[rhythmIndex] < barProgress))
				{
					return false;
				}
				if (!(((nextRhythmIndex != 0) ? num3 : 1f) > barProgress))
				{
					return false;
				}
				isDone[rhythmIndex] = true;
				AddRhythmIndex();
				return true;
			}
			return false;
		}

		private void AddRhythmIndex()
		{
			int rhythmIndex = _rhythmIndex;
			CallState callState = _callState;
			_rhythmIndex = rhythmIndex + 1;
			int num = callState.Time.Length;
			int num2;
			if (rhythmIndex + 1 < num)
			{
				num2 = rhythmIndex + 1;
			}
			else
			{
				_rhythmIndex = 0;
				num2 = 0;
			}
			_nextRhythmIndex = ((num2 != num + -1) ? (num2 + 1) : 0);
		}
	}
}
