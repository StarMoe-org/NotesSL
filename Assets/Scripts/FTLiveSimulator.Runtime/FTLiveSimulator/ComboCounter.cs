using System;
using System.Collections.Generic;
using UnityEngine;

namespace FTLiveSimulator
{
	public class ComboCounter : IComboGetter
	{
		private struct JudgementEntry
		{
			public int TimeMs;

			public NoteSimulateJudgement Judgement;

			public int Order;
		}

		private struct ComboState
		{
			public int Combo;

			public int MaxCombo;

			public bool IsAllPerfect;

			public bool IsFullCombo;
		}

		private class JudgementEntryComparer : IComparer<JudgementEntry>
		{
			public int Compare(JudgementEntry x, JudgementEntry y)
			{
				int num = ((int)x.TimeMs).CompareTo(y.TimeMs);
				if (num == 0)
				{
					num = ((int)x.Order).CompareTo(y.Order);
				}
				return num;
			}
		}

		private JudgementEntry[] _entries;

		private ComboState[] _stateAtIndex;

		private int _entryCount;

		private int _addOrder;

		private static readonly JudgementEntryComparer Comparer = new JudgementEntryComparer();

		public ComboCounter(int totalNoteCount)
		{
			_entries = new JudgementEntry[totalNoteCount];
			_stateAtIndex = new ComboState[totalNoteCount];
			_entryCount = 0;
			_addOrder = 0;
		}

		public void AddJudgement(int timeMs, NoteSimulateJudgement judgement)
		{
			if (judgement == NoteSimulateJudgement.Wait || judgement == NoteSimulateJudgement.Pass)
			{
				return;
			}
			JudgementEntry[] entries = _entries;
			int entryCount = _entryCount;
			bool flag;
			if (entryCount < entries.Length)
			{
				flag = (uint)entryCount >> 31 != 0;
			}
			else
			{
				Debug.LogError("[ComboCounter] 配列拡張が発生: どこかでコンボがずれている可能性あるので修正必要");
				int num = _entries.Length;
				Array.Resize(ref _entries, (num & 0x7FFFFFFF) << 1);
				Array.Resize(ref _stateAtIndex, (num & 0x7FFFFFFF) << 1);
				entryCount = _entryCount;
				flag = (uint)entryCount >> 31 != 0;
			}
			int addOrder = _addOrder;
			_addOrder = addOrder + 1;
			int num2 = entryCount;
			long num3 = (uint)entryCount + -1L;
			long num4;
			while (true)
			{
				if (num2 < 1)
				{
					num2 = entryCount & ((int)((flag ? 1u : 0u) << 31) >> 31);
					num4 = (uint)(entryCount & ((int)((flag ? 1u : 0u) << 31) >> 31));
					break;
				}
				JudgementEntry[] entries2 = _entries;
				if ((uint)(num2 + -1) >= (uint)entries2.Length)
				{
					throw new IndexOutOfRangeException();
				}
				if ((uint)Comparer.Compare(y: entries2[(nint)num3], x: new JudgementEntry
				{
					TimeMs = timeMs,
					Judgement = judgement,
					Order = addOrder
				}) >> 31 << 31 != 0)
				{
					num2 += -1;
					num3 += -1L;
					continue;
				}
				num4 = (uint)num2;
				break;
			}
			int entryCount2 = _entryCount;
			JudgementEntry[] entries3 = _entries;
			if (entryCount2 > num2)
			{
				Array.Copy(entries3, num2, entries3, num2 + 1, entryCount2 - num2);
				entries3 = _entries;
			}
			if ((uint)num2 >= (uint)entries3.Length)
			{
				throw new IndexOutOfRangeException();
			}
			entries3[(nint)num4] = new JudgementEntry
			{
				TimeMs = timeMs,
				Judgement = judgement,
				Order = addOrder
			};
			_entryCount++;
			RecomputeStateFrom(num2);
		}

		public int GetTimingCombo(int timeMs)
		{
			if (_entryCount != 0)
			{
				int num = FindLastIndexBefore(timeMs);
				if ((uint)num >> 31 << 31 != 0)
				{
					return 0;
				}
				return _stateAtIndex[num].Combo;
			}
			return 0;
		}

		public int GetTimingMaxCombo(int timeMs)
		{
			if (_entryCount != 0)
			{
				int num = FindLastIndexBefore(timeMs);
				if ((uint)num >> 31 << 31 != 0)
				{
					return 0;
				}
				return _stateAtIndex[num].MaxCombo;
			}
			return 0;
		}

		public bool GetTimingIsAllPerfect(int timeMs)
		{
			if (_entryCount != 0)
			{
				int num = FindLastIndexAtOrBefore(timeMs);
				if ((uint)num >> 31 << 31 != 0)
				{
					return true;
				}
				return _stateAtIndex[num].IsAllPerfect;
			}
			return true;
		}

