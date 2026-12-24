using System;
using System.Collections.Generic;
using System.Linq;

namespace FTLiveSimulator
{
	public class MusicScore : IReadOnlyMusicScore
	{
		private readonly MusicScorePosition _positionCache = new MusicScorePosition();

		private int _bpmChangeEventCount;

		private int _barChangeEventCount;

		public int LaneCount { get; private set; }

		public IReadOnlyList<INote> LastTimingNoteList { get; private set; }

		public IReadOnlyMusicScorePosition LastTimingNotePosition { get; private set; }

		public IReadOnlyDictionary<int, INote> NoteDictionary { get; private set; }

		public IReadOnlyDictionary<int, INoteLine> NoteLineDictionary { get; private set; }

		public IReadOnlyList<BPMChangeEvent> BpmChangeEventList { get; private set; }

		public IReadOnlyList<BarChangeEvent> BarChangeEventList { get; private set; }

		public IReadOnlyList<int> BarLineTimeMsList { get; private set; }

		public IReadOnlyList<IFever> FeverList { get; private set; }

		public IReadOnlyList<SkillEvent> SkillEventList { get; private set; }

		public IReadOnlyList<CallChangeEvent> CallChangeEventList { get; private set; }

		public float GetBPM(int timeMs)
		{
			int num = _bpmChangeEventCount;
			while (num + -1 >= 0)
			{
				BPMChangeEvent bPMChangeEvent = BpmChangeEventList[num + -1];
				if (bPMChangeEvent.MusicScorePosition.TimeMs > timeMs)
				{
					num += -1;
					continue;
				}
				return bPMChangeEvent.ChangeBPM;
			}
			return 0f;
		}

		public IReadOnlyMusicScorePosition GetMusicScorePositionFromTimeMs(int timeMs)
		{
			int num = _bpmChangeEventCount;
			while (num + -1 >= 0)
			{
				BPMChangeEvent bPMChangeEvent = BpmChangeEventList[num + -1];
				if (bPMChangeEvent.MusicScorePosition.TimeMs > timeMs)
				{
					num += -1;
					continue;
				}
				IReadOnlyMusicScorePosition musicScorePosition = bPMChangeEvent.MusicScorePosition;
				if (musicScorePosition == null)
				{
					return new MusicScorePosition();
				}
				float changeBPM = bPMChangeEvent.ChangeBPM;
				int num2 = _barChangeEventCount;
				float num3;
				while (true)
				{
					if (num2 + -1 >= 0)
					{
						BarChangeEvent barChangeEvent = BarChangeEventList[num2 + -1];
						int timeMs2 = barChangeEvent.MusicScorePosition.TimeMs;
						if (timeMs2 > timeMs)
						{
							num2 += -1;
							continue;
						}
						num3 = barChangeEvent.ChangeBar;
						if (timeMs2 > musicScorePosition.TimeMs)
						{
							musicScorePosition = barChangeEvent.MusicScorePosition;
						}
						break;
					}
					num3 = 4f;
					break;
				}
				int timeMs3 = musicScorePosition.TimeMs;
				float barProgress = musicScorePosition.BarProgress;
				float num4 = ((float)timeMs / 1000f - (float)timeMs3 / 1000f) / (num3 * 60f / changeBPM) + barProgress;
				float num5 = (float)Math.Floor(num4 * 8f);
				float num6 = num5;
				int num7 = ((num6 == num6) ? ((!(num6 < 2.1474836E+09f)) ? int.MaxValue : ((num6 > -2.1474836E+09f) ? ((int)num6) : int.MinValue)) : 0) & 7;
				float num8 = (float)Math.Floor(num4);
				int num9;
				if (num8 == float.PositiveInfinity)
				{
					num9 = int.MinValue;
				}
				else
				{
					float num10 = num8;
					num9 = ((num10 == num10) ? ((!(num10 < 2.1474836E+09f)) ? int.MaxValue : ((num10 > -2.1474836E+09f) ? ((int)num10) : int.MinValue)) : 0);
				}
				int num11 = num9;
				MusicScorePosition positionCache = _positionCache;
				int bar = musicScorePosition.Bar;
				int bar2 = bar + num11;
				int rhythm;
				if (num5 == float.PositiveInfinity)
				{
					rhythm = 0;
				}
				else
				{
					uint num12 = 0u;
					float num13 = num5;
					rhythm = (((int)num12 - ((num13 == num13) ? ((!(num13 < 2.1474836E+09f)) ? int.MaxValue : ((num13 > -2.1474836E+09f) ? ((int)num13) : int.MinValue)) : 0) >= 0) ? (-((0 - num7) & 7)) : num7);
				}
				positionCache.Apply(bar2, rhythm, 8, num4 - (float)num11, timeMs);
				return _positionCache;
			}
			return new MusicScorePosition();
		}

		public IReadOnlyList<INote> GetNoteFromRangeAlloc(int fromTimeMs, int toTimeMs)
		{
			List<INote> list = new List<INote>();
			foreach (INote value in NoteDictionary.Values)
			{
				IReadOnlyMusicScorePosition musicScorePosition = value.MusicScorePosition;
				if (musicScorePosition.TimeMs >= fromTimeMs && musicScorePosition.TimeMs <= toTimeMs)
				{
					list.Add(value);
				}
			}
			return list;
		}

		public void SetLaneCount(int laneCount)
		{
			LaneCount = laneCount;
		}

		public void SetNoteList(IReadOnlyDictionary<float, List<INote>> noteDictionary)
		{
			NoteDictionary = noteDictionary.SelectMany((KeyValuePair<float, List<INote>> x) => (global::System.Collections.Generic.IEnumerable<global::FTLiveSimulator.INote>)x.Value).ToDictionary((INote x) => x.Id, (INote x) => x);
			float key = noteDictionary.Keys.Max();
			LastTimingNoteList = noteDictionary[key];
			LastTimingNotePosition = noteDictionary[key][0].MusicScorePosition;
		}

		public void SetNoteLineList(IReadOnlyDictionary<int, INoteLine> noteLineDictionary)
		{
			NoteLineDictionary = noteLineDictionary;
		}

		public void SetBpmChangeEventList(IReadOnlyList<BPMChangeEvent> bpmChangeEventList)
		{
			BpmChangeEventList = bpmChangeEventList;
			_bpmChangeEventCount = BpmChangeEventList.Count;
		}

		public void SetBarChangeEventList(IReadOnlyList<BarChangeEvent> barChangeInfoList)
		{
			BarChangeEventList = barChangeInfoList;
			_barChangeEventCount = BarChangeEventList.Count;
		}

		public void SetFeverEventList(IReadOnlyList<IFever> feverList)
		{
			FeverList = feverList;
		}

		public void SetSkillEventList(IReadOnlyList<SkillEvent> skillEventList)
		{
			SkillEventList = skillEventList;
		}

		public void SetCallChangeEventList(IReadOnlyList<CallChangeEvent> callChangeEventList)
		{
			CallChangeEventList = callChangeEventList;
		}

		public void SetBarLineTimeMsList(IReadOnlyList<int> barLineTimeMsList)
		{
			BarLineTimeMsList = barLineTimeMsList;
		}
	}
}
