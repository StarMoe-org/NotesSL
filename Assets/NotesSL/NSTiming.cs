using System;
using System.Collections.Generic;
using System.Linq;
using FTLiveSimulator;
using UnityEngine;

namespace NotesSL
{
	/// <summary>
	/// How early or late each note of the live was pressed, for the 统计 tab. The game keeps every note's judgment until the
	/// live ends (press time − note time, positive = late); here positive is early (FAST), as in SekaiSL.
	/// Slide ticks and relay points are left out (no press of their own); a miss, a trace and the end of a slide are kept
	/// without an offset: a slide held through its end counts as exactly on time, so only early releases would show.
	/// Auto plays are not recorded.
	/// </summary>
	public static class NSTiming
	{
		/// <summary>One live's notes, in the order of the chart.</summary>
		public sealed class Data
		{
			public int V = 1;

			/// <summary>Note times, ms into the chart.</summary>
			public List<int> T = new List<int>();

			/// <summary>Offsets in ms, positive = early (FAST); <see cref="None"/> for a note judged without a press.</summary>
			public List<int> O = new List<int>();

			/// <summary>Results: 0 miss, 1 bad, 2 good, 3 great, 4 perfect.</summary>
			public List<byte> R = new List<byte>();

			/// <summary>Kinds: 0 tap, 1 flick, 2 slide start, 3 slide end, 4 trace.</summary>
			public List<byte> K = new List<byte>();

			/// <summary>First and last lane of each note, as the chart has them.</summary>
			public List<byte> Ls = new List<byte>();

			public List<byte> Le = new List<byte>();

			/// <summary>What interrupted the live: [song time in ms, kind] (<see cref="Pause"/>, <see cref="Left"/>).</summary>
			public List<int[]> E = new List<int[]>();

			public int Count => T.Count;
		}

		public const int None = short.MinValue;

		public const byte Tap = 0, Flick = 1, HoldStart = 2, HoldEnd = 3, Trace = 4;

		/// <summary>Interruptions: the player paused, or the app went to the background (the game pauses the live then).</summary>
		public const int Pause = 0, Left = 1;

		private static Data data = new Data();
		private static int leftFrame = Never, pausedFrame = Never;

		/// <summary>The app left and the game's own pause for it lie at most this many frames apart, in either order.</summary>
		private const int LeftFrames = 3, Never = -1000;

		/// <summary>A new live, or 从头再来 in the pause menu.</summary>
		public static void Reset()
		{
			data = new Data();
			leftFrame = pausedFrame = Never;
		}

		/// <summary>LiveEntryPoint.SoloLivePaused: the live paused at song time <paramref name="ms"/>.</summary>
		public static void Paused(int ms)
		{
			pausedFrame = Time.frameCount;
			data.E.Add(new[] { Math.Max(0, ms), pausedFrame - leftFrame <= LeftFrames ? Left : Pause });
		}

		/// <summary>The app went to the background; the game pauses the live for it.</summary>
		public static void Background()
		{
			leftFrame = Time.frameCount;
			if (leftFrame - pausedFrame <= LeftFrames && data.E.Count > 0) data.E[data.E.Count - 1][1] = Left;
		}

		/// <summary>LiveEntryPoint.SoloLiveJudged: every note as it was judged, when the live has ended.</summary>
		public static void Judged(IReadOnlyDictionary<int, INoteSimulateResult> notes)
		{
			foreach (INoteSimulateResult n in notes.Values.OrderBy(x => x.Note.MusicScorePosition.TimeMs).ThenBy(x => x.NoteId))
			{
				INoteSimulateJudgementResult j = n.JudgementResult;
				byte kind = Kind(n.Note.NoteOperateType, j.JudgementType), result = Code(j.Judgement);
				if (kind == byte.MaxValue || result == byte.MaxValue) continue;
				int late = j.OriginJudgementDiffTimeMs;
				bool pressed = kind <= HoldStart && result > 0 && late != int.MaxValue && late != int.MinValue;
				data.T.Add(n.Note.MusicScorePosition.TimeMs);
				data.O.Add(pressed ? Mathf.Clamp(-late, -30000, 30000) : None);
				data.R.Add(result);
				data.K.Add(kind);
				data.Ls.Add((byte)Mathf.Clamp(n.Note.LaneStartIndex, 0, 255));
				data.Le.Add((byte)Mathf.Clamp(n.Note.LaneEndIndex, 0, 255));
			}
		}

		/// <summary>The notes recorded since the last reset (null when none), and starts over.</summary>
		public static Data Take()
		{
			Data d = data;
			Reset();
			return d.Count > 0 ? d : null;
		}