		public bool GetTimingIsFullCombo(int timeMs)
		{
			if (_entryCount != 0)
			{
				int num = FindLastIndexAtOrBefore(timeMs);
				if ((uint)num >> 31 << 31 != 0)
				{
					return true;
				}
				return _stateAtIndex[num].IsFullCombo;
			}
			return true;
		}

		private void RecomputeStateFrom(int startIndex)
		{
			int num;
			int num2;
			bool flag;
			int num3;
			if (startIndex >= 1)
			{
				ComboState[] stateAtIndex = _stateAtIndex;
				num = stateAtIndex[startIndex + -1].Combo;
				num2 = stateAtIndex[startIndex + -1].MaxCombo;
				bool isAllPerfect = stateAtIndex[startIndex + -1].IsAllPerfect;
				bool isFullCombo = stateAtIndex[startIndex + -1].IsFullCombo;
				flag = isAllPerfect;
				num3 = (byte)((isFullCombo ? 1 : 0) & 1);
			}
			else
			{
				num = 0;
				num2 = 0;
				flag = true;
				num3 = 1;
			}
			if (_entryCount <= startIndex)
			{
				return;
			}
			int num4 = startIndex;
			int num5 = startIndex;
			long num6 = startIndex;
			while (true)
			{
				JudgementEntry[] entries = _entries;
				if ((uint)num4 >= (uint)entries.Length)
				{
					throw new IndexOutOfRangeException();
				}
				NoteSimulateJudgement judgement = entries[num5].Judgement;
				NoteSimulateJudgement noteSimulateJudgement = judgement + -3;
				int num7 = (((uint)noteSimulateJudgement < 4294967294u) ? 1 : 0) & 1 & num3;
				int num8 = ((num7 != 0) ? 256 : 0);
				int num9 = (((uint)noteSimulateJudgement < 4294967294u) ? (num + 1) : 0);
				int num10 = ((num9 <= num2) ? num2 : num9);
				ComboState[] stateAtIndex2 = _stateAtIndex;
				if ((uint)num4 >= (uint)stateAtIndex2.Length)
				{
					throw new IndexOutOfRangeException();
				}
				stateAtIndex2[num5] = new ComboState
				{
					Combo = num9,
					MaxCombo = num10,
					IsAllPerfect = ((byte)((byte)(((flag && (!flag || (uint)(judgement + -5) < 2u)) ? 1 : 0) & 1) | (byte)((byte)(((uint)num8 >> 1) & 0x7F) << (1 & 7))) != (byte)0),
					IsFullCombo = ((((uint)num8 >> 8) & 0xFF) != 0)
				};
				if (num6 + 1L >= _entryCount)
				{
					break;
				}
				int num11 = num4 + 1;
				int num12 = num5 + 1;
				bool num13 = flag && (!flag || (uint)(judgement + -5) < 2u);
				num6++;
				num3 = num7;
				flag = num13;
				num2 = num10;
				num = num9;
				num5 = num12;
				num4 = num11;
			}
		}

		private int FindLastIndexBefore(int timeMs)
		{
			int entryCount = _entryCount;
			if (entryCount != 0)
			{
				JudgementEntry[] entries = _entries;
				if (entries[0].TimeMs >= timeMs)
				{
					return -1;
				}
				if (entryCount + -1 >= 1)
				{
					int num = 0;
					int num2 = entryCount + -1;
					int num5;
					while (true)
					{
						int num3 = num + ((int)((uint)((num2 - num + 1 >= 0) ? (num2 - num + 1) : (num2 - num + 2)) >> 1 << 1) >> 1);
						int timeMs2 = entries[num3].TimeMs;
						int num4 = ((timeMs2 >= timeMs) ? (num3 + -1) : num2);
						num5 = ((timeMs2 >= timeMs) ? num : num3);
						if (num5 >= num4)
						{
							break;
						}
						num = num5;
						num2 = num4;
					}
					return num5;
				}
				return 0;
			}
			return -1;
		}

		private int FindLastIndexAtOrBefore(int timeMs)
		{
			int entryCount = _entryCount;
			if (entryCount != 0)
			{
				JudgementEntry[] entries = _entries;
				if (entries[0].TimeMs > timeMs)
				{
					return -1;
				}
				if (entryCount + -1 >= 1)
				{
					int num = 0;
					int num2 = entryCount + -1;
					int num5;
					while (true)
					{
						int num3 = num + ((int)((uint)((num2 - num + 1 >= 0) ? (num2 - num + 1) : (num2 - num + 2)) >> 1 << 1) >> 1);
						int timeMs2 = entries[num3].TimeMs;
						int num4 = ((timeMs2 <= timeMs) ? num2 : (num3 + -1));
						num5 = ((timeMs2 <= timeMs) ? num3 : num);
						if (num5 >= num4)
						{
							break;
						}
						num = num5;
						num2 = num4;
					}
					return num5;
				}
				return 0;
			}
			return -1;
		}
	}
}
