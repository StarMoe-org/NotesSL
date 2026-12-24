using System;
using System.Collections.Generic;
using UnityEngine;

namespace FTLiveSimulator
{
	public static class MusicScoreUtility
	{
		public static bool EqualMusicInfoPosition(IReadOnlyMusicScorePosition a, IReadOnlyMusicScorePosition b)
		{
			if (a.Bar == b.Bar)
			{
				float barProgress = a.BarProgress;
				float barProgress2 = b.BarProgress;
				float num = ((!(Math.Abs(barProgress) > Math.Abs(barProgress2))) ? Math.Abs(barProgress2) : Math.Abs(barProgress)) * 1E-06f;
				float epsilon = Mathf.Epsilon;
				return Math.Abs(barProgress2 - barProgress) < ((!(num > epsilon * 8f)) ? (epsilon * 8f) : num);
			}
			return false;
		}

		public static float GetBarRhythm(int bar, IReadOnlyList<BarChangeEvent> barChangeEvents)
		{
			int num = 0;
			float result = 4f;
			while (num < barChangeEvents.Count)
			{
				if (barChangeEvents[num].MusicScorePosition.Bar > bar)
				{
					return result;
				}
				result = barChangeEvents[num].ChangeBar;
				num++;
			}
			return result;
		}

		public static int GetTimeMsFromBar(int bar, float barProgress, IReadOnlyList<BPMChangeEvent> bpmChangeEvents, IReadOnlyList<BarChangeEvent> barChangeEvents)
		{
			MusicScorePosition musicScorePosition = new MusicScorePosition();
			musicScorePosition.Apply(0, 0, 0, 0f, 0);
			IEnumerator<BarChangeEvent> enumerator = barChangeEvents.GetEnumerator();
			IReadOnlyMusicScorePosition readOnlyMusicScorePosition = musicScorePosition;
			float num = 4f;
			try
			{
				while (enumerator.MoveNext())
				{
					BarChangeEvent current = enumerator.Current;
					IReadOnlyMusicScorePosition musicScorePosition2 = current.MusicScorePosition;
					int bar2 = musicScorePosition2.Bar;
					float barProgress2 = musicScorePosition2.BarProgress;
					if (bar2 < bar || (bar2 == bar && barProgress2 < barProgress))
					{
						num = current.ChangeBar;
						readOnlyMusicScorePosition = ((readOnlyMusicScorePosition.TimeMs >= musicScorePosition2.TimeMs) ? readOnlyMusicScorePosition : musicScorePosition2);
					}
				}
			}
			finally
			{
				enumerator?.Dispose();
			}
			IEnumerator<BPMChangeEvent> enumerator2 = bpmChangeEvents.GetEnumerator();
			float num2 = 160f;
			try
			{
				while (enumerator2.MoveNext())
				{
					BPMChangeEvent current2 = enumerator2.Current;
					IReadOnlyMusicScorePosition musicScorePosition3 = current2.MusicScorePosition;
					int bar3 = musicScorePosition3.Bar;
					float barProgress3 = musicScorePosition3.BarProgress;
					if (bar3 < bar || (bar3 == bar && barProgress3 < barProgress))
					{
						num2 = current2.ChangeBPM;
						readOnlyMusicScorePosition = ((readOnlyMusicScorePosition.TimeMs >= musicScorePosition3.TimeMs) ? readOnlyMusicScorePosition : musicScorePosition3);
					}
				}
			}
			finally
			{
				enumerator2?.Dispose();
			}
			int bar4 = readOnlyMusicScorePosition.Bar;
			float barProgress4 = readOnlyMusicScorePosition.BarProgress;
			float num3 = (float)Math.Floor((num * 60f / num2 * (float)(bar - bar4) + num * 60f / num2 * (barProgress - barProgress4)) * 1000f);
			int num4 = readOnlyMusicScorePosition.TimeMs;
			int num5;
			if (num3 == float.PositiveInfinity)
			{
				num5 = int.MinValue;
			}
			else
			{
				float num6 = num3;
				num5 = ((num6 == num6) ? ((!(num6 < 2.1474836E+09f)) ? int.MaxValue : ((num6 > -2.1474836E+09f) ? ((int)num6) : int.MinValue)) : 0);
			}
			return num4 + num5;
		}

		public static (float start, float end) GetLanePosition(IReadOnlyMusicScorePosition pos, INote startNote, INote endNote)
		{
			NoteLineEaseType lineEaseType = startNote.LineEaseType;
			int timeMs = endNote.MusicScorePosition.TimeMs;
			int timeMs2 = startNote.MusicScorePosition.TimeMs;
			float t;
			if (timeMs == timeMs2)
			{
				int bar = endNote.MusicScorePosition.Bar;
				float barProgress = endNote.MusicScorePosition.BarProgress;
				int bar2 = startNote.MusicScorePosition.Bar;
				float barProgress2 = startNote.MusicScorePosition.BarProgress;
				if (!(barProgress + (float)bar - (barProgress2 + (float)bar2) > 0f))
				{
					t = 1f;
				}
				else
				{
					int bar3 = pos.Bar;
					float barProgress3 = pos.BarProgress;
					int bar4 = startNote.MusicScorePosition.Bar;
					t = (barProgress3 + (float)bar3 - (startNote.MusicScorePosition.BarProgress + (float)bar4)) / (barProgress + (float)bar - (barProgress2 + (float)bar2));
				}
			}
			else
			{
				t = (float)(pos.TimeMs - startNote.MusicScorePosition.TimeMs) / (float)(timeMs - timeMs2);
			}
			float noteLineTypeEasing = LiveCalculator.GetNoteLineTypeEasing(t, lineEaseType);
			float laneStartFloat = startNote.LaneStartFloat;
			float laneStartFloat2 = endNote.LaneStartFloat;
			float laneEndFloat = startNote.LaneEndFloat;
			float laneEndFloat2 = endNote.LaneEndFloat;
			(float, float) result = default;
			result = (laneStartFloat + ((noteLineTypeEasing < 0f) ? 0f : ((!(noteLineTypeEasing > 1f)) ? noteLineTypeEasing : 1f)) * (laneStartFloat2 - laneStartFloat), laneEndFloat + ((noteLineTypeEasing < 0f) ? 0f : ((!(noteLineTypeEasing > 1f)) ? noteLineTypeEasing : 1f)) * (laneEndFloat2 - laneEndFloat));
			return result;
		}
	}
}