		private static byte Kind(NoteOperateType operate, NoteJudgementType judgement)
		{
			switch (operate)
			{
			case NoteOperateType.None:
			case NoteOperateType.SlideConnection:
			case NoteOperateType.SlideConnectionTrace:
			case NoteOperateType.HiddenSlideBegin:
			case NoteOperateType.HiddenSlideEnd:
			case NoteOperateType.GuideBegin:
			case NoteOperateType.GuideEnd:
			case NoteOperateType.Combo:
			case NoteOperateType.ComboSkip:
			case NoteOperateType.Hidden:
			case NoteOperateType.InvalidHidden:
				return byte.MaxValue;
			}
			switch (judgement)
			{
			case NoteJudgementType.Normal:
			case NoteJudgementType.EasyNormal:
				return Tap;
			case NoteJudgementType.Flick:
			case NoteJudgementType.SlideEndFlick:
				return Flick;
			case NoteJudgementType.SlideBegin:
			case NoteJudgementType.SlideBeginEasy:
				return HoldStart;
			case NoteJudgementType.SlideEnd:
				return HoldEnd;
			default:
				return Trace;
			}
		}

		private static byte Code(NoteSimulateJudgement j)
		{
			switch (j)
			{
			case NoteSimulateJudgement.Miss:
				return 0;
			case NoteSimulateJudgement.Bad:
				return 1;
			case NoteSimulateJudgement.Good:
				return 2;
			case NoteSimulateJudgement.Great:
				return 3;
			case NoteSimulateJudgement.Perfect:
			case NoteSimulateJudgement.Just:
			case NoteSimulateJudgement.Excellent:
				return 4;
			default:
				return byte.MaxValue;
			}
		}

		/// <summary>Mean and spread of a set of offsets (ms).</summary>
		public struct Summary
		{
			public int N;
			public float Mean;
			public float Sd;
			public int FastN;
			public float FastMean;
			public int LateN;
			public float LateMean;

			/// <summary>The P95 区间: the middle 95% of the offsets lie between these (the 2.5% and the 97.5% point).</summary>
			public float Lo, Hi;

			/// <summary>Half the width of the 95% confidence interval of the mean.</summary>
			public float Ci95 => N > 1 ? 1.96f * Sd / Mathf.Sqrt(N) : 0f;

			/// <summary>Enough notes for a P95 区间 to say anything.</summary>
			public bool HasP95 => N >= 10;
		}

		/// <summary>Offsets up to this count as neither early nor late: the game's JUST window (MasterLiveJudgementTiming).</summary>
		public const float JustHalfMs = 2f;

		public static Summary Summarize(IEnumerable<int> offsets)
		{
			var s = new Summary();
			double sum = 0, sq = 0, fast = 0, late = 0;
			var sorted = new List<int>();
			foreach (int o in offsets)
			{
				if (o == None) continue;
				sorted.Add(o);
				s.N++;
				sum += o;
				sq += (double)o * o;
				if (o > JustHalfMs)
				{
					s.FastN++;
					fast += o;
				}
				else if (o < -JustHalfMs)
				{
					s.LateN++;
					late += o;
				}
			}
			if (s.N == 0) return s;
			s.Mean = (float)(sum / s.N);
			s.Sd = s.N > 1 ? (float)Math.Sqrt(Math.Max(0.0, (sq - sum * sum / s.N) / (s.N - 1))) : 0f;
			s.FastMean = s.FastN > 0 ? (float)(fast / s.FastN) : 0f;
			s.LateMean = s.LateN > 0 ? (float)(late / s.LateN) : 0f;
			sorted.Sort();
			s.Lo = Quantile(sorted, 0.025f);
			s.Hi = Quantile(sorted, 0.975f);
			return s;
		}

		/// <summary>The value a part <paramref name="q"/> of the sorted values lies below (between two values by proportion).</summary>
		private static float Quantile(List<int> sorted, float q)
		{
			float at = q * (sorted.Count - 1);
			int i = Mathf.FloorToInt(at);
			return Mathf.Lerp(sorted[i], sorted[Mathf.Min(i + 1, sorted.Count - 1)], at - i);
		}

		/// <summary>"偏早 3.2 ms" / "偏晚 …" / "不早不晚".</summary>
		public static string Lean(float meanMs)
		{
			if (Mathf.Abs(meanMs) < 0.05f) return "不早不晚";
			return (meanMs > 0f ? "偏早 " : "偏晚 ") + Mathf.Abs(meanMs).ToString("0.0") + " ms";
		}

		/// <summary>An offset in whole ms by its side: "早 32", "晚 34", "0".</summary>
		public static string Side(float ms)
		{
			int v = Mathf.RoundToInt(ms);
			return v > 0 ? "早 " + v : v < 0 ? "晚 " + -v : "0";
		}

		/// <summary>The notes between two offsets: "晚 34～早 32 ms".</summary>
		public static string Span(float lo, float hi) => Side(lo) + "～" + Side(hi) + " ms";
	}
}
